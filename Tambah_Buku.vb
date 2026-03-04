Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing.Printing
Imports System.IO

Public Class Tambah_Buku

    Private koneksi As String = GlobalSession.koneksi

    Private SelectedIDBuku As Integer = 0
    Private CurrentGenreFilter As String = "Semua Genre"
    Private CurrentKeyword As String = ""

    Private WithEvents pd As New PrintDocument()
    Private pvd As New PrintPreviewDialog()
    Private printRowIndex As Integer = 0
    Private printPageNumber As Integer = 1
    Private namaFakultasDicetak As String = ""

    Private Sub Buku_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadGenreToComboBox(cbGenre)
        LoadGenreToComboBox(cbFilterGenre)

        cbFilterGenre.Text = CurrentGenreFilter

        LoadDataBuku()
        BersihkanInput()
    End Sub

    Private Function GetNamaFakultasFromDB(ByVal idFakultas As Integer) As String
        If idFakultas = 0 Then
            Return "SEMUA FAKULTAS"
        End If

        Dim namaFakultas As String = "FAKULTAS TIDAK DIKETAHUI"
        Dim query As String = "SELECT nama_fakultas FROM fakultas WHERE id_fakultas = @idFakultas"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultas)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        namaFakultas = result.ToString().Trim().ToUpper()
                    End If
                End Using
            End Using
        Catch ex As Exception
        End Try

        Return namaFakultas
    End Function

    Private Sub LoadGenreToComboBox(ByVal cb As ComboBox)
        Dim currentText As String = cb.Text
        cb.Items.Clear()
        If cb.Name = "cbFilterGenre" Then
            cb.Items.Add("Semua Genre")
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String

                If GlobalSession.RoleLogin = "superadmin" Then
                    query = "SELECT DISTINCT genre FROM buku WHERE genre IS NOT NULL AND genre != '' ORDER BY genre"
                Else
                    query = "SELECT DISTINCT genre FROM buku WHERE id_fakultas = @idFakultas AND genre IS NOT NULL AND genre != '' ORDER BY genre"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    End If
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cb.Items.Add(reader.GetString("genre"))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar genre: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        cb.Text = currentText
        If cb.Name = "cbFilterGenre" AndAlso String.IsNullOrEmpty(currentText) Then
            cb.Text = CurrentGenreFilter
        End If
    End Sub

    Private Sub LoadDataBuku(Optional keyword As String = "", Optional genreFilter As String = "Semua Genre")
        Dim idFakultasSesi As Integer = GlobalSession.ID_Fakultas
        Dim isSuperAdmin As Boolean = (GlobalSession.RoleLogin = "superadmin")

        Dim query As String = "SELECT id_buku, judul_buku, genre, pengarang, penerbit, tahun_terbit, stok " &
                           "FROM Buku " &
                           "WHERE 1=1 "
        query &= " AND judul_buku != 'GENRE DUMMY' "

        If Not isSuperAdmin Then
            query &= " AND id_fakultas = @idFakultas "
        End If
        If genreFilter <> "Semua Genre" Then
            query &= " AND genre = @genreFilter "
        End If
        If Not String.IsNullOrEmpty(keyword) Then
            query &= " AND (judul_buku LIKE @keyword OR pengarang LIKE @keyword OR penerbit LIKE @keyword) "
        End If
        query &= " ORDER BY judul_buku"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If Not isSuperAdmin Then
                        cmd.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    End If
                    If genreFilter <> "Semua Genre" Then
                        cmd.Parameters.AddWithValue("@genreFilter", genreFilter)
                    End If
                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DataGridView1.DataSource = table
                        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data buku: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub BersihkanInput()
        txtIDBuku.Clear()
        txtJudul.Clear()
        cbGenre.SelectedIndex = -1
        cbGenre.Text = ""
        txtPengarang.Clear()
        txtPenerbit.Clear()
        txtTahunTerbit.Clear()
        txtStok.Clear()
        SelectedIDBuku = 0
        txtIDBuku.ReadOnly = True
        txtIDBuku.Enabled = True
        txtJudul.ReadOnly = False
        txtJudul.Enabled = True
        txtPengarang.ReadOnly = False
        txtPengarang.Enabled = True
        txtPenerbit.ReadOnly = False
        txtPenerbit.Enabled = True
        txtTahunTerbit.ReadOnly = False
        txtTahunTerbit.Enabled = True
        txtStok.ReadOnly = False
        txtStok.Enabled = True
        cbGenre.Enabled = True
        btnTambah.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False
    End Sub

    Private Sub filter_buku_Click(sender As Object, e As EventArgs) Handles filter_buku.Click
        Dim genreBaru As String = InputBox("Masukkan Nama Genre Baru:", "Tambah Filter Genre Baru")
        If String.IsNullOrWhiteSpace(genreBaru) Then
            MessageBox.Show("Penambahan Genre dibatalkan.", "Batal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim genreTrimmed As String = genreBaru.Trim()
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim idFakultasSesi As Integer = GlobalSession.ID_Fakultas

                Dim queryCek As String = "SELECT COUNT(*) FROM buku WHERE genre = @genreBaru AND id_fakultas = @idFakultas"
                Using cmdCek As New MySqlCommand(queryCek, conn)
                    cmdCek.Parameters.AddWithValue("@genreBaru", genreTrimmed)
                    cmdCek.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then
                        MessageBox.Show("Genre '" & genreTrimmed & "' sudah ada.", "Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End Using

                Dim queryInsert As String = "INSERT INTO buku (judul_buku, genre, stok, id_fakultas) " &
                                     "VALUES ('GENRE DUMMY', @genreBaru, 0, @idFakultas)"
                Using cmdInsert As New MySqlCommand(queryInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@genreBaru", genreTrimmed)
                    cmdInsert.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    cmdInsert.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Genre '" & genreTrimmed & "' berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadGenreToComboBox(cbGenre)
            LoadGenreToComboBox(cbFilterGenre)
            cbGenre.Text = genreTrimmed
            LoadDataBuku(CurrentKeyword, CurrentGenreFilter)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan Genre baru: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cbFilterGenre_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbFilterGenre.SelectedIndexChanged
        CurrentGenreFilter = cbFilterGenre.Text
        LoadDataBuku(CurrentKeyword, CurrentGenreFilter)
        BersihkanInput()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        CurrentKeyword = txtCari.Text.Trim()
        LoadDataBuku(CurrentKeyword, CurrentGenreFilter)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        BersihkanInput()
        txtCari.Clear()
        cbFilterGenre.SelectedIndex = 0
        cbFilterGenre.Text = "Semua Genre"
        CurrentGenreFilter = "Semua Genre"
        CurrentKeyword = ""
        LoadDataBuku()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If String.IsNullOrEmpty(txtJudul.Text) Or String.IsNullOrEmpty(cbGenre.Text) Or cbGenre.Text = "Semua Genre" Then
            MessageBox.Show("Judul dan Genre wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If String.IsNullOrEmpty(txtStok.Text) Or Not IsNumeric(txtStok.Text) Then
            MessageBox.Show("Stok wajib diisi dan harus berupa angka.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim idFakultasSesi As Integer = GlobalSession.ID_Fakultas
            Dim query As String = "INSERT INTO Buku (judul_buku, genre, pengarang, penerbit, tahun_terbit, stok, id_fakultas) VALUES (@judul, @genre, @pengarang, @penerbit, @tahun, @stok, @idFakultas)"

            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim())
                    cmd.Parameters.AddWithValue("@genre", cbGenre.Text)
                    cmd.Parameters.AddWithValue("@pengarang", txtPengarang.Text)
                    cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text)
                    cmd.Parameters.AddWithValue("@tahun", txtTahunTerbit.Text)
                    cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text))
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data buku berhasil ditambahkan.", "Sukses")
            LoadDataBuku(CurrentKeyword, CurrentGenreFilter)
            BersihkanInput()
        Catch ex As Exception
            MessageBox.Show("Error saat menambah data: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If SelectedIDBuku = 0 Then Exit Sub

        If String.IsNullOrEmpty(txtJudul.Text) Or String.IsNullOrEmpty(cbGenre.Text) Or cbGenre.Text = "Semua Genre" Then
            MessageBox.Show("Judul dan Genre wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If String.IsNullOrEmpty(txtStok.Text) Or Not IsNumeric(txtStok.Text) Then
            MessageBox.Show("Stok wajib diisi dan harus berupa angka.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim idFakultasSesi As Integer = GlobalSession.ID_Fakultas
            Dim query As String = "UPDATE Buku SET judul_buku=@judul, genre=@genre, pengarang=@pengarang, penerbit=@penerbit, tahun_terbit=@tahun, stok=@stok " &
                              "WHERE id_buku = @idBuku AND id_fakultas = @idFakultas"

            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@judul", txtJudul.Text.Trim())
                    cmd.Parameters.AddWithValue("@genre", cbGenre.Text)
                    cmd.Parameters.AddWithValue("@pengarang", txtPengarang.Text)
                    cmd.Parameters.AddWithValue("@penerbit", txtPenerbit.Text)
                    cmd.Parameters.AddWithValue("@tahun", txtTahunTerbit.Text)
                    cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text))
                    cmd.Parameters.AddWithValue("@idBuku", SelectedIDBuku)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data buku berhasil diubah.", "Sukses")
            LoadDataBuku(CurrentKeyword, CurrentGenreFilter)
            BersihkanInput()
        Catch ex As Exception
            MessageBox.Show("Error saat mengubah data: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If SelectedIDBuku = 0 Then Exit Sub
        If MessageBox.Show("Apakah Anda yakin ingin menghapus buku '" & txtJudul.Text & "'?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Exit Sub
        End If

        Try
            Dim idFakultasSesi As Integer = GlobalSession.ID_Fakultas
            Dim query As String = "DELETE FROM Buku WHERE id_buku = @idBuku AND id_fakultas = @idFakultas"

            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idBuku", SelectedIDBuku)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data buku berhasil dihapus.", "Sukses")
            LoadDataBuku(CurrentKeyword, CurrentGenreFilter)
            BersihkanInput()
        Catch ex As MySqlException
            If ex.Number = 1451 Then
                MessageBox.Show("Gagal menghapus! Buku ini masih terdata di riwayat peminjaman.", "Error Relasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Error saat menghapus data: " & ex.Message, "Error Database")
            End If
        Catch ex As Exception
            MessageBox.Show("Error saat menghapus data: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 AndAlso Not DataGridView1.Rows(e.RowIndex).IsNewRow Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            SelectedIDBuku = Convert.ToInt32(row.Cells("id_buku").Value)
            txtIDBuku.Text = SelectedIDBuku.ToString()
            txtJudul.Text = row.Cells("judul_buku").Value.ToString()
            cbGenre.Text = row.Cells("genre").Value.ToString()
            txtPengarang.Text = row.Cells("pengarang").Value.ToString()
            txtPenerbit.Text = row.Cells("penerbit").Value.ToString()
            txtTahunTerbit.Text = row.Cells("tahun_terbit").Value.ToString()
            txtStok.Text = row.Cells("stok").Value.ToString()

            btnTambah.Enabled = False
            btnUbah.Enabled = True
            btnHapus.Enabled = True
            txtIDBuku.ReadOnly = True

            txtJudul.Enabled = True
            txtPengarang.Enabled = True
            txtPenerbit.Enabled = True
            txtTahunTerbit.Enabled = True
            txtStok.Enabled = True
            cbGenre.Enabled = True
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If GlobalSession.RoleLogin = "superadmin" Then
            namaFakultasDicetak = "SEMUA FAKULTAS"
        ElseIf Not String.IsNullOrEmpty(GlobalSession.NamaFakultas) Then
            namaFakultasDicetak = GlobalSession.NamaFakultas.ToUpper()
        Else
            namaFakultasDicetak = GetNamaFakultasFromDB(GlobalSession.ID_Fakultas)
        End If

        printRowIndex = 0
        printPageNumber = 1

        pd.DocumentName = "Laporan Data Buku"
        pvd.Document = pd
        pvd.PrintPreviewControl.Zoom = 1.0
        pvd.WindowState = FormWindowState.Maximized
        pvd.ShowDialog()
    End Sub

    Private Sub pd_PrintPage(sender As Object, e As PrintPageEventArgs) Handles pd.PrintPage
        Dim headerFont As Font = Nothing
        Dim bodyFont As Font = Nothing
        Dim titleFont As Font = Nothing
        Dim subtitleFont As Font = Nothing
        Dim normalFont As Font = Nothing
        Dim formatCenter As StringFormat = Nothing
        Dim formatLeft As StringFormat = Nothing
        Dim formatRight As StringFormat = Nothing
        Dim logo As Image = Nothing

        Try
            titleFont = New Font("Arial", 14, FontStyle.Bold)
            subtitleFont = New Font("Arial", 10, FontStyle.Bold)
            headerFont = New Font("Arial", 9, FontStyle.Bold)
            bodyFont = New Font("Arial", 9, FontStyle.Regular)
            normalFont = New Font("Arial", 8, FontStyle.Regular)

            Dim leftMargin As Integer = e.MarginBounds.Left
            Dim rightMargin As Integer = e.MarginBounds.Right
            Dim pageWidth As Integer = e.MarginBounds.Width
            Dim topMargin As Integer = e.MarginBounds.Top
            Dim currentY As Integer = topMargin
            Dim currentX As Integer = leftMargin

            Dim cellHeight As Integer = bodyFont.GetHeight(e.Graphics) + 8
            Dim headerRowHeight As Integer = headerFont.GetHeight(e.Graphics) + 10

            formatCenter = New StringFormat()
            formatCenter.Alignment = StringAlignment.Center
            formatCenter.LineAlignment = StringAlignment.Center

            formatLeft = New StringFormat()
            formatLeft.Alignment = StringAlignment.Near
            formatLeft.LineAlignment = StringAlignment.Center
            formatLeft.Trimming = StringTrimming.EllipsisCharacter

            formatRight = New StringFormat()
            formatRight.Alignment = StringAlignment.Far
            formatRight.LineAlignment = StringAlignment.Center
            formatRight.Trimming = StringTrimming.EllipsisCharacter

            Dim logoWidth As Integer = 80
            Dim logoHeight As Integer = 80
            Dim logoPath As String = Application.StartupPath & "\unesa_logo.png"
            If File.Exists(logoPath) Then
                logo = Image.FromFile(logoPath)
            End If

            If printPageNumber = 1 Then
                Dim logoRect As New Rectangle(leftMargin, currentY, logoWidth, logoHeight)
                If logo IsNot Nothing Then
                    e.Graphics.DrawImage(logo, logoRect)
                End If

                Dim headerTextLeft As Integer = leftMargin + logoWidth + 10
                Dim headerTextWidth As Integer = pageWidth - logoWidth - 10
                Dim headerTextRect As New Rectangle(headerTextLeft, currentY, headerTextWidth, logoHeight)

                Dim namaKementerian As String = "KEMENTERIAN PENDIDIKAN, KEBUDAYAAN, RISET, DAN TEKNOLOGI"
                Dim namaUniversitas As String = "UNIVERSITAS NEGERI SURABAYA"
                Dim namaFakultasLine As String = namaFakultasDicetak

                If namaFakultasDicetak <> "SEMUA FAKULTAS" AndAlso Not namaFakultasDicetak.StartsWith("FAKULTAS ") Then
                    namaFakultasLine = "FAKULTAS " & namaFakultasDicetak
                End If

                Dim headerLines As New List(Of String)()
                headerLines.Add(namaKementerian)
                headerLines.Add(namaFakultasLine)
                headerLines.Add(namaUniversitas)
                headerLines.Add("PERPUSTAKAAN")

                Dim lineY As Integer = topMargin + CInt((logoHeight - (headerLines.Count * subtitleFont.GetHeight(e.Graphics))) / 2)
                If lineY < topMargin Then lineY = topMargin

                For Each line As String In headerLines
                    Dim lineSize As SizeF = e.Graphics.MeasureString(line, subtitleFont)
                    Dim lineX As Integer = headerTextLeft + CInt((headerTextWidth - lineSize.Width) / 2)
                    e.Graphics.DrawString(line, subtitleFont, Brushes.Black, lineX, lineY)
                    lineY += CInt(lineSize.Height)
                Next
                currentY = topMargin + logoHeight + 20
            End If

            Dim reportTitle As String = "DAFTAR BUKU"
            e.Graphics.DrawString(reportTitle, titleFont, Brushes.Black, leftMargin + (pageWidth - e.Graphics.MeasureString(reportTitle, titleFont).Width) / 2, currentY)
            currentY += 40

            Dim totalWidth As Integer = pageWidth
            Dim colWidths As Integer() = {
                CInt(totalWidth * 0.05),
                CInt(totalWidth * 0.07),
                CInt(totalWidth * 0.25),
                CInt(totalWidth * 0.1),
                CInt(totalWidth * 0.18),
                CInt(totalWidth * 0.18),
                CInt(totalWidth * 0.1),
                CInt(totalWidth * 0.07)
            }

            currentX = leftMargin

            For i As Integer = 0 To DataGridView1.Columns.Count
                Dim colText As String = ""
                Dim currentColWidth As Integer = 0

                If i = 0 Then
                    colText = "NO."
                    currentColWidth = colWidths(0)
                Else
                    Dim col As DataGridViewColumn = DataGridView1.Columns(i - 1)
                    colText = col.HeaderText
                    currentColWidth = colWidths(i)
                End If

                Dim headerRect As New Rectangle(currentX, currentY, currentColWidth, headerRowHeight)

                e.Graphics.FillRectangle(Brushes.LightGray, headerRect)
                e.Graphics.DrawRectangle(Pens.Black, headerRect)
                e.Graphics.DrawString(colText, headerFont, Brushes.Black, headerRect, formatCenter)

                currentX += currentColWidth
            Next
            currentY += headerRowHeight

            While printRowIndex < DataGridView1.Rows.Count
                Dim row As DataGridViewRow = DataGridView1.Rows(printRowIndex)
                If row.IsNewRow Then
                    printRowIndex += 1
                    Continue While
                End If

                If currentY + cellHeight > e.MarginBounds.Bottom - 30 Then
                    e.HasMorePages = True
                    printPageNumber += 1
                    Return
                End If

                currentX = leftMargin

                Dim noRect As New Rectangle(currentX, currentY, colWidths(0), cellHeight)
                e.Graphics.DrawRectangle(Pens.Black, noRect)
                e.Graphics.DrawString((printRowIndex + 1).ToString(), bodyFont, Brushes.Black, noRect, formatCenter)
                currentX += colWidths(0)

                For i As Integer = 0 To DataGridView1.Columns.Count - 1
                    Dim cellRect As New Rectangle(currentX, currentY, colWidths(i + 1), cellHeight)
                    Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")

                    e.Graphics.DrawRectangle(Pens.Black, cellRect)
                    Dim cellFormat As StringFormat
                    If DataGridView1.Columns(i).Name = "stok" Or DataGridView1.Columns(i).Name = "id_buku" Then
                        cellFormat = formatCenter
                    Else
                        cellFormat = formatLeft
                    End If

                    e.Graphics.DrawString(cellValue, bodyFont, Brushes.Black, cellRect, cellFormat)

                    currentX += colWidths(i + 1)
                Next

                currentY += cellHeight
                printRowIndex += 1

            End While

            Dim pageNumText As String = "Halaman " & printPageNumber.ToString()
            Dim pageNumSize As SizeF = e.Graphics.MeasureString(pageNumText, normalFont)
            e.Graphics.DrawString(pageNumText, normalFont, Brushes.Black, e.MarginBounds.Right - pageNumSize.Width, e.MarginBounds.Bottom + 5)

            e.HasMorePages = False

        Catch ex As Exception
            MessageBox.Show("Gagal memproses dokumen print: " & ex.Message, "Error Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If titleFont IsNot Nothing Then titleFont.Dispose()
            If subtitleFont IsNot Nothing Then subtitleFont.Dispose()
            If headerFont IsNot Nothing Then headerFont.Dispose()
            If bodyFont IsNot Nothing Then bodyFont.Dispose()
            If normalFont IsNot Nothing Then normalFont.Dispose()
            If formatCenter IsNot Nothing Then formatCenter.Dispose()
            If formatLeft IsNot Nothing Then formatLeft.Dispose()
            If formatRight IsNot Nothing Then formatRight.Dispose()
            If logo IsNot Nothing Then logo.Dispose()

            If Not e.HasMorePages Then
                printRowIndex = 0
                printPageNumber = 1
            End If
        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
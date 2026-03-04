Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO

Public Class Anggota

    Dim koneksi As String = "server=localhost;user id=root;password=;database=perpustakaan_fakultas"
    Private SelectedNIM As String = ""
    Private CurrentProdiFilter As String = "Semua Prodi"
    Private CurrentKeyword As String = ""

    Private WithEvents pd As New PrintDocument()
    Private pvd As New PrintPreviewDialog()
    Private printRowIndex As Integer = 0
    Private printPageNumber As Integer = 1
    Private namaFakultasDicetak As String = ""

    Private Sub LoadData(Optional keyword As String = "", Optional prodiFilter As String = "Semua Prodi")
        Try
            Dim idFakultasAdmin As Integer = GlobalSession.ID_Fakultas
            Dim isSuperAdmin As Boolean = (GlobalSession.RoleLogin = "superadmin")

            Dim query As String = "SELECT nim, nama, jenis_kelamin, prodi, no_hp FROM mahasiswa WHERE 1=1 "
            query &= " AND nama != 'PRODI DUMMY' "

            If Not isSuperAdmin Then
                query &= " AND id_fakultas = @idFakultas "
            End If
            If prodiFilter <> "Semua Prodi" Then
                query &= " AND prodi = @prodiFilter "
            End If
            If Not String.IsNullOrEmpty(keyword) Then
                query &= " AND (nim LIKE @keyword OR nama LIKE @keyword) "
            End If
            query &= " ORDER BY nim DESC"

            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If Not isSuperAdmin Then
                        cmd.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    End If
                    If prodiFilter <> "Semua Prodi" Then
                        cmd.Parameters.AddWithValue("@prodiFilter", prodiFilter)
                    End If
                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DGVAnggota.DataSource = table
                        DGVAnggota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data anggota: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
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

    Private Sub BersihkanInput()
        txtNIM.Clear()
        txtNama.Clear()
        cbJenisKelamin.SelectedIndex = -1
        cbProdi.SelectedIndex = -1
        txtNoHP.Clear()
        SelectedNIM = ""
        txtNIM.ReadOnly = False
        btnTambah.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False
        txtNIM.Focus()
    End Sub

    Private Sub LoadProdiToComboBox(ByVal cb As ComboBox)
        Dim currentText As String = cb.Text
        cb.Items.Clear()
        If cb.Name = "ComboBox2" Then
            cb.Items.Add("Semua Prodi")
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String
                If GlobalSession.RoleLogin = "superadmin" Then
                    query = "SELECT DISTINCT prodi FROM mahasiswa WHERE prodi IS NOT NULL AND prodi != '' ORDER BY prodi"
                Else
                    query = "SELECT DISTINCT prodi FROM mahasiswa WHERE id_fakultas = @idFakultas AND prodi IS NOT NULL AND prodi != '' ORDER BY prodi"
                End If

                Using cmd As New MySqlCommand(query, conn)
                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    End If
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cb.Items.Add(reader.GetString("prodi"))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat daftar prodi: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        cb.Text = currentText
        If cb.Name = "ComboBox2" AndAlso String.IsNullOrEmpty(currentText) Then
            cb.Text = CurrentProdiFilter
        End If
    End Sub

    Private Sub Anggota_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbJenisKelamin.Items.Clear()
        cbJenisKelamin.Items.Add("Laki-laki")
        cbJenisKelamin.Items.Add("Perempuan")

        LoadProdiToComboBox(cbProdi)
        LoadProdiToComboBox(ComboBox2)
        ComboBox2.Text = CurrentProdiFilter

        LoadData()
        BersihkanInput()
    End Sub

    Private Sub ButtonTambalFilter_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim prodiBaru As String = InputBox("Masukkan Nama Prodi Baru:", "Tambah Filter Prodi Baru")
        If String.IsNullOrWhiteSpace(prodiBaru) Then
            MessageBox.Show("Penambahan Prodi dibatalkan.", "Batal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim prodiTrimmed As String = prodiBaru.Trim()
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim idFakultasSesi As Integer = GlobalSession.ID_Fakultas

                Dim queryCek As String = "SELECT COUNT(*) FROM mahasiswa WHERE prodi = @prodiBaru AND id_fakultas = @idFakultas"
                Using cmdCek As New MySqlCommand(queryCek, conn)
                    cmdCek.Parameters.AddWithValue("@prodiBaru", prodiTrimmed)
                    cmdCek.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then
                        MessageBox.Show("Prodi '" & prodiTrimmed & "' sudah ada.", "Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End Using

                Dim dummyNIM As String = GenerateDummyNIM(prodiTrimmed)
                Dim queryInsert As String = "INSERT INTO mahasiswa (nim, nama, jenis_kelamin, prodi, no_hp, id_fakultas) " &
                              "VALUES (@nim, 'PRODI DUMMY', 'Laki-laki', @prodiBaru, '0', @idFakultas)"
                Using cmdInsert As New MySqlCommand(queryInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@nim", dummyNIM)
                    cmdInsert.Parameters.AddWithValue("@prodiBaru", prodiTrimmed)
                    cmdInsert.Parameters.AddWithValue("@idFakultas", idFakultasSesi)
                    cmdInsert.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Prodi '" & prodiTrimmed & "' berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadProdiToComboBox(ComboBox2)
            LoadProdiToComboBox(cbProdi)
            cbProdi.Text = prodiTrimmed
            LoadData(CurrentKeyword, CurrentProdiFilter)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan Prodi baru: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GenerateDummyNIM(ByVal prodiName As String) As String
        Dim uniquePart As String = DateTime.Now.ToString("mmssffff")
        Dim prefix As String = prodiName.Trim().ToUpper().Substring(0, Math.Min(4, prodiName.Trim().Length))
        Return "DUMMY-" & prefix & uniquePart
    End Function

    Private Sub TextBoxCari_TextChanged(sender As Object, e As EventArgs) Handles tbcari.TextChanged
        CurrentKeyword = tbcari.Text.Trim()
        LoadData(CurrentKeyword, CurrentProdiFilter)
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        CurrentProdiFilter = ComboBox2.Text
        LoadData(CurrentKeyword, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles Button4.Click
        BersihkanInput()
        tbcari.Clear()
        ComboBox2.SelectedIndex = 0
        CurrentProdiFilter = "Semua Prodi"
        CurrentKeyword = ""
        LoadData()
    End Sub

    Private Sub ButtonTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If String.IsNullOrEmpty(txtNIM.Text) Or String.IsNullOrEmpty(txtNama.Text) Or cbJenisKelamin.SelectedIndex = -1 Or String.IsNullOrEmpty(txtNoHP.Text) Then
            MessageBox.Show("NIM, Nama, Jenis Kelamin, dan No. HP wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If cbProdi.SelectedIndex = -1 Or cbProdi.Text = "Semua Prodi" Or String.IsNullOrEmpty(cbProdi.Text) Then
            MessageBox.Show("Prodi wajib dipilih.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String = "INSERT INTO mahasiswa (nim, nama, jenis_kelamin, prodi, no_hp, id_fakultas) VALUES (@nim, @nama, @jk, @prodi, @hp, @idFakultas)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", txtNIM.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", cbJenisKelamin.Text)
                    cmd.Parameters.AddWithValue("@prodi", cbProdi.Text)
                    cmd.Parameters.AddWithValue("@hp", txtNoHP.Text.Trim())
                    cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data anggota berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData(CurrentKeyword, CurrentProdiFilter)
            BersihkanInput()
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("NIM sudah terdaftar.", "Error Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Error saat menambah data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If String.IsNullOrEmpty(SelectedNIM) Then Exit Sub
        If String.IsNullOrEmpty(txtNama.Text) Or cbJenisKelamin.SelectedIndex = -1 Or String.IsNullOrEmpty(txtNoHP.Text) Then
            MessageBox.Show("Nama, Jenis Kelamin, dan No. HP wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If cbProdi.SelectedIndex = -1 Or cbProdi.Text = "Semua Prodi" Or String.IsNullOrEmpty(cbProdi.Text) Then
            MessageBox.Show("Prodi wajib dipilih.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String = "UPDATE mahasiswa SET nama = @nama, jenis_kelamin = @jk, prodi = @prodi, no_hp = @hp WHERE nim = @nimLama AND id_fakultas = @idFakultas"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                    cmd.Parameters.AddWithValue("@jk", cbJenisKelamin.Text)
                    cmd.Parameters.AddWithValue("@prodi", cbProdi.Text)
                    cmd.Parameters.AddWithValue("@hp", txtNoHP.Text.Trim())
                    cmd.Parameters.AddWithValue("@nimLama", SelectedNIM)
                    cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data anggota berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData(CurrentKeyword, CurrentProdiFilter)
            BersihkanInput()
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat mengubah data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If String.IsNullOrEmpty(SelectedNIM) Then Exit Sub
        If MessageBox.Show("Apakah Anda yakin ingin menghapus data " & txtNama.Text & " (" & SelectedNIM & ")?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Exit Sub
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Dim query As String = "DELETE FROM mahasiswa WHERE nim = @nimLama AND id_fakultas = @idFakultas"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nimLama", SelectedNIM)
                    cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data anggota berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData(CurrentKeyword, CurrentProdiFilter)
            BersihkanInput()
        Catch ex As MySqlException
            If ex.Number = 1451 Then
                MessageBox.Show("Gagal menghapus! Anggota ini masih memiliki riwayat peminjaman.", "Error Relasi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Else
                MessageBox.Show("Error saat menghapus data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat menghapus data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextBox_HandleEnter(ByVal sender As Object, ByVal e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Me.SelectNextControl(DirectCast(sender, Control), True, True, True, True)
        End If
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNIM.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNama.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub ComboBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles cbJenisKelamin.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub ComboBox3_KeyDown(sender As Object, e As KeyEventArgs) Handles cbProdi.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub TextBox4_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNoHP.KeyDown
        TextBox_HandleEnter(sender, e)
    End Sub
    Private Sub TextBox5_KeyDown(sender As Object, e As KeyEventArgs) Handles tbcari.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If GlobalSession.RoleLogin = "superadmin" Then
            namaFakultasDicetak = "SEMUA FAKULTAS"
        ElseIf Not String.IsNullOrEmpty(GlobalSession.NamaFakultas) Then
            namaFakultasDicetak = GlobalSession.NamaFakultas.ToUpper()
        Else
            namaFakultasDicetak = GetNamaFakultasFromDB(GlobalSession.ID_Fakultas)
        End If

        printRowIndex = 0
        printPageNumber = 1

        pd.DocumentName = "Laporan Data Mahasiswa"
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
        Dim logo As Image = Nothing

        Try
            titleFont = New Font("Arial", 14, FontStyle.Bold)
            subtitleFont = New Font("Arial", 10, FontStyle.Bold)
            headerFont = New Font("Arial", 9, FontStyle.Bold)
            bodyFont = New Font("Arial", 9, FontStyle.Regular)
            normalFont = New Font("Arial", 8, FontStyle.Regular)

            Dim leftMargin As Integer = e.MarginBounds.Left
            Dim topMargin As Integer = e.MarginBounds.Top
            Dim pageWidth As Integer = e.MarginBounds.Width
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

                Dim totalHeightText As Integer = CInt(headerLines.Count * subtitleFont.GetHeight(e.Graphics))
                Dim lineY As Integer = topMargin + CInt((logoHeight - totalHeightText) / 2)
                If lineY < topMargin Then lineY = topMargin

                For Each line As String In headerLines
                    Dim lineSize As SizeF = e.Graphics.MeasureString(line, subtitleFont)
                    Dim lineX As Integer = headerTextLeft + CInt((headerTextWidth - lineSize.Width) / 2)
                    e.Graphics.DrawString(line, subtitleFont, Brushes.Black, lineX, lineY)
                    lineY += CInt(lineSize.Height)
                Next

                currentY = topMargin + logoHeight + 20

                Dim reportTitle As String = "DAFTAR ANGGOTA MAHASISWA"
                Dim titleSize As SizeF = e.Graphics.MeasureString(reportTitle, titleFont)
                e.Graphics.DrawString(reportTitle, titleFont, Brushes.Black, leftMargin + (pageWidth - titleSize.Width) / 2, currentY)
                currentY += 40

            End If

            Dim totalWidth As Integer = pageWidth
            Dim colWidths As Integer() = {
              CInt(totalWidth * 0.15),
                      CInt(totalWidth * 0.25),
                      CInt(totalWidth * 0.2),
                      CInt(totalWidth * 0.15),
                      CInt(totalWidth * 0.25)
                  }

            If printPageNumber > 1 Or printRowIndex = 0 Then
                currentX = leftMargin
                For i As Integer = 0 To DGVAnggota.Columns.Count - 1
                    Dim col As DataGridViewColumn = DGVAnggota.Columns(i)
                    Dim headerRect As New Rectangle(currentX, currentY, colWidths(i), headerRowHeight)

                    e.Graphics.FillRectangle(Brushes.LightGray, headerRect)
                    e.Graphics.DrawRectangle(Pens.Black, headerRect)
                    e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, headerRect, formatLeft)

                    currentX += colWidths(i)
                Next
                currentY += headerRowHeight
            End If

            While printRowIndex < DGVAnggota.Rows.Count
                Dim row As DataGridViewRow = DGVAnggota.Rows(printRowIndex)

                If row.IsNewRow Then
                    printRowIndex += 1
                    Continue While
                End If

                If currentY + cellHeight > e.MarginBounds.Bottom Then
                    e.HasMorePages = True
                    printPageNumber += 1
                    Return
                End If

                currentX = leftMargin

                For i As Integer = 0 To DGVAnggota.Columns.Count - 1
                    Dim cellRect As New Rectangle(currentX, currentY, colWidths(i), cellHeight)
                    Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")

                    e.Graphics.DrawRectangle(Pens.Black, cellRect)
                    e.Graphics.DrawString(cellValue, bodyFont, Brushes.Black, cellRect, formatLeft)

                    currentX += colWidths(i)
                Next

                currentY += cellHeight
                printRowIndex += 1

            End While

            Dim pageNumText As String = "Halaman " & printPageNumber.ToString()
            Dim pageNumSize As SizeF = e.Graphics.MeasureString(pageNumText, normalFont)
            e.Graphics.DrawString(pageNumText, normalFont, Brushes.Black, e.MarginBounds.Left + (e.MarginBounds.Width - pageNumSize.Width), e.MarginBounds.Bottom + 5)

            e.HasMorePages = False
            printRowIndex = 0
            printPageNumber = 1

        Catch ex As Exception
            MessageBox.Show("Gagal memproses dokumen print: " & ex.Message, "Error Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
            printRowIndex = 0
            printPageNumber = 1
        Finally
            If titleFont IsNot Nothing Then titleFont.Dispose()
            If subtitleFont IsNot Nothing Then subtitleFont.Dispose()
            If headerFont IsNot Nothing Then headerFont.Dispose()
            If bodyFont IsNot Nothing Then bodyFont.Dispose()
            If normalFont IsNot Nothing Then normalFont.Dispose()
            If formatCenter IsNot Nothing Then formatCenter.Dispose()
            If formatLeft IsNot Nothing Then formatLeft.Dispose()
            If logo IsNot Nothing Then logo.Dispose()

            If Not e.HasMorePages Then
                printRowIndex = 0
                printPageNumber = 1
            End If
        End Try
    End Sub

    Private Sub DGVAnggota_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVAnggota.CellClick
        If e.RowIndex >= 0 AndAlso Not DGVAnggota.Rows(e.RowIndex).IsNewRow Then
            Dim row As DataGridViewRow = DGVAnggota.Rows(e.RowIndex)
            SelectedNIM = row.Cells("nim").Value.ToString()

            txtNIM.Text = SelectedNIM
            txtNama.Text = row.Cells("nama").Value.ToString()
            cbJenisKelamin.Text = row.Cells("jenis_kelamin").Value.ToString()
            cbProdi.Text = row.Cells("prodi").Value.ToString()
            txtNoHP.Text = row.Cells("no_hp").Value.ToString()

            btnTambah.Enabled = False
            btnUbah.Enabled = True
            btnHapus.Enabled = True
            txtNIM.ReadOnly = True
        End If
    End Sub

    Private Sub DGVAnggota_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVAnggota.CellContentClick
    End Sub
    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
    End Sub
    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
    End Sub
    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter
    End Sub

End Class
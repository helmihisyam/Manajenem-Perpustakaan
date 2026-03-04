Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms

Public Class Pengembalian

    Private koneksi As String = GlobalSession.koneksi

    Private SelectedIdPeminjaman As Integer = 0
    Private SelectedIdBuku As Integer = 0
    Private SelectedTglPinjam As Date
    Private SelectedTglKembaliTarget As Date

    Private CalculatedLamaTerlambat As Integer = 0
    Private CalculatedDenda As Decimal = 0.00

    Private CurrentKeyword As String = ""
    Private CurrentProdiFilter As String = "Semua Prodi"

    Private WithEvents pdRekap As New PrintDocument()
    Private WithEvents pdTandaTerima As New PrintDocument()
    Private pvd As New PrintPreviewDialog()
    Private printRowIndex As Integer = 0
    Private printPageNumber As Integer = 1
    Private namaFakultasDicetak As String = ""
    Private namaPetugasSesi As String = ""

    Private Sub Pengembalian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        namaPetugasSesi = GetNamaPetugasFromDB(GlobalSession.ID_Petugas)
        LoadFilterComboBox()
        cbFilter.Text = "Dipinjam"
        LoadProdiToComboBox(cbProdiFilter)
        cbProdiFilter.Text = CurrentProdiFilter
        LoadData("Dipinjam", txtCari.Text, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    Private Sub LoadFilterComboBox()
        cbFilter.Items.Clear()
        cbFilter.Items.Add("Dipinjam")
        cbFilter.Items.Add("Selesai")
        cbFilter.Items.Add("Semua Status")
    End Sub

    Private Sub LoadProdiToComboBox(ByVal cb As ComboBox)
        cb.Items.Clear()
        cb.Items.Add("Semua Prodi")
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
        End Try
        cb.Text = CurrentProdiFilter
    End Sub

    Private Sub LoadData(ByVal filterStatus As String, Optional ByVal keyword As String = "", Optional ByVal filterProdi As String = "Semua Prodi")
        Dim idFakultasAdmin As Integer = GlobalSession.ID_Fakultas
        Dim isSuperAdmin As Boolean = (GlobalSession.RoleLogin = "superadmin")

        Dim query As String = "SELECT p.id_peminjaman, p.id_buku, b.judul_buku, p.nim, m.nama, m.prodi, p.tgl_pinjam, p.tgl_kembali_target, p.status, k.lama_terlambat, k.denda " &
                              "FROM peminjaman p " &
                              "JOIN mahasiswa m ON p.nim = m.nim " &
                              "JOIN buku b ON p.id_buku = b.id_buku " &
                              "JOIN pengguna pt ON p.id_petugas_pinjam = pt.id_pengguna " &
                              "LEFT JOIN pengembalian k ON p.id_peminjaman = k.id_peminjaman "

        If Not isSuperAdmin Then
            query &= " WHERE pt.id_fakultas = @idFakultas "
        Else
            query &= " WHERE 1=1 "
        End If

        If filterStatus <> "Semua Status" Then
            query &= " AND p.status = @status "
        End If

        If filterProdi <> "Semua Prodi" Then
            query &= " AND m.prodi = @prodiFilter "
        End If

        If Not String.IsNullOrEmpty(keyword) Then
            query &= " AND (p.nim LIKE @keyword OR m.nama LIKE @keyword OR b.judul_buku LIKE @keyword) "
        End If

        query &= " ORDER BY p.tgl_pinjam DESC"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If Not isSuperAdmin Then
                        cmd.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    End If
                    If filterStatus <> "Semua Status" Then
                        cmd.Parameters.AddWithValue("@status", filterStatus)
                    End If
                    If filterProdi <> "Semua Prodi" Then
                        cmd.Parameters.AddWithValue("@prodiFilter", filterProdi)
                    End If
                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DGV_Data.DataSource = table
                        DGV_Data.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                        If DGV_Data.Columns.Contains("prodi") Then DGV_Data.Columns("prodi").Visible = True
                        If DGV_Data.Columns.Contains("lama_terlambat") Then DGV_Data.Columns("lama_terlambat").Visible = True
                        If DGV_Data.Columns.Contains("denda") Then DGV_Data.Columns("denda").Visible = True
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data peminjaman: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BersihkanInput()
        SelectedIdPeminjaman = 0
        SelectedIdBuku = 0
        CalculatedLamaTerlambat = 0
        CalculatedDenda = 0.00

        dtpTglPinjam.Value = DateTime.Now
        dtpTglKembaliAktual.Value = DateTime.Now

        dtpTglPinjam.Enabled = False
        dtpTglKembaliAktual.Enabled = False

        txtJumlahDenda.Enabled = True
        txtJumlahDenda.Text = "1000.00"

        txtLamaPinjam.Clear()
        txtLamaTerlambat.Clear()
        txtDenda.Clear()

        txtLamaPinjam.ReadOnly = True
        txtLamaTerlambat.ReadOnly = True
        txtDenda.ReadOnly = True

        btnCekDenda.Enabled = False
        btnKembalikan.Enabled = False
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        BersihkanInput()
        txtCari.Clear()
        cbFilter.Text = "Dipinjam"
        cbProdiFilter.Text = "Semua Prodi"
        LoadData("Dipinjam", txtCari.Text, "Semua Prodi")
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        CurrentKeyword = txtCari.Text
        LoadData(cbFilter.Text, CurrentKeyword, cbProdiFilter.Text)
    End Sub

    Private Sub cbFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbFilter.SelectedIndexChanged
        LoadData(cbFilter.Text, txtCari.Text, cbProdiFilter.Text)
        BersihkanInput()
    End Sub

    Private Sub cbProdiFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbProdiFilter.SelectedIndexChanged
        CurrentProdiFilter = cbProdiFilter.Text
        LoadData(cbFilter.Text, txtCari.Text, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    Private Sub ButtonTambalFilter_Click(sender As Object, e As EventArgs) Handles ButtonTambalFilter.Click
        Dim prodiBaru As String = InputBox("Masukkan Nama Prodi Baru:", "Tambah Filter Prodi Baru")
        If String.IsNullOrWhiteSpace(prodiBaru) Then Exit Sub

        Dim prodiTrimmed As String = prodiBaru.Trim()
        LoadProdiToComboBox(cbProdiFilter)

        If cbProdiFilter.Items.Contains(prodiTrimmed) Then
            cbProdiFilter.Text = prodiTrimmed
        End If
    End Sub

    Private Sub DGV_Data_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Data.CellClick
        If e.RowIndex >= 0 AndAlso Not DGV_Data.Rows(e.RowIndex).IsNewRow Then
            Dim row As DataGridViewRow = DGV_Data.Rows(e.RowIndex)
            Dim statusSaatIni As String = row.Cells("status").Value.ToString()

            If statusSaatIni = "Selesai" Then
                MessageBox.Show("Buku ini sudah dikembalikan. Tidak perlu diproses lagi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Dim lamaTerlambatTersimpan As Integer = If(row.Cells("lama_terlambat").Value IsNot DBNull.Value, Convert.ToInt32(row.Cells("lama_terlambat").Value), 0)
                Dim dendaTersimpan As Decimal = If(row.Cells("denda").Value IsNot DBNull.Value, Convert.ToDecimal(row.Cells("denda").Value), 0)

                txtDenda.Text = "Rp " & dendaTersimpan.ToString("N2")
                txtLamaTerlambat.Text = lamaTerlambatTersimpan.ToString() & " hari"

                Dim tglPinjam As Date = Convert.ToDateTime(row.Cells("tgl_pinjam").Value)
                Dim tglKembaliTarget As Date = Convert.ToDateTime(row.Cells("tgl_kembali_target").Value)
                Dim lamaTarget As TimeSpan = tglKembaliTarget.Subtract(tglPinjam)
                Dim lamaPinjamTargetHari As Integer = CInt(Math.Ceiling(lamaTarget.TotalDays))
                txtLamaPinjam.Text = lamaPinjamTargetHari.ToString() & " hari"

                btnCekDenda.Enabled = False
                btnKembalikan.Enabled = False
                Return
            End If

            SelectedIdPeminjaman = Convert.ToInt32(row.Cells("id_peminjaman").Value)
            SelectedIdBuku = Convert.ToInt32(row.Cells("id_buku").Value)
            SelectedTglPinjam = Convert.ToDateTime(row.Cells("tgl_pinjam").Value)
            SelectedTglKembaliTarget = Convert.ToDateTime(row.Cells("tgl_kembali_target").Value)

            dtpTglPinjam.Value = SelectedTglPinjam
            dtpTglPinjam.Enabled = False

            dtpTglKembaliAktual.Value = DateTime.Now.Date
            dtpTglKembaliAktual.Enabled = True

            Dim lamaTargetTS_Calc As TimeSpan = SelectedTglKembaliTarget.Subtract(SelectedTglPinjam)
            Dim lamaPinjamTargetHari_Calc As Integer = CInt(Math.Ceiling(lamaTargetTS_Calc.TotalDays))
            txtLamaPinjam.Text = lamaPinjamTargetHari_Calc.ToString() & " hari"

            txtJumlahDenda.Enabled = True
            btnCekDenda.Enabled = True
            btnKembalikan.Enabled = False
            txtJumlahDenda.Focus()

            txtLamaTerlambat.Clear()
            txtDenda.Clear()
        End If
    End Sub

    Private Sub dtpTglKembaliAktual_ValueChanged(sender As Object, e As EventArgs) Handles dtpTglKembaliAktual.ValueChanged
        If SelectedIdPeminjaman <> 0 Then
            btnKembalikan.Enabled = False
            txtDenda.Clear()
            txtLamaTerlambat.Clear()
        End If
    End Sub

    Private Sub btnCekDenda_Click(sender As Object, e As EventArgs) Handles btnCekDenda.Click
        If SelectedIdPeminjaman = 0 Then Return

        Dim dendaPerHari As Decimal = 0.00
        If String.IsNullOrEmpty(txtJumlahDenda.Text) Or Not IsNumeric(txtJumlahDenda.Text) Then
            MessageBox.Show("Masukkan 'Jumlah Denda' per hari (harus angka).", "Input Denda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtJumlahDenda.Focus()
            Return
        End If
        dendaPerHari = Convert.ToDecimal(txtJumlahDenda.Text)

        Dim tglAktual As Date = dtpTglKembaliAktual.Value.Date
        Dim totalTerlambatTS As TimeSpan = tglAktual.Subtract(SelectedTglKembaliTarget)

        If totalTerlambatTS.TotalDays > 0 Then
            CalculatedLamaTerlambat = CInt(Math.Ceiling(totalTerlambatTS.TotalDays))
        Else
            CalculatedLamaTerlambat = 0
        End If

        txtLamaTerlambat.Text = CalculatedLamaTerlambat.ToString() & " hari"
        CalculatedDenda = CalculatedLamaTerlambat * dendaPerHari
        txtDenda.Text = "Rp " & CalculatedDenda.ToString("N2")

        btnKembalikan.Enabled = True
    End Sub

    Private Sub btnKembalikan_Click(sender As Object, e As EventArgs) Handles btnKembalikan.Click
        If Not btnKembalikan.Enabled Or SelectedIdPeminjaman = 0 Then
            MessageBox.Show("Pilih buku dan klik 'Cek Denda' terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Kembalikan buku ini?" & vbCrLf & "Total Denda: " & txtDenda.Text, "Konfirmasi Pengembalian", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        Dim conn As New MySqlConnection(koneksi)
        Dim trans As MySqlTransaction = Nothing
        Try
            conn.Open()
            trans = conn.BeginTransaction()

            Dim queryUpdatePeminjaman As String = "UPDATE peminjaman SET status = 'Selesai' WHERE id_peminjaman = @idPeminjaman"
            Using cmd1 As New MySqlCommand(queryUpdatePeminjaman, conn, trans)
                cmd1.Parameters.AddWithValue("@idPeminjaman", SelectedIdPeminjaman)
                cmd1.ExecuteNonQuery()
            End Using

            Dim queryUpdateStok As String = "UPDATE buku SET stok = stok + 1 WHERE id_buku = @idBuku"
            Using cmd2 As New MySqlCommand(queryUpdateStok, conn, trans)
                cmd2.Parameters.AddWithValue("@idBuku", SelectedIdBuku)
                cmd2.ExecuteNonQuery()
            End Using

            Dim queryInsertPengembalian As String = "INSERT INTO pengembalian (id_peminjaman, id_petugas_kembali, tgl_kembali_aktual, lama_terlambat, denda) " &
           "VALUES (@idPinjam, @idPetugas, @tglAktual, @terlambat, @denda)"
            Using cmd3 As New MySqlCommand(queryInsertPengembalian, conn, trans)
                cmd3.Parameters.AddWithValue("@idPinjam", SelectedIdPeminjaman)
                cmd3.Parameters.AddWithValue("@idPetugas", GlobalSession.ID_Petugas)
                cmd3.Parameters.AddWithValue("@tglAktual", dtpTglKembaliAktual.Value.Date)
                cmd3.Parameters.AddWithValue("@terlambat", CalculatedLamaTerlambat)
                cmd3.Parameters.AddWithValue("@denda", CalculatedDenda)
                cmd3.ExecuteNonQuery()
            End Using

            trans.Commit()
            MessageBox.Show("✅ Pengembalian berhasil dicatat.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If MessageBox.Show("Cetak Tanda Terima Pengembalian untuk Mahasiswa?", "Cetak Bukti", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                TriggerPrintTandaTerima(SelectedIdPeminjaman)
            End If

        Catch ex As Exception
            trans?.Rollback()
            MessageBox.Show("Gagal menyimpan data pengembalian: " & ex.Message, "Error Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn?.Close()
        End Try

        cbFilter.Text = "Selesai"
        LoadData("Selesai", txtCari.Text)
        BersihkanInput()
    End Sub

    Private Sub DGV_Data_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DGV_Data.CellFormatting
        If e.RowIndex < 0 Then Return

        Try
            Dim status As String = DGV_Data.Rows(e.RowIndex).Cells("status").Value.ToString()
            Dim lamaTerlambat As Integer = 0
            Dim cellValue = DGV_Data.Rows(e.RowIndex).Cells("lama_terlambat").Value

            If cellValue IsNot Nothing AndAlso Not IsDBNull(cellValue) Then
                lamaTerlambat = Convert.ToInt32(cellValue)
            End If

            If status = "Selesai" Then
                If lamaTerlambat > 0 Then
                    e.CellStyle.BackColor = Color.Salmon
                    e.CellStyle.ForeColor = Color.Black
                Else
                    e.CellStyle.BackColor = Color.LightGreen
                    e.CellStyle.ForeColor = Color.Black
                End If
            Else
                Dim tglTarget As Date = Convert.ToDateTime(DGV_Data.Rows(e.RowIndex).Cells("tgl_kembali_target").Value)
                If tglTarget.Date < DateTime.Now.Date Then
                    e.CellStyle.BackColor = Color.LightYellow
                Else
                    e.CellStyle.BackColor = Color.White
                End If
                e.CellStyle.ForeColor = Color.Black
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Function GetNamaFakultasFromDB(ByVal idFakultas As Integer) As String
        If idFakultas = 0 Then Return "SEMUA FAKULTAS"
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
                    Else
                        namaFakultas = "FAKULTAS TIDAK DIKETAHUI"
                    End If
                End Using
            End Using
        Catch ex As Exception
            namaFakultas = "ERROR FAKULTAS"
        End Try
        Return namaFakultas
    End Function

    Private Function GetNamaPetugasFromDB(ByVal idPetugas As Integer) As String
        If idPetugas = 0 Then Return "Petugas Tidak Dikenal"
        Dim namaPetugas As String = ""
        Dim query As String = "SELECT nama FROM pengguna WHERE id_pengguna = @idPetugas"
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idPetugas", idPetugas)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        namaPetugas = result.ToString().Trim()
                    Else
                        namaPetugas = "Petugas ID: " & idPetugas
                    End If
                End Using
            End Using
        Catch ex As Exception
            namaPetugas = "Error Petugas"
        End Try
        Return namaPetugas
    End Function

    Private Sub ButtonPrint_Click(sender As Object, e As EventArgs) Handles ButtonPrint.Click
        namaFakultasDicetak = If(GlobalSession.RoleLogin = "superadmin", "SEMUA FAKULTAS", GetNamaFakultasFromDB(GlobalSession.ID_Fakultas))

        Dim result As DialogResult = MessageBox.Show(
          "🚀 **Pilih Dokumen Cetak:**" & ControlChars.NewLine & ControlChars.NewLine &
                "Klik **YES** untuk membuat **Rekap Data Pengembalian** (Laporan Tabel)." & ControlChars.NewLine &
                "Klik **NO** untuk mencetak **Tanda Terima** (Kartu Pengembalian).",
          "Cetak Dokumen Pengembalian",
          MessageBoxButtons.YesNoCancel,
          MessageBoxIcon.Question
        )

        If result = DialogResult.Yes Then
            pdRekap.DocumentName = "Rekap Pengembalian " & namaFakultasDicetak
            pvd.Document = pdRekap
            pvd.ShowDialog()
        ElseIf result = DialogResult.No Then
            If DGV_Data.SelectedRows.Count = 0 Then
                MessageBox.Show("Mohon pilih baris data pengembalian di tabel terlebih dahulu.", "Data Belum Dipilih", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim idPeminjamanDipilih As Integer = Convert.ToInt32(DGV_Data.SelectedRows(0).Cells("id_peminjaman").Value)
            TriggerPrintTandaTerima(idPeminjamanDipilih)
        End If
    End Sub

    Private Sub TriggerPrintTandaTerima(ByVal idPeminjamanToPrint As Integer)
        pdTandaTerima.DocumentName = "Tanda Terima Pengembalian #" & idPeminjamanToPrint
        pvd.Document = pdTandaTerima
        pvd.ShowDialog()
    End Sub

    Private Sub pdRekap_PrintPage(sender As Object, e As PrintPageEventArgs) Handles pdRekap.PrintPage
        Dim headerFont As Font = Nothing
        Dim bodyFont As Font = Nothing
        Dim titleFont As Font = Nothing
        Dim subtitleFont As Font = Nothing
        Dim normalFont As Font = Nothing
        Dim formatCenter As StringFormat = Nothing
        Dim formatLeft As StringFormat = Nothing
        Dim logo As Image = Nothing
        Dim currentX As Integer = 0
        Dim headerRowHeight As Integer = 0
        Dim cellHeight As Integer = 0

        Dim numDataCols As Integer = DGV_Data.Columns.Count
        Dim numColsPrint As Integer = numDataCols + 1

        Try
            titleFont = New Font("Arial", 14, FontStyle.Bold)
            subtitleFont = New Font("Arial", 10, FontStyle.Bold)
            headerFont = New Font("Arial", 7, FontStyle.Bold)
            bodyFont = New Font("Arial", 7, FontStyle.Regular)
            normalFont = New Font("Arial", 6, FontStyle.Regular)

            Dim leftMargin As Integer = e.MarginBounds.Left
            Dim topMargin As Integer = e.MarginBounds.Top
            Dim pageWidth As Integer = e.MarginBounds.Width
            Dim currentY As Integer = topMargin

            formatCenter = New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            formatLeft = New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter}

            cellHeight = bodyFont.GetHeight(e.Graphics) + 6
            headerRowHeight = headerFont.GetHeight(e.Graphics) + 8

            Dim logoWidth As Integer = 60
            Dim logoHeight As Integer = 60
            Dim logoPath As String = Application.StartupPath & "\unesa_logo.png"
            If File.Exists(logoPath) Then logo = Image.FromFile(logoPath)

            If printPageNumber = 1 Then
                Dim headerTextWidth As Integer = pageWidth - logoWidth - 10
                Dim headerTextLeft As Integer = leftMargin + logoWidth + 10

                If logo IsNot Nothing Then
                    e.Graphics.DrawImage(logo, New Rectangle(leftMargin, currentY, logoWidth, logoHeight))
                End If

                Dim headerLines As New List(Of String)()
                headerLines.Add("KEMENTERIAN PENDIDIKAN, KEBUDAYAAN, RISET, DAN TEKNOLOGI")
                headerLines.Add(If(namaFakultasDicetak = "SEMUA FAKULTAS", namaFakultasDicetak, "FAKULTAS " & namaFakultasDicetak))
                headerLines.Add("UNIVERSITAS NEGERI SURABAYA")
                headerLines.Add("REKAP DATA PENGEMBALIAN")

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

                Dim filterSummary As String = "Status Filter: " & cbFilter.Text & " | Kata Kunci: " & If(String.IsNullOrEmpty(txtCari.Text), "-", txtCari.Text)
                e.Graphics.DrawString(filterSummary, bodyFont, Brushes.Gray, leftMargin, currentY)
                currentY += CInt(bodyFont.GetHeight(e.Graphics)) + 10
            End If

            Dim totalWidth As Integer = pageWidth
            Dim colWidths As Integer() = {
                CInt(totalWidth * 0.04),
                CInt(totalWidth * 0.07),
                CInt(totalWidth * 0.09),
                CInt(totalWidth * 0.12),
                CInt(totalWidth * 0.06),
                CInt(totalWidth * 0.17),
                CInt(totalWidth * 0.07),
                CInt(totalWidth * 0.08),
                CInt(totalWidth * 0.08),
                CInt(totalWidth * 0.08),
                CInt(totalWidth * 0.08),
                CInt(totalWidth * 0.08)
            }

            Dim sumOfFixedWidths As Integer = colWidths.Take(numColsPrint - 1).Sum()
            Dim lastColWidth As Integer = totalWidth - sumOfFixedWidths

            Dim headerTexts As String() = {"NO", "ID PINJAM", "NIM", "NAMA", "ID BUKU", "JUDUL BUKU", "PRODI", "TGL PINJAM", "TARGET KMBL", "STATUS", "TERLAMBAT", "DENDA"}
            Dim dgvColumns As String() = {"id_peminjaman", "nim", "nama", "id_buku", "judul_buku", "prodi", "tgl_pinjam", "tgl_kembali_target", "status", "lama_terlambat", "denda"}

            currentX = leftMargin

            For i As Integer = 0 To numColsPrint - 1
                Dim colWidth As Integer = If(i = numColsPrint - 1, lastColWidth, colWidths(i))

                Dim headerRect As New Rectangle(currentX, currentY, colWidth, headerRowHeight)
                e.Graphics.FillRectangle(Brushes.LightGray, headerRect)
                e.Graphics.DrawRectangle(Pens.Black, headerRect)
                e.Graphics.DrawString(headerTexts(i), headerFont, Brushes.Black, headerRect, formatCenter)
                currentX += colWidth
            Next
            currentY += headerRowHeight

            While printRowIndex < DGV_Data.Rows.Count
                Dim row As DataGridViewRow = DGV_Data.Rows(printRowIndex)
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

                Dim noRect As New Rectangle(currentX, currentY, colWidths(0), cellHeight)
                e.Graphics.DrawRectangle(Pens.Black, noRect)
                e.Graphics.DrawString((printRowIndex + 1).ToString(), bodyFont, Brushes.Black, noRect, formatCenter)
                currentX += colWidths(0)

                For i As Integer = 0 To numDataCols - 1
                    Dim colWidth As Integer = If(i = numDataCols - 1, lastColWidth, colWidths(i + 1))
                    Dim colDataName As String = DGV_Data.Columns(i).Name

                    Dim cellValue As String = If(row.Cells(colDataName).Value IsNot DBNull.Value, row.Cells(colDataName).Value.ToString(), "-")

                    If colDataName.StartsWith("tgl") AndAlso cellValue <> "-" Then
                        If Date.TryParse(cellValue, Nothing) Then
                            cellValue = Convert.ToDateTime(cellValue).ToString("dd-MM-yy")
                        End If
                    End If

                    If colDataName = "denda" AndAlso cellValue <> "-" Then
                        cellValue = "Rp " & Convert.ToDecimal(cellValue).ToString("N0")
                    ElseIf colDataName = "lama_terlambat" AndAlso cellValue <> "-" Then
                        cellValue &= " hari"
                    End If

                    Dim cellFormat As StringFormat = formatLeft
                    If colDataName = "id_peminjaman" Or colDataName = "nim" Or colDataName = "id_buku" Or colDataName = "lama_terlambat" Then
                        cellFormat = formatCenter
                    End If

                    Dim cellRect As New Rectangle(currentX, currentY, colWidth, cellHeight)
                    e.Graphics.DrawRectangle(Pens.Black, cellRect)
                    e.Graphics.DrawString(cellValue, bodyFont, Brushes.Black, cellRect, cellFormat)
                    currentX += colWidth
                Next

                currentY += cellHeight
                printRowIndex += 1
            End While

            Dim pageNumText As String = "Halaman " & printPageNumber.ToString()
            Dim pageNumSize As SizeF = e.Graphics.MeasureString(pageNumText, normalFont)
            Dim rightMargin As Integer = e.MarginBounds.Left + pageWidth
            e.Graphics.DrawString(pageNumText, normalFont, Brushes.Black, rightMargin - pageNumSize.Width, e.MarginBounds.Bottom + 5)

            e.HasMorePages = False

        Catch ex As Exception
            MessageBox.Show("💥 Gagal memproses dokumen rekap! Error detail: " & ex.Message, "Error Fatal Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If Not e.HasMorePages Then printRowIndex = 0 : printPageNumber = 1
            If titleFont IsNot Nothing Then titleFont.Dispose()
            If subtitleFont IsNot Nothing Then subtitleFont.Dispose()
            If headerFont IsNot Nothing Then headerFont.Dispose()
            If bodyFont IsNot Nothing Then bodyFont.Dispose()
            If normalFont IsNot Nothing Then normalFont.Dispose()
            If formatCenter IsNot Nothing Then formatCenter.Dispose()
            If formatLeft IsNot Nothing Then formatLeft.Dispose()
            If logo IsNot Nothing Then logo.Dispose()
        End Try
    End Sub

    Private Sub pdTandaTerima_PrintPage(sender As Object, e As PrintPageEventArgs) Handles pdTandaTerima.PrintPage
        Dim titleFont As Font = New Font("Arial", 16, FontStyle.Bold)
        Dim subTitleFont As Font = New Font("Arial", 11, FontStyle.Bold)
        Dim bodyFont As Font = New Font("Arial", 10, FontStyle.Regular)
        Dim smallFont As Font = New Font("Arial", 9, FontStyle.Italic)

        Dim currentY As Integer = e.MarginBounds.Top
        Dim leftMargin As Integer = e.MarginBounds.Left
        Dim pageWidth As Integer = e.MarginBounds.Width
        Dim halfWidth As Integer = pageWidth / 2

        Try
            If DGV_Data.SelectedRows.Count = 0 Then
                e.Graphics.DrawString("Tidak ada data pengembalian yang dipilih.", bodyFont, Brushes.Black, leftMargin, currentY)
                e.HasMorePages = False
                Return
            End If

            Dim row As DataGridViewRow = DGV_Data.SelectedRows(0)
            Dim namaMahasiswa As String = row.Cells("nama").Value.ToString()
            Dim dendaTotal As Decimal = If(row.Cells("denda").Value IsNot DBNull.Value, Convert.ToDecimal(row.Cells("denda").Value), 0)
            Dim statusPengembalian As String = row.Cells("status").Value.ToString()

            e.Graphics.DrawString("PERPUSTAKAAN " & namaFakultasDicetak, subTitleFont, Brushes.Black, leftMargin, currentY)
            currentY += 30

            e.Graphics.DrawString("Kepada Sdr/i " & namaMahasiswa & ",", titleFont, Brushes.DarkBlue, leftMargin, currentY)
            currentY += 30

            If statusPengembalian = "Selesai" Then
                e.Graphics.DrawString("🎉 Selamat! Buku Anda sudah berhasil dikembalikan.", titleFont, Brushes.DarkGreen, leftMargin, currentY)
                currentY += 25
                If dendaTotal > 0 Then
                    e.Graphics.DrawString("Mohon pastikan denda sebesar:", subTitleFont, Brushes.Black, leftMargin, currentY)
                    currentY += 25
                    e.Graphics.DrawString("Rp " & dendaTotal.ToString("N2"), titleFont, Brushes.Red, leftMargin, currentY)
                    currentY += 30
                Else
                    e.Graphics.DrawString("Terima kasih telah mengembalikan tepat waktu!", subTitleFont, Brushes.Black, leftMargin, currentY)
                    currentY += 30
                End If
            Else
                e.Graphics.DrawString("BUKTI PENGEMBALIAN TIDAK VALID", titleFont, Brushes.Red, leftMargin, currentY)
                currentY += 25
            End If

            currentY += 20
            e.Graphics.DrawLine(Pens.Gray, leftMargin, currentY, leftMargin + pageWidth, currentY)
            currentY += 20

            e.Graphics.DrawString("DETAIL TRANSAKSI:", subTitleFont, Brushes.DarkBlue, leftMargin, currentY)
            currentY += 20

            e.Graphics.DrawString("ID Peminjaman:", bodyFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(row.Cells("id_peminjaman").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 150, currentY)
            currentY += 20
            e.Graphics.DrawString("ID Buku:", bodyFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(row.Cells("id_buku").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 150, currentY)
            currentY += 20
            e.Graphics.DrawString("Judul Buku:", bodyFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(row.Cells("judul_buku").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 150, currentY)
            currentY += 20

            Dim ttdY As Integer = currentY - 80
            e.Graphics.DrawString("Dicatat oleh Petugas,", smallFont, Brushes.Black, leftMargin + halfWidth, ttdY)
            ttdY += 70
            e.Graphics.DrawString(namaPetugasSesi, bodyFont, Brushes.Black, leftMargin + halfWidth, ttdY)
            ttdY += 20
            e.Graphics.DrawString("Tanggal Dicatat: " & DateTime.Now.ToString("dd-MM-yy"), smallFont, Brushes.Gray, leftMargin + halfWidth, ttdY)

            currentY += 30

            e.Graphics.DrawString("Status:", subTitleFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(statusPengembalian, subTitleFont, Brushes.Black, leftMargin + 150, currentY)
            currentY += 25

            e.Graphics.DrawString("Keterangan:", bodyFont, Brushes.Gray, leftMargin, currentY)
            currentY += 20
            e.Graphics.DrawString("- Tanda terima ini adalah bukti legal pengembalian buku.", smallFont, Brushes.Gray, leftMargin, currentY)
            currentY += 15
            e.Graphics.DrawString("- Mohon simpan bukti ini.", smallFont, Brushes.Gray, leftMargin, currentY)

            e.HasMorePages = False

        Catch ex As Exception
            MessageBox.Show("❌ Gagal memproses dokumen Tanda Terima: " & ex.Message, "Error Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            titleFont.Dispose()
            subTitleFont.Dispose()
            bodyFont.Dispose()
            smallFont.Dispose()
        End Try
    End Sub
End Class
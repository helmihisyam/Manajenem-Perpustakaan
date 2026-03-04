Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Windows.Forms

Public Class Pinjaman

    Private koneksi As String = GlobalSession.koneksi

    Private SelectedIDPeminjaman As Integer = 0
    Private SelectedIDBuku_from_DGV As Integer = 0
    Private SelectedStatus_from_DGV As String = ""

    Private CurrentKeyword As String = ""
    Private CurrentProdiFilter As String = "Semua Prodi"

    Private WithEvents pdRekap As New PrintDocument()
    Private WithEvents pdInvoice As New PrintDocument()
    Private pvd As New PrintPreviewDialog()

    Private printRowIndex As Integer = 0
    Private printPageNumber As Integer = 1
    Private namaFakultasDicetak As String = ""
    Private namaPetugasPinjam As String = ""

    Private Sub Peminjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadFilterComboBox()
        cbFilter.Text = "Dipinjam"

        LoadProdiToComboBox(cbProdiFilter)
        cbProdiFilter.Text = CurrentProdiFilter

        LoadData(txtCari.Text, cbFilter.Text, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    Private Sub LoadFilterComboBox()
        cbFilter.Items.Clear()
        cbFilter.Items.Add("Semua Status")
        cbFilter.Items.Add("Dipinjam")
        cbFilter.Items.Add("Selesai")
    End Sub

    Private Sub LoadProdiToComboBox(ByVal cb As ComboBox)
        Dim currentText As String = cb.Text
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
            MessageBox.Show("Gagal memuat daftar prodi: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        cb.Text = currentText
    End Sub

    Private Sub LoadData(Optional keyword As String = "", Optional filterStatus As String = "Semua Status", Optional filterProdi As String = "Semua Prodi")
        Dim idFakultasAdmin As Integer = GlobalSession.ID_Fakultas
        Dim isSuperAdmin As Boolean = (GlobalSession.RoleLogin = "superadmin")

        Dim query As String = "SELECT p.id_peminjaman, p.nim, m.nama, p.id_buku, b.judul_buku, m.prodi, " &
       "p.tgl_pinjam, p.tgl_kembali_target, p.status " &
       "FROM peminjaman p " &
       "JOIN mahasiswa m ON p.nim = m.nim " &
       "JOIN buku b ON p.id_buku = b.id_buku " &
       "JOIN pengguna pt ON p.id_petugas_pinjam = pt.id_pengguna "

        If GlobalSession.RoleLogin <> "superadmin" Then
            query &= " WHERE pt.id_fakultas = @idFakultas "
        Else
            query &= " WHERE 1=1 "
        End If

        If filterStatus <> "Semua Status" Then
            query &= " AND p.status = @status "
        End If

        If filterProdi <> "Semua Prodi" Then
            query &= " AND m.prodi = @prodi "
        End If

        If Not String.IsNullOrEmpty(keyword) Then
            query &= " AND (p.nim LIKE @keyword OR m.nama LIKE @keyword OR b.judul_buku LIKE @keyword) "
        End If

        query &= " ORDER BY p.tgl_pinjam DESC"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    End If
                    If filterStatus <> "Semua Status" Then
                        cmd.Parameters.AddWithValue("@status", filterStatus)
                    End If
                    If filterProdi <> "Semua Prodi" Then
                        cmd.Parameters.AddWithValue("@prodi", filterProdi)
                    End If
                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DGV_Peminjaman.DataSource = table
                        DGV_Peminjaman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data peminjaman: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BersihkanInput()
        SelectedIDPeminjaman = 0
        SelectedIDBuku_from_DGV = 0
        SelectedStatus_from_DGV = ""

        txtIDBuku.Clear()
        txtJudulBuku.Clear()
        txtNIM.Clear()
        txtNama.Clear()

        dtpTglPinjam.Value = DateTime.Now
        dtpTglKembali.Value = DateTime.Now.AddDays(7)

        txtIDBuku.ReadOnly = False
        txtNIM.ReadOnly = False
        txtJudulBuku.ReadOnly = True
        txtNama.ReadOnly = True
        dtpTglPinjam.Enabled = True

        btnTambah.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False

        txtIDBuku.Focus()
    End Sub

    Private Sub txtNIM_Leave(sender As Object, e As EventArgs) Handles txtNIM.Leave
        If String.IsNullOrEmpty(txtNIM.Text) Then
            txtNama.Text = ""
            Return
        End If

        Dim query As String = "SELECT nama FROM mahasiswa WHERE nim = @nim"
        If GlobalSession.RoleLogin <> "superadmin" Then
            query &= " AND id_fakultas = @idFakultas"
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nim", txtNIM.Text)
                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    End If

                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        txtNama.Text = result.ToString()
                        txtNama.ForeColor = Color.Black
                    Else
                        txtNama.Text = "NIM tidak ditemukan! (Pastikan NIM benar)"
                        txtNama.ForeColor = Color.Red
                    End If
                End Using
            End Using
        Catch ex As Exception
            txtNama.Text = "Error: " & ex.Message
        End Try
    End Sub

    Private Sub txtIDBuku_Leave(sender As Object, e As EventArgs) Handles txtIDBuku.Leave
        If String.IsNullOrEmpty(txtIDBuku.Text) Or Not IsNumeric(txtIDBuku.Text) Then
            txtJudulBuku.Text = ""
            Return
        End If

        Dim query As String = "SELECT judul_buku, stok FROM buku WHERE id_buku = @idBuku"
        If GlobalSession.RoleLogin <> "superadmin" Then
            query &= " AND id_fakultas = @idFakultas"
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idBuku", Convert.ToInt32(txtIDBuku.Text))
                    If GlobalSession.RoleLogin <> "superadmin" Then
                        cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)
                    End If

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtJudulBuku.Text = reader("judul_buku").ToString()
                            Dim stok As Integer = Convert.ToInt32(reader("stok"))
                            If stok <= 0 Then
                                txtJudulBuku.Text = "STOK HABIS (0) - Tidak bisa dipinjam!"
                            Else
                                txtJudulBuku.Text &= " (Stok Tersedia: " & stok & ")"
                                txtJudulBuku.ForeColor = Color.DarkGreen
                            End If
                        Else
                            txtJudulBuku.Text = "ID Buku tidak ditemukan!"
                            txtJudulBuku.ForeColor = Color.Red
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            txtJudulBuku.Text = "Error: " & ex.Message
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        BersihkanInput()
        txtCari.Clear()
        cbFilter.Text = "Dipinjam"
        cbProdiFilter.Text = "Semua Prodi"
        LoadData(txtCari.Text, cbFilter.Text, "Semua Prodi")
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        CurrentKeyword = txtCari.Text
        LoadData(CurrentKeyword, cbFilter.Text, CurrentProdiFilter)
    End Sub

    Private Sub cbFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbFilter.SelectedIndexChanged
        LoadData(txtCari.Text, cbFilter.Text, CurrentProdiFilter)
    End Sub

    Private Sub cbProdiFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbProdiFilter.SelectedIndexChanged
        CurrentProdiFilter = cbProdiFilter.Text
        LoadData(txtCari.Text, cbFilter.Text, CurrentProdiFilter)
    End Sub

    Private Sub ButtonTambalFilter_Click(sender As Object, e As EventArgs) Handles ButtonTambalFilter.Click
        Dim prodiBaru As String = InputBox("Masukkan Nama Prodi Baru:", "Tambah Filter Prodi Baru")
        If String.IsNullOrWhiteSpace(prodiBaru) Then Exit Sub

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

                Dim dummyNIM As String = "DUMMY-" & DateTime.Now.ToString("mmssffff")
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

            LoadProdiToComboBox(cbProdiFilter)
            CurrentProdiFilter = prodiTrimmed
            cbProdiFilter.Text = prodiTrimmed
            LoadData(CurrentKeyword, cbFilter.Text, CurrentProdiFilter)

        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan Prodi baru: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If String.IsNullOrEmpty(txtIDBuku.Text) Or Not IsNumeric(txtIDBuku.Text) Or String.IsNullOrEmpty(txtNIM.Text) Then
            MessageBox.Show("ID Buku dan NIM Peminjam wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If txtNama.Text.Contains("!") Or txtJudulBuku.Text.Contains("!") Or txtJudulBuku.Text.Contains("STOK HABIS") Then
            MessageBox.Show("Data Buku atau NIM tidak valid atau stok habis. Mohon periksa input.", "Perhatian!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        If dtpTglKembali.Value.Date < dtpTglPinjam.Value.Date Then
            MessageBox.Show("Tanggal kembali tidak boleh sebelum tanggal pinjam. Periksa kalender!", "Peringatan Waktu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim conn As New MySqlConnection(koneksi)
        Dim trans As MySqlTransaction = Nothing
        Dim lastInsertedID As Long = 0

        Try
            conn.Open()
            trans = conn.BeginTransaction()

            Dim queryCekStok As String = "SELECT stok FROM buku WHERE id_buku = @idBuku FOR UPDATE"
            Using cmdCek As New MySqlCommand(queryCekStok, conn, trans)
                cmdCek.Parameters.AddWithValue("@idBuku", Convert.ToInt32(txtIDBuku.Text))
                Dim result = cmdCek.ExecuteScalar()
                If result Is Nothing OrElse Convert.ToInt32(result) <= 0 Then
                    MessageBox.Show("Stok buku sudah habis atau ID buku tidak valid.", "Gagal Transaksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    trans.Rollback()
                    conn.Close()
                    Return
                End If
            End Using

            Dim queryInsert As String = "INSERT INTO peminjaman (nim, id_buku, id_petugas_pinjam, tgl_pinjam, tgl_kembali_target, status) " &
     "VALUES (@nim, @idBuku, @idPetugas, @tglPinjam, @tglKembali, 'Dipinjam'); SELECT LAST_INSERT_ID();"
            Using cmdInsert As New MySqlCommand(queryInsert, conn, trans)
                cmdInsert.Parameters.AddWithValue("@nim", txtNIM.Text)
                cmdInsert.Parameters.AddWithValue("@idBuku", Convert.ToInt32(txtIDBuku.Text))
                cmdInsert.Parameters.AddWithValue("@idPetugas", GlobalSession.ID_Petugas)
                cmdInsert.Parameters.AddWithValue("@tglPinjam", dtpTglPinjam.Value.Date)
                cmdInsert.Parameters.AddWithValue("@tglKembali", dtpTglKembali.Value.Date)

                lastInsertedID = Convert.ToInt64(cmdInsert.ExecuteScalar())
            End Using

            Dim queryUpdateStok As String = "UPDATE buku SET stok = stok - 1 WHERE id_buku = @idBuku"
            Using cmdUpdate As New MySqlCommand(queryUpdateStok, conn, trans)
                cmdUpdate.Parameters.AddWithValue("@idBuku", Convert.ToInt32(txtIDBuku.Text))
                cmdUpdate.ExecuteNonQuery()
            End Using

            trans.Commit()

            LoadData(CurrentKeyword, cbFilter.Text, CurrentProdiFilter)
            BersihkanInput()

        Catch ex As Exception
            trans?.Rollback()
            MessageBox.Show("❌ Gagal melakukan peminjaman: " & ex.Message, "Error Transaksi Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn?.Close()
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If SelectedIDPeminjaman = 0 Then Return

        If dtpTglKembali.Value.Date < dtpTglPinjam.Value.Date Then
            MessageBox.Show("Tanggal kembali tidak boleh sebelum tanggal pinjam. Periksa kalender!", "Peringatan Waktu", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "UPDATE peminjaman SET tgl_pinjam = @tglPinjam, tgl_kembali_target = @tglKembali " &
          "WHERE id_peminjaman = @idPeminjaman"
        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@tglPinjam", dtpTglPinjam.Value.Date)
                    cmd.Parameters.AddWithValue("@tglKembali", dtpTglKembali.Value.Date)
                    cmd.Parameters.AddWithValue("@idPeminjaman", SelectedIDPeminjaman)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Data pinjaman berhasil diperbarui.", "Sukses Update", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        LoadData(CurrentKeyword, cbFilter.Text, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If SelectedIDPeminjaman = 0 Then Return
        If MessageBox.Show("Apakah Anda yakin menghapus data pinjaman ini? (Stok buku akan dikembalikan jika status 'Dipinjam')", "Konfirmasi Hapus Data", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        Dim conn As New MySqlConnection(koneksi)
        Dim trans As MySqlTransaction = Nothing
        Try
            conn.Open()
            trans = conn.BeginTransaction()

            Dim queryDelete As String = "DELETE FROM peminjaman WHERE id_peminjaman = @idPeminjaman"
            Using cmdDelete As New MySqlCommand(queryDelete, conn, trans)
                cmdDelete.Parameters.AddWithValue("@idPeminjaman", SelectedIDPeminjaman)
                cmdDelete.ExecuteNonQuery()
            End Using

            If SelectedStatus_from_DGV = "Dipinjam" Then
                Dim queryUpdateStok As String = "UPDATE buku SET stok = stok + 1 WHERE id_buku = @idBuku"
                Using cmdUpdate As New MySqlCommand(queryUpdateStok, conn, trans)
                    cmdUpdate.Parameters.AddWithValue("@idBuku", SelectedIDBuku_from_DGV)
                    cmdUpdate.ExecuteNonQuery()
                End Using
            End If

            trans.Commit()
            MessageBox.Show("Data pinjaman berhasil dihapus.", "Sukses Hapus", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            trans?.Rollback()
            MessageBox.Show("❌ Gagal menghapus data: " & ex.Message, "Error Transaksi Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn?.Close()
        End Try

        LoadData(CurrentKeyword, cbFilter.Text, CurrentProdiFilter)
        BersihkanInput()
    End Sub

    Private Sub DGV_Peminjaman_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Peminjaman.CellClick
        If e.RowIndex >= 0 AndAlso Not DGV_Peminjaman.Rows(e.RowIndex).IsNewRow Then
            Dim row As DataGridViewRow = DGV_Peminjaman.Rows(e.RowIndex)

            SelectedIDPeminjaman = Convert.ToInt32(row.Cells("id_peminjaman").Value)
            SelectedIDBuku_from_DGV = Convert.ToInt32(row.Cells("id_buku").Value)
            SelectedStatus_from_DGV = row.Cells("status").Value.ToString()

            txtIDBuku.Text = SelectedIDBuku_from_DGV.ToString()
            txtJudulBuku.Text = row.Cells("judul_buku").Value.ToString()
            txtNIM.Text = row.Cells("nim").Value.ToString()
            txtNama.Text = row.Cells("nama").Value.ToString()
            dtpTglPinjam.Value = Convert.ToDateTime(row.Cells("tgl_pinjam").Value)
            dtpTglKembali.Value = Convert.ToDateTime(row.Cells("tgl_kembali_target").Value)

            txtJudulBuku.ForeColor = Color.Black
            txtNama.ForeColor = Color.Black

            txtIDBuku.ReadOnly = True
            txtNIM.ReadOnly = True

            dtpTglPinjam.Enabled = Not SelectedStatus_from_DGV = "Selesai"

            btnTambah.Enabled = False
            btnUbah.Enabled = True
            btnHapus.Enabled = True
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Peminjaman.CellContentClick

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
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        namaFakultas = result.ToString().Trim().ToUpper()
                    End If
                End Using
            End Using
        Catch ex As Exception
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
                    Dim result = cmd.ExecuteScalar()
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

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        namaFakultasDicetak = If(GlobalSession.RoleLogin = "superadmin", "SEMUA FAKULTAS", GetNamaFakultasFromDB(GlobalSession.ID_Fakultas))
        namaPetugasPinjam = GetNamaPetugasFromDB(GlobalSession.ID_Petugas)

        Dim result As DialogResult = MessageBox.Show(
          "🚀 **Pilih Dokumen Cetak:**" & ControlChars.NewLine & ControlChars.NewLine &
          "Klik **YES** untuk membuat **Rekap Data Peminjaman** (Laporan Lengkap)." & ControlChars.NewLine &
          "Klik **NO** untuk mencetak **Tanda Terima** (Kartu Ucapan Selamat).",
          "Cetak Dokumen Perpustakaan",
          MessageBoxButtons.YesNoCancel,
          MessageBoxIcon.Question
        )

        If result = DialogResult.Yes Then
            pdRekap.DocumentName = "Rekap Peminjaman " & namaFakultasDicetak
            pvd.Document = pdRekap
            pvd.ShowDialog()
        ElseIf result = DialogResult.No Then
            If SelectedIDPeminjaman = 0 OrElse DGV_Peminjaman.SelectedRows.Count = 0 Then
                MessageBox.Show("Mohon pilih baris data pinjaman di tabel terlebih dahulu untuk mencetak Tanda Terima.", "Data Belum Dipilih", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            TriggerInvoicePrint(SelectedIDPeminjaman)
        End If

    End Sub

    Private Sub TriggerInvoicePrint(ByVal idPeminjamanToPrint As Long)
        pdInvoice.DocumentName = "Tanda Terima Pinjaman #" & idPeminjamanToPrint
        pvd.Document = pdInvoice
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
        Dim numDataCols As Integer = DGV_Peminjaman.Columns.Count
        Dim numColsPrint As Integer = numDataCols + 1

        Try
            titleFont = New Font("Arial", 14, FontStyle.Bold)
            subtitleFont = New Font("Arial", 10, FontStyle.Bold)
            headerFont = New Font("Arial", 8, FontStyle.Bold)
            bodyFont = New Font("Arial", 8, FontStyle.Regular)
            normalFont = New Font("Arial", 7, FontStyle.Regular)

            Dim leftMargin As Integer = e.MarginBounds.Left
            Dim topMargin As Integer = e.MarginBounds.Top
            Dim pageWidth As Integer = e.MarginBounds.Width
            Dim currentY As Integer = topMargin

            formatCenter = New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            formatLeft = New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter}

            cellHeight = bodyFont.GetHeight(e.Graphics) + 8
            headerRowHeight = headerFont.GetHeight(e.Graphics) + 10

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
                headerLines.Add("REKAP DATA PEMINJAMAN")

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

                Dim filterSummary As String = "Status Filter: " & cbFilter.Text & " | Kata Kunci: " & If(String.IsNullOrEmpty(CurrentKeyword), "-", CurrentKeyword)
                e.Graphics.DrawString(filterSummary, bodyFont, Brushes.Gray, leftMargin, currentY)
                currentY += CInt(bodyFont.GetHeight(e.Graphics)) + 10
            End If

            Dim totalWidth As Integer = pageWidth

            Dim colWidths As Integer() = {
    CInt(totalWidth * 0.04),
    CInt(totalWidth * 0.06),
    CInt(totalWidth * 0.1),
    CInt(totalWidth * 0.15),
    CInt(totalWidth * 0.06),
    CInt(totalWidth * 0.19),
    CInt(totalWidth * 0.08),
    CInt(totalWidth * 0.1),
    CInt(totalWidth * 0.1)
}

            Dim sumOfFixedWidths As Integer = colWidths.Take(numColsPrint - 1).Sum()
            Dim lastColWidth As Integer = totalWidth - sumOfFixedWidths

            Dim headerTexts As String() = {"NO", "ID", "NIM", "NAMA", "ID BUKU", "JUDUL BUKU", "PRODI", "TGL PINJAM", "TARGET KMBL", "STATUS"}
            Dim dgvColumns As String() = {"id_peminjaman", "nim", "nama", "id_buku", "judul_buku", "prodi", "tgl_pinjam", "tgl_kembali_target", "status"}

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

            While printRowIndex < DGV_Peminjaman.Rows.Count
                Dim row As DataGridViewRow = DGV_Peminjaman.Rows(printRowIndex)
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
                    Dim colDataName As String = dgvColumns(i)

                    Dim cellValue As String = If(row.Cells(colDataName).Value IsNot DBNull.Value, row.Cells(colDataName).Value.ToString(), "-")

                    If colDataName.StartsWith("tgl") AndAlso cellValue <> "-" Then
                        If Date.TryParse(cellValue, Nothing) Then
                            cellValue = Convert.ToDateTime(cellValue).ToString("dd-MM-yy")
                        End If
                    End If

                    Dim cellFormat As StringFormat = formatLeft
                    If colDataName = "id_peminjaman" Or colDataName = "nim" Or colDataName = "id_buku" Then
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
            MessageBox.Show("Gagal memproses dokumen rekap! Error detail: " & ex.Message, "Error Fatal Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

    Private Sub pdInvoice_PrintPage(sender As Object, e As PrintPageEventArgs) Handles pdInvoice.PrintPage

        Dim titleFont As Font = New Font("Arial", 14, FontStyle.Bold)
        Dim subTitleFont As Font = New Font("Arial", 10, FontStyle.Bold)
        Dim headerFont As Font = New Font("Arial", 9, FontStyle.Bold)
        Dim bodyFont As Font = New Font("Arial", 9, FontStyle.Regular)
        Dim italicFont As Font = New Font("Arial", 8, FontStyle.Italic)

        Dim currentY As Integer = e.MarginBounds.Top
        Dim leftMargin As Integer = e.MarginBounds.Left
        Dim pageWidth As Integer = e.MarginBounds.Width
        Dim halfWidth As Integer = pageWidth / 2
        Dim quarterWidth As Integer = pageWidth / 4

        Try
            If DGV_Peminjaman.SelectedRows.Count = 0 Then
                e.Graphics.DrawString("Tidak ada data pinjaman yang dipilih untuk dicetak.", bodyFont, Brushes.Black, leftMargin, currentY)
                e.HasMorePages = False
                Return
            End If

            Dim row As DataGridViewRow = DGV_Peminjaman.SelectedRows(0)

            e.Graphics.DrawString("PERPUSTAKAAN", titleFont, Brushes.Black, leftMargin, currentY)
            currentY += 18
            e.Graphics.DrawString(namaFakultasDicetak, subTitleFont, Brushes.Black, leftMargin, currentY)
            currentY += 25
            e.Graphics.DrawLine(Pens.Black, leftMargin, currentY, leftMargin + pageWidth, currentY)
            currentY += 10

            Dim JudulDokumen As String = "TANDA TERIMA BUKTI PEMINJAMAN"
            Dim JudulSize As SizeF = e.Graphics.MeasureString(JudulDokumen, titleFont)
            e.Graphics.DrawString(JudulDokumen, titleFont, Brushes.Black, leftMargin + (pageWidth - JudulSize.Width) / 2, currentY)
            currentY += 30

            e.Graphics.DrawString("NO. TRANSAKSI:", headerFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString("#" & row.Cells("id_peminjaman").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 150, currentY)

            e.Graphics.DrawString("Petugas:", headerFont, Brushes.Black, leftMargin + halfWidth, currentY)
            e.Graphics.DrawString(namaPetugasPinjam, bodyFont, Brushes.Black, leftMargin + halfWidth + 70, currentY)
            currentY += 20

            e.Graphics.DrawString("Tanggal Cetak:", headerFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(DateTime.Now.ToString("dd-MM-yyyy HH:mm"), bodyFont, Brushes.Black, leftMargin + 150, currentY)
            currentY += 30

            e.Graphics.DrawString("DATA PEMINJAM MAHASISWA:", subTitleFont, Brushes.DarkBlue, leftMargin, currentY)
            currentY += 20

            e.Graphics.DrawString("NIM:", headerFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(row.Cells("nim").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 150, currentY)

            Dim prodiValue As Object = row.Cells("prodi").Value
            e.Graphics.DrawString("Prodi:", headerFont, Brushes.Black, leftMargin + halfWidth, currentY)
            e.Graphics.DrawString(If(prodiValue IsNot DBNull.Value, prodiValue.ToString(), "-"), bodyFont, Brushes.Black, leftMargin + halfWidth + 70, currentY)
            currentY += 20

            e.Graphics.DrawString("Nama:", headerFont, Brushes.Black, leftMargin, currentY)
            e.Graphics.DrawString(row.Cells("nama").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 150, currentY)
            currentY += 30

            e.Graphics.DrawString("DETAIL BUKU:", subTitleFont, Brushes.DarkBlue, leftMargin, currentY)
            currentY += 20

            Dim boxY As Integer = currentY
            Dim boxHeight As Integer = 50
            e.Graphics.DrawRectangle(Pens.Black, leftMargin, boxY, pageWidth, boxHeight)

            e.Graphics.DrawString("ID BUKU", headerFont, Brushes.Black, leftMargin + 10, boxY + 5)
            e.Graphics.DrawString("JUDUL BUKU", headerFont, Brushes.Black, leftMargin + quarterWidth * 1.5, boxY + 5)

            e.Graphics.DrawLine(Pens.Black, leftMargin + quarterWidth, boxY, leftMargin + quarterWidth, boxY + boxHeight)

            e.Graphics.DrawString(row.Cells("id_buku").Value.ToString(), bodyFont, Brushes.Black, leftMargin + 10, boxY + 25)
            e.Graphics.DrawString(row.Cells("judul_buku").Value.ToString(), bodyFont, Brushes.Black, leftMargin + quarterWidth * 1.5, boxY + 25)

            currentY += boxHeight + 30

            Dim tglKembaliTarget As DateTime = Convert.ToDateTime(row.Cells("tgl_kembali_target").Value)
            Dim tglKembaliString As String = tglKembaliTarget.ToString("dd MMMM yyyy")

            e.Graphics.DrawString("WAKTU PENGEMBALIAN TERAKHIR:", titleFont, Brushes.DarkRed, leftMargin, currentY)
            currentY += 25

            Dim rectTarget As New Rectangle(leftMargin, currentY, pageWidth, 30)
            e.Graphics.FillRectangle(Brushes.LightCoral, rectTarget)
            e.Graphics.DrawRectangle(Pens.DarkRed, rectTarget)

            e.Graphics.DrawString("TANGGAL: " & tglKembaliString, subTitleFont, Brushes.DarkRed, leftMargin + 10, currentY + 7)
            currentY += 40

            e.Graphics.DrawString("KETENTUAN:", italicFont, Brushes.Gray, leftMargin, currentY)
            currentY += 15
            e.Graphics.DrawString("- Tanda terima ini WAJIB dibawa saat pengembalian.", italicFont, Brushes.Gray, leftMargin, currentY)
            currentY += 15
            e.Graphics.DrawString("- Keterlambatan pengembalian akan dikenakan denda sesuai peraturan perpustakaan.", italicFont, Brushes.Gray, leftMargin, currentY)
            currentY += 30

            e.Graphics.DrawString("Petugas,", bodyFont, Brushes.Black, leftMargin + pageWidth - 100, currentY)
            currentY += 60
            e.Graphics.DrawString("(& " & namaPetugasPinjam & " &)", bodyFont, Brushes.Black, leftMargin + pageWidth - 120, currentY)

            e.HasMorePages = False

        Catch ex As Exception
            MessageBox.Show("Gagal memproses dokumen Tanda Terima: " & ex.Message, "Error Print", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            titleFont.Dispose()
            subTitleFont.Dispose()
            headerFont.Dispose()
            bodyFont.Dispose()
            italicFont.Dispose()
        End Try

    End Sub
End Class
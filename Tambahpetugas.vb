Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Security.Cryptography
Imports System.Text

Public Class Tambahpetugas

    Private koneksi As String = GlobalSession.koneksi

    Private SelectedIDPengguna As Integer = 0

    Private Sub Tambahpetugas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "•"c
        txtRePassword.PasswordChar = "•"c

        LoadDataPetugas()
        BersihkanInput()
    End Sub

    Private Sub LoadDataPetugas(Optional keyword As String = "")
        Dim idFakultasAdmin As Integer = GlobalSession.ID_Fakultas

        Dim query As String = "SELECT id_pengguna, nama, email, level, status FROM pengguna " &
                              "WHERE id_fakultas = @idFakultas AND level = 'Petugas' "

        If Not String.IsNullOrEmpty(keyword) Then
            query &= " AND (nama LIKE @keyword OR email LIKE @keyword) "
        End If
        query &= " ORDER BY nama"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    If Not String.IsNullOrEmpty(keyword) Then
                        cmd.Parameters.AddWithValue("@keyword", "%" & keyword & "%")
                    End If

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim table As New DataTable()
                        adapter.Fill(table)
                        DGV_Petugas.DataSource = table
                        DGV_Petugas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data petugas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BersihkanInput()
        SelectedIDPengguna = 0
        txtNama.Clear()
        txtEmail.Clear()
        txtPassword.Clear()
        txtRePassword.Clear()

        btnDaftar.Enabled = True
        btnUbah.Enabled = False
        btnHapus.Enabled = False

        txtEmail.ReadOnly = False
        txtNama.Focus()
    End Sub

    Private Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        BersihkanInput()
        txtCari.Clear()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        LoadDataPetugas(txtCari.Text)
    End Sub

    Private Sub btnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click
        If String.IsNullOrWhiteSpace(txtNama.Text) Or String.IsNullOrWhiteSpace(txtEmail.Text) Or String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Nama, E-Mail, dan Password wajib diisi.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtPassword.Text <> txtRePassword.Text Then
            MessageBox.Show("Password dan Re-Password tidak cocok.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim emailBaru As String = txtEmail.Text.Trim()
        Dim passwordHash As String = HashPassword(txtPassword.Text)
        Dim idFakultasAdmin As Integer = GlobalSession.ID_Fakultas

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()

                Dim queryCek As String = "SELECT COUNT(*) FROM pengguna WHERE email = @email"
                Using cmdCek As New MySqlCommand(queryCek, conn)
                    cmdCek.Parameters.AddWithValue("@email", emailBaru)
                    If Convert.ToInt32(cmdCek.ExecuteScalar()) > 0 Then
                        MessageBox.Show("E-Mail ini sudah terdaftar. Gunakan E-Mail lain.", "Error Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using

                Dim queryInsert As String = "INSERT INTO pengguna (id_fakultas, nama, email, password, level, status) " &
                                            "VALUES (@idFakultas, @nama, @email, @password, 'Petugas', 'Aktif')"

                Using cmdInsert As New MySqlCommand(queryInsert, conn)
                    cmdInsert.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    cmdInsert.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                    cmdInsert.Parameters.AddWithValue("@email", emailBaru)
                    cmdInsert.Parameters.AddWithValue("@password", passwordHash)
                    cmdInsert.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Petugas baru berhasil didaftarkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataPetugas()
            BersihkanInput()

        Catch ex As Exception
            MessageBox.Show("Gagal mendaftarkan petugas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If SelectedIDPengguna = 0 Then Return

        If String.IsNullOrWhiteSpace(txtNama.Text) Then
            MessageBox.Show("Nama tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String
        Dim passwordHash As String = ""

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            query = "UPDATE pengguna SET nama = @nama WHERE id_pengguna = @id"
        Else
            If txtPassword.Text <> txtRePassword.Text Then
                MessageBox.Show("Password dan Re-Password tidak cocok.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            passwordHash = HashPassword(txtPassword.Text)
            query = "UPDATE pengguna SET nama = @nama, password = @password WHERE id_pengguna = @id"
        End If

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                    cmd.Parameters.AddWithValue("@id", SelectedIDPengguna)
                    If Not String.IsNullOrWhiteSpace(passwordHash) Then
                        cmd.Parameters.AddWithValue("@password", passwordHash)
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Data petugas berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataPetugas(txtCari.Text)
            BersihkanInput()

        Catch ex As Exception
            MessageBox.Show("Gagal mengubah data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If SelectedIDPengguna = 0 Then Return
        If MessageBox.Show("Apakah Anda yakin ingin menonaktifkan petugas ini? (Status akan diubah menjadi 'Nonaktif')", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        Dim query As String = "UPDATE pengguna SET status = 'Nonaktif' WHERE id_pengguna = @id"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", SelectedIDPengguna)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Petugas berhasil dinonaktifkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataPetugas(txtCari.Text)
            BersihkanInput()

        Catch ex As Exception
            MessageBox.Show("Gagal menonaktifkan petugas: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DGV_Petugas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Petugas.CellClick
        If e.RowIndex >= 0 AndAlso Not DGV_Petugas.Rows(e.RowIndex).IsNewRow Then
            Dim row As DataGridViewRow = DGV_Petugas.Rows(e.RowIndex)

            SelectedIDPengguna = Convert.ToInt32(row.Cells("id_pengguna").Value)
            txtNama.Text = row.Cells("nama").Value.ToString()
            txtEmail.Text = row.Cells("email").Value.ToString()

            txtPassword.Clear()
            txtRePassword.Clear()

            btnDaftar.Enabled = False
            btnUbah.Enabled = True
            btnHapus.Enabled = True

            txtEmail.ReadOnly = True
        End If
    End Sub

    Private Sub DGV_Petugas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Petugas.CellContentClick

    End Sub
End Class
Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms

Public Class Pengaturanakun

    Private koneksi As String = GlobalSession.koneksi
    Private idAdmin As Integer = GlobalSession.ID_Petugas
    Private idFakultasAdmin As Integer = GlobalSession.ID_Fakultas

    Public Event NamaDiperbarui(newNama As String)

    Private Sub Akun_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "•"c
        txtRePassword.PasswordChar = "•"c

        LoadDataAkun()
        LockForm()
    End Sub

    Private Sub LoadDataAkun()
        Dim adminNama As String = ""
        Dim adminEmail As String = ""
        Dim fakNama As String = ""
        Dim fakGedung As String = ""

        If idAdmin = 0 Or idFakultasAdmin = 0 Then
            MessageBox.Show("Gagal memuat data sesi login. Silakan login ulang.", "Error Sesi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Using conn1 As New MySqlConnection(koneksi)
                conn1.Open()
                Dim queryAdmin As String = "SELECT nama, email FROM pengguna WHERE id_pengguna = @id"
                Using cmdAdmin As New MySqlCommand(queryAdmin, conn1)
                    cmdAdmin.Parameters.AddWithValue("@id", idAdmin)
                    Using reader As MySqlDataReader = cmdAdmin.ExecuteReader()
                        If reader.Read() Then
                            adminNama = reader("nama").ToString()
                            adminEmail = reader("email").ToString()
                        End If
                    End Using
                End Using
            End Using

            Using conn2 As New MySqlConnection(koneksi)
                conn2.Open()
                Dim queryFakultas As String = "SELECT nama_fakultas, no_gedung FROM fakultas WHERE id_fakultas = @idFakultas"
                Using cmdFakultas As New MySqlCommand(queryFakultas, conn2)
                    cmdFakultas.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    Using reader As MySqlDataReader = cmdFakultas.ExecuteReader()
                        If reader.Read() Then
                            fakNama = reader("nama_fakultas").ToString()
                            If Not reader.IsDBNull(reader.GetOrdinal("no_gedung")) Then
                                fakGedung = reader("no_gedung").ToString()
                            Else
                                fakGedung = ""
                            End If
                        End If
                    End Using
                End Using
            End Using

            txtNama.Text = adminNama
            txtEmail.Text = adminEmail
            txtNamaJurusan.Text = fakNama
            txtNomorGedung.Text = fakGedung

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data akun: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LockForm()
        txtNamaJurusan.ReadOnly = True
        txtNomorGedung.ReadOnly = True
        txtNama.ReadOnly = True
        txtEmail.ReadOnly = True
        txtPassword.ReadOnly = True
        txtRePassword.ReadOnly = True
        txtPassword.Clear()
        txtRePassword.Clear()
        btnEdit.Enabled = True
        btnSimpan.Enabled = False
    End Sub

    Private Sub UnlockForm()
        txtNamaJurusan.ReadOnly = False
        txtNomorGedung.ReadOnly = False
        txtNama.ReadOnly = False
        txtEmail.ReadOnly = True
        txtPassword.ReadOnly = False
        txtRePassword.ReadOnly = False
        btnEdit.Enabled = False
        btnSimpan.Enabled = True
        txtNama.Focus()
    End Sub

    Private Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        UnlockForm()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Dim formHome As Form = Nothing
            For Each form As Form In Application.OpenForms
                If form.Name = "Home" Then
                    formHome = form
                    Exit For
                End If
            Next

            GlobalSession.ID_Petugas = 0
            GlobalSession.ID_Fakultas = 0
            GlobalSession.NamaUser = ""
            GlobalSession.RoleLogin = ""
            GlobalSession.EmailLogin = ""
            GlobalSession.NamaFakultas = ""

            Dim loginForm As New Masuk()
            loginForm.Show()

            If formHome IsNot Nothing Then
                formHome.Close()
            End If
            Me.Close()
        End If
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If String.IsNullOrWhiteSpace(txtNama.Text) Or String.IsNullOrWhiteSpace(txtNamaJurusan.Text) Then
            MessageBox.Show("Nama dan Nama Jurusan tidak boleh kosong.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim queryPengguna As String
        Dim passwordHash As String = ""

        If Not String.IsNullOrWhiteSpace(txtPassword.Text) Then
            If txtPassword.Text <> txtRePassword.Text Then
                MessageBox.Show("Password dan Re-Password tidak cocok.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            passwordHash = HashPassword(txtPassword.Text)
            queryPengguna = "UPDATE pengguna SET nama = @nama, password = @password WHERE id_pengguna = @id"
        Else
            queryPengguna = "UPDATE pengguna SET nama = @nama WHERE id_pengguna = @id"
        End If

        Dim queryFakultas As String = "UPDATE fakultas SET nama_fakultas = @namaFakultas, no_gedung = @noGedung WHERE id_fakultas = @idFakultas"

        Using conn As New MySqlConnection(koneksi)
            Dim trans As MySqlTransaction = Nothing
            Try
                conn.Open()
                trans = conn.BeginTransaction()

                Using cmd1 As New MySqlCommand(queryPengguna, conn, trans)
                    cmd1.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                    cmd1.Parameters.AddWithValue("@id", idAdmin)
                    If Not String.IsNullOrEmpty(passwordHash) Then
                        cmd1.Parameters.AddWithValue("@password", passwordHash)
                    End If
                    cmd1.ExecuteNonQuery()
                End Using

                Using cmd2 As New MySqlCommand(queryFakultas, conn, trans)
                    cmd2.Parameters.AddWithValue("@namaFakultas", txtNamaJurusan.Text.Trim())
                    cmd2.Parameters.AddWithValue("@noGedung", txtNomorGedung.Text.Trim())
                    cmd2.Parameters.AddWithValue("@idFakultas", idFakultasAdmin)
                    cmd2.ExecuteNonQuery()
                End Using

                trans.Commit()

                MessageBox.Show("Data akun berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                GlobalSession.NamaUser = txtNama.Text.Trim()
                RaiseEvent NamaDiperbarui(txtNama.Text.Trim())

                LockForm()

            Catch ex As Exception
                trans?.Rollback()
                MessageBox.Show("Gagal menyimpan data: " & ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub txtNamaJurusan_TextChanged(sender As Object, e As EventArgs) Handles txtNamaJurusan.TextChanged

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub
End Class
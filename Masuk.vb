Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Security.Cryptography
Imports System.Text

Public Class Masuk

    Private ReadOnly koneksi As String = "server=localhost;user id=root;password=;database=perpustakaan_fakultas"

    Private Sub BtnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click

        If String.IsNullOrEmpty(txtEmail.Text) Or String.IsNullOrEmpty(txtPassword.Text) Then
            MessageBox.Show("Email dan Password harus diisi.", "Kesalahan Input")
            Return
        End If

        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text
        Dim level As String = ""

        If rbAdmin.Checked Then
            level = "Admin"
        ElseIf rbPetugas.Checked Then
            level = "Petugas"
        Else
            MessageBox.Show("Pilih mode login (Admin atau Petugas).", "Kesalahan Input")
            Return
        End If

        Dim sql As String = "SELECT id_pengguna, id_fakultas, nama, password, level " &
                            "FROM Pengguna " &
                            "WHERE email = @email AND level = @level AND status = 'Aktif';"

        Try
            Using conn As New MySqlConnection(koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@level", level)

                    Using reader As MySqlDataReader = cmd.ExecuteReader(CommandBehavior.SingleRow)
                        If reader.Read() Then
                            Dim storedHashedPassword As String = reader("password").ToString()

                            If VerifyPasswordHash(password, storedHashedPassword) Then

                                GlobalSession.ID_Petugas = Convert.ToInt32(reader("id_pengguna"))
                                GlobalSession.ID_Fakultas = Convert.ToInt32(reader("id_fakultas"))
                                GlobalSession.NamaUser = reader("nama").ToString()
                                GlobalSession.RoleLogin = reader("level").ToString()
                                GlobalSession.EmailLogin = email

                                MessageBox.Show("Login " & GlobalSession.RoleLogin & " Berhasil!", "Sukses")

                                If GlobalSession.RoleLogin = "Admin" Then
                                    Dim homeForm As New Home()
                                    homeForm.Show()
                                ElseIf GlobalSession.RoleLogin = "Petugas" Then
                                    Dim homePetugasForm As New Home_Petugas()
                                    homePetugasForm.Show()
                                Else
                                    MessageBox.Show("Level login tidak dikenali.")
                                End If

                                Me.Hide()

                            Else
                                MessageBox.Show("Email atau Password salah.", "Gagal Login")
                            End If
                        Else
                            MessageBox.Show("Akun tidak ditemukan atau tidak aktif untuk level " & level & ".", "Gagal Login")
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Terjadi error saat mencoba login: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub BtnDaftarAdmin_Click(sender As Object, e As EventArgs) Handles btnDaftarAdmin.Click
        Dim formDaftar As New Daftar()
        formDaftar.Show()
        Me.Hide()
    End Sub

    Private Function HashPassword(ByVal password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For i As Integer = 0 To bytes.Length - 1
                builder.Append(bytes(i).ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    Private Function VerifyPasswordHash(ByVal inputPassword As String, ByVal storedHash As String) As Boolean
        Dim inputHash As String = HashPassword(inputPassword)
        Return String.Equals(inputHash, storedHash)
    End Function

    Private Sub Masuk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.PasswordChar = "•"c
    End Sub
End Class
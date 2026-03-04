Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Security.Cryptography
Imports System.Text

Public Class Daftar

    Private ReadOnly koneksi As String = "server=localhost;user id=root;password=;database=perpustakaan_fakultas"


    Private Sub BtnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click

        Const KUNCI_RAHASIA As String = "UNESALIB123"

        If txtPassword.Text <> txtRePassword.Text Then
            MessageBox.Show("Password dan Re-Password tidak cocok.", "Validasi Gagal")
            Return
        End If
        If String.IsNullOrWhiteSpace(txtNamaJurusan.Text) Or String.IsNullOrWhiteSpace(txtEmail.Text) Or String.IsNullOrWhiteSpace(txtKunciAdmin.Text) Or String.IsNullOrWhiteSpace(txtNamaAdmin.Text) Then
            MessageBox.Show("Semua kolom harus diisi, termasuk Kunci Admin.", "Validasi Gagal")
            Return
        End If
        If txtKunciAdmin.Text <> KUNCI_RAHASIA Then
            MessageBox.Show("Kunci Admin salah. Pendaftaran Admin dibatasi.", "Akses Ditolak")
            txtKunciAdmin.Clear()
            Return
        End If

        Dim idFakultasBaru As Integer = -1
        Dim transaction As MySqlTransaction = Nothing

        Using conn As New MySqlConnection(koneksi)
            conn.Open()
            transaction = conn.BeginTransaction()

            Try
                Dim sqlFakultas As String = "INSERT INTO Fakultas (nama_fakultas, no_gedung, tentang) VALUES (@fakultas, @gedung, @tentang);"

                Using cmdFakultas As New MySqlCommand(sqlFakultas, conn, transaction)
                    cmdFakultas.Parameters.AddWithValue("@fakultas", txtNamaJurusan.Text)
                    cmdFakultas.Parameters.AddWithValue("@gedung", txtNomorGedung.Text)
                    cmdFakultas.Parameters.AddWithValue("@tentang", "Perpustakaan Fakultas " & txtNamaJurusan.Text)

                    cmdFakultas.ExecuteNonQuery()
                End Using

                Dim sqlGetID As String = "SELECT LAST_INSERT_ID();"
                Using cmdGetID As New MySqlCommand(sqlGetID, conn, transaction)
                    idFakultasBaru = Convert.ToInt32(cmdGetID.ExecuteScalar())
                End Using

                Dim hashedPassword As String = HashPassword(txtPassword.Text)

                Dim sqlPengguna As String = "INSERT INTO Pengguna (id_fakultas, nama, email, password, level, status) VALUES (@idFakultas, @nama, @email, @password, 'Admin', 'Aktif');"

                Using cmdPengguna As New MySqlCommand(sqlPengguna, conn, transaction)
                    cmdPengguna.Parameters.AddWithValue("@idFakultas", idFakultasBaru)
                    cmdPengguna.Parameters.AddWithValue("@nama", txtNamaAdmin.Text)
                    cmdPengguna.Parameters.AddWithValue("@email", txtEmail.Text)
                    cmdPengguna.Parameters.AddWithValue("@password", hashedPassword)

                    cmdPengguna.ExecuteNonQuery()
                End Using

                transaction.Commit()

                MessageBox.Show("Pendaftaran Admin untuk Fakultas " & txtNamaJurusan.Text & " berhasil! Silakan login.", "Sukses")

                Dim formMasuk As New Masuk()
                formMasuk.Show()
                Me.Close()

            Catch ex As Exception
                If transaction IsNot Nothing Then
                    transaction.Rollback()
                End If
                MessageBox.Show("Pendaftaran GAGAL. Pesan Error: " & ex.Message, "Error Database")
            End Try
        End Using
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

    Private Sub btKembali_Click(sender As Object, e As EventArgs) Handles btKembali.Click
        Dim formMasuk As New Masuk()
        formMasuk.Show()
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub txtNamaJurusan_TextChanged(sender As Object, e As EventArgs) Handles txtNamaJurusan.TextChanged

    End Sub

    Private Sub Daftar_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
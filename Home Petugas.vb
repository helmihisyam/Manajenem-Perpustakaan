Imports System.Windows.Forms
Imports System.Drawing

Public Class Home_Petugas

    Private currentChildForm As Form = Nothing

    Private Sub OpenChildForm(ByVal childForm As Form)
        If currentChildForm IsNot Nothing Then
            currentChildForm.Close()
        End If

        currentChildForm = childForm

        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill

        Panel10.Controls.Clear()
        Panel10.Controls.Add(childForm)

        childForm.BringToFront()
        childForm.Show()
    End Sub

    Private Sub Home_Petugas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If GlobalSession.NamaUser <> "" Then
            labelNamaPetugas.Text = GlobalSession.NamaUser.ToUpper()
        Else
            labelNamaPetugas.Text = "PETUGAS"
        End If

        Me.Text = "Perpustakaan - Petugas: " & GlobalSession.NamaUser
    End Sub

    Private Sub btnAnggota_Click(sender As Object, e As EventArgs) Handles btnAnggota.Click
        OpenChildForm(New Anggota())
    End Sub

    Private Sub btnBuku_Click(sender As Object, e As EventArgs) Handles btnBuku.Click
        OpenChildForm(New Tambah_Buku())
    End Sub

    Private Sub btnPeminjaman_Click(sender As Object, e As EventArgs) Handles btnPeminjaman.Click
        OpenChildForm(New Pinjaman())
    End Sub

    Private Sub btnPengembalian_Click(sender As Object, e As EventArgs) Handles btnPengembalian.Click
        OpenChildForm(New Pengembalian())
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        If MessageBox.Show("Anda yakin ingin keluar?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Dim loginForm As Form = Nothing
            For Each form As Form In Application.OpenForms
                If form.Name = "Masuk" Or form.Name = "FormLogin" Then
                    loginForm = form
                    Exit For
                End If
            Next

            GlobalSession.ID_Petugas = 0
            GlobalSession.NamaUser = ""
            GlobalSession.Level = ""

            If loginForm IsNot Nothing Then
                loginForm.Show()
            Else
                Dim newLoginForm As New Masuk()
                newLoginForm.Show()
            End If

            Me.Close()
        End If
    End Sub

    Private Sub labelNamaPetugas_Click(sender As Object, e As EventArgs) Handles labelNamaPetugas.Click
    End Sub

    Private Sub Panel10_Paint(sender As Object, e As PaintEventArgs) Handles Panel10.Paint
    End Sub

End Class
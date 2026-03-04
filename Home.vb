Imports MySql.Data.MySqlClient
Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO

Public Class Home

    Private koneksi As String = GlobalSession.koneksi

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub OpenChildForm(ByVal childForm As Form)
        If Panel10.Controls.Count > 0 Then
            Panel10.Controls.Clear()
        End If

        If TypeOf childForm Is Pengaturanakun Then
            Dim formAkun As Pengaturanakun = DirectCast(childForm, Pengaturanakun)
            AddHandler formAkun.NamaDiperbarui, AddressOf HandleNamaDiperbarui
        End If

        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        Panel10.Controls.Add(childForm)
        childForm.Show()
    End Sub

    Private Sub HandleNamaDiperbarui(ByVal NamaBaru As String)
        GlobalSession.NamaUser = NamaBaru
        Label5.Text = GlobalSession.NamaUser
    End Sub

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label5.Text = GlobalSession.NamaUser
        OpenChildForm(New Dasboard())
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        OpenChildForm(New Dasboard())
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        OpenChildForm(New Anggota())
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        OpenChildForm(New Tambah_Buku())
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        OpenChildForm(New Pinjaman())
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        OpenChildForm(New Tambahpetugas())
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        OpenChildForm(New Pengembalian())
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        OpenChildForm(New Pengaturanakun())
    End Sub

    Private Sub Panel10_Paint(sender As Object, e As PaintEventArgs) Handles Panel10.Paint
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
    End Sub

    Private Sub Panel6_Paint(sender As Object, e As PaintEventArgs) Handles Panel6.Paint
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    End Sub

    Private Sub Panel4_Paint(sender As Object, e As PaintEventArgs) Handles Panel4.Paint
    End Sub

End Class
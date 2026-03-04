Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Dasboard

    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStatistik()
        LoadDataPerpustakaan()
    End Sub

    Private Sub LoadDataPerpustakaan()
        Dim query As String = "SELECT nama_fakultas, no_gedung FROM Fakultas WHERE id_fakultas = @idFakultas"

        Try
            Using conn As New MySqlConnection(GlobalSession.koneksi)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@idFakultas", GlobalSession.ID_Fakultas)

                    Using reader As MySqlDataReader = cmd.ExecuteReader(CommandBehavior.SingleRow)
                        If reader.Read() Then
                            lblNamaPerpus.Text = reader("nama_fakultas").ToString()

                            Dim noGedungValue As String = "-"

                            If Not reader.IsDBNull(reader.GetOrdinal("no_gedung")) Then
                                noGedungValue = reader("no_gedung").ToString()
                            End If

                            lblTentang.Text = noGedungValue
                            lblTentang.Text = noGedungValue
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat data perpustakaan: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub LoadStatistik()
        Dim idFakultas As Integer = GlobalSession.ID_Fakultas

        Dim queryMahasiswa As String = "SELECT COUNT(nim) FROM Mahasiswa WHERE id_fakultas = @idFakultas AND nama != 'PRODI DUMMY'"
        Dim queryTotalInventaris As String = "SELECT SUM(stok) FROM Buku WHERE id_fakultas = @idFakultas AND judul_buku != 'GENRE DUMMY'"
        Dim queryBukuDipinjam As String = "SELECT COUNT(P.id_peminjaman) FROM Peminjaman P " &
                                          "INNER JOIN pengguna pt ON P.id_petugas_pinjam = pt.id_pengguna " &
                                          "WHERE pt.id_fakultas = @idFakultas AND P.status = 'Dipinjam'"

        Dim jmlMahasiswa As Integer = 0
        Dim totalInventaris As Integer = 0
        Dim bukuDipinjam As Integer = 0
        Dim bukuDiRak As Integer = 0

        Try
            Using conn As New MySqlConnection(GlobalSession.koneksi)
                conn.Open()

                Using cmd As New MySqlCommand(queryMahasiswa, conn)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultas)
                    jmlMahasiswa = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                Using cmd As New MySqlCommand(queryTotalInventaris, conn)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultas)
                    Dim totalBukuResult = cmd.ExecuteScalar()
                    totalInventaris = If(IsDBNull(totalBukuResult), 0, Convert.ToInt32(totalBukuResult))
                End Using

                Using cmd As New MySqlCommand(queryBukuDipinjam, conn)
                    cmd.Parameters.AddWithValue("@idFakultas", idFakultas)
                    bukuDipinjam = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

            End Using

            bukuDiRak = totalInventaris - bukuDipinjam

            lblJmlMahasiswa.Text = jmlMahasiswa.ToString()
            lblJmlBuku.Text = totalInventaris.ToString()
            lblJmlTransaksi.Text = bukuDipinjam.ToString()

            asdada.Text = totalInventaris.ToString()
            lblBukuDipinjam.Text = bukuDipinjam.ToString()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat statistik: " & ex.Message, "Error Database")
        End Try
    End Sub

    Private Sub GroupBox5_Enter(sender As Object, e As EventArgs) Handles GroupBox5.Enter
    End Sub
    Private Sub lblNoGedung_Click(sender As Object, e As EventArgs) Handles lblTentang.Click
    End Sub

    Private Sub ButtonAnggota_Click(sender As Object, e As EventArgs)
    End Sub
End Class
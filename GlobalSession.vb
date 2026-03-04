Public Module GlobalSession

    ' Variabel Koneksi Database
    Public koneksi As String = "server=localhost;user id=root;password=;database=perpustakaan_fakultas"

    ' =================================================================
    ' === VARIABEL SESI PENGGUNA (DIISI SAAT LOGIN) ===
    ' =================================================================

    ' ID unik pengguna dari tabel 'pengguna'
    Public ID_Petugas As Integer = 0

    ' ID fakultas tempat pengguna bekerja
    Public ID_Fakultas As Integer = 3 ' Contoh ID, sesuaikan saat login

    ' Nama lengkap pengguna (misal: "helmi")
    Public NamaUser As String = ""

    Public Level As String = ""
    ' Level pengguna (misal: "superadmin" atau "admin")
    Public RoleLogin As String = "admin" ' Contoh Role, sesuaikan saat login

    ' Email pengguna
    Public EmailLogin As String = ""

    ' *** TAMBAHAN BARU: Nama Fakultas Pengguna (misal: "FEB") ***
    Public NamaFakultas As String = ""

End Module
Imports MySql.Data.MySqlClient
Imports System.Data

Public Module DB

    ' Menggunakan string koneksi dari GlobalSession
    Public ReadOnly Property Connection() As MySqlConnection
        Get
            Return New MySqlConnection(GlobalSession.koneksi)
        End Get
    End Property

End Module
Imports System.Configuration
Imports MySql.Data.MySqlClient

Module ModulKoneksiDB

    Private ReadOnly ConnectionString As String =
        ConfigurationManager.AppSettings("KoneksiDB")

    Public Function GetConnection() As MySqlConnection

        If String.IsNullOrWhiteSpace(ConnectionString) Then
            Throw New Exception(
                "Connection String KoneksiDB belum diatur di App.config.")
        End If

        Return New MySqlConnection(ConnectionString)

    End Function

    ' TES KONEKSI DATABASE
    Public Sub UjiKoneksi()

        Try
            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                MessageBox.Show(
                    "Koneksi MySQL Berhasil!",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Koneksi gagal: " & ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

End Module
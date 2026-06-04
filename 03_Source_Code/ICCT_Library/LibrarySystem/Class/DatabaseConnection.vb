Imports MySql.Data.MySqlClient

Public Class DatabaseConnection
    ' Connecting to your local XAMPP MySQL server running on custom port 3307
    Private Shared ConnectionString As String = "Server=127.0.0.1;Port=3307;Database=db_library;Uid=root;Pwd=;"

    Public Shared Function GetConnection() As MySqlConnection
        Dim conn As New MySqlConnection(ConnectionString)
        Try
            conn.Open()
            Return conn
        Catch ex As Exception
            MsgBox("Database Connection Failed! Make sure XAMPP is running: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
            Return Nothing
        End Try
    End Function
End Class
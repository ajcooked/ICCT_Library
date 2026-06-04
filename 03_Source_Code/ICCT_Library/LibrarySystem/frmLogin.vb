Imports MySql.Data.MySqlClient

Public Class frmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = "" Or password = "" Then
            MsgBox("Please fill in both username and password fields!", MsgBoxStyle.Exclamation, "Validation Error")
            Exit Sub
        End If

        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()

        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT * FROM tbl_users WHERE username = @user AND password = @pass"
                Dim cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@user", username)
                cmd.Parameters.AddWithValue("@pass", password)

                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)

                If table.Rows.Count > 0 Then
                    Dim fullName As String = table.Rows(0)("fullname").ToString()
                    MsgBox("Welcome back, " & fullName & "!", MsgBoxStyle.Information, "Login Success")


                    ' TODO: Open your main dashboard form here once designed!
                    ' frmDashboard.Show()
                    ' Me.Hide()
                Else
                    MsgBox("Invalid Username or Password. Please try again.", MsgBoxStyle.Critical, "Access Denied")
                End If

            Catch ex As Exception
                MsgBox("An error occurred while logging in: " & ex.Message, MsgBoxStyle.Critical, "System Error")
            Finally
                ' Always close the connection when done
                conn.Close()
            End Try
        End If
    End Sub
End Class
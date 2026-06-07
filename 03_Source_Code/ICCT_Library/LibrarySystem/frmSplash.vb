Public Class frmSplash

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Start the timer when the splash screen loads
        TimerSplash.Start()
    End Sub

    Private Sub TimerSplash_Tick(sender As Object, e As EventArgs) Handles TimerSplash.Tick
        ' Stop the timer to prevent multiple executions
        TimerSplash.Stop()

        ' Open the Login form
        Dim loginForm As New frmLogin()
        loginForm.Show()

        ' Close the Splash screen
        Me.Close()
    End Sub

End Class

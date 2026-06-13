Public Class frmSplash

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TimerSplash.Start()
    End Sub

    Private Sub TimerSplash_Tick(sender As Object, e As EventArgs) Handles TimerSplash.Tick
        TimerSplash.Stop()

        ' Open Dashboard directly
        Dim dashForm As New frmDashboard()
        dashForm.Show()

        Me.Close()
    End Sub

End Class

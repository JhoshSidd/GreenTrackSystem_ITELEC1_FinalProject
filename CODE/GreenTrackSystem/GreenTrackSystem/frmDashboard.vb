Public Class frmDashboard

    Private Sub btnTrees_Click(sender As Object, e As EventArgs) Handles btnTrees.Click

        frmTrees.ShowDialog()

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        frmLogin.Show()
        Me.Hide()

    End Sub

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        btnTrees = New Button()
        btnLogout = New Button()
        Panel1 = New Panel()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnTrees
        ' 
        btnTrees.FlatAppearance.BorderSize = 0
        btnTrees.FlatStyle = FlatStyle.Flat
        btnTrees.ForeColor = Color.White
        btnTrees.Location = New Point(20, 17)
        btnTrees.Name = "btnTrees"
        btnTrees.Size = New Size(147, 26)
        btnTrees.TabIndex = 0
        btnTrees.Text = "Tree Inventory"
        btnTrees.TextAlign = ContentAlignment.MiddleLeft
        btnTrees.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(20, 49)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(147, 26)
        btnLogout.TabIndex = 1
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(34), CByte(112), CByte(63))
        Panel1.Controls.Add(btnTrees)
        Panel1.Controls.Add(btnLogout)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(200, 100)
        Panel1.TabIndex = 2
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(248))
        ClientSize = New Size(235, 131)
        Controls.Add(Panel1)
        Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmDashboard"
        Text = "frmDashboard"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnTrees As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel1 As Panel
End Class

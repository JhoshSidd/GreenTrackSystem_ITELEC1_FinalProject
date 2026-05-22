<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrees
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        lblSpecies = New Label()
        lblHealth = New Label()
        lblHeight = New Label()
        txtSpecies = New TextBox()
        cboHealth = New ComboBox()
        txtHeight = New TextBox()
        dtpDatePlanted = New DateTimePicker()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        txtSearch = New TextBox()
        btnSearch = New Button()
        dgvTrees = New DataGridView()
        btnReport = New Button()
        CType(dgvTrees, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblSpecies
        ' 
        lblSpecies.AutoSize = True
        lblSpecies.Location = New Point(11, 10)
        lblSpecies.Name = "lblSpecies"
        lblSpecies.Size = New Size(95, 17)
        lblSpecies.TabIndex = 0
        lblSpecies.Text = "Species Name:"
        ' 
        ' lblHealth
        ' 
        lblHealth.AutoSize = True
        lblHealth.Location = New Point(133, 10)
        lblHealth.Name = "lblHealth"
        lblHealth.Size = New Size(93, 17)
        lblHealth.TabIndex = 1
        lblHealth.Text = "Health Status:"
        ' 
        ' lblHeight
        ' 
        lblHeight.AutoSize = True
        lblHeight.Location = New Point(278, 10)
        lblHeight.Name = "lblHeight"
        lblHeight.Size = New Size(52, 17)
        lblHeight.TabIndex = 2
        lblHeight.Text = "Height:"
        ' 
        ' txtSpecies
        ' 
        txtSpecies.Location = New Point(11, 31)
        txtSpecies.Name = "txtSpecies"
        txtSpecies.Size = New Size(114, 25)
        txtSpecies.TabIndex = 3
        ' 
        ' cboHealth
        ' 
        cboHealth.FormattingEnabled = True
        cboHealth.Location = New Point(133, 31)
        cboHealth.Name = "cboHealth"
        cboHealth.Size = New Size(138, 25)
        cboHealth.TabIndex = 4
        ' 
        ' txtHeight
        ' 
        txtHeight.Location = New Point(278, 31)
        txtHeight.Name = "txtHeight"
        txtHeight.Size = New Size(114, 25)
        txtHeight.TabIndex = 5
        ' 
        ' dtpDatePlanted
        ' 
        dtpDatePlanted.Location = New Point(399, 31)
        dtpDatePlanted.Name = "dtpDatePlanted"
        dtpDatePlanted.Size = New Size(228, 25)
        dtpDatePlanted.TabIndex = 6
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(34), CByte(112), CByte(63))
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(11, 62)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(86, 26)
        btnAdd.TabIndex = 7
        btnAdd.Text = "Add Tree"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.FromArgb(CByte(0), CByte(122), CByte(255))
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(103, 62)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(86, 26)
        btnUpdate.TabIndex = 8
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(CByte(209), CByte(52), CByte(56))
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(195, 62)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(86, 26)
        btnDelete.TabIndex = 9
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(220), CByte(224), CByte(230))
        btnClear.ForeColor = Color.Black
        btnClear.Location = New Point(287, 62)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(86, 26)
        btnClear.TabIndex = 10
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(399, 63)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(114, 25)
        txtSearch.TabIndex = 11
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.FromArgb(CByte(60), CByte(64), CByte(67))
        btnSearch.ForeColor = Color.White
        btnSearch.Location = New Point(519, 62)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(86, 26)
        btnSearch.TabIndex = 12
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' dgvTrees
        ' 
        dgvTrees.BackgroundColor = Color.White
        dgvTrees.BorderStyle = BorderStyle.None
        dgvTrees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(34), CByte(112), CByte(63))
        DataGridViewCellStyle1.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvTrees.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvTrees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTrees.GridColor = Color.FromArgb(CByte(230), CByte(233), CByte(237))
        dgvTrees.Location = New Point(11, 94)
        dgvTrees.Name = "dgvTrees"
        dgvTrees.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTrees.Size = New Size(812, 401)
        dgvTrees.TabIndex = 13
        ' 
        ' btnReport
        ' 
        btnReport.Location = New Point(611, 64)
        btnReport.Name = "btnReport"
        btnReport.Size = New Size(212, 23)
        btnReport.TabIndex = 14
        btnReport.Text = "Generate Summary Report"
        btnReport.UseVisualStyleBackColor = True
        ' 
        ' frmTrees
        ' 
        AutoScaleDimensions = New SizeF(8F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(248))
        ClientSize = New Size(884, 513)
        Controls.Add(btnReport)
        Controls.Add(dgvTrees)
        Controls.Add(btnSearch)
        Controls.Add(txtSearch)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(dtpDatePlanted)
        Controls.Add(txtHeight)
        Controls.Add(cboHealth)
        Controls.Add(txtSpecies)
        Controls.Add(lblHeight)
        Controls.Add(lblHealth)
        Controls.Add(lblSpecies)
        Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmTrees"
        Text = "frmTrees"
        CType(dgvTrees, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblSpecies As Label
    Friend WithEvents lblHealth As Label
    Friend WithEvents lblHeight As Label
    Friend WithEvents txtSpecies As TextBox
    Friend WithEvents cboHealth As ComboBox
    Friend WithEvents txtHeight As TextBox
    Friend WithEvents dtpDatePlanted As DateTimePicker
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvTrees As DataGridView
    Friend WithEvents btnReport As Button
End Class

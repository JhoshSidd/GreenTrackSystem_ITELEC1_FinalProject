Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class frmTrees

    Dim selectedID As Integer = -1

    Private Sub frmTrees_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboHealth.Items.Clear()
        cboHealth.Items.Add("Healthy")
        cboHealth.Items.Add("Needs Attention")
        cboHealth.Items.Add("Critical")

        dgvTrees.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 112, 63)
        dgvTrees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvTrees.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        ' - MANDATORY USER ROLE AWARENESS ENFORCEMENT (FR4) -
        If ConnectionManager.CurrentUserRole = "Standard User" Then
            btnDelete.Enabled = False
            btnDelete.BackColor = Color.LightGray
            btnDelete.Text = "Delete (Admin Only)"
        End If

        LoadData()
    End Sub

    ' 1. LOAD DATA ROUTINE
    Public Sub LoadData()
        Try
            ConnectionManager.conn.Open()
            Dim adapter As New SqlDataAdapter("SELECT * FROM TreeInventory", ConnectionManager.conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvTrees.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        Finally
            ConnectionManager.conn.Close()
        End Try
    End Sub

    ' 2. ADD TREE BUTTON
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' Validation checks
        If String.IsNullOrWhiteSpace(txtSpecies.Text) OrElse cboHealth.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(txtHeight.Text) Then
            MessageBox.Show("Please fill out all fields before adding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            ConnectionManager.conn.Open()
            Dim query As String = "INSERT INTO TreeInventory (SpeciesName, HealthStatus, Height, DatePlanted) VALUES (@Species, @Health, @Height, @Date)"
            Using cmd As New SqlCommand(query, ConnectionManager.conn)
                cmd.Parameters.AddWithValue("@Species", txtSpecies.Text.Trim())
                cmd.Parameters.AddWithValue("@Health", cboHealth.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@Height", Convert.ToDecimal(txtHeight.Text))
                cmd.Parameters.AddWithValue("@Date", dtpDatePlanted.Value.Date)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Tree added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error adding tree: " & ex.Message)
        Finally
            ConnectionManager.conn.Close()
        End Try

        LoadData()
        ClearFields()
    End Sub

    ' 3. UPDATE TREE BUTTON
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedID = -1 Then
            MessageBox.Show("Please select a tree record from the table list first to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            ConnectionManager.conn.Open()
            Dim query As String = "UPDATE TreeInventory SET SpeciesName=@Species, HealthStatus=@Health, Height=@Height, DatePlanted=@Date WHERE TreeID=@ID"
            Using cmd As New SqlCommand(query, ConnectionManager.conn)
                cmd.Parameters.AddWithValue("@Species", txtSpecies.Text.Trim())
                cmd.Parameters.AddWithValue("@Health", cboHealth.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@Height", Convert.ToDecimal(txtHeight.Text))
                cmd.Parameters.AddWithValue("@Date", dtpDatePlanted.Value.Date)
                cmd.Parameters.AddWithValue("@ID", selectedID)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Tree record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error updating tree: " & ex.Message)
        Finally
            ConnectionManager.conn.Close()
        End Try

        LoadData()
        ClearFields()
    End Sub

    ' 4. DELETE TREE BUTTON
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedID = -1 Then
            MessageBox.Show("Please select a tree record from the table list first to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to permanently delete this tree?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Exit Sub

        Try
            ConnectionManager.conn.Open()
            Dim query As String = "DELETE FROM TreeInventory WHERE TreeID=@ID"
            Using cmd As New SqlCommand(query, ConnectionManager.conn)
                cmd.Parameters.AddWithValue("@ID", selectedID)
                cmd.ExecuteNonQuery()
                MessageBox.Show("Tree deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error deleting tree: " & ex.Message)
        Finally
            ConnectionManager.conn.Close()
        End Try

        LoadData()
        ClearFields()
    End Sub

    ' 5. DATA GRID VIEW CELL CLICK
    Private Sub dgvTrees_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTrees.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvTrees.Rows(e.RowIndex)

            selectedID = Convert.ToInt32(row.Cells("TreeID").Value)

            txtSpecies.Text = row.Cells("SpeciesName").Value.ToString()
            cboHealth.SelectedItem = row.Cells("HealthStatus").Value.ToString()
            txtHeight.Text = row.Cells("Height").Value.ToString()
            dtpDatePlanted.Value = Convert.ToDateTime(row.Cells("DatePlanted").Value)
        End If
    End Sub

    ' 6. SEARCH SYSTEM
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            ConnectionManager.conn.Open()
            Dim query As String = "SELECT * FROM TreeInventory WHERE SpeciesName LIKE @Search"
            Dim adapter As New SqlDataAdapter(query, ConnectionManager.conn)
            adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" & txtSearch.Text.Trim() & "%")

            Dim table As New DataTable()
            adapter.Fill(table)
            dgvTrees.DataSource = table
        Catch ex As Exception
            MessageBox.Show("Error searching records: " & ex.Message)
        Finally
            ConnectionManager.conn.Close()
        End Try
    End Sub

    ' 7. UTILITIES: CLEAR FIELDS
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Public Sub ClearFields()
        txtSpecies.Clear()
        cboHealth.SelectedIndex = -1
        txtHeight.Clear()
        dtpDatePlanted.Value = DateTime.Now
        txtSearch.Clear()
        selectedID = -1
    End Sub

    ' 8. UTILITIES: NUMERIC VALIDATOR
    Private Sub txtHeight_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHeight.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> "." Then
            e.Handled = True
        End If
    End Sub

    ' REPORT BUTTON (FR3)
    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        Try
            Dim totalTrees As Integer = 0
            Dim healthyCount As Integer = 0
            Dim needsAttentionCount As Integer = 0
            Dim criticalCount As Integer = 0
            Dim totalHeight As Decimal = 0
            Dim aggregateCarbonOffset As Decimal = 0

            For Each gridRow As DataGridViewRow In dgvTrees.Rows
                If gridRow.IsNewRow Then Continue For

                totalTrees += 1

                ' HEIGHT RECORD
                If gridRow.Cells("Height").Value IsNot Nothing Then
                    totalHeight += Convert.ToDecimal(gridRow.Cells("Height").Value)
                End If

                Dim currentTree As New Tree()
                currentTree.HealthStatus = gridRow.Cells("HealthStatus").Value.ToString()
                currentTree.Height = Convert.ToDecimal(gridRow.Cells("Height").Value)
                aggregateCarbonOffset += currentTree.CalculateCarbonOffset()

                ' SEPERATE HEALTH STATUS
                Dim status As String = gridRow.Cells("HealthStatus").Value.ToString().Trim()
                If status = "Healthy" Then
                    healthyCount += 1
                ElseIf status = "Needs Attention" Then
                    needsAttentionCount += 1
                ElseIf status = "Critical" Then
                    criticalCount += 1
                End If
            Next

            Dim sb As New System.Text.StringBuilder()
            sb.AppendLine("=======================================")
            sb.AppendLine("GREENTRACKSYSTEM - ECO-METRICS SUMMARY REPORT")
            sb.AppendLine("=======================================")
            sb.AppendLine($"Date Generated: {DateTime.Now:MMMM dd, yyyy}")
            sb.AppendLine("Target SDG focus: Goal 15 (Life on Land)")
            sb.AppendLine()
            sb.AppendLine("[ FOREST STATUS SUMMARY ]")
            sb.AppendLine($"- Total Active Seedlings Planted : {totalTrees} Trees")
            sb.AppendLine($"- Healthy Status Count           : {healthyCount} Trees")
            sb.AppendLine($"- Needs Attention Count          : {needsAttentionCount} Trees")
            sb.AppendLine($"- Critical Status Count           : {criticalCount} Trees")
            sb.AppendLine()
            sb.AppendLine("[ ENVIRONMENTAL IMPACT MATH ]")
            sb.AppendLine($"- Total Height Biomass Pool      : {totalHeight:N2} Meters")
            sb.AppendLine($"- Total Estimated Carbon Offset  : {aggregateCarbonOffset:N2} kg / Year")
            sb.AppendLine()
            sb.AppendLine("=======================================")
            sb.AppendLine("Status: SUCCESS (Ecosystem Balanced)")
            sb.AppendLine("=======================================")

            ' COMPLETE REPORT ON SCREEN
            MessageBox.Show(sb.ToString(), "Active Eco-Metrics Summary Insights", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("An anomaly occurred while assembling the trends report metrics: " & ex.Message, "Reporting Failure", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

End Class
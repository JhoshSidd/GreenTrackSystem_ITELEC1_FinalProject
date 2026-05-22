Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class frmLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Basic input validation check
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            ConnectionManager.conn.Open()

            ' --- AUTOMATIC BULLETPROOF DATABASE REPAIR LAYER ---
            Dim repairQuery As String = "
                IF NOT EXISTS (
                    SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'UserRole'
                )
                BEGIN
                    ALTER TABLE Users ADD UserRole NVARCHAR(20) NOT NULL DEFAULT 'Standard User';
                END

                -- Siguraduhing may Admin Account
                IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
                BEGIN
                    INSERT INTO Users (Username, Password, UserRole) VALUES ('admin', 'admin123', 'Admin');
                END
                ELSE
                BEGIN
                    UPDATE Users SET UserRole = 'Admin' WHERE Username = 'admin';
                END

                -- FIX: Siguraduhing may Standard User Account para sa Testing!
                IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'worker')
                BEGIN
                    INSERT INTO Users (Username, Password, UserRole) VALUES ('worker', 'worker123', 'Standard User');
                END"

            Using repairCmd As New SqlCommand(repairQuery, ConnectionManager.conn)
                repairCmd.ExecuteNonQuery()
            End Using
            ' ---------------------------------------------------
            ' ---------------------------------------------------

            ' Execute login credential lookup securely
            Dim query As String = "SELECT UserRole FROM Users WHERE Username = @User AND Password = @Pass"

            Using cmd As New SqlCommand(query, ConnectionManager.conn)
                cmd.Parameters.AddWithValue("@User", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@Pass", txtPassword.Text.Trim())

                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    ' Save the role context globally so your trees dashboard can see it
                    ConnectionManager.CurrentUserRole = result.ToString()

                    ' Show the dashboard and hide login form
                    frmDashboard.Show()
                    Me.Hide()
                Else
                    ' If credentials don't match, show a clean message box instead of crashing
                    MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Database login connection error: " & ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Guarantee connection is always safely closed
            If ConnectionManager.conn.State = ConnectionState.Open Then
                ConnectionManager.conn.Close()
            End If
        End Try
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

End Class
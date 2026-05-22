Imports Microsoft.Data.SqlClient

Public Class ConnectionManager
    ' Your database connection object (Shared makes it visible across all forms)
    Public Shared conn As New SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=GreenTrackDB;Integrated Security=True;")

    ' Moving this INSIDE the Class block fixes the "Declaration Expected" error!
    Public Shared CurrentUserRole As String = "Standard User"
End Class
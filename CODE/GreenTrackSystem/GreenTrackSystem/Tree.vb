''' <summary>
''' Represents a Managed Tree asset tracking environmental metrics for UN SDG 15.
''' </summary>
Public Class Tree
    ' Properties representing the data fields
    Public Property TreeID As Integer
    Public Property SpeciesName As String
    Public Property HealthStatus As String
    Public Property Height As Decimal
    Public Property DatePlanted As DateTime
    Public Property ZoneID As Integer

    ' Empty Constructor
    Public Sub New()
    End Sub

    ''' <summary>
    ''' Mandatory Business Logic (FR2): Dynamically estimates carbon sequestration metrics.
    ''' </summary>
    Public Function CalculateCarbonOffset() As Decimal
        Dim baseRate As Decimal = 21.8D ' Average kg of CO2 absorbed by a mature tree annually

        ' Dynamic adjustments based on health state parameters
        If HealthStatus = "Healthy" Then
            Return Height * baseRate
        ElseIf HealthStatus = "Needs Attention" Then
            Return Height * (baseRate * 0.5D)
        Else
            Return Height * (baseRate * 0.1D) ' Critical health severely stunts absorption rates
        End If
    End Function
End Class
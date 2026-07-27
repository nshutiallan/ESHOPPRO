Imports Microsoft.Data.SqlClient
Imports System.Data

Public Class DatabaseHelper

    Private Shared connectionString As String = "Server=ALLAN;Database=ESHOPDB;Integrated Security=True;TrustServerCertificate=True"

    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(connectionString)
    End Function

    Public Shared Sub ExecuteNonQuery(query As String, parameters As SqlParameter())
        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Function ExecuteQuery(query As String, parameters As SqlParameter()) As DataTable
        Using conn As SqlConnection = GetConnection()
            Using cmd As New SqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If
                Dim dt As New DataTable()
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
                Return dt
            End Using
        End Using
    End Function
End Class

Imports System.Data.OleDb
Module Module1
    Public conectar As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\WinFormsApp2\WinFormsApp2\bin\Debug\net8.0-windows\Database1.mdb")
    Public conect As New OleDb.OleDbCommand
    Public ejecutar As OleDb.OleDbDataReader

    Public Sub conexion()
        Try
            conectar.Close()
            conectar.Open()

        Catch ex As Exception
            MsgBox(ex.ToString)

        End Try
    End Sub

End Module

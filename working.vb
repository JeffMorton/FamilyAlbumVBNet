Imports System.Security.Policy

Public Class Working
    Private Sub Working_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.TopMost = True
        Me.Size = New Size(300, 100)
        Me.BackColor = Color.DarkOrange
        Dim lb As New Label With {
            .Text = "Please wait...",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .Location = New Point(90, 40)
        }
        Me.Controls.Add(lb)
    End Sub
End Class

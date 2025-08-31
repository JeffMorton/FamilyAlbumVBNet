
Imports System.Security.Policy
Imports System.Diagnostics
Imports System.Media
Public Class VPlayer
    Inherits Form
    Dim WithEvents PlayButton1 As New Button()
    Public Property SFileName As String
        Get
            Return _sFileName
        End Get
        Set(value As String)
            _sFileName = value
        End Set
    End Property

    Private _sFileName As String ' Private backing field
    'Public Property SFileName As String
    Dim Button1 As New Button

    Private Sub VPlayer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        Dim screenWidth As Integer = Screen.PrimaryScreen.Bounds.Width
        Dim screenHeight As Integer = Screen.PrimaryScreen.Bounds.Height

        ' Initialize the Windows Media Player control and add it to the form
        Dim playerPanel As New Panel With {
            .Size = New Size(1600, 1400),
            .Location = New Point(100, 100)
        }

        Me.Controls.Add(playerPanel)
        PlayerV()

    End Sub



    Private Sub PlayerV()
        Dim processStartInfo As New ProcessStartInfo()
        processStartInfo.FileName = "C:\Program Files (x86)\Windows Media Player\wmplayer.exe"
        processStartInfo.Arguments = """" & SFileName & """"
        processStartInfo.WorkingDirectory = IO.Path.GetDirectoryName(SFileName)
        processStartInfo.UseShellExecute = True

        Dim mediaPlayerProcess As Process = Nothing  ' Initialize to Nothing

        ' Kill existing Media Player instances
        For Each proc As Process In Process.GetProcessesByName("wmplayer")
            proc.Kill()
        Next

        Try
            ' Start the process and assign the result
            mediaPlayerProcess = Process.Start(processStartInfo)
        Catch ex As Exception
            MessageBox.Show("Error launching media player: " & ex.Message)
        End Try

        ' Ensure mediaPlayerProcess is initialized before calling WaitForExit
        If mediaPlayerProcess IsNot Nothing Then
            mediaPlayerProcess.WaitForExit()
            Me.Close()
        Else
            Debug.WriteLine("Failed to start the media player.")
        End If
    End Sub

End Class
Imports System.IO
Imports System.Runtime
Imports Shell32

Public Class VideoInfo
    Public Shared Function GetBasicVideoInfo(ByVal filePath As String) As Dictionary(Of String, String)
        Dim info As New Dictionary(Of String, String)

        Try
            Dim shell As New Shell32.Shell()
            Dim folder As Folder = shell.NameSpace(Path.GetDirectoryName(filePath))
            Dim folderItem As FolderItem = folder.ParseName(Path.GetFileName(filePath))

            ' Get specific properties
            info.Add("Date Taken", folder.GetDetailsOf(folderItem, 208))  ' Date Taken
            info.Add("Length", folder.GetDetailsOf(folderItem, 27))       ' Run Time
            info.Add("Dimensions", folder.GetDetailsOf(folderItem, 31))   ' Width x Height

            ' Clean up
            System.Runtime.InteropServices.Marshal.ReleaseComObject(shell)

        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        End Try

        Return info
    End Function
End Class


Imports System.IO
Imports System.Text.Json

Public NotInheritable Class FolderValidationResult
    Public Property DirectoryExists As Boolean
    Public Property NormalizedPath As String = String.Empty
    Public Property HasEngine As Boolean
    Public Property HasModAndAmx As Boolean
    Public Property LauncherName As String = String.Empty
    Public Property HasXtremeSignature As Boolean

    Public ReadOnly Property HasLauncher As Boolean
        Get
            Return Not String.IsNullOrEmpty(LauncherName)
        End Get
    End Property

    Public ReadOnly Property IsValid As Boolean
        Get
            Return DirectoryExists AndAlso HasEngine AndAlso HasModAndAmx AndAlso HasLauncher AndAlso HasXtremeSignature
        End Get
    End Property
End Class

Public NotInheritable Class BackupResult
    Public Property CreatedNew As Boolean
    Public Property BackupPath As String = String.Empty
    Public Property FileCount As Integer
End Class

Public Module GameStorageService
    Public Const BackupFolderName As String = "counter strike balancer - nst backup"

    Private ReadOnly SettingsFilePath As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CounterStrikeBalancer",
        "settings.json"
    )

    Private Class AppSettings
        Public Property GameFolderPath As String = String.Empty
    End Class

    Public Function LoadSavedGameFolder() As String
        Try
            If Not File.Exists(SettingsFilePath) Then
                Return String.Empty
            End If

            Dim json = File.ReadAllText(SettingsFilePath)
            Dim settings = JsonSerializer.Deserialize(Of AppSettings)(json)
            Return If(settings?.GameFolderPath, String.Empty)
        Catch
            Return String.Empty
        End Try
    End Function

    Public Sub SaveGameFolder(folderPath As String)
        Dim dir = Path.GetDirectoryName(SettingsFilePath)
        If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If

        Dim settings As New AppSettings With {
            .GameFolderPath = If(folderPath, String.Empty).Trim()
        }
        Dim json = JsonSerializer.Serialize(settings, New JsonSerializerOptions With {.WriteIndented = True})
        File.WriteAllText(SettingsFilePath, json)
    End Sub

    Public Function ValidateGameFolder(rawPath As String) As FolderValidationResult
        Dim folderPath = If(rawPath, String.Empty).Trim().Trim(""""c)
        Dim result As New FolderValidationResult With {
            .NormalizedPath = folderPath
        }

        If String.IsNullOrWhiteSpace(folderPath) OrElse Not Directory.Exists(folderPath) Then
            Return result
        End If

        result.DirectoryExists = True
        result.HasEngine = File.Exists(Path.Combine(folderPath, "hl.exe"))

        Dim cstrikeDir = Path.Combine(folderPath, "cstrike")
        Dim amxModDir = Path.Combine(cstrikeDir, "addons", "amxmodx")
        result.HasModAndAmx = Directory.Exists(cstrikeDir) AndAlso Directory.Exists(amxModDir)
        result.LauncherName = FindLauncherExecutable(folderPath)
        result.HasXtremeSignature = HasXtremeV6Signature(folderPath, cstrikeDir, amxModDir)

        Return result
    End Function

    Public Function GetBackupFolderPath(gameFolder As String) As String
        Return Path.Combine(gameFolder.Trim(), BackupFolderName)
    End Function

    ''' <summary>
    ''' Creates the initial NST backup folder inside the game directory if it does not already exist.
    ''' </summary>
    Public Function EnsureNstBackupExists(gameFolder As String) As BackupResult
        Dim backupRoot = GetBackupFolderPath(gameFolder)
        If Directory.Exists(backupRoot) AndAlso Directory.EnumerateFiles(backupRoot, "*", SearchOption.AllDirectories).Any() Then
            Return New BackupResult With {
                .CreatedNew = False,
                .BackupPath = backupRoot,
                .FileCount = Directory.EnumerateFiles(backupRoot, "*", SearchOption.AllDirectories).Count()
            }
        End If

        Directory.CreateDirectory(backupRoot)
        Dim copiedCount = 0

        ' Back up nst_* configuration and plugin files
        copiedCount += CopyMatchingFiles(gameFolder, backupRoot, Path.Combine("cstrike", "addons", "amxmodx", "configs"), "nst_*.*")
        copiedCount += CopyMatchingFiles(gameFolder, backupRoot, Path.Combine("cstrike", "addons", "amxmodx", "plugins"), "nst_*.*")
        copiedCount += CopyMatchingFiles(gameFolder, backupRoot, "cstrike", "nst_*.*")

        ' Back up NST model folders (nst_wpn, nst_player, etc.) if present
        Dim modelsDir = Path.Combine(gameFolder, "cstrike", "models")
        If Directory.Exists(modelsDir) Then
            For Each subDir In Directory.EnumerateDirectories(modelsDir, "nst_*")
                Dim relPath = Path.GetRelativePath(gameFolder, subDir)
                copiedCount += CopyDirectoryRecursive(subDir, Path.Combine(backupRoot, relPath))
            Next
        End If

        Return New BackupResult With {
            .CreatedNew = True,
            .BackupPath = backupRoot,
            .FileCount = copiedCount
        }
    End Function

    ''' <summary>
    ''' Restores all NST files from the backup folder back into the game directory.
    ''' </summary>
    Public Function RestoreNstFromBackup(gameFolder As String) As Integer
        Dim backupRoot = GetBackupFolderPath(gameFolder)
        If Not Directory.Exists(backupRoot) Then
            Throw New DirectoryNotFoundException($"Backup folder not found: {backupRoot}")
        End If

        Return CopyDirectoryRecursive(backupRoot, gameFolder)
    End Function

    Private Function FindLauncherExecutable(folderPath As String) As String
        Dim knownLaunchers = {
            "Counter Strike Xtreme.exe",
            "Counter-Strike Xtreme V6.exe",
            "CSXtreme.exe",
            "Launcher.exe",
            "Counter-Strike.exe"
        }

        For Each exeName In knownLaunchers
            If File.Exists(Path.Combine(folderPath, exeName)) Then
                Return exeName
            End If
        Next

        Return String.Empty
    End Function

    Private Function HasXtremeV6Signature(folderPath As String, cstrikeDir As String, amxModDir As String) As Boolean
        If Not Directory.Exists(cstrikeDir) Then
            Return False
        End If

        Dim configsDir = Path.Combine(amxModDir, "configs")
        If Directory.Exists(configsDir) AndAlso Directory.EnumerateFiles(configsDir, "nst_*.*").Any() Then
            Return True
        End If

        Dim pluginsDir = Path.Combine(amxModDir, "plugins")
        If Directory.Exists(pluginsDir) AndAlso Directory.EnumerateFiles(pluginsDir, "nst_*.amxx").Any() Then
            Return True
        End If

        If Directory.Exists(Path.Combine(cstrikeDir, "models", "nst_wpn")) Then
            Return True
        End If

        Return Directory.EnumerateFiles(folderPath, "*Xtreme*", SearchOption.TopDirectoryOnly).Any()
    End Function

    Private Function CopyMatchingFiles(gameFolder As String, backupRoot As String, relativeDir As String, searchPattern As String) As Integer
        Dim sourceDir = Path.Combine(gameFolder, relativeDir)
        If Not Directory.Exists(sourceDir) Then
            Return 0
        End If

        Dim targetDir = Path.Combine(backupRoot, relativeDir)
        Dim count = 0

        For Each sourceFile In Directory.EnumerateFiles(sourceDir, searchPattern, SearchOption.TopDirectoryOnly)
            If Not Directory.Exists(targetDir) Then
                Directory.CreateDirectory(targetDir)
            End If

            Dim destFile = Path.Combine(targetDir, Path.GetFileName(sourceFile))
            File.Copy(sourceFile, destFile, overwrite:=True)
            count += 1
        Next

        Return count
    End Function

    Private Function CopyDirectoryRecursive(sourceDir As String, targetDir As String) As Integer
        If Not Directory.Exists(sourceDir) Then
            Return 0
        End If

        Directory.CreateDirectory(targetDir)
        Dim count = 0

        For Each filePath In Directory.EnumerateFiles(sourceDir, "*", SearchOption.AllDirectories)
            Dim relPath = Path.GetRelativePath(sourceDir, filePath)
            Dim destPath = Path.Combine(targetDir, relPath)
            Dim destFolder = Path.GetDirectoryName(destPath)
            If Not String.IsNullOrEmpty(destFolder) AndAlso Not Directory.Exists(destFolder) Then
                Directory.CreateDirectory(destFolder)
            End If

            File.Copy(filePath, destPath, overwrite:=True)
            count += 1
        Next

        Return count
    End Function
End Module

Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions

Public NotInheritable Class NstHumanPlayerEntry
    Public Property LineIndex As Integer
    Public Property IsEnabled As Boolean = True
    Public Property Pairs As New List(Of KeyValuePair(Of String, String))()

    Public Function GetValue(key As String, Optional defaultValue As String = "") As String
        For i = Pairs.Count - 1 To 0 Step -1
            If String.Equals(Pairs(i).Key, key, StringComparison.OrdinalIgnoreCase) Then
                Return Pairs(i).Value
            End If
        Next
        Return defaultValue
    End Function

    Public Function GetInt(key As String, Optional defaultValue As Integer = 0) As Integer
        Dim raw = GetValue(key)
        Dim parsed As Integer
        If Integer.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, parsed) Then
            Return parsed
        End If
        Return defaultValue
    End Function

    Public Sub SetValue(key As String, value As String)
        For i = Pairs.Count - 1 To 0 Step -1
            If String.Equals(Pairs(i).Key, key, StringComparison.OrdinalIgnoreCase) Then
                Pairs(i) = New KeyValuePair(Of String, String)(Pairs(i).Key, value)
                Return
            End If
        Next
        Pairs.Add(New KeyValuePair(Of String, String)(key, value))
    End Sub

    Public Sub SetInt(key As String, value As Integer)
        SetValue(key, value.ToString(CultureInfo.InvariantCulture))
    End Sub

    Public Function SerializeLine() As String
        Dim sb As New StringBuilder()
        If Not IsEnabled Then
            sb.Append(";"c)
        End If
        For Each pair In Pairs
            sb.Append("["c).Append(pair.Key).Append("]"c).Append(pair.Value)
        Next
        Return sb.ToString()
    End Function

    Public Overrides Function ToString() As String
        Dim charName = GetValue("name", "(Unnamed)")
        Dim teamLabel = If(GetInt("team", 1) = 2, "CT", "T")
        Dim statusSuffix = If(IsEnabled, String.Empty, "  [Disabled]")
        Return $"{charName}  [{teamLabel}]{statusSuffix}"
    End Function
End Class

Public NotInheritable Class NstHumanPlayerDocument
    Public Property FilePath As String = String.Empty
    Public Property RawLines As New List(Of String)()
    Public Property Players As New List(Of NstHumanPlayerEntry)()
End Class

Public NotInheritable Class NstZombieClassEntry
    Public Property SectionName As String = String.Empty
    Public Property HeaderLineIndex As Integer
    Public Property IsEnabled As Boolean = True
    Public Property Properties As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Public Property PropertyLines As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

    Public Function GetValue(key As String, Optional defaultValue As String = "") As String
        Dim val As String = Nothing
        If Properties.TryGetValue(key, val) Then
            Return val
        End If
        Return defaultValue
    End Function

    Public Function GetDecimal(key As String, Optional defaultValue As Decimal = 0D) As Decimal
        Dim raw = GetValue(key)
        Dim parsed As Decimal
        If Decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, parsed) Then
            Return parsed
        End If
        Return defaultValue
    End Function

    Public Function GetInt(key As String, Optional defaultValue As Integer = 0) As Integer
        Dim raw = GetValue(key)
        Dim parsed As Integer
        If Integer.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, parsed) Then
            Return parsed
        End If
        Return defaultValue
    End Function

    Public Sub SetValue(key As String, value As String)
        Properties(key) = value
    End Sub

    Public Sub SetDecimal(key As String, value As Decimal)
        SetValue(key, value.ToString("0.###", CultureInfo.InvariantCulture))
    End Sub

    Public Sub SetInt(key As String, value As Integer)
        SetValue(key, value.ToString(CultureInfo.InvariantCulture))
    End Sub

    Public Overrides Function ToString() As String
        Dim displayName = GetValue("NAME", SectionName)
        Dim bossSuffix = If(GetInt("BOSS", 0) = 1, "  [Boss]", String.Empty)
        Dim disabledSuffix = If(IsEnabled, String.Empty, "  [Disabled]")
        Return $"{displayName}{bossSuffix}{disabledSuffix}"
    End Function
End Class

Public NotInheritable Class NstZombieClassDocument
    Public Property FilePath As String = String.Empty
    Public Property RawLines As New List(Of String)()
    Public Property ZombieClasses As New List(Of NstZombieClassEntry)()
End Class

Public Module NstCharacterService
    Private ReadOnly TagRegex As New Regex("\[([a-zA-Z0-9_]+)\]([^\[]*)", RegexOptions.Compiled)

    Public Function GetHumanPlayersIniPath(gameFolder As String) As String
        Return Path.Combine(gameFolder, "cstrike", "addons", "amxmodx", "configs", "nst_player.ini")
    End Function

    Public Function GetZombieClassesIniPath(gameFolder As String) As String
        Return Path.Combine(gameFolder, "cstrike", "addons", "amxmodx", "configs", "nst_zombie_class.ini")
    End Function

    Public Function LoadHumanPlayersIni(gameFolder As String) As NstHumanPlayerDocument
        Dim iniPath = GetHumanPlayersIniPath(gameFolder)
        If Not File.Exists(iniPath) Then
            Throw New FileNotFoundException($"Could not find nst_player.ini at: {iniPath}")
        End If

        Dim doc As New NstHumanPlayerDocument With {
            .FilePath = iniPath
        }

        Dim lines = File.ReadAllLines(iniPath)
        doc.RawLines.AddRange(lines)

        For i = 0 To lines.Length - 1
            Dim trimmed = lines(i).Trim()
            If String.IsNullOrEmpty(trimmed) Then
                Continue For
            End If

            Dim isEnabled = True
            Dim parseTarget = trimmed
            If trimmed.StartsWith(";"c) Then
                Dim uncommented = trimmed.TrimStart(";"c).Trim()
                If Not uncommented.StartsWith("[name]", StringComparison.OrdinalIgnoreCase) AndAlso
                   Not (uncommented.StartsWith("["c) AndAlso uncommented.Contains("[name]", StringComparison.OrdinalIgnoreCase)) Then
                    Continue For
                End If
                isEnabled = False
                parseTarget = uncommented
            End If

            If parseTarget.StartsWith("["c) Then
                Dim matches = TagRegex.Matches(parseTarget)
                If matches.Count > 0 Then
                    Dim entry As New NstHumanPlayerEntry With {
                        .LineIndex = i,
                        .IsEnabled = isEnabled
                    }
                    For Each m As Match In matches
                        entry.Pairs.Add(New KeyValuePair(Of String, String)(m.Groups(1).Value, m.Groups(2).Value))
                    Next
                    doc.Players.Add(entry)
                End If
            End If
        Next

        Return doc
    End Function

    Public Sub SaveHumanPlayersIni(doc As NstHumanPlayerDocument)
        If doc Is Nothing OrElse String.IsNullOrEmpty(doc.FilePath) Then
            Throw New InvalidOperationException("No nst_player.ini document is loaded.")
        End If

        For Each player In doc.Players
            If player.LineIndex >= 0 AndAlso player.LineIndex < doc.RawLines.Count Then
                doc.RawLines(player.LineIndex) = player.SerializeLine()
            End If
        Next

        File.WriteAllLines(doc.FilePath, doc.RawLines)
    End Sub

    Public Function LoadZombieClassesIni(gameFolder As String) As NstZombieClassDocument
        Dim iniPath = GetZombieClassesIniPath(gameFolder)
        If Not File.Exists(iniPath) Then
            Throw New FileNotFoundException($"Could not find nst_zombie_class.ini at: {iniPath}")
        End If

        Dim doc As New NstZombieClassDocument With {
            .FilePath = iniPath
        }

        Dim lines = File.ReadAllLines(iniPath)
        doc.RawLines.AddRange(lines)

        Dim currentEntry As NstZombieClassEntry = Nothing

        For i = 0 To lines.Length - 1
            Dim trimmed = lines(i).Trim()
            If String.IsNullOrEmpty(trimmed) Then
                Continue For
            End If

            Dim lineCommented = trimmed.StartsWith(";"c)
            Dim effective = If(lineCommented, trimmed.TrimStart(";"c).Trim(), trimmed)

            ' Section header: [Section Name] or ;[Section Name]
            If effective.StartsWith("["c) AndAlso effective.EndsWith("]"c) AndAlso effective.Length > 2 Then
                currentEntry = New NstZombieClassEntry With {
                    .SectionName = effective.Substring(1, effective.Length - 2).Trim(),
                    .HeaderLineIndex = i,
                    .IsEnabled = Not lineCommented
                }
                doc.ZombieClasses.Add(currentEntry)
                Continue For
            End If

            ' Key = Value line inside a section
            If currentEntry IsNot Nothing Then
                Dim eqIdx = effective.IndexOf("="c)
                If eqIdx > 0 Then
                    Dim key = effective.Substring(0, eqIdx).Trim()
                    Dim value = effective.Substring(eqIdx + 1).Trim()
                    currentEntry.Properties(key) = value
                    currentEntry.PropertyLines(key) = i
                End If
            End If
        Next

        Return doc
    End Function

    Public Sub SaveZombieClassesIni(doc As NstZombieClassDocument)
        If doc Is Nothing OrElse String.IsNullOrEmpty(doc.FilePath) Then
            Throw New InvalidOperationException("No nst_zombie_class.ini document is loaded.")
        End If

        For Each zmb In doc.ZombieClasses
            Dim prefix = If(zmb.IsEnabled, String.Empty, ";")
            If zmb.HeaderLineIndex >= 0 AndAlso zmb.HeaderLineIndex < doc.RawLines.Count Then
                doc.RawLines(zmb.HeaderLineIndex) = $"{prefix}[{zmb.SectionName}]"
            End If

            For Each kvp In zmb.PropertyLines
                Dim lineIdx = kvp.Value
                If lineIdx >= 0 AndAlso lineIdx < doc.RawLines.Count Then
                    Dim val = zmb.GetValue(kvp.Key)
                    doc.RawLines(lineIdx) = $"{prefix}{kvp.Key} = {val}"
                End If
            Next
        Next

        File.WriteAllLines(doc.FilePath, doc.RawLines)
    End Sub
End Module

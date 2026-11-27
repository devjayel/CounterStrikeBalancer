Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions

Public NotInheritable Class NstWeaponEntry
    Public Property LineIndex As Integer
    Public Property Category As String = "General"
    Public Property IsEnabled As Boolean = True
    Public Property Pairs As New List(Of KeyValuePair(Of String, String))()

    Public Function HasKey(key As String) As Boolean
        Return Pairs.Any(Function(p) String.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function GetValue(key As String, Optional defaultValue As String = "") As String
        ' Use last matching key in case an INI line has duplicate keys
        For i = Pairs.Count - 1 To 0 Step -1
            If String.Equals(Pairs(i).Key, key, StringComparison.OrdinalIgnoreCase) Then
                Return Pairs(i).Value
            End If
        Next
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
        Dim updated = False
        For i = Pairs.Count - 1 To 0 Step -1
            If String.Equals(Pairs(i).Key, key, StringComparison.OrdinalIgnoreCase) Then
                If Not updated Then
                    Pairs(i) = New KeyValuePair(Of String, String)(Pairs(i).Key, value)
                    updated = True
                Else
                    ' Remove earlier duplicate key so the saved value is unambiguous
                    Pairs.RemoveAt(i)
                End If
            End If
        Next

        If Not updated Then
            Pairs.Add(New KeyValuePair(Of String, String)(key, value))
        End If
    End Sub

    Public Sub SetDecimal(key As String, value As Decimal)
        SetValue(key, value.ToString("0.###", CultureInfo.InvariantCulture))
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
        Dim wpnName = GetValue("name", "(Unnamed)")
        Dim statusSuffix = If(IsEnabled, String.Empty, "  [Disabled]")
        Return $"{wpnName}  [{Category}]{statusSuffix}"
    End Function
End Class

Public NotInheritable Class NstWeaponDocument
    Public Property FilePath As String = String.Empty
    Public Property RawLines As New List(Of String)()
    Public Property Weapons As New List(Of NstWeaponEntry)()
End Class

Public Module NstWeaponService
    Private ReadOnly TagRegex As New Regex("\[([a-zA-Z0-9_]+)\]([^\[]*)", RegexOptions.Compiled)

    Public Function GetWeaponsIniPath(gameFolder As String) As String
        Return Path.Combine(gameFolder, "cstrike", "addons", "amxmodx", "configs", "nst_wpn.ini")
    End Function

    Public Function LoadWeaponsIni(gameFolder As String) As NstWeaponDocument
        Dim iniPath = GetWeaponsIniPath(gameFolder)
        If Not File.Exists(iniPath) Then
            Throw New FileNotFoundException($"Could not find nst_wpn.ini at: {iniPath}")
        End If

        Dim doc As New NstWeaponDocument With {
            .FilePath = iniPath
        }

        Dim lines = File.ReadAllLines(iniPath)
        doc.RawLines.AddRange(lines)

        Dim currentCategory = "General"
        For i = 0 To lines.Length - 1
            Dim trimmed = lines(i).Trim()
            If String.IsNullOrEmpty(trimmed) Then
                Continue For
            End If

            Dim isEnabled = True
            Dim parseTarget = trimmed

            If trimmed.StartsWith(";"c) Then
                Dim commentText = trimmed.TrimStart(";"c).Trim()
                If commentText.StartsWith("["c) Then
                    ' Commented-out weapon line (e.g. ;[type]1[name]Hammer...)
                    isEnabled = False
                    parseTarget = commentText
                Else
                    If Not String.IsNullOrEmpty(commentText) Then
                        currentCategory = commentText
                    End If
                    Continue For
                End If
            End If

            If parseTarget.StartsWith("["c) Then
                Dim matches = TagRegex.Matches(parseTarget)
                If matches.Count > 0 Then
                    Dim entry As New NstWeaponEntry With {
                        .LineIndex = i,
                        .Category = currentCategory,
                        .IsEnabled = isEnabled
                    }
                    For Each m As Match In matches
                        entry.Pairs.Add(New KeyValuePair(Of String, String)(m.Groups(1).Value, m.Groups(2).Value))
                    Next
                    doc.Weapons.Add(entry)
                End If
            End If
        Next

        Return doc
    End Function

    Public Sub SaveWeaponsIni(doc As NstWeaponDocument)
        If doc Is Nothing OrElse String.IsNullOrEmpty(doc.FilePath) Then
            Throw New InvalidOperationException("No nst_wpn.ini document is loaded.")
        End If

        For Each weapon In doc.Weapons
            If weapon.LineIndex >= 0 AndAlso weapon.LineIndex < doc.RawLines.Count Then
                doc.RawLines(weapon.LineIndex) = weapon.SerializeLine()
            End If
        Next

        File.WriteAllLines(doc.FilePath, doc.RawLines)
    End Sub
End Module

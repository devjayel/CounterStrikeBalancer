Imports System.Diagnostics
Imports System.IO

Public Class MainForm
    Private Shared ReadOnly ColorTabBarBg As Color = Color.FromArgb(22, 27, 34)
    Private Shared ReadOnly ColorTabSelectedBg As Color = Color.FromArgb(28, 34, 43)
    Private Shared ReadOnly ColorBorderIdle As Color = Color.FromArgb(45, 54, 68)
    Private Shared ReadOnly ColorTextPrimary As Color = Color.FromArgb(241, 245, 249)
    Private Shared ReadOnly ColorTextMuted As Color = Color.FromArgb(148, 163, 184)
    Private Shared ReadOnly ColorTextValid As Color = Color.FromArgb(52, 211, 153)
    Private Shared ReadOnly ColorTextWarning As Color = Color.FromArgb(251, 191, 36)
    Private Shared ReadOnly ColorAccentAmber As Color = Color.FromArgb(245, 158, 11)
    Private Shared ReadOnly ColorButtonMutedBg As Color = Color.FromArgb(51, 65, 85)
    Private Shared ReadOnly ColorDarkText As Color = Color.FromArgb(18, 22, 28)

    Private Shared ReadOnly ClassicHumanModels As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "terror", "leet", "arctic", "guerilla", "militia",
        "urban", "gsg9", "sas", "gign", "spetsnaz"
    }

    Private ReadOnly _gameFolder As String
    Private _weaponDoc As NstWeaponDocument
    Private _currentWeapon As NstWeaponEntry
    Private _isPopulatingFields As Boolean = False

    Private _zombieDoc As NstZombieClassDocument
    Private _humanDoc As NstHumanPlayerDocument
    Private _isZombieMode As Boolean = True
    Private _currentZombie As NstZombieClassEntry
    Private _currentHuman As NstHumanPlayerEntry
    Private _isPopulatingCharFields As Boolean = False

    ''' <summary>
    ''' Gets whether the user closed this form to change the game folder.
    ''' </summary>
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ChangeFolderRequested As Boolean = False

    Public Sub New(gameFolder As String)
        InitializeComponent()
        _gameFolder = gameFolder
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim backupPath = GameStorageService.GetBackupFolderPath(_gameFolder)
        lblGameFolderValue.Text = _gameFolder
        lblBackupFolderValue.Text = backupPath

        SelectTab(btnTabModWeapons, pnlWeaponsPage)
        LoadWeaponsFromIni()
        LoadCharactersFromIni()
        RefreshAdvanceTabState()
        UpdateRunGameButtonState()
        gameStatusTimer.Start()
    End Sub

    Private Sub gameStatusTimer_Tick(sender As Object, e As EventArgs)
        UpdateRunGameButtonState()
    End Sub

    Private Sub UpdateRunGameButtonState()
        Dim running = GetRunningGameProcesses().Count > 0
        If running Then
            If btnRunGame.Text <> "↻  Restart CS Extreme" Then
                btnRunGame.Text = "↻  Restart CS Extreme"
                btnRunGame.BackColor = ColorAccentAmber
                btnRunGame.FlatAppearance.MouseOverBackColor = Color.FromArgb(251, 191, 36)
                btnRunGame.FlatAppearance.MouseDownBackColor = Color.FromArgb(217, 119, 6)
            End If
        Else
            If btnRunGame.Text <> "▶  Run CS Extreme" Then
                btnRunGame.Text = "▶  Run CS Extreme"
                btnRunGame.BackColor = Color.FromArgb(16, 185, 129)
                btnRunGame.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 211, 153)
                btnRunGame.FlatAppearance.MouseDownBackColor = Color.FromArgb(5, 150, 105)
            End If
        End If
    End Sub

    Private Function GetRunningGameProcesses() As List(Of Process)
        Dim result As New List(Of Process)()
        Dim validation = GameStorageService.ValidateGameFolder(_gameFolder)
        Dim candidateNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "hl",
            "Counter Strike Xtreme"
        }

        If validation.HasLauncher Then
            candidateNames.Add(Path.GetFileNameWithoutExtension(validation.LauncherName))
        End If

        For Each procName In candidateNames
            For Each proc In Process.GetProcessesByName(procName)
                If String.Equals(procName, "hl", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(procName, "Counter Strike Xtreme", StringComparison.OrdinalIgnoreCase) Then
                    result.Add(proc)
                Else
                    Try
                        Dim fileName = proc.MainModule?.FileName
                        If Not String.IsNullOrEmpty(fileName) AndAlso
                           fileName.StartsWith(_gameFolder, StringComparison.OrdinalIgnoreCase) Then
                            result.Add(proc)
                        End If
                    Catch
                        ' Ignore processes we cannot inspect
                    End Try
                End If
            Next
        Next

        Return result
    End Function

    Private Sub btnRunGame_Click(sender As Object, e As EventArgs) Handles btnRunGame.Click
        Dim validation = GameStorageService.ValidateGameFolder(_gameFolder)
        Dim exeName = If(validation.HasLauncher, validation.LauncherName, "Counter Strike Xtreme.exe")
        Dim exePath = Path.Combine(_gameFolder, exeName)

        If Not File.Exists(exePath) Then
            MessageBox.Show(
                Me,
                $"Could not find {exeName} in:{Environment.NewLine}{_gameFolder}",
                "Launch Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
            Return
        End If

        Try
            Cursor = Cursors.WaitCursor
            Dim runningProcs = GetRunningGameProcesses()
            If runningProcs.Count > 0 Then
                For Each proc In runningProcs
                    Try
                        If Not proc.HasExited Then
                            proc.Kill()
                            proc.WaitForExit(3000)
                        End If
                    Catch
                        ' Best-effort close before relaunch
                    End Try
                Next
            End If

            Dim startInfo As New ProcessStartInfo With {
                .FileName = exePath,
                .WorkingDirectory = _gameFolder,
                .UseShellExecute = True
            }
            Process.Start(startInfo)
            UpdateRunGameButtonState()
        Catch ex As Exception
            MessageBox.Show(
                Me,
                $"Failed to launch {exeName}:{Environment.NewLine}{ex.Message}",
                "Launch Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnTabModWeapons_Click(sender As Object, e As EventArgs) Handles btnTabModWeapons.Click
        SelectTab(btnTabModWeapons, pnlWeaponsPage)
    End Sub

    Private Sub btnTabModCharacters_Click(sender As Object, e As EventArgs) Handles btnTabModCharacters.Click
        SelectTab(btnTabModCharacters, pnlCharactersPage)
    End Sub

    Private Sub btnTabAdvance_Click(sender As Object, e As EventArgs) Handles btnTabAdvance.Click
        RefreshAdvanceTabState()
        SelectTab(btnTabAdvance, pnlAdvancePage)
    End Sub

    Private Sub btnTabSettings_Click(sender As Object, e As EventArgs) Handles btnTabSettings.Click
        SelectTab(btnTabSettings, pnlSettingsPage)
    End Sub

    Private Sub SelectTab(activeButton As Button, activePage As Panel)
        Dim tabPairs = {
            (btnTabModWeapons, pnlWeaponsPage),
            (btnTabModCharacters, pnlCharactersPage),
            (btnTabAdvance, pnlAdvancePage),
            (btnTabSettings, pnlSettingsPage)
        }

        For Each pair In tabPairs
            Dim isSelected = (pair.Item1 Is activeButton)
            pair.Item1.BackColor = If(isSelected, ColorTabSelectedBg, ColorTabBarBg)
            pair.Item1.ForeColor = If(isSelected, ColorTextPrimary, ColorTextMuted)
            pair.Item2.Visible = isSelected
        Next

        activePage.BringToFront()
        pnlTabIndicator.Left = activeButton.Left
        pnlTabIndicator.Width = activeButton.Width
        pnlTabIndicator.BringToFront()
    End Sub

#Region "Mod Weapons"

    Private Sub LoadWeaponsFromIni()
        Try
            _weaponDoc = NstWeaponService.LoadWeaponsIni(_gameFolder)
            _currentWeapon = Nothing
            PopulateWeaponList(txtWeaponSearch.Text)
            SetWeaponSaveStatus("Loaded from nst_wpn.ini", ColorTextMuted)
        Catch ex As Exception
            _weaponDoc = Nothing
            _currentWeapon = Nothing
            lstWeapons.Items.Clear()
            lblWeaponCount.Text = "WEAPONS (0)"
            lblSelectedWeaponName.Text = "Failed to load nst_wpn.ini"
            lblSelectedWeaponMeta.Text = ex.Message
            tlpWeaponFields.Enabled = False
        End Try
    End Sub

    Private Sub PopulateWeaponList(filterText As String)
        lstWeapons.BeginUpdate()
        lstWeapons.Items.Clear()

        If _weaponDoc IsNot Nothing Then
            Dim query = If(filterText, String.Empty).Trim()
            For Each weapon In _weaponDoc.Weapons
                Dim displayName = weapon.GetValue("name")
                If String.IsNullOrEmpty(query) OrElse
                   displayName.Contains(query, StringComparison.OrdinalIgnoreCase) OrElse
                   weapon.Category.Contains(query, StringComparison.OrdinalIgnoreCase) Then
                    lstWeapons.Items.Add(weapon)
                End If
            Next
        End If

        lstWeapons.EndUpdate()
        lblWeaponCount.Text = $"WEAPONS ({lstWeapons.Items.Count})"

        If lstWeapons.Items.Count > 0 Then
            lstWeapons.SelectedIndex = 0
        Else
            _currentWeapon = Nothing
            lblSelectedWeaponName.Text = "No weapons found"
            lblSelectedWeaponMeta.Text = "Try clearing the search filter."
            tlpWeaponFields.Enabled = False
        End If
    End Sub

    Private Sub txtWeaponSearch_TextChanged(sender As Object, e As EventArgs) Handles txtWeaponSearch.TextChanged
        PopulateWeaponList(txtWeaponSearch.Text)
    End Sub

    Private Sub lstWeapons_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstWeapons.SelectedIndexChanged
        Dim selected = TryCast(lstWeapons.SelectedItem, NstWeaponEntry)
        If selected Is Nothing Then
            Return
        End If

        CommitCurrentWeaponEdits()
        _currentWeapon = selected
        PopulateWeaponFields(selected)
    End Sub

    Private Sub PopulateWeaponFields(weapon As NstWeaponEntry)
        _isPopulatingFields = True
        Try
            tlpWeaponFields.Enabled = True
            lblSelectedWeaponName.Text = weapon.GetValue("name", "(Unnamed)")
            lblSelectedWeaponMeta.Text = $"Category: {weapon.Category}   •   Model: {weapon.GetValue("model", "n/a")}   •   Type: {weapon.GetValue("type", "n/a")}"

            txtWpnName.Text = weapon.GetValue("name")

            SetNumericField(numWpnDamage, weapon, "damage")
            SetNumericField(numWpnRecoil, weapon, "recoil")
            SetNumericField(numWpnSpeed, weapon, "speed")
            SetNumericField(numWpnClip, weapon, "clip")
            SetNumericField(numWpnAmmo, weapon, "ammo")
            SetNumericField(numWpnCost, weapon, "cost")
            SetNumericField(numWpnGravity, weapon, "gravity")
            SetNumericField(numWpnKnockback, weapon, "knockback")
            SetNumericField(numWpnReload, weapon, "reload")
            SetNumericField(numWpnDeploy, weapon, "deploy")

            Dim teamVal = weapon.GetInt("team", 0)
            cmbWpnTeam.Enabled = weapon.HasKey("team")
            cmbWpnTeam.SelectedIndex = If(teamVal >= 0 AndAlso teamVal <= 2, teamVal, 0)

            chkWpnBuy.Enabled = weapon.HasKey("buy")
            chkWpnBuy.Checked = (weapon.GetInt("buy", 0) = 1)
        Finally
            _isPopulatingFields = False
        End Try
    End Sub

    Private Shared Sub SetNumericField(control As NumericUpDown, weapon As NstWeaponEntry, key As String)
        Dim hasKey = weapon.HasKey(key)
        control.Enabled = hasKey
        If Not hasKey Then
            control.Value = 0D
            Return
        End If

        ClampNumericValue(control, weapon.GetDecimal(key, 0D))
    End Sub

    Private Shared Sub ClampNumericValue(control As NumericUpDown, val As Decimal)
        If val < control.Minimum Then val = control.Minimum
        If val > control.Maximum Then val = control.Maximum
        control.Value = val
    End Sub

    Private Sub CommitCurrentWeaponEdits()
        If _currentWeapon Is Nothing OrElse _isPopulatingFields Then
            Return
        End If

        _currentWeapon.SetValue("name", txtWpnName.Text.Trim())

        If numWpnDamage.Enabled Then _currentWeapon.SetDecimal("damage", numWpnDamage.Value)
        If numWpnRecoil.Enabled Then _currentWeapon.SetDecimal("recoil", numWpnRecoil.Value)
        If numWpnSpeed.Enabled Then _currentWeapon.SetDecimal("speed", numWpnSpeed.Value)
        If numWpnClip.Enabled Then _currentWeapon.SetInt("clip", CInt(numWpnClip.Value))
        If numWpnAmmo.Enabled Then _currentWeapon.SetInt("ammo", CInt(numWpnAmmo.Value))
        If numWpnCost.Enabled Then _currentWeapon.SetInt("cost", CInt(numWpnCost.Value))
        If numWpnGravity.Enabled Then _currentWeapon.SetInt("gravity", CInt(numWpnGravity.Value))
        If numWpnKnockback.Enabled Then _currentWeapon.SetDecimal("knockback", numWpnKnockback.Value)
        If numWpnReload.Enabled Then _currentWeapon.SetDecimal("reload", numWpnReload.Value)
        If numWpnDeploy.Enabled Then _currentWeapon.SetDecimal("deploy", numWpnDeploy.Value)

        If cmbWpnTeam.Enabled AndAlso cmbWpnTeam.SelectedIndex >= 0 Then
            _currentWeapon.SetInt("team", cmbWpnTeam.SelectedIndex)
        End If

        If chkWpnBuy.Enabled Then
            _currentWeapon.SetInt("buy", If(chkWpnBuy.Checked, 1, 0))
        End If
    End Sub

    Private Sub OnWeaponFieldEdited(sender As Object, e As EventArgs) Handles _
        txtWpnName.TextChanged,
        numWpnDamage.ValueChanged,
        numWpnRecoil.ValueChanged,
        numWpnSpeed.ValueChanged,
        numWpnClip.ValueChanged,
        numWpnAmmo.ValueChanged,
        numWpnCost.ValueChanged,
        numWpnGravity.ValueChanged,
        numWpnKnockback.ValueChanged,
        numWpnReload.ValueChanged,
        numWpnDeploy.ValueChanged,
        cmbWpnTeam.SelectedIndexChanged,
        chkWpnBuy.CheckedChanged

        If _isPopulatingFields OrElse _currentWeapon Is Nothing Then
            Return
        End If

        CommitCurrentWeaponEdits()
        If sender Is txtWpnName Then
            lblSelectedWeaponName.Text = _currentWeapon.GetValue("name", "(Unnamed)")
            Dim idx = lstWeapons.SelectedIndex
            If idx >= 0 Then
                lstWeapons.Items(idx) = _currentWeapon
            End If
        End If

        SetWeaponSaveStatus("Unsaved changes", ColorTextWarning)
    End Sub

    Private Sub btnSaveWeapons_Click(sender As Object, e As EventArgs) Handles btnSaveWeapons.Click
        If _weaponDoc Is Nothing Then
            Return
        End If

        CommitCurrentWeaponEdits()
        Try
            Cursor = Cursors.WaitCursor
            NstWeaponService.SaveWeaponsIni(_weaponDoc)
            SetWeaponSaveStatus($"Saved at {DateTime.Now:HH:mm:ss}", ColorTextValid)
        Catch ex As Exception
            MessageBox.Show(
                Me,
                $"Failed to save nst_wpn.ini:{Environment.NewLine}{ex.Message}",
                "Save Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnReloadWeapons_Click(sender As Object, e As EventArgs) Handles btnReloadWeapons.Click
        LoadWeaponsFromIni()
    End Sub

    Private Sub SetWeaponSaveStatus(text As String, color As Color)
        lblWeaponsSaveStatus.Text = text
        lblWeaponsSaveStatus.ForeColor = color
    End Sub

#End Region

#Region "Mod Characters"

    Private Sub LoadCharactersFromIni()
        Try
            _zombieDoc = NstCharacterService.LoadZombieClassesIni(_gameFolder)
            _humanDoc = NstCharacterService.LoadHumanPlayersIni(_gameFolder)
            _currentZombie = Nothing
            _currentHuman = Nothing
            ApplyCharacterModeUi()
            PopulateCharacterList(txtCharSearch.Text)
            SetCharSaveStatus("Loaded character configs", ColorTextMuted)
        Catch ex As Exception
            _zombieDoc = Nothing
            _humanDoc = Nothing
            _currentZombie = Nothing
            _currentHuman = Nothing
            lstCharacters.Items.Clear()
            lblCharCount.Text = "CHARACTERS (0)"
            lblSelectedCharName.Text = "Failed to load character configs"
            lblSelectedCharMeta.Text = ex.Message
            tlpCharFields.Enabled = False
        End Try
    End Sub

    Private Sub btnModeZombies_Click(sender As Object, e As EventArgs) Handles btnModeZombies.Click
        If _isZombieMode Then Return
        CommitCurrentCharacterEdits()
        _isZombieMode = True
        ApplyCharacterModeUi()
        PopulateCharacterList(txtCharSearch.Text)
    End Sub

    Private Sub btnModeHumans_Click(sender As Object, e As EventArgs) Handles btnModeHumans.Click
        If Not _isZombieMode Then Return
        CommitCurrentCharacterEdits()
        _isZombieMode = False
        ApplyCharacterModeUi()
        PopulateCharacterList(txtCharSearch.Text)
    End Sub

    Private Sub ApplyCharacterModeUi()
        btnModeZombies.BackColor = If(_isZombieMode, ColorAccentAmber, ColorButtonMutedBg)
        btnModeZombies.ForeColor = If(_isZombieMode, ColorDarkText, ColorTextPrimary)
        btnModeHumans.BackColor = If(Not _isZombieMode, ColorAccentAmber, ColorButtonMutedBg)
        btnModeHumans.ForeColor = If(Not _isZombieMode, ColorDarkText, ColorTextPrimary)

        btnSaveCharacters.Text = If(_isZombieMode, "Save nst_zombie_class.ini", "Save nst_player.ini")

        ' Show only relevant rows in the TableLayoutPanel
        SetRowVisible(2, _isZombieMode)  ' Health
        SetRowVisible(3, _isZombieMode)  ' Speed
        SetRowVisible(4, _isZombieMode)  ' Gravity
        SetRowVisible(5, _isZombieMode)  ' Knockback
        SetRowVisible(6, _isZombieMode)  ' Boss
        SetRowVisible(7, Not _isZombieMode) ' Team
        SetRowVisible(8, True)              ' Sex (both)
        SetRowVisible(9, Not _isZombieMode) ' Hand
    End Sub

    Private Sub SetRowVisible(rowIndex As Integer, visible As Boolean)
        tlpCharFields.RowStyles(rowIndex).Height = If(visible, 36.0F, 0.0F)
        For col = 0 To 1
            Dim ctrl = tlpCharFields.GetControlFromPosition(col, rowIndex)
            If ctrl IsNot Nothing Then
                ctrl.Visible = visible
            End If
        Next
    End Sub

    Private Sub PopulateCharacterList(filterText As String)
        lstCharacters.BeginUpdate()
        lstCharacters.Items.Clear()
        Dim query = If(filterText, String.Empty).Trim()

        If _isZombieMode AndAlso _zombieDoc IsNot Nothing Then
            For Each zmb In _zombieDoc.ZombieClasses
                Dim displayName = zmb.GetValue("NAME", zmb.SectionName)
                If String.IsNullOrEmpty(query) OrElse
                   displayName.Contains(query, StringComparison.OrdinalIgnoreCase) OrElse
                   zmb.SectionName.Contains(query, StringComparison.OrdinalIgnoreCase) Then
                    lstCharacters.Items.Add(zmb)
                End If
            Next
            lblCharCount.Text = $"ZOMBIE CLASSES ({lstCharacters.Items.Count})"
        ElseIf Not _isZombieMode AndAlso _humanDoc IsNot Nothing Then
            For Each plr In _humanDoc.Players
                Dim displayName = plr.GetValue("name")
                If String.IsNullOrEmpty(query) OrElse
                   displayName.Contains(query, StringComparison.OrdinalIgnoreCase) Then
                    lstCharacters.Items.Add(plr)
                End If
            Next
            lblCharCount.Text = $"HUMAN PLAYERS ({lstCharacters.Items.Count})"
        End If

        lstCharacters.EndUpdate()

        If lstCharacters.Items.Count > 0 Then
            lstCharacters.SelectedIndex = 0
        Else
            _currentZombie = Nothing
            _currentHuman = Nothing
            lblSelectedCharName.Text = "No characters found"
            lblSelectedCharMeta.Text = "Try clearing the search filter."
            tlpCharFields.Enabled = False
        End If
    End Sub

    Private Sub txtCharSearch_TextChanged(sender As Object, e As EventArgs) Handles txtCharSearch.TextChanged
        PopulateCharacterList(txtCharSearch.Text)
    End Sub

    Private Sub lstCharacters_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstCharacters.SelectedIndexChanged
        CommitCurrentCharacterEdits()

        If _isZombieMode Then
            Dim selected = TryCast(lstCharacters.SelectedItem, NstZombieClassEntry)
            If selected Is Nothing Then Return
            _currentZombie = selected
            _currentHuman = Nothing
            PopulateZombieFields(selected)
        Else
            Dim selected = TryCast(lstCharacters.SelectedItem, NstHumanPlayerEntry)
            If selected Is Nothing Then Return
            _currentHuman = selected
            _currentZombie = Nothing
            PopulateHumanFields(selected)
        End If
    End Sub

    Private Sub PopulateZombieFields(zmb As NstZombieClassEntry)
        _isPopulatingCharFields = True
        Try
            tlpCharFields.Enabled = True
            lblSelectedCharName.Text = zmb.GetValue("NAME", zmb.SectionName)
            lblSelectedCharMeta.Text = $"Section: [{zmb.SectionName}]   •   Model: {zmb.GetValue("MODEL", "n/a")}"

            chkCharEnabled.Checked = zmb.IsEnabled
            txtCharName.Text = zmb.GetValue("NAME", zmb.SectionName)
            ClampNumericValue(numZmbHealth, zmb.GetDecimal("HEALTH", 1000D))
            ClampNumericValue(numZmbSpeed, zmb.GetDecimal("SPEED", 280D))
            ClampNumericValue(numZmbGravity, zmb.GetDecimal("GRAVITY", 1.0D))
            ClampNumericValue(numZmbKnockback, zmb.GetDecimal("KNOCK_BACK", 2.0D))
            chkZmbBoss.Checked = (zmb.GetInt("BOSS", 0) = 1)

            Dim sexVal = zmb.GetInt("SEX", 1)
            cmbCharSex.SelectedIndex = If(sexVal = 2, 1, 0)
        Finally
            _isPopulatingCharFields = False
        End Try
    End Sub

    Private Sub PopulateHumanFields(plr As NstHumanPlayerEntry)
        _isPopulatingCharFields = True
        Try
            tlpCharFields.Enabled = True
            lblSelectedCharName.Text = plr.GetValue("name", "(Unnamed)")
            lblSelectedCharMeta.Text = $"Model: {plr.GetValue("model", "n/a")}"

            chkCharEnabled.Checked = plr.IsEnabled
            txtCharName.Text = plr.GetValue("name")

            Dim teamVal = plr.GetInt("team", 1)
            cmbCharTeam.SelectedIndex = If(teamVal = 2, 1, 0)

            Dim sexVal = plr.GetInt("sex", 1)
            cmbCharSex.SelectedIndex = If(sexVal = 2, 1, 0)

            Dim handVal = plr.GetInt("hand", 0)
            cmbCharHand.SelectedIndex = If(handVal = 1, 1, 0)
        Finally
            _isPopulatingCharFields = False
        End Try
    End Sub

    Private Sub CommitCurrentCharacterEdits()
        If _isPopulatingCharFields Then Return

        If _isZombieMode AndAlso _currentZombie IsNot Nothing Then
            _currentZombie.IsEnabled = chkCharEnabled.Checked
            _currentZombie.SetValue("NAME", txtCharName.Text.Trim())
            _currentZombie.SetInt("HEALTH", CInt(numZmbHealth.Value))
            _currentZombie.SetInt("SPEED", CInt(numZmbSpeed.Value))
            _currentZombie.SetDecimal("GRAVITY", numZmbGravity.Value)
            _currentZombie.SetDecimal("KNOCK_BACK", numZmbKnockback.Value)
            _currentZombie.SetInt("BOSS", If(chkZmbBoss.Checked, 1, 0))
            _currentZombie.SetInt("SEX", If(cmbCharSex.SelectedIndex = 1, 2, 1))
        ElseIf Not _isZombieMode AndAlso _currentHuman IsNot Nothing Then
            _currentHuman.IsEnabled = chkCharEnabled.Checked
            _currentHuman.SetValue("name", txtCharName.Text.Trim())
            _currentHuman.SetInt("team", If(cmbCharTeam.SelectedIndex = 1, 2, 1))
            _currentHuman.SetInt("sex", If(cmbCharSex.SelectedIndex = 1, 2, 1))
            _currentHuman.SetInt("hand", If(cmbCharHand.SelectedIndex = 1, 1, 0))
        End If
    End Sub

    Private Sub OnCharacterFieldEdited(sender As Object, e As EventArgs) Handles _
        chkCharEnabled.CheckedChanged,
        txtCharName.TextChanged,
        numZmbHealth.ValueChanged,
        numZmbSpeed.ValueChanged,
        numZmbGravity.ValueChanged,
        numZmbKnockback.ValueChanged,
        chkZmbBoss.CheckedChanged,
        cmbCharTeam.SelectedIndexChanged,
        cmbCharSex.SelectedIndexChanged,
        cmbCharHand.SelectedIndexChanged

        If _isPopulatingCharFields Then Return
        If (_isZombieMode AndAlso _currentZombie Is Nothing) OrElse (Not _isZombieMode AndAlso _currentHuman Is Nothing) Then
            Return
        End If

        CommitCurrentCharacterEdits()

        If sender Is txtCharName OrElse sender Is chkCharEnabled OrElse sender Is chkZmbBoss OrElse sender Is cmbCharTeam Then
            If _isZombieMode Then
                lblSelectedCharName.Text = _currentZombie.GetValue("NAME", _currentZombie.SectionName)
            Else
                lblSelectedCharName.Text = _currentHuman.GetValue("name", "(Unnamed)")
            End If

            Dim idx = lstCharacters.SelectedIndex
            If idx >= 0 Then
                lstCharacters.Items(idx) = If(_isZombieMode, CObj(_currentZombie), CObj(_currentHuman))
            End If
        End If

        SetCharSaveStatus("Unsaved changes", ColorTextWarning)
    End Sub

    Private Sub btnSaveCharacters_Click(sender As Object, e As EventArgs) Handles btnSaveCharacters.Click
        CommitCurrentCharacterEdits()
        Try
            Cursor = Cursors.WaitCursor
            If _isZombieMode AndAlso _zombieDoc IsNot Nothing Then
                NstCharacterService.SaveZombieClassesIni(_zombieDoc)
                SetCharSaveStatus($"Saved nst_zombie_class.ini at {DateTime.Now:HH:mm:ss}", ColorTextValid)
            ElseIf Not _isZombieMode AndAlso _humanDoc IsNot Nothing Then
                NstCharacterService.SaveHumanPlayersIni(_humanDoc)
                SetCharSaveStatus($"Saved nst_player.ini at {DateTime.Now:HH:mm:ss}", ColorTextValid)
            End If
        Catch ex As Exception
            MessageBox.Show(
                Me,
                $"Failed to save character config:{Environment.NewLine}{ex.Message}",
                "Save Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnReloadCharacters_Click(sender As Object, e As EventArgs) Handles btnReloadCharacters.Click
        LoadCharactersFromIni()
    End Sub

    Private Sub SetCharSaveStatus(text As String, color As Color)
        lblCharSaveStatus.Text = text
        lblCharSaveStatus.ForeColor = color
    End Sub

#End Region

#Region "Advance / Classic Mode"

    Private Sub RefreshAdvanceTabState()
        If _weaponDoc IsNot Nothing AndAlso _weaponDoc.Weapons.Count > 0 Then
            Dim disabledWeapons = _weaponDoc.Weapons.Where(Function(w) Not w.IsEnabled).Count()
            chkDisableAllModWeapons.Checked = (disabledWeapons = _weaponDoc.Weapons.Count)
            lblModWeaponsSummary.Text = $"Comments out all modded weapons in nst_wpn.ini with "";"" ({disabledWeapons}/{_weaponDoc.Weapons.Count} currently disabled)."
        Else
            chkDisableAllModWeapons.Checked = False
            lblModWeaponsSummary.Text = "Comments out all modded weapons in nst_wpn.ini with "";""."
        End If

        If _humanDoc IsNot Nothing AndAlso _humanDoc.Players.Count > 0 Then
            Dim customHumans = _humanDoc.Players.Where(Function(p) Not ClassicHumanModels.Contains(p.GetValue("model"))).ToList()
            Dim disabledCustom = customHumans.Where(Function(p) Not p.IsEnabled).Count()
            chkDisableNonClassicHumans.Checked = (customHumans.Count > 0 AndAlso disabledCustom = customHumans.Count)
            lblNonClassicHumansSummary.Text = $"Keeps classic CS models only ({disabledCustom}/{customHumans.Count} custom human characters currently disabled)."
        Else
            chkDisableNonClassicHumans.Checked = False
            lblNonClassicHumansSummary.Text = "Keeps classic CS models (terror, leet, arctic, guerilla, militia, urban, gsg9, sas, gign, spetsnaz)."
        End If
    End Sub

    Private Sub btnApplyAdvance_Click(sender As Object, e As EventArgs) Handles btnApplyAdvance.Click
        Try
            Cursor = Cursors.WaitCursor

            If _weaponDoc IsNot Nothing Then
                Dim disableWeapons = chkDisableAllModWeapons.Checked
                For Each weapon In _weaponDoc.Weapons
                    weapon.IsEnabled = Not disableWeapons
                Next
                NstWeaponService.SaveWeaponsIni(_weaponDoc)
                PopulateWeaponList(txtWeaponSearch.Text)
            End If

            If _humanDoc IsNot Nothing Then
                Dim disableCustomHumans = chkDisableNonClassicHumans.Checked
                For Each player In _humanDoc.Players
                    Dim modelName = player.GetValue("model")
                    If ClassicHumanModels.Contains(modelName) Then
                        player.IsEnabled = True
                    Else
                        player.IsEnabled = Not disableCustomHumans
                    End If
                Next
                NstCharacterService.SaveHumanPlayersIni(_humanDoc)
                PopulateCharacterList(txtCharSearch.Text)
            End If

            RefreshAdvanceTabState()
            lblAdvanceStatus.ForeColor = ColorTextValid
            lblAdvanceStatus.Text = $"Applied and saved changes at {DateTime.Now:HH:mm:ss}."
        Catch ex As Exception
            lblAdvanceStatus.ForeColor = ColorTextWarning
            lblAdvanceStatus.Text = $"Error: {ex.Message}"
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

#End Region

#Region "Borders & Settings"

    Private Sub pnlNavBar_Paint(sender As Object, e As PaintEventArgs) Handles pnlNavBar.Paint
        Using pen As New Pen(ColorBorderIdle, 1)
            e.Graphics.DrawLine(pen, 0, pnlNavBar.Height - 1, pnlNavBar.Width, pnlNavBar.Height - 1)
        End Using
    End Sub

    Private Sub pnlWeaponListSide_Paint(sender As Object, e As PaintEventArgs) Handles pnlWeaponListSide.Paint
        DrawBorder(pnlWeaponListSide, e.Graphics)
    End Sub

    Private Sub pnlWeaponEditorSide_Paint(sender As Object, e As PaintEventArgs) Handles pnlWeaponEditorSide.Paint
        DrawBorder(pnlWeaponEditorSide, e.Graphics)
    End Sub

    Private Sub pnlCharListSide_Paint(sender As Object, e As PaintEventArgs) Handles pnlCharListSide.Paint
        DrawBorder(pnlCharListSide, e.Graphics)
    End Sub

    Private Sub pnlCharEditorSide_Paint(sender As Object, e As PaintEventArgs) Handles pnlCharEditorSide.Paint
        DrawBorder(pnlCharEditorSide, e.Graphics)
    End Sub

    Private Sub pnlAdvanceCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlAdvanceCard.Paint
        DrawBorder(pnlAdvanceCard, e.Graphics)
    End Sub

    Private Sub pnlSettingsCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlSettingsCard.Paint
        DrawBorder(pnlSettingsCard, e.Graphics)
    End Sub

    Private Shared Sub DrawBorder(target As Control, graphics As Graphics)
        Using pen As New Pen(ColorBorderIdle, 1)
            graphics.DrawRectangle(pen, 0, 0, target.Width - 1, target.Height - 1)
        End Using
    End Sub

    Private Sub btnChangeFolder_Click(sender As Object, e As EventArgs) Handles btnChangeFolder.Click
        ChangeFolderRequested = True
        Me.Close()
    End Sub

    Private Sub btnResetBackup_Click(sender As Object, e As EventArgs) Handles btnResetBackup.Click
        Dim confirm = MessageBox.Show(
            Me,
            $"This will overwrite your current NST files (nst_wpn, configs, etc.) with the original backup in:{Environment.NewLine}{GameStorageService.GetBackupFolderPath(_gameFolder)}{Environment.NewLine}{Environment.NewLine}Continue?",
            "Reset Everything from Backup",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )

        If confirm <> DialogResult.Yes Then
            Return
        End If

        Try
            Cursor = Cursors.WaitCursor
            Dim restoredCount = GameStorageService.RestoreNstFromBackup(_gameFolder)
            LoadWeaponsFromIni()
            LoadCharactersFromIni()
            RefreshAdvanceTabState()
            MessageBox.Show(
                Me,
                $"Successfully restored {restoredCount} file(s) from the NST backup.",
                "Restore Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )
        Catch ex As Exception
            MessageBox.Show(
                Me,
                $"Failed to restore from backup:{Environment.NewLine}{ex.Message}",
                "Restore Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

#End Region

End Class

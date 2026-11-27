<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlHeader = New Panel()
        btnRunGame = New Button()
        lblTitle = New Label()
        pnlAccentBar = New Panel()
        pnlNavBar = New Panel()
        pnlTabIndicator = New Panel()
        btnTabSettings = New Button()
        btnTabAdvance = New Button()
        btnTabModCharacters = New Button()
        btnTabModWeapons = New Button()
        pnlContentHost = New Panel()
        pnlSettingsPage = New Panel()
        pnlSettingsCard = New Panel()
        lblSettingsNote = New Label()
        btnResetBackup = New Button()
        btnChangeFolder = New Button()
        lblBackupFolderValue = New Label()
        lblBackupFolderLabel = New Label()
        lblGameFolderValue = New Label()
        lblGameFolderLabel = New Label()
        lblSettingsHeader = New Label()
        pnlAdvancePage = New Panel()
        pnlAdvanceCard = New Panel()
        lblAdvanceStatus = New Label()
        btnApplyAdvance = New Button()
        lblNonClassicHumansSummary = New Label()
        chkDisableNonClassicHumans = New CheckBox()
        lblModWeaponsSummary = New Label()
        chkDisableAllModWeapons = New CheckBox()
        lblAdvanceSubtitle = New Label()
        lblAdvanceHeader = New Label()
        pnlCharactersPage = New Panel()
        pnlCharEditorSide = New Panel()
        tlpCharFields = New TableLayoutPanel()
        lblCharEnabled = New Label()
        chkCharEnabled = New CheckBox()
        lblCharName = New Label()
        txtCharName = New TextBox()
        lblZmbHealth = New Label()
        numZmbHealth = New NumericUpDown()
        lblZmbSpeed = New Label()
        numZmbSpeed = New NumericUpDown()
        lblZmbGravity = New Label()
        numZmbGravity = New NumericUpDown()
        lblZmbKnockback = New Label()
        numZmbKnockback = New NumericUpDown()
        lblZmbBoss = New Label()
        chkZmbBoss = New CheckBox()
        lblCharTeam = New Label()
        cmbCharTeam = New ComboBox()
        lblCharSex = New Label()
        cmbCharSex = New ComboBox()
        lblCharHand = New Label()
        cmbCharHand = New ComboBox()
        pnlCharActions = New Panel()
        lblCharSaveStatus = New Label()
        btnReloadCharacters = New Button()
        btnSaveCharacters = New Button()
        pnlCharEditorHeader = New Panel()
        lblSelectedCharMeta = New Label()
        lblSelectedCharName = New Label()
        pnlCharListSide = New Panel()
        lstCharacters = New ListBox()
        pnlCharSearchHost = New Panel()
        txtCharSearch = New TextBox()
        lblCharCount = New Label()
        pnlCharModeSwitch = New Panel()
        btnModeHumans = New Button()
        btnModeZombies = New Button()
        pnlWeaponsPage = New Panel()
        pnlWeaponEditorSide = New Panel()
        tlpWeaponFields = New TableLayoutPanel()
        lblFieldName = New Label()
        txtWpnName = New TextBox()
        lblFieldDamage = New Label()
        numWpnDamage = New NumericUpDown()
        lblFieldRecoil = New Label()
        numWpnRecoil = New NumericUpDown()
        lblFieldSpeed = New Label()
        numWpnSpeed = New NumericUpDown()
        lblFieldClip = New Label()
        numWpnClip = New NumericUpDown()
        lblFieldAmmo = New Label()
        numWpnAmmo = New NumericUpDown()
        lblFieldCost = New Label()
        numWpnCost = New NumericUpDown()
        lblFieldGravity = New Label()
        numWpnGravity = New NumericUpDown()
        lblFieldKnockback = New Label()
        numWpnKnockback = New NumericUpDown()
        lblFieldReload = New Label()
        numWpnReload = New NumericUpDown()
        lblFieldDeploy = New Label()
        numWpnDeploy = New NumericUpDown()
        lblFieldTeam = New Label()
        cmbWpnTeam = New ComboBox()
        lblFieldBuy = New Label()
        chkWpnBuy = New CheckBox()
        pnlWeaponActions = New Panel()
        lblWeaponsSaveStatus = New Label()
        btnReloadWeapons = New Button()
        btnSaveWeapons = New Button()
        pnlWeaponEditorHeader = New Panel()
        lblSelectedWeaponMeta = New Label()
        lblSelectedWeaponName = New Label()
        pnlWeaponListSide = New Panel()
        lstWeapons = New ListBox()
        pnlWeaponSearchHost = New Panel()
        txtWeaponSearch = New TextBox()
        lblWeaponCount = New Label()
        gameStatusTimer = New Timer(components)
        pnlHeader.SuspendLayout()
        pnlNavBar.SuspendLayout()
        pnlContentHost.SuspendLayout()
        pnlSettingsPage.SuspendLayout()
        pnlSettingsCard.SuspendLayout()
        pnlAdvancePage.SuspendLayout()
        pnlAdvanceCard.SuspendLayout()
        pnlCharactersPage.SuspendLayout()
        pnlCharEditorSide.SuspendLayout()
        tlpCharFields.SuspendLayout()
        CType(numZmbHealth, ComponentModel.ISupportInitialize).BeginInit()
        CType(numZmbSpeed, ComponentModel.ISupportInitialize).BeginInit()
        CType(numZmbGravity, ComponentModel.ISupportInitialize).BeginInit()
        CType(numZmbKnockback, ComponentModel.ISupportInitialize).BeginInit()
        pnlCharActions.SuspendLayout()
        pnlCharEditorHeader.SuspendLayout()
        pnlCharListSide.SuspendLayout()
        pnlCharSearchHost.SuspendLayout()
        pnlCharModeSwitch.SuspendLayout()
        pnlWeaponsPage.SuspendLayout()
        pnlWeaponEditorSide.SuspendLayout()
        tlpWeaponFields.SuspendLayout()
        CType(numWpnDamage, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnRecoil, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnSpeed, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnClip, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnAmmo, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnCost, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnGravity, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnKnockback, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnReload, ComponentModel.ISupportInitialize).BeginInit()
        CType(numWpnDeploy, ComponentModel.ISupportInitialize).BeginInit()
        pnlWeaponActions.SuspendLayout()
        pnlWeaponEditorHeader.SuspendLayout()
        pnlWeaponListSide.SuspendLayout()
        pnlWeaponSearchHost.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        pnlHeader.Controls.Add(btnRunGame)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(pnlAccentBar)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(24, 16, 24, 12)
        pnlHeader.Size = New Size(940, 78)
        pnlHeader.TabIndex = 0
        ' 
        ' btnRunGame
        ' 
        btnRunGame.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnRunGame.BackColor = Color.FromArgb(CByte(16), CByte(185), CByte(129))
        btnRunGame.Cursor = Cursors.Hand
        btnRunGame.FlatAppearance.BorderSize = 0
        btnRunGame.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(5), CByte(150), CByte(105))
        btnRunGame.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(52), CByte(211), CByte(153))
        btnRunGame.FlatStyle = FlatStyle.Flat
        btnRunGame.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRunGame.ForeColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        btnRunGame.Location = New Point(746, 19)
        btnRunGame.Name = "btnRunGame"
        btnRunGame.Size = New Size(170, 40)
        btnRunGame.TabIndex = 2
        btnRunGame.Text = "▶  Run CS Extreme"
        btnRunGame.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lblTitle.Location = New Point(40, 24)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(288, 28)
        lblTitle.TabIndex = 1
        lblTitle.Text = "COUNTER-STRIKE BALANCER"
        ' 
        ' pnlAccentBar
        ' 
        pnlAccentBar.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        pnlAccentBar.Dock = DockStyle.Left
        pnlAccentBar.Location = New Point(24, 16)
        pnlAccentBar.Name = "pnlAccentBar"
        pnlAccentBar.Size = New Size(4, 50)
        pnlAccentBar.TabIndex = 0
        ' 
        ' pnlNavBar
        ' 
        pnlNavBar.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        pnlNavBar.Controls.Add(pnlTabIndicator)
        pnlNavBar.Controls.Add(btnTabSettings)
        pnlNavBar.Controls.Add(btnTabAdvance)
        pnlNavBar.Controls.Add(btnTabModCharacters)
        pnlNavBar.Controls.Add(btnTabModWeapons)
        pnlNavBar.Dock = DockStyle.Top
        pnlNavBar.Location = New Point(0, 78)
        pnlNavBar.Name = "pnlNavBar"
        pnlNavBar.Size = New Size(940, 44)
        pnlNavBar.TabIndex = 1
        ' 
        ' pnlTabIndicator
        ' 
        pnlTabIndicator.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        pnlTabIndicator.Location = New Point(24, 41)
        pnlTabIndicator.Name = "pnlTabIndicator"
        pnlTabIndicator.Size = New Size(150, 3)
        pnlTabIndicator.TabIndex = 3
        ' 
        ' btnTabSettings
        ' 
        btnTabSettings.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        btnTabSettings.Cursor = Cursors.Hand
        btnTabSettings.FlatAppearance.BorderSize = 0
        btnTabSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(35), CByte(42), CByte(53))
        btnTabSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        btnTabSettings.FlatStyle = FlatStyle.Flat
        btnTabSettings.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTabSettings.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnTabSettings.Location = New Point(481, 0)
        btnTabSettings.Name = "btnTabSettings"
        btnTabSettings.Size = New Size(130, 41)
        btnTabSettings.TabIndex = 3
        btnTabSettings.Text = "Settings"
        btnTabSettings.UseVisualStyleBackColor = False
        ' 
        ' btnTabAdvance
        ' 
        btnTabAdvance.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        btnTabAdvance.Cursor = Cursors.Hand
        btnTabAdvance.FlatAppearance.BorderSize = 0
        btnTabAdvance.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(35), CByte(42), CByte(53))
        btnTabAdvance.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        btnTabAdvance.FlatStyle = FlatStyle.Flat
        btnTabAdvance.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTabAdvance.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnTabAdvance.Location = New Point(342, 0)
        btnTabAdvance.Name = "btnTabAdvance"
        btnTabAdvance.Size = New Size(135, 41)
        btnTabAdvance.TabIndex = 2
        btnTabAdvance.Text = "Advance"
        btnTabAdvance.UseVisualStyleBackColor = False
        ' 
        ' btnTabModCharacters
        ' 
        btnTabModCharacters.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        btnTabModCharacters.Cursor = Cursors.Hand
        btnTabModCharacters.FlatAppearance.BorderSize = 0
        btnTabModCharacters.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(35), CByte(42), CByte(53))
        btnTabModCharacters.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        btnTabModCharacters.FlatStyle = FlatStyle.Flat
        btnTabModCharacters.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTabModCharacters.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnTabModCharacters.Location = New Point(178, 0)
        btnTabModCharacters.Name = "btnTabModCharacters"
        btnTabModCharacters.Size = New Size(160, 41)
        btnTabModCharacters.TabIndex = 1
        btnTabModCharacters.Text = "Mod Characters"
        btnTabModCharacters.UseVisualStyleBackColor = False
        ' 
        ' btnTabModWeapons
        ' 
        btnTabModWeapons.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        btnTabModWeapons.Cursor = Cursors.Hand
        btnTabModWeapons.FlatAppearance.BorderSize = 0
        btnTabModWeapons.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(35), CByte(42), CByte(53))
        btnTabModWeapons.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        btnTabModWeapons.FlatStyle = FlatStyle.Flat
        btnTabModWeapons.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTabModWeapons.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnTabModWeapons.Location = New Point(24, 0)
        btnTabModWeapons.Name = "btnTabModWeapons"
        btnTabModWeapons.Size = New Size(150, 41)
        btnTabModWeapons.TabIndex = 0
        btnTabModWeapons.Text = "Mod Weapons"
        btnTabModWeapons.UseVisualStyleBackColor = False
        ' 
        ' pnlContentHost
        ' 
        pnlContentHost.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlContentHost.Controls.Add(pnlSettingsPage)
        pnlContentHost.Controls.Add(pnlAdvancePage)
        pnlContentHost.Controls.Add(pnlCharactersPage)
        pnlContentHost.Controls.Add(pnlWeaponsPage)
        pnlContentHost.Dock = DockStyle.Fill
        pnlContentHost.Location = New Point(0, 122)
        pnlContentHost.Name = "pnlContentHost"
        pnlContentHost.Padding = New Padding(20)
        pnlContentHost.Size = New Size(940, 528)
        pnlContentHost.TabIndex = 2
        ' 
        ' pnlSettingsPage
        ' 
        pnlSettingsPage.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlSettingsPage.Controls.Add(pnlSettingsCard)
        pnlSettingsPage.Dock = DockStyle.Fill
        pnlSettingsPage.Location = New Point(20, 20)
        pnlSettingsPage.Name = "pnlSettingsPage"
        pnlSettingsPage.Size = New Size(900, 488)
        pnlSettingsPage.TabIndex = 2
        pnlSettingsPage.Visible = False
        ' 
        ' pnlSettingsCard
        ' 
        pnlSettingsCard.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlSettingsCard.Controls.Add(lblSettingsNote)
        pnlSettingsCard.Controls.Add(btnResetBackup)
        pnlSettingsCard.Controls.Add(btnChangeFolder)
        pnlSettingsCard.Controls.Add(lblBackupFolderValue)
        pnlSettingsCard.Controls.Add(lblBackupFolderLabel)
        pnlSettingsCard.Controls.Add(lblGameFolderValue)
        pnlSettingsCard.Controls.Add(lblGameFolderLabel)
        pnlSettingsCard.Controls.Add(lblSettingsHeader)
        pnlSettingsCard.Dock = DockStyle.Fill
        pnlSettingsCard.Location = New Point(0, 0)
        pnlSettingsCard.Name = "pnlSettingsCard"
        pnlSettingsCard.Padding = New Padding(24)
        pnlSettingsCard.Size = New Size(900, 488)
        pnlSettingsCard.TabIndex = 0
        ' 
        ' lblSettingsNote
        ' 
        lblSettingsNote.AutoSize = True
        lblSettingsNote.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSettingsNote.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblSettingsNote.Location = New Point(24, 272)
        lblSettingsNote.Name = "lblSettingsNote"
        lblSettingsNote.Size = New Size(585, 15)
        lblSettingsNote.TabIndex = 7
        lblSettingsNote.Text = "Resetting restores all original nst_wpn and NST configuration files from ""counter strike balancer - nst backup""."
        ' 
        ' btnResetBackup
        ' 
        btnResetBackup.BackColor = Color.FromArgb(CByte(185), CByte(28), CByte(28))
        btnResetBackup.Cursor = Cursors.Hand
        btnResetBackup.FlatAppearance.BorderSize = 0
        btnResetBackup.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(153), CByte(27), CByte(27))
        btnResetBackup.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(220), CByte(38), CByte(38))
        btnResetBackup.FlatStyle = FlatStyle.Flat
        btnResetBackup.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnResetBackup.ForeColor = Color.FromArgb(CByte(254), CByte(242), CByte(242))
        btnResetBackup.Location = New Point(250, 214)
        btnResetBackup.Name = "btnResetBackup"
        btnResetBackup.Size = New Size(250, 42)
        btnResetBackup.TabIndex = 6
        btnResetBackup.Text = "Reset Everything from Backup"
        btnResetBackup.UseVisualStyleBackColor = False
        ' 
        ' btnChangeFolder
        ' 
        btnChangeFolder.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnChangeFolder.Cursor = Cursors.Hand
        btnChangeFolder.FlatAppearance.BorderSize = 0
        btnChangeFolder.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnChangeFolder.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(63), CByte(79), CByte(102))
        btnChangeFolder.FlatStyle = FlatStyle.Flat
        btnChangeFolder.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnChangeFolder.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnChangeFolder.Location = New Point(24, 214)
        btnChangeFolder.Name = "btnChangeFolder"
        btnChangeFolder.Size = New Size(210, 42)
        btnChangeFolder.TabIndex = 5
        btnChangeFolder.Text = "Change Game Folder"
        btnChangeFolder.UseVisualStyleBackColor = False
        ' 
        ' lblBackupFolderValue
        ' 
        lblBackupFolderValue.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblBackupFolderValue.AutoEllipsis = True
        lblBackupFolderValue.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        lblBackupFolderValue.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBackupFolderValue.ForeColor = Color.FromArgb(CByte(52), CByte(211), CByte(153))
        lblBackupFolderValue.Location = New Point(24, 153)
        lblBackupFolderValue.Name = "lblBackupFolderValue"
        lblBackupFolderValue.Padding = New Padding(10, 0, 10, 0)
        lblBackupFolderValue.Size = New Size(852, 36)
        lblBackupFolderValue.TabIndex = 4
        lblBackupFolderValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblBackupFolderLabel
        ' 
        lblBackupFolderLabel.AutoSize = True
        lblBackupFolderLabel.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBackupFolderLabel.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblBackupFolderLabel.Location = New Point(24, 132)
        lblBackupFolderLabel.Name = "lblBackupFolderLabel"
        lblBackupFolderLabel.Size = New Size(124, 15)
        lblBackupFolderLabel.TabIndex = 3
        lblBackupFolderLabel.Text = "NST Backup Location"
        ' 
        ' lblGameFolderValue
        ' 
        lblGameFolderValue.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblGameFolderValue.AutoEllipsis = True
        lblGameFolderValue.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        lblGameFolderValue.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblGameFolderValue.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lblGameFolderValue.Location = New Point(24, 79)
        lblGameFolderValue.Name = "lblGameFolderValue"
        lblGameFolderValue.Padding = New Padding(10, 0, 10, 0)
        lblGameFolderValue.Size = New Size(852, 36)
        lblGameFolderValue.TabIndex = 2
        lblGameFolderValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblGameFolderLabel
        ' 
        lblGameFolderLabel.AutoSize = True
        lblGameFolderLabel.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblGameFolderLabel.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblGameFolderLabel.Location = New Point(24, 58)
        lblGameFolderLabel.Name = "lblGameFolderLabel"
        lblGameFolderLabel.Size = New Size(117, 15)
        lblGameFolderLabel.TabIndex = 1
        lblGameFolderLabel.Text = "Active Game Folder"
        ' 
        ' lblSettingsHeader
        ' 
        lblSettingsHeader.AutoSize = True
        lblSettingsHeader.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSettingsHeader.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblSettingsHeader.Location = New Point(24, 22)
        lblSettingsHeader.Name = "lblSettingsHeader"
        lblSettingsHeader.Size = New Size(199, 19)
        lblSettingsHeader.TabIndex = 0
        lblSettingsHeader.Text = "GAME FOLDER & NST BACKUP"
        ' 
        ' pnlAdvancePage
        ' 
        pnlAdvancePage.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlAdvancePage.Controls.Add(pnlAdvanceCard)
        pnlAdvancePage.Dock = DockStyle.Fill
        pnlAdvancePage.Location = New Point(20, 20)
        pnlAdvancePage.Name = "pnlAdvancePage"
        pnlAdvancePage.Size = New Size(900, 488)
        pnlAdvancePage.TabIndex = 2
        pnlAdvancePage.Visible = False
        ' 
        ' pnlAdvanceCard
        ' 
        pnlAdvanceCard.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlAdvanceCard.Controls.Add(lblAdvanceStatus)
        pnlAdvanceCard.Controls.Add(btnApplyAdvance)
        pnlAdvanceCard.Controls.Add(lblNonClassicHumansSummary)
        pnlAdvanceCard.Controls.Add(chkDisableNonClassicHumans)
        pnlAdvanceCard.Controls.Add(lblModWeaponsSummary)
        pnlAdvanceCard.Controls.Add(chkDisableAllModWeapons)
        pnlAdvanceCard.Controls.Add(lblAdvanceSubtitle)
        pnlAdvanceCard.Controls.Add(lblAdvanceHeader)
        pnlAdvanceCard.Dock = DockStyle.Fill
        pnlAdvanceCard.Location = New Point(0, 0)
        pnlAdvanceCard.Name = "pnlAdvanceCard"
        pnlAdvanceCard.Padding = New Padding(24)
        pnlAdvanceCard.Size = New Size(900, 488)
        pnlAdvanceCard.TabIndex = 0
        ' 
        ' lblAdvanceStatus
        ' 
        lblAdvanceStatus.AutoSize = True
        lblAdvanceStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAdvanceStatus.ForeColor = Color.FromArgb(CByte(52), CByte(211), CByte(153))
        lblAdvanceStatus.Location = New Point(24, 288)
        lblAdvanceStatus.Name = "lblAdvanceStatus"
        lblAdvanceStatus.Size = New Size(0, 15)
        lblAdvanceStatus.TabIndex = 7
        ' 
        ' btnApplyAdvance
        ' 
        btnApplyAdvance.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnApplyAdvance.Cursor = Cursors.Hand
        btnApplyAdvance.FlatAppearance.BorderSize = 0
        btnApplyAdvance.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(217), CByte(119), CByte(6))
        btnApplyAdvance.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(191), CByte(36))
        btnApplyAdvance.FlatStyle = FlatStyle.Flat
        btnApplyAdvance.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnApplyAdvance.ForeColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        btnApplyAdvance.Location = New Point(24, 232)
        btnApplyAdvance.Name = "btnApplyAdvance"
        btnApplyAdvance.Size = New Size(210, 42)
        btnApplyAdvance.TabIndex = 6
        btnApplyAdvance.Text = "Apply & Save Changes"
        btnApplyAdvance.UseVisualStyleBackColor = False
        ' 
        ' lblNonClassicHumansSummary
        ' 
        lblNonClassicHumansSummary.AutoSize = True
        lblNonClassicHumansSummary.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblNonClassicHumansSummary.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblNonClassicHumansSummary.Location = New Point(44, 187)
        lblNonClassicHumansSummary.Name = "lblNonClassicHumansSummary"
        lblNonClassicHumansSummary.Size = New Size(492, 15)
        lblNonClassicHumansSummary.TabIndex = 5
        lblNonClassicHumansSummary.Text = "Keeps classic CS models (terror, leet, arctic, guerilla, militia, urban, gsg9, sas, gign, spetsnaz)."
        ' 
        ' chkDisableNonClassicHumans
        ' 
        chkDisableNonClassicHumans.AutoSize = True
        chkDisableNonClassicHumans.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkDisableNonClassicHumans.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        chkDisableNonClassicHumans.Location = New Point(24, 160)
        chkDisableNonClassicHumans.Name = "chkDisableNonClassicHumans"
        chkDisableNonClassicHumans.Size = New Size(518, 23)
        chkDisableNonClassicHumans.TabIndex = 4
        chkDisableNonClassicHumans.Text = "Disable custom human characters (keep classic Counter-Strike characters)"
        chkDisableNonClassicHumans.UseVisualStyleBackColor = True
        ' 
        ' lblModWeaponsSummary
        ' 
        lblModWeaponsSummary.AutoSize = True
        lblModWeaponsSummary.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblModWeaponsSummary.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblModWeaponsSummary.Location = New Point(44, 119)
        lblModWeaponsSummary.Name = "lblModWeaponsSummary"
        lblModWeaponsSummary.Size = New Size(321, 15)
        lblModWeaponsSummary.TabIndex = 3
        lblModWeaponsSummary.Text = "Comments out all modded weapons in nst_wpn.ini with "";""."
        ' 
        ' chkDisableAllModWeapons
        ' 
        chkDisableAllModWeapons.AutoSize = True
        chkDisableAllModWeapons.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        chkDisableAllModWeapons.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        chkDisableAllModWeapons.Location = New Point(24, 92)
        chkDisableAllModWeapons.Name = "chkDisableAllModWeapons"
        chkDisableAllModWeapons.Size = New Size(221, 23)
        chkDisableAllModWeapons.TabIndex = 2
        chkDisableAllModWeapons.Text = "Disable all modded weapons"
        chkDisableAllModWeapons.UseVisualStyleBackColor = True
        ' 
        ' lblAdvanceSubtitle
        ' 
        lblAdvanceSubtitle.AutoSize = True
        lblAdvanceSubtitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAdvanceSubtitle.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblAdvanceSubtitle.Location = New Point(24, 46)
        lblAdvanceSubtitle.Name = "lblAdvanceSubtitle"
        lblAdvanceSubtitle.Size = New Size(453, 15)
        lblAdvanceSubtitle.TabIndex = 1
        lblAdvanceSubtitle.Text = "Quickly toggle modded weapons or custom human skins without deleting your files."
        ' 
        ' lblAdvanceHeader
        ' 
        lblAdvanceHeader.AutoSize = True
        lblAdvanceHeader.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAdvanceHeader.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblAdvanceHeader.Location = New Point(24, 22)
        lblAdvanceHeader.Name = "lblAdvanceHeader"
        lblAdvanceHeader.Size = New Size(236, 19)
        lblAdvanceHeader.TabIndex = 0
        lblAdvanceHeader.Text = "ADVANCE / CLASSIC MODE TOOLS"
        ' 
        ' pnlCharactersPage
        ' 
        pnlCharactersPage.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlCharactersPage.Controls.Add(pnlCharEditorSide)
        pnlCharactersPage.Controls.Add(pnlCharListSide)
        pnlCharactersPage.Dock = DockStyle.Fill
        pnlCharactersPage.Location = New Point(20, 20)
        pnlCharactersPage.Name = "pnlCharactersPage"
        pnlCharactersPage.Size = New Size(900, 488)
        pnlCharactersPage.TabIndex = 1
        pnlCharactersPage.Visible = False
        ' 
        ' pnlCharEditorSide
        ' 
        pnlCharEditorSide.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlCharEditorSide.Controls.Add(tlpCharFields)
        pnlCharEditorSide.Controls.Add(pnlCharActions)
        pnlCharEditorSide.Controls.Add(pnlCharEditorHeader)
        pnlCharEditorSide.Dock = DockStyle.Fill
        pnlCharEditorSide.Location = New Point(280, 0)
        pnlCharEditorSide.Name = "pnlCharEditorSide"
        pnlCharEditorSide.Padding = New Padding(20, 14, 20, 14)
        pnlCharEditorSide.Size = New Size(620, 488)
        pnlCharEditorSide.TabIndex = 1
        ' 
        ' tlpCharFields
        ' 
        tlpCharFields.AutoScroll = True
        tlpCharFields.ColumnCount = 2
        tlpCharFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 165.0F))
        tlpCharFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpCharFields.Controls.Add(lblCharEnabled, 0, 0)
        tlpCharFields.Controls.Add(chkCharEnabled, 1, 0)
        tlpCharFields.Controls.Add(lblCharName, 0, 1)
        tlpCharFields.Controls.Add(txtCharName, 1, 1)
        tlpCharFields.Controls.Add(lblZmbHealth, 0, 2)
        tlpCharFields.Controls.Add(numZmbHealth, 1, 2)
        tlpCharFields.Controls.Add(lblZmbSpeed, 0, 3)
        tlpCharFields.Controls.Add(numZmbSpeed, 1, 3)
        tlpCharFields.Controls.Add(lblZmbGravity, 0, 4)
        tlpCharFields.Controls.Add(numZmbGravity, 1, 4)
        tlpCharFields.Controls.Add(lblZmbKnockback, 0, 5)
        tlpCharFields.Controls.Add(numZmbKnockback, 1, 5)
        tlpCharFields.Controls.Add(lblZmbBoss, 0, 6)
        tlpCharFields.Controls.Add(chkZmbBoss, 1, 6)
        tlpCharFields.Controls.Add(lblCharTeam, 0, 7)
        tlpCharFields.Controls.Add(cmbCharTeam, 1, 7)
        tlpCharFields.Controls.Add(lblCharSex, 0, 8)
        tlpCharFields.Controls.Add(cmbCharSex, 1, 8)
        tlpCharFields.Controls.Add(lblCharHand, 0, 9)
        tlpCharFields.Controls.Add(cmbCharHand, 1, 9)
        tlpCharFields.Dock = DockStyle.Fill
        tlpCharFields.Location = New Point(20, 68)
        tlpCharFields.Name = "tlpCharFields"
        tlpCharFields.Padding = New Padding(0, 4, 8, 4)
        tlpCharFields.RowCount = 10
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpCharFields.Size = New Size(580, 356)
        tlpCharFields.TabIndex = 1
        ' 
        ' lblCharEnabled
        ' 
        lblCharEnabled.Dock = DockStyle.Fill
        lblCharEnabled.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCharEnabled.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblCharEnabled.Location = New Point(3, 4)
        lblCharEnabled.Name = "lblCharEnabled"
        lblCharEnabled.Size = New Size(159, 36)
        lblCharEnabled.TabIndex = 0
        lblCharEnabled.Text = "Status"
        lblCharEnabled.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' chkCharEnabled
        ' 
        chkCharEnabled.Anchor = AnchorStyles.Left
        chkCharEnabled.AutoSize = True
        chkCharEnabled.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkCharEnabled.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        chkCharEnabled.Location = New Point(168, 11)
        chkCharEnabled.Name = "chkCharEnabled"
        chkCharEnabled.Size = New Size(245, 21)
        chkCharEnabled.TabIndex = 1
        chkCharEnabled.Text = "Enabled in game (uncheck to disable)"
        chkCharEnabled.UseVisualStyleBackColor = True
        ' 
        ' lblCharName
        ' 
        lblCharName.Dock = DockStyle.Fill
        lblCharName.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCharName.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblCharName.Location = New Point(3, 40)
        lblCharName.Name = "lblCharName"
        lblCharName.Size = New Size(159, 36)
        lblCharName.TabIndex = 2
        lblCharName.Text = "Display Name"
        lblCharName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCharName
        ' 
        txtCharName.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtCharName.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        txtCharName.BorderStyle = BorderStyle.FixedSingle
        txtCharName.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCharName.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtCharName.Location = New Point(168, 46)
        txtCharName.Name = "txtCharName"
        txtCharName.Size = New Size(384, 24)
        txtCharName.TabIndex = 3
        ' 
        ' lblZmbHealth
        ' 
        lblZmbHealth.Dock = DockStyle.Fill
        lblZmbHealth.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblZmbHealth.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblZmbHealth.Location = New Point(3, 76)
        lblZmbHealth.Name = "lblZmbHealth"
        lblZmbHealth.Size = New Size(159, 36)
        lblZmbHealth.TabIndex = 4
        lblZmbHealth.Text = "Health (HP)"
        lblZmbHealth.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numZmbHealth
        ' 
        numZmbHealth.Anchor = AnchorStyles.Left
        numZmbHealth.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numZmbHealth.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numZmbHealth.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numZmbHealth.Increment = New Decimal(New Integer() {100, 0, 0, 0})
        numZmbHealth.Location = New Point(168, 82)
        numZmbHealth.Maximum = New Decimal(New Integer() {100000, 0, 0, 0})
        numZmbHealth.Name = "numZmbHealth"
        numZmbHealth.Size = New Size(140, 24)
        numZmbHealth.TabIndex = 5
        ' 
        ' lblZmbSpeed
        ' 
        lblZmbSpeed.Dock = DockStyle.Fill
        lblZmbSpeed.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblZmbSpeed.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblZmbSpeed.Location = New Point(3, 112)
        lblZmbSpeed.Name = "lblZmbSpeed"
        lblZmbSpeed.Size = New Size(159, 36)
        lblZmbSpeed.TabIndex = 6
        lblZmbSpeed.Text = "Move Speed"
        lblZmbSpeed.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numZmbSpeed
        ' 
        numZmbSpeed.Anchor = AnchorStyles.Left
        numZmbSpeed.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numZmbSpeed.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numZmbSpeed.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numZmbSpeed.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        numZmbSpeed.Location = New Point(168, 118)
        numZmbSpeed.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
        numZmbSpeed.Name = "numZmbSpeed"
        numZmbSpeed.Size = New Size(140, 24)
        numZmbSpeed.TabIndex = 7
        ' 
        ' lblZmbGravity
        ' 
        lblZmbGravity.Dock = DockStyle.Fill
        lblZmbGravity.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblZmbGravity.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblZmbGravity.Location = New Point(3, 148)
        lblZmbGravity.Name = "lblZmbGravity"
        lblZmbGravity.Size = New Size(159, 36)
        lblZmbGravity.TabIndex = 8
        lblZmbGravity.Text = "Gravity"
        lblZmbGravity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numZmbGravity
        ' 
        numZmbGravity.Anchor = AnchorStyles.Left
        numZmbGravity.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numZmbGravity.DecimalPlaces = 3
        numZmbGravity.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numZmbGravity.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numZmbGravity.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
        numZmbGravity.Location = New Point(168, 154)
        numZmbGravity.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        numZmbGravity.Name = "numZmbGravity"
        numZmbGravity.Size = New Size(140, 24)
        numZmbGravity.TabIndex = 9
        ' 
        ' lblZmbKnockback
        ' 
        lblZmbKnockback.Dock = DockStyle.Fill
        lblZmbKnockback.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblZmbKnockback.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblZmbKnockback.Location = New Point(3, 184)
        lblZmbKnockback.Name = "lblZmbKnockback"
        lblZmbKnockback.Size = New Size(159, 36)
        lblZmbKnockback.TabIndex = 10
        lblZmbKnockback.Text = "Knockback"
        lblZmbKnockback.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numZmbKnockback
        ' 
        numZmbKnockback.Anchor = AnchorStyles.Left
        numZmbKnockback.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numZmbKnockback.DecimalPlaces = 2
        numZmbKnockback.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numZmbKnockback.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numZmbKnockback.Increment = New Decimal(New Integer() {25, 0, 0, 131072})
        numZmbKnockback.Location = New Point(168, 190)
        numZmbKnockback.Name = "numZmbKnockback"
        numZmbKnockback.Size = New Size(140, 24)
        numZmbKnockback.TabIndex = 11
        ' 
        ' lblZmbBoss
        ' 
        lblZmbBoss.Dock = DockStyle.Fill
        lblZmbBoss.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblZmbBoss.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblZmbBoss.Location = New Point(3, 220)
        lblZmbBoss.Name = "lblZmbBoss"
        lblZmbBoss.Size = New Size(159, 36)
        lblZmbBoss.TabIndex = 12
        lblZmbBoss.Text = "Boss Class"
        lblZmbBoss.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' chkZmbBoss
        ' 
        chkZmbBoss.Anchor = AnchorStyles.Left
        chkZmbBoss.AutoSize = True
        chkZmbBoss.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkZmbBoss.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        chkZmbBoss.Location = New Point(168, 227)
        chkZmbBoss.Name = "chkZmbBoss"
        chkZmbBoss.Size = New Size(169, 21)
        chkZmbBoss.TabIndex = 13
        chkZmbBoss.Text = "Boss Zombie (BOSS = 1)"
        chkZmbBoss.UseVisualStyleBackColor = True
        ' 
        ' lblCharTeam
        ' 
        lblCharTeam.Dock = DockStyle.Fill
        lblCharTeam.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCharTeam.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblCharTeam.Location = New Point(3, 256)
        lblCharTeam.Name = "lblCharTeam"
        lblCharTeam.Size = New Size(159, 36)
        lblCharTeam.TabIndex = 14
        lblCharTeam.Text = "Team"
        lblCharTeam.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbCharTeam
        ' 
        cmbCharTeam.Anchor = AnchorStyles.Left
        cmbCharTeam.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        cmbCharTeam.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCharTeam.FlatStyle = FlatStyle.Flat
        cmbCharTeam.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbCharTeam.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        cmbCharTeam.FormattingEnabled = True
        cmbCharTeam.Items.AddRange(New Object() {"1 - Terrorist (T)", "2 - Counter-Terrorist (CT)"})
        cmbCharTeam.Location = New Point(168, 261)
        cmbCharTeam.Name = "cmbCharTeam"
        cmbCharTeam.Size = New Size(220, 25)
        cmbCharTeam.TabIndex = 15
        ' 
        ' lblCharSex
        ' 
        lblCharSex.Dock = DockStyle.Fill
        lblCharSex.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCharSex.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblCharSex.Location = New Point(3, 292)
        lblCharSex.Name = "lblCharSex"
        lblCharSex.Size = New Size(159, 36)
        lblCharSex.TabIndex = 16
        lblCharSex.Text = "Gender"
        lblCharSex.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbCharSex
        ' 
        cmbCharSex.Anchor = AnchorStyles.Left
        cmbCharSex.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        cmbCharSex.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCharSex.FlatStyle = FlatStyle.Flat
        cmbCharSex.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbCharSex.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        cmbCharSex.FormattingEnabled = True
        cmbCharSex.Items.AddRange(New Object() {"1 - Male", "2 - Female"})
        cmbCharSex.Location = New Point(168, 297)
        cmbCharSex.Name = "cmbCharSex"
        cmbCharSex.Size = New Size(220, 25)
        cmbCharSex.TabIndex = 17
        ' 
        ' lblCharHand
        ' 
        lblCharHand.Dock = DockStyle.Fill
        lblCharHand.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCharHand.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblCharHand.Location = New Point(3, 328)
        lblCharHand.Name = "lblCharHand"
        lblCharHand.Size = New Size(159, 36)
        lblCharHand.TabIndex = 18
        lblCharHand.Text = "Viewmodel Hands"
        lblCharHand.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbCharHand
        ' 
        cmbCharHand.Anchor = AnchorStyles.Left
        cmbCharHand.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        cmbCharHand.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCharHand.FlatStyle = FlatStyle.Flat
        cmbCharHand.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbCharHand.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        cmbCharHand.FormattingEnabled = True
        cmbCharHand.Items.AddRange(New Object() {"0 - Standard Hands", "1 - Female Hands"})
        cmbCharHand.Location = New Point(168, 333)
        cmbCharHand.Name = "cmbCharHand"
        cmbCharHand.Size = New Size(220, 25)
        cmbCharHand.TabIndex = 19
        ' 
        ' pnlCharActions
        ' 
        pnlCharActions.Controls.Add(lblCharSaveStatus)
        pnlCharActions.Controls.Add(btnReloadCharacters)
        pnlCharActions.Controls.Add(btnSaveCharacters)
        pnlCharActions.Dock = DockStyle.Bottom
        pnlCharActions.Location = New Point(20, 424)
        pnlCharActions.Name = "pnlCharActions"
        pnlCharActions.Padding = New Padding(0, 10, 0, 0)
        pnlCharActions.Size = New Size(580, 50)
        pnlCharActions.TabIndex = 2
        ' 
        ' lblCharSaveStatus
        ' 
        lblCharSaveStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblCharSaveStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCharSaveStatus.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCharSaveStatus.Location = New Point(0, 10)
        lblCharSaveStatus.Name = "lblCharSaveStatus"
        lblCharSaveStatus.Size = New Size(266, 38)
        lblCharSaveStatus.TabIndex = 2
        lblCharSaveStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnReloadCharacters
        ' 
        btnReloadCharacters.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnReloadCharacters.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnReloadCharacters.Cursor = Cursors.Hand
        btnReloadCharacters.FlatAppearance.BorderSize = 0
        btnReloadCharacters.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnReloadCharacters.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(63), CByte(79), CByte(102))
        btnReloadCharacters.FlatStyle = FlatStyle.Flat
        btnReloadCharacters.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReloadCharacters.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnReloadCharacters.Location = New Point(276, 10)
        btnReloadCharacters.Name = "btnReloadCharacters"
        btnReloadCharacters.Size = New Size(104, 38)
        btnReloadCharacters.TabIndex = 1
        btnReloadCharacters.Text = "Reload"
        btnReloadCharacters.UseVisualStyleBackColor = False
        ' 
        ' btnSaveCharacters
        ' 
        btnSaveCharacters.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSaveCharacters.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnSaveCharacters.Cursor = Cursors.Hand
        btnSaveCharacters.FlatAppearance.BorderSize = 0
        btnSaveCharacters.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(217), CByte(119), CByte(6))
        btnSaveCharacters.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(191), CByte(36))
        btnSaveCharacters.FlatStyle = FlatStyle.Flat
        btnSaveCharacters.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveCharacters.ForeColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        btnSaveCharacters.Location = New Point(390, 10)
        btnSaveCharacters.Name = "btnSaveCharacters"
        btnSaveCharacters.Size = New Size(190, 38)
        btnSaveCharacters.TabIndex = 0
        btnSaveCharacters.Text = "Save Changes"
        btnSaveCharacters.UseVisualStyleBackColor = False
        ' 
        ' pnlCharEditorHeader
        ' 
        pnlCharEditorHeader.Controls.Add(lblSelectedCharMeta)
        pnlCharEditorHeader.Controls.Add(lblSelectedCharName)
        pnlCharEditorHeader.Dock = DockStyle.Top
        pnlCharEditorHeader.Location = New Point(20, 14)
        pnlCharEditorHeader.Name = "pnlCharEditorHeader"
        pnlCharEditorHeader.Size = New Size(580, 54)
        pnlCharEditorHeader.TabIndex = 0
        ' 
        ' lblSelectedCharMeta
        ' 
        lblSelectedCharMeta.AutoSize = True
        lblSelectedCharMeta.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSelectedCharMeta.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblSelectedCharMeta.Location = New Point(0, 26)
        lblSelectedCharMeta.Name = "lblSelectedCharMeta"
        lblSelectedCharMeta.Size = New Size(178, 15)
        lblSelectedCharMeta.TabIndex = 1
        lblSelectedCharMeta.Text = "Choose a character from the list."
        ' 
        ' lblSelectedCharName
        ' 
        lblSelectedCharName.AutoSize = True
        lblSelectedCharName.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSelectedCharName.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblSelectedCharName.Location = New Point(0, 0)
        lblSelectedCharName.Name = "lblSelectedCharName"
        lblSelectedCharName.Size = New Size(144, 21)
        lblSelectedCharName.TabIndex = 0
        lblSelectedCharName.Text = "Select a character"
        ' 
        ' pnlCharListSide
        ' 
        pnlCharListSide.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlCharListSide.Controls.Add(lstCharacters)
        pnlCharListSide.Controls.Add(pnlCharSearchHost)
        pnlCharListSide.Controls.Add(lblCharCount)
        pnlCharListSide.Controls.Add(pnlCharModeSwitch)
        pnlCharListSide.Dock = DockStyle.Left
        pnlCharListSide.Location = New Point(0, 0)
        pnlCharListSide.Name = "pnlCharListSide"
        pnlCharListSide.Padding = New Padding(12)
        pnlCharListSide.Size = New Size(280, 488)
        pnlCharListSide.TabIndex = 0
        ' 
        ' lstCharacters
        ' 
        lstCharacters.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        lstCharacters.BorderStyle = BorderStyle.None
        lstCharacters.Dock = DockStyle.Fill
        lstCharacters.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstCharacters.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lstCharacters.IntegralHeight = False
        lstCharacters.Location = New Point(12, 108)
        lstCharacters.Name = "lstCharacters"
        lstCharacters.Size = New Size(256, 368)
        lstCharacters.TabIndex = 3
        ' 
        ' pnlCharSearchHost
        ' 
        pnlCharSearchHost.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlCharSearchHost.Controls.Add(txtCharSearch)
        pnlCharSearchHost.Dock = DockStyle.Top
        pnlCharSearchHost.Location = New Point(12, 74)
        pnlCharSearchHost.Name = "pnlCharSearchHost"
        pnlCharSearchHost.Padding = New Padding(8, 6, 8, 6)
        pnlCharSearchHost.Size = New Size(256, 34)
        pnlCharSearchHost.TabIndex = 2
        ' 
        ' txtCharSearch
        ' 
        txtCharSearch.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        txtCharSearch.BorderStyle = BorderStyle.None
        txtCharSearch.Dock = DockStyle.Fill
        txtCharSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCharSearch.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtCharSearch.Location = New Point(8, 6)
        txtCharSearch.Name = "txtCharSearch"
        txtCharSearch.PlaceholderText = "Search characters..."
        txtCharSearch.Size = New Size(240, 17)
        txtCharSearch.TabIndex = 0
        ' 
        ' lblCharCount
        ' 
        lblCharCount.Dock = DockStyle.Top
        lblCharCount.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCharCount.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblCharCount.Location = New Point(12, 52)
        lblCharCount.Name = "lblCharCount"
        lblCharCount.Size = New Size(256, 22)
        lblCharCount.TabIndex = 1
        lblCharCount.Text = "ZOMBIE CLASSES (0)"
        ' 
        ' pnlCharModeSwitch
        ' 
        pnlCharModeSwitch.Controls.Add(btnModeHumans)
        pnlCharModeSwitch.Controls.Add(btnModeZombies)
        pnlCharModeSwitch.Dock = DockStyle.Top
        pnlCharModeSwitch.Location = New Point(12, 12)
        pnlCharModeSwitch.Name = "pnlCharModeSwitch"
        pnlCharModeSwitch.Padding = New Padding(0, 0, 0, 8)
        pnlCharModeSwitch.Size = New Size(256, 40)
        pnlCharModeSwitch.TabIndex = 0
        ' 
        ' btnModeHumans
        ' 
        btnModeHumans.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnModeHumans.Cursor = Cursors.Hand
        btnModeHumans.Dock = DockStyle.Right
        btnModeHumans.FlatAppearance.BorderSize = 0
        btnModeHumans.FlatStyle = FlatStyle.Flat
        btnModeHumans.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModeHumans.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnModeHumans.Location = New Point(130, 0)
        btnModeHumans.Name = "btnModeHumans"
        btnModeHumans.Size = New Size(126, 32)
        btnModeHumans.TabIndex = 1
        btnModeHumans.Text = "Human Players"
        btnModeHumans.UseVisualStyleBackColor = False
        ' 
        ' btnModeZombies
        ' 
        btnModeZombies.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnModeZombies.Cursor = Cursors.Hand
        btnModeZombies.Dock = DockStyle.Left
        btnModeZombies.FlatAppearance.BorderSize = 0
        btnModeZombies.FlatStyle = FlatStyle.Flat
        btnModeZombies.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnModeZombies.ForeColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        btnModeZombies.Location = New Point(0, 0)
        btnModeZombies.Name = "btnModeZombies"
        btnModeZombies.Size = New Size(126, 32)
        btnModeZombies.TabIndex = 0
        btnModeZombies.Text = "Zombie Classes"
        btnModeZombies.UseVisualStyleBackColor = False
        ' 
        ' pnlWeaponsPage
        ' 
        pnlWeaponsPage.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlWeaponsPage.Controls.Add(pnlWeaponEditorSide)
        pnlWeaponsPage.Controls.Add(pnlWeaponListSide)
        pnlWeaponsPage.Dock = DockStyle.Fill
        pnlWeaponsPage.Location = New Point(20, 20)
        pnlWeaponsPage.Name = "pnlWeaponsPage"
        pnlWeaponsPage.Size = New Size(900, 488)
        pnlWeaponsPage.TabIndex = 0
        ' 
        ' pnlWeaponEditorSide
        ' 
        pnlWeaponEditorSide.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlWeaponEditorSide.Controls.Add(tlpWeaponFields)
        pnlWeaponEditorSide.Controls.Add(pnlWeaponActions)
        pnlWeaponEditorSide.Controls.Add(pnlWeaponEditorHeader)
        pnlWeaponEditorSide.Dock = DockStyle.Fill
        pnlWeaponEditorSide.Location = New Point(280, 0)
        pnlWeaponEditorSide.Name = "pnlWeaponEditorSide"
        pnlWeaponEditorSide.Padding = New Padding(20, 14, 20, 14)
        pnlWeaponEditorSide.Size = New Size(620, 488)
        pnlWeaponEditorSide.TabIndex = 1
        ' 
        ' tlpWeaponFields
        ' 
        tlpWeaponFields.AutoScroll = True
        tlpWeaponFields.ColumnCount = 2
        tlpWeaponFields.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 165.0F))
        tlpWeaponFields.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpWeaponFields.Controls.Add(lblFieldName, 0, 0)
        tlpWeaponFields.Controls.Add(txtWpnName, 1, 0)
        tlpWeaponFields.Controls.Add(lblFieldDamage, 0, 1)
        tlpWeaponFields.Controls.Add(numWpnDamage, 1, 1)
        tlpWeaponFields.Controls.Add(lblFieldRecoil, 0, 2)
        tlpWeaponFields.Controls.Add(numWpnRecoil, 1, 2)
        tlpWeaponFields.Controls.Add(lblFieldSpeed, 0, 3)
        tlpWeaponFields.Controls.Add(numWpnSpeed, 1, 3)
        tlpWeaponFields.Controls.Add(lblFieldClip, 0, 4)
        tlpWeaponFields.Controls.Add(numWpnClip, 1, 4)
        tlpWeaponFields.Controls.Add(lblFieldAmmo, 0, 5)
        tlpWeaponFields.Controls.Add(numWpnAmmo, 1, 5)
        tlpWeaponFields.Controls.Add(lblFieldCost, 0, 6)
        tlpWeaponFields.Controls.Add(numWpnCost, 1, 6)
        tlpWeaponFields.Controls.Add(lblFieldGravity, 0, 7)
        tlpWeaponFields.Controls.Add(numWpnGravity, 1, 7)
        tlpWeaponFields.Controls.Add(lblFieldKnockback, 0, 8)
        tlpWeaponFields.Controls.Add(numWpnKnockback, 1, 8)
        tlpWeaponFields.Controls.Add(lblFieldReload, 0, 9)
        tlpWeaponFields.Controls.Add(numWpnReload, 1, 9)
        tlpWeaponFields.Controls.Add(lblFieldDeploy, 0, 10)
        tlpWeaponFields.Controls.Add(numWpnDeploy, 1, 10)
        tlpWeaponFields.Controls.Add(lblFieldTeam, 0, 11)
        tlpWeaponFields.Controls.Add(cmbWpnTeam, 1, 11)
        tlpWeaponFields.Controls.Add(lblFieldBuy, 0, 12)
        tlpWeaponFields.Controls.Add(chkWpnBuy, 1, 12)
        tlpWeaponFields.Dock = DockStyle.Fill
        tlpWeaponFields.Location = New Point(20, 68)
        tlpWeaponFields.Name = "tlpWeaponFields"
        tlpWeaponFields.Padding = New Padding(0, 4, 8, 4)
        tlpWeaponFields.RowCount = 13
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        tlpWeaponFields.Size = New Size(580, 356)
        tlpWeaponFields.TabIndex = 1
        ' 
        ' lblFieldName
        ' 
        lblFieldName.Dock = DockStyle.Fill
        lblFieldName.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldName.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldName.Location = New Point(3, 4)
        lblFieldName.Name = "lblFieldName"
        lblFieldName.Size = New Size(159, 36)
        lblFieldName.TabIndex = 0
        lblFieldName.Text = "Weapon Name"
        lblFieldName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtWpnName
        ' 
        txtWpnName.Anchor = AnchorStyles.Left Or AnchorStyles.Right
        txtWpnName.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        txtWpnName.BorderStyle = BorderStyle.FixedSingle
        txtWpnName.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtWpnName.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtWpnName.Location = New Point(168, 10)
        txtWpnName.Name = "txtWpnName"
        txtWpnName.Size = New Size(384, 24)
        txtWpnName.TabIndex = 1
        ' 
        ' lblFieldDamage
        ' 
        lblFieldDamage.Dock = DockStyle.Fill
        lblFieldDamage.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldDamage.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldDamage.Location = New Point(3, 40)
        lblFieldDamage.Name = "lblFieldDamage"
        lblFieldDamage.Size = New Size(159, 36)
        lblFieldDamage.TabIndex = 2
        lblFieldDamage.Text = "Damage Multiplier"
        lblFieldDamage.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnDamage
        ' 
        numWpnDamage.Anchor = AnchorStyles.Left
        numWpnDamage.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnDamage.DecimalPlaces = 3
        numWpnDamage.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnDamage.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnDamage.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
        numWpnDamage.Location = New Point(168, 46)
        numWpnDamage.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        numWpnDamage.Name = "numWpnDamage"
        numWpnDamage.Size = New Size(140, 24)
        numWpnDamage.TabIndex = 3
        ' 
        ' lblFieldRecoil
        ' 
        lblFieldRecoil.Dock = DockStyle.Fill
        lblFieldRecoil.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldRecoil.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldRecoil.Location = New Point(3, 76)
        lblFieldRecoil.Name = "lblFieldRecoil"
        lblFieldRecoil.Size = New Size(159, 36)
        lblFieldRecoil.TabIndex = 4
        lblFieldRecoil.Text = "Recoil"
        lblFieldRecoil.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnRecoil
        ' 
        numWpnRecoil.Anchor = AnchorStyles.Left
        numWpnRecoil.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnRecoil.DecimalPlaces = 3
        numWpnRecoil.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnRecoil.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnRecoil.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
        numWpnRecoil.Location = New Point(168, 82)
        numWpnRecoil.Name = "numWpnRecoil"
        numWpnRecoil.Size = New Size(140, 24)
        numWpnRecoil.TabIndex = 5
        ' 
        ' lblFieldSpeed
        ' 
        lblFieldSpeed.Dock = DockStyle.Fill
        lblFieldSpeed.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldSpeed.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldSpeed.Location = New Point(3, 112)
        lblFieldSpeed.Name = "lblFieldSpeed"
        lblFieldSpeed.Size = New Size(159, 36)
        lblFieldSpeed.TabIndex = 6
        lblFieldSpeed.Text = "Fire Speed"
        lblFieldSpeed.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnSpeed
        ' 
        numWpnSpeed.Anchor = AnchorStyles.Left
        numWpnSpeed.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnSpeed.DecimalPlaces = 3
        numWpnSpeed.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnSpeed.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnSpeed.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
        numWpnSpeed.Location = New Point(168, 118)
        numWpnSpeed.Name = "numWpnSpeed"
        numWpnSpeed.Size = New Size(140, 24)
        numWpnSpeed.TabIndex = 7
        ' 
        ' lblFieldClip
        ' 
        lblFieldClip.Dock = DockStyle.Fill
        lblFieldClip.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldClip.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldClip.Location = New Point(3, 148)
        lblFieldClip.Name = "lblFieldClip"
        lblFieldClip.Size = New Size(159, 36)
        lblFieldClip.TabIndex = 8
        lblFieldClip.Text = "Clip Size"
        lblFieldClip.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnClip
        ' 
        numWpnClip.Anchor = AnchorStyles.Left
        numWpnClip.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnClip.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnClip.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnClip.Location = New Point(168, 154)
        numWpnClip.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        numWpnClip.Name = "numWpnClip"
        numWpnClip.Size = New Size(140, 24)
        numWpnClip.TabIndex = 9
        ' 
        ' lblFieldAmmo
        ' 
        lblFieldAmmo.Dock = DockStyle.Fill
        lblFieldAmmo.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldAmmo.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldAmmo.Location = New Point(3, 184)
        lblFieldAmmo.Name = "lblFieldAmmo"
        lblFieldAmmo.Size = New Size(159, 36)
        lblFieldAmmo.TabIndex = 10
        lblFieldAmmo.Text = "Reserve Ammo"
        lblFieldAmmo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnAmmo
        ' 
        numWpnAmmo.Anchor = AnchorStyles.Left
        numWpnAmmo.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnAmmo.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnAmmo.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnAmmo.Location = New Point(168, 190)
        numWpnAmmo.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
        numWpnAmmo.Name = "numWpnAmmo"
        numWpnAmmo.Size = New Size(140, 24)
        numWpnAmmo.TabIndex = 11
        ' 
        ' lblFieldCost
        ' 
        lblFieldCost.Dock = DockStyle.Fill
        lblFieldCost.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldCost.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldCost.Location = New Point(3, 220)
        lblFieldCost.Name = "lblFieldCost"
        lblFieldCost.Size = New Size(159, 36)
        lblFieldCost.TabIndex = 12
        lblFieldCost.Text = "Cost ($)"
        lblFieldCost.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnCost
        ' 
        numWpnCost.Anchor = AnchorStyles.Left
        numWpnCost.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnCost.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnCost.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnCost.Increment = New Decimal(New Integer() {50, 0, 0, 0})
        numWpnCost.Location = New Point(168, 226)
        numWpnCost.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        numWpnCost.Name = "numWpnCost"
        numWpnCost.Size = New Size(140, 24)
        numWpnCost.TabIndex = 13
        ' 
        ' lblFieldGravity
        ' 
        lblFieldGravity.Dock = DockStyle.Fill
        lblFieldGravity.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldGravity.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldGravity.Location = New Point(3, 256)
        lblFieldGravity.Name = "lblFieldGravity"
        lblFieldGravity.Size = New Size(159, 36)
        lblFieldGravity.TabIndex = 14
        lblFieldGravity.Text = "Move Speed (Gravity)"
        lblFieldGravity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnGravity
        ' 
        numWpnGravity.Anchor = AnchorStyles.Left
        numWpnGravity.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnGravity.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnGravity.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnGravity.Increment = New Decimal(New Integer() {5, 0, 0, 0})
        numWpnGravity.Location = New Point(168, 262)
        numWpnGravity.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
        numWpnGravity.Name = "numWpnGravity"
        numWpnGravity.Size = New Size(140, 24)
        numWpnGravity.TabIndex = 15
        ' 
        ' lblFieldKnockback
        ' 
        lblFieldKnockback.Dock = DockStyle.Fill
        lblFieldKnockback.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldKnockback.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldKnockback.Location = New Point(3, 292)
        lblFieldKnockback.Name = "lblFieldKnockback"
        lblFieldKnockback.Size = New Size(159, 36)
        lblFieldKnockback.TabIndex = 16
        lblFieldKnockback.Text = "Knockback"
        lblFieldKnockback.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnKnockback
        ' 
        numWpnKnockback.Anchor = AnchorStyles.Left
        numWpnKnockback.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnKnockback.DecimalPlaces = 2
        numWpnKnockback.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnKnockback.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnKnockback.Increment = New Decimal(New Integer() {5, 0, 0, 65536})
        numWpnKnockback.Location = New Point(168, 298)
        numWpnKnockback.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        numWpnKnockback.Name = "numWpnKnockback"
        numWpnKnockback.Size = New Size(140, 24)
        numWpnKnockback.TabIndex = 17
        ' 
        ' lblFieldReload
        ' 
        lblFieldReload.Dock = DockStyle.Fill
        lblFieldReload.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldReload.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldReload.Location = New Point(3, 328)
        lblFieldReload.Name = "lblFieldReload"
        lblFieldReload.Size = New Size(159, 36)
        lblFieldReload.TabIndex = 18
        lblFieldReload.Text = "Reload Time (s)"
        lblFieldReload.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnReload
        ' 
        numWpnReload.Anchor = AnchorStyles.Left
        numWpnReload.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnReload.DecimalPlaces = 2
        numWpnReload.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnReload.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnReload.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        numWpnReload.Location = New Point(168, 334)
        numWpnReload.Name = "numWpnReload"
        numWpnReload.Size = New Size(140, 24)
        numWpnReload.TabIndex = 19
        ' 
        ' lblFieldDeploy
        ' 
        lblFieldDeploy.Dock = DockStyle.Fill
        lblFieldDeploy.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldDeploy.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldDeploy.Location = New Point(3, 364)
        lblFieldDeploy.Name = "lblFieldDeploy"
        lblFieldDeploy.Size = New Size(159, 36)
        lblFieldDeploy.TabIndex = 20
        lblFieldDeploy.Text = "Deploy Time (s)"
        lblFieldDeploy.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' numWpnDeploy
        ' 
        numWpnDeploy.Anchor = AnchorStyles.Left
        numWpnDeploy.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        numWpnDeploy.DecimalPlaces = 2
        numWpnDeploy.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        numWpnDeploy.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        numWpnDeploy.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        numWpnDeploy.Location = New Point(168, 370)
        numWpnDeploy.Name = "numWpnDeploy"
        numWpnDeploy.Size = New Size(140, 24)
        numWpnDeploy.TabIndex = 21
        ' 
        ' lblFieldTeam
        ' 
        lblFieldTeam.Dock = DockStyle.Fill
        lblFieldTeam.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldTeam.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldTeam.Location = New Point(3, 400)
        lblFieldTeam.Name = "lblFieldTeam"
        lblFieldTeam.Size = New Size(159, 36)
        lblFieldTeam.TabIndex = 22
        lblFieldTeam.Text = "Team"
        lblFieldTeam.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbWpnTeam
        ' 
        cmbWpnTeam.Anchor = AnchorStyles.Left
        cmbWpnTeam.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        cmbWpnTeam.DropDownStyle = ComboBoxStyle.DropDownList
        cmbWpnTeam.FlatStyle = FlatStyle.Flat
        cmbWpnTeam.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbWpnTeam.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        cmbWpnTeam.FormattingEnabled = True
        cmbWpnTeam.Items.AddRange(New Object() {"0 - All Teams", "1 - Terrorist (T)", "2 - Counter-Terrorist (CT)"})
        cmbWpnTeam.Location = New Point(168, 405)
        cmbWpnTeam.Name = "cmbWpnTeam"
        cmbWpnTeam.Size = New Size(220, 25)
        cmbWpnTeam.TabIndex = 23
        ' 
        ' lblFieldBuy
        ' 
        lblFieldBuy.Dock = DockStyle.Fill
        lblFieldBuy.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFieldBuy.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblFieldBuy.Location = New Point(3, 436)
        lblFieldBuy.Name = "lblFieldBuy"
        lblFieldBuy.Size = New Size(159, 36)
        lblFieldBuy.TabIndex = 24
        lblFieldBuy.Text = "Buyable"
        lblFieldBuy.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' chkWpnBuy
        ' 
        chkWpnBuy.Anchor = AnchorStyles.Left
        chkWpnBuy.AutoSize = True
        chkWpnBuy.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkWpnBuy.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        chkWpnBuy.Location = New Point(168, 443)
        chkWpnBuy.Name = "chkWpnBuy"
        chkWpnBuy.Size = New Size(219, 21)
        chkWpnBuy.TabIndex = 25
        chkWpnBuy.Text = "Allow players to buy this weapon"
        chkWpnBuy.UseVisualStyleBackColor = True
        ' 
        ' pnlWeaponActions
        ' 
        pnlWeaponActions.Controls.Add(lblWeaponsSaveStatus)
        pnlWeaponActions.Controls.Add(btnReloadWeapons)
        pnlWeaponActions.Controls.Add(btnSaveWeapons)
        pnlWeaponActions.Dock = DockStyle.Bottom
        pnlWeaponActions.Location = New Point(20, 424)
        pnlWeaponActions.Name = "pnlWeaponActions"
        pnlWeaponActions.Padding = New Padding(0, 10, 0, 0)
        pnlWeaponActions.Size = New Size(580, 50)
        pnlWeaponActions.TabIndex = 2
        ' 
        ' lblWeaponsSaveStatus
        ' 
        lblWeaponsSaveStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        lblWeaponsSaveStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWeaponsSaveStatus.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblWeaponsSaveStatus.Location = New Point(0, 10)
        lblWeaponsSaveStatus.Name = "lblWeaponsSaveStatus"
        lblWeaponsSaveStatus.Size = New Size(286, 38)
        lblWeaponsSaveStatus.TabIndex = 2
        lblWeaponsSaveStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnReloadWeapons
        ' 
        btnReloadWeapons.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnReloadWeapons.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnReloadWeapons.Cursor = Cursors.Hand
        btnReloadWeapons.FlatAppearance.BorderSize = 0
        btnReloadWeapons.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnReloadWeapons.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(63), CByte(79), CByte(102))
        btnReloadWeapons.FlatStyle = FlatStyle.Flat
        btnReloadWeapons.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReloadWeapons.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnReloadWeapons.Location = New Point(296, 10)
        btnReloadWeapons.Name = "btnReloadWeapons"
        btnReloadWeapons.Size = New Size(104, 38)
        btnReloadWeapons.TabIndex = 1
        btnReloadWeapons.Text = "Reload"
        btnReloadWeapons.UseVisualStyleBackColor = False
        ' 
        ' btnSaveWeapons
        ' 
        btnSaveWeapons.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSaveWeapons.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        btnSaveWeapons.Cursor = Cursors.Hand
        btnSaveWeapons.FlatAppearance.BorderSize = 0
        btnSaveWeapons.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(217), CByte(119), CByte(6))
        btnSaveWeapons.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(191), CByte(36))
        btnSaveWeapons.FlatStyle = FlatStyle.Flat
        btnSaveWeapons.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveWeapons.ForeColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        btnSaveWeapons.Location = New Point(410, 10)
        btnSaveWeapons.Name = "btnSaveWeapons"
        btnSaveWeapons.Size = New Size(170, 38)
        btnSaveWeapons.TabIndex = 0
        btnSaveWeapons.Text = "Save to nst_wpn.ini"
        btnSaveWeapons.UseVisualStyleBackColor = False
        ' 
        ' pnlWeaponEditorHeader
        ' 
        pnlWeaponEditorHeader.Controls.Add(lblSelectedWeaponMeta)
        pnlWeaponEditorHeader.Controls.Add(lblSelectedWeaponName)
        pnlWeaponEditorHeader.Dock = DockStyle.Top
        pnlWeaponEditorHeader.Location = New Point(20, 14)
        pnlWeaponEditorHeader.Name = "pnlWeaponEditorHeader"
        pnlWeaponEditorHeader.Size = New Size(580, 54)
        pnlWeaponEditorHeader.TabIndex = 0
        ' 
        ' lblSelectedWeaponMeta
        ' 
        lblSelectedWeaponMeta.AutoSize = True
        lblSelectedWeaponMeta.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSelectedWeaponMeta.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblSelectedWeaponMeta.Location = New Point(0, 26)
        lblSelectedWeaponMeta.Name = "lblSelectedWeaponMeta"
        lblSelectedWeaponMeta.Size = New Size(171, 15)
        lblSelectedWeaponMeta.TabIndex = 1
        lblSelectedWeaponMeta.Text = "Choose a weapon from the list."
        ' 
        ' lblSelectedWeaponName
        ' 
        lblSelectedWeaponName.AutoSize = True
        lblSelectedWeaponName.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSelectedWeaponName.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblSelectedWeaponName.Location = New Point(0, 0)
        lblSelectedWeaponName.Name = "lblSelectedWeaponName"
        lblSelectedWeaponName.Size = New Size(134, 21)
        lblSelectedWeaponName.TabIndex = 0
        lblSelectedWeaponName.Text = "Select a weapon"
        ' 
        ' pnlWeaponListSide
        ' 
        pnlWeaponListSide.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlWeaponListSide.Controls.Add(lstWeapons)
        pnlWeaponListSide.Controls.Add(pnlWeaponSearchHost)
        pnlWeaponListSide.Controls.Add(lblWeaponCount)
        pnlWeaponListSide.Dock = DockStyle.Left
        pnlWeaponListSide.Location = New Point(0, 0)
        pnlWeaponListSide.Name = "pnlWeaponListSide"
        pnlWeaponListSide.Padding = New Padding(12)
        pnlWeaponListSide.Size = New Size(280, 488)
        pnlWeaponListSide.TabIndex = 0
        ' 
        ' lstWeapons
        ' 
        lstWeapons.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        lstWeapons.BorderStyle = BorderStyle.None
        lstWeapons.Dock = DockStyle.Fill
        lstWeapons.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lstWeapons.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lstWeapons.IntegralHeight = False
        lstWeapons.Location = New Point(12, 68)
        lstWeapons.Name = "lstWeapons"
        lstWeapons.Size = New Size(256, 408)
        lstWeapons.TabIndex = 2
        ' 
        ' pnlWeaponSearchHost
        ' 
        pnlWeaponSearchHost.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlWeaponSearchHost.Controls.Add(txtWeaponSearch)
        pnlWeaponSearchHost.Dock = DockStyle.Top
        pnlWeaponSearchHost.Location = New Point(12, 34)
        pnlWeaponSearchHost.Name = "pnlWeaponSearchHost"
        pnlWeaponSearchHost.Padding = New Padding(8, 6, 8, 6)
        pnlWeaponSearchHost.Size = New Size(256, 34)
        pnlWeaponSearchHost.TabIndex = 1
        ' 
        ' txtWeaponSearch
        ' 
        txtWeaponSearch.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        txtWeaponSearch.BorderStyle = BorderStyle.None
        txtWeaponSearch.Dock = DockStyle.Fill
        txtWeaponSearch.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtWeaponSearch.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtWeaponSearch.Location = New Point(8, 6)
        txtWeaponSearch.Name = "txtWeaponSearch"
        txtWeaponSearch.PlaceholderText = "Search weapons..."
        txtWeaponSearch.Size = New Size(240, 17)
        txtWeaponSearch.TabIndex = 0
        ' 
        ' lblWeaponCount
        ' 
        lblWeaponCount.Dock = DockStyle.Top
        lblWeaponCount.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWeaponCount.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblWeaponCount.Location = New Point(12, 12)
        lblWeaponCount.Name = "lblWeaponCount"
        lblWeaponCount.Size = New Size(256, 22)
        lblWeaponCount.TabIndex = 0
        lblWeaponCount.Text = "WEAPONS (0)"
        ' 
        ' gameStatusTimer
        ' 
        gameStatusTimer.Interval = 1500
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        ClientSize = New Size(940, 650)
        Controls.Add(pnlContentHost)
        Controls.Add(pnlNavBar)
        Controls.Add(pnlHeader)
        ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        MinimumSize = New Size(820, 560)
        Name = "MainForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Counter-Strike Balancer — Dashboard"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlNavBar.ResumeLayout(False)
        pnlContentHost.ResumeLayout(False)
        pnlSettingsPage.ResumeLayout(False)
        pnlSettingsCard.ResumeLayout(False)
        pnlSettingsCard.PerformLayout()
        pnlAdvancePage.ResumeLayout(False)
        pnlAdvanceCard.ResumeLayout(False)
        pnlAdvanceCard.PerformLayout()
        pnlCharactersPage.ResumeLayout(False)
        pnlCharEditorSide.ResumeLayout(False)
        tlpCharFields.ResumeLayout(False)
        tlpCharFields.PerformLayout()
        CType(numZmbHealth, ComponentModel.ISupportInitialize).EndInit()
        CType(numZmbSpeed, ComponentModel.ISupportInitialize).EndInit()
        CType(numZmbGravity, ComponentModel.ISupportInitialize).EndInit()
        CType(numZmbKnockback, ComponentModel.ISupportInitialize).EndInit()
        pnlCharActions.ResumeLayout(False)
        pnlCharEditorHeader.ResumeLayout(False)
        pnlCharEditorHeader.PerformLayout()
        pnlCharListSide.ResumeLayout(False)
        pnlCharSearchHost.ResumeLayout(False)
        pnlCharSearchHost.PerformLayout()
        pnlCharModeSwitch.ResumeLayout(False)
        pnlWeaponsPage.ResumeLayout(False)
        pnlWeaponEditorSide.ResumeLayout(False)
        tlpWeaponFields.ResumeLayout(False)
        tlpWeaponFields.PerformLayout()
        CType(numWpnDamage, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnRecoil, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnSpeed, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnClip, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnAmmo, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnCost, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnGravity, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnKnockback, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnReload, ComponentModel.ISupportInitialize).EndInit()
        CType(numWpnDeploy, ComponentModel.ISupportInitialize).EndInit()
        pnlWeaponActions.ResumeLayout(False)
        pnlWeaponEditorHeader.ResumeLayout(False)
        pnlWeaponEditorHeader.PerformLayout()
        pnlWeaponListSide.ResumeLayout(False)
        pnlWeaponSearchHost.ResumeLayout(False)
        pnlWeaponSearchHost.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlAccentBar As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnRunGame As Button
    Friend WithEvents gameStatusTimer As Timer
    Friend WithEvents pnlNavBar As Panel
    Friend WithEvents pnlTabIndicator As Panel
    Friend WithEvents btnTabModWeapons As Button
    Friend WithEvents btnTabModCharacters As Button
    Friend WithEvents btnTabAdvance As Button
    Friend WithEvents btnTabSettings As Button
    Friend WithEvents pnlContentHost As Panel
    Friend WithEvents pnlWeaponsPage As Panel
    Friend WithEvents pnlWeaponListSide As Panel
    Friend WithEvents lblWeaponCount As Label
    Friend WithEvents pnlWeaponSearchHost As Panel
    Friend WithEvents txtWeaponSearch As TextBox
    Friend WithEvents lstWeapons As ListBox
    Friend WithEvents pnlWeaponEditorSide As Panel
    Friend WithEvents pnlWeaponEditorHeader As Panel
    Friend WithEvents lblSelectedWeaponName As Label
    Friend WithEvents lblSelectedWeaponMeta As Label
    Friend WithEvents tlpWeaponFields As TableLayoutPanel
    Friend WithEvents lblFieldName As Label
    Friend WithEvents txtWpnName As TextBox
    Friend WithEvents lblFieldDamage As Label
    Friend WithEvents numWpnDamage As NumericUpDown
    Friend WithEvents lblFieldRecoil As Label
    Friend WithEvents numWpnRecoil As NumericUpDown
    Friend WithEvents lblFieldSpeed As Label
    Friend WithEvents numWpnSpeed As NumericUpDown
    Friend WithEvents lblFieldClip As Label
    Friend WithEvents numWpnClip As NumericUpDown
    Friend WithEvents lblFieldAmmo As Label
    Friend WithEvents numWpnAmmo As NumericUpDown
    Friend WithEvents lblFieldCost As Label
    Friend WithEvents numWpnCost As NumericUpDown
    Friend WithEvents lblFieldGravity As Label
    Friend WithEvents numWpnGravity As NumericUpDown
    Friend WithEvents lblFieldKnockback As Label
    Friend WithEvents numWpnKnockback As NumericUpDown
    Friend WithEvents lblFieldReload As Label
    Friend WithEvents numWpnReload As NumericUpDown
    Friend WithEvents lblFieldDeploy As Label
    Friend WithEvents numWpnDeploy As NumericUpDown
    Friend WithEvents lblFieldTeam As Label
    Friend WithEvents cmbWpnTeam As ComboBox
    Friend WithEvents lblFieldBuy As Label
    Friend WithEvents chkWpnBuy As CheckBox
    Friend WithEvents pnlWeaponActions As Panel
    Friend WithEvents btnSaveWeapons As Button
    Friend WithEvents btnReloadWeapons As Button
    Friend WithEvents lblWeaponsSaveStatus As Label
    Friend WithEvents pnlCharactersPage As Panel
    Friend WithEvents pnlCharListSide As Panel
    Friend WithEvents pnlCharModeSwitch As Panel
    Friend WithEvents btnModeZombies As Button
    Friend WithEvents btnModeHumans As Button
    Friend WithEvents lblCharCount As Label
    Friend WithEvents pnlCharSearchHost As Panel
    Friend WithEvents txtCharSearch As TextBox
    Friend WithEvents lstCharacters As ListBox
    Friend WithEvents pnlCharEditorSide As Panel
    Friend WithEvents pnlCharEditorHeader As Panel
    Friend WithEvents lblSelectedCharName As Label
    Friend WithEvents lblSelectedCharMeta As Label
    Friend WithEvents tlpCharFields As TableLayoutPanel
    Friend WithEvents lblCharEnabled As Label
    Friend WithEvents chkCharEnabled As CheckBox
    Friend WithEvents lblCharName As Label
    Friend WithEvents txtCharName As TextBox
    Friend WithEvents lblZmbHealth As Label
    Friend WithEvents numZmbHealth As NumericUpDown
    Friend WithEvents lblZmbSpeed As Label
    Friend WithEvents numZmbSpeed As NumericUpDown
    Friend WithEvents lblZmbGravity As Label
    Friend WithEvents numZmbGravity As NumericUpDown
    Friend WithEvents lblZmbKnockback As Label
    Friend WithEvents numZmbKnockback As NumericUpDown
    Friend WithEvents lblZmbBoss As Label
    Friend WithEvents chkZmbBoss As CheckBox
    Friend WithEvents lblCharTeam As Label
    Friend WithEvents cmbCharTeam As ComboBox
    Friend WithEvents lblCharSex As Label
    Friend WithEvents cmbCharSex As ComboBox
    Friend WithEvents lblCharHand As Label
    Friend WithEvents cmbCharHand As ComboBox
    Friend WithEvents pnlCharActions As Panel
    Friend WithEvents btnSaveCharacters As Button
    Friend WithEvents btnReloadCharacters As Button
    Friend WithEvents lblCharSaveStatus As Label
    Friend WithEvents pnlAdvancePage As Panel
    Friend WithEvents pnlAdvanceCard As Panel
    Friend WithEvents lblAdvanceHeader As Label
    Friend WithEvents lblAdvanceSubtitle As Label
    Friend WithEvents chkDisableAllModWeapons As CheckBox
    Friend WithEvents lblModWeaponsSummary As Label
    Friend WithEvents chkDisableNonClassicHumans As CheckBox
    Friend WithEvents lblNonClassicHumansSummary As Label
    Friend WithEvents btnApplyAdvance As Button
    Friend WithEvents lblAdvanceStatus As Label
    Friend WithEvents pnlSettingsPage As Panel
    Friend WithEvents pnlSettingsCard As Panel
    Friend WithEvents lblSettingsHeader As Label
    Friend WithEvents lblGameFolderLabel As Label
    Friend WithEvents lblGameFolderValue As Label
    Friend WithEvents lblBackupFolderLabel As Label
    Friend WithEvents lblBackupFolderValue As Label
    Friend WithEvents btnChangeFolder As Button
    Friend WithEvents btnResetBackup As Button
    Friend WithEvents lblSettingsNote As Label
End Class

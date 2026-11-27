<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlHeader = New Panel()
        lblSubtitle = New Label()
        lblTitle = New Label()
        pnlAccentBar = New Panel()
        pnlMainCard = New Panel()
        btnContinue = New Button()
        pnlChecksContainer = New Panel()
        lblCheckXtreme = New Label()
        lblCheckLauncher = New Label()
        lblCheckMod = New Label()
        lblCheckEngine = New Label()
        lblChecksHeader = New Label()
        pnlStatusBanner = New Panel()
        lblStatusMessage = New Label()
        lblStatusIcon = New Label()
        pnlInputRow = New Panel()
        btnBrowse = New Button()
        pnlTextBoxBorder = New Panel()
        txtFolderPath = New TextBox()
        lblFolderHint = New Label()
        lblSectionTitle = New Label()
        folderBrowserDialog = New FolderBrowserDialog()
        validationTimer = New Timer(components)
        pnlHeader.SuspendLayout()
        pnlMainCard.SuspendLayout()
        pnlChecksContainer.SuspendLayout()
        pnlStatusBanner.SuspendLayout()
        pnlInputRow.SuspendLayout()
        pnlTextBoxBorder.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(pnlAccentBar)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(24, 18, 24, 16)
        pnlHeader.Size = New Size(720, 86)
        pnlHeader.TabIndex = 0
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubtitle.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblSubtitle.Location = New Point(41, 46)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(329, 17)
        lblSubtitle.TabIndex = 2
        lblSubtitle.Text = "Select & verify your Counter-Strike Xtreme V6 installation"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        lblTitle.Location = New Point(40, 15)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(288, 28)
        lblTitle.TabIndex = 1
        lblTitle.Text = "COUNTER-STRIKE BALANCER"
        ' 
        ' pnlAccentBar
        ' 
        pnlAccentBar.BackColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        pnlAccentBar.Dock = DockStyle.Left
        pnlAccentBar.Location = New Point(24, 18)
        pnlAccentBar.Name = "pnlAccentBar"
        pnlAccentBar.Size = New Size(4, 52)
        pnlAccentBar.TabIndex = 0
        ' 
        ' pnlMainCard
        ' 
        pnlMainCard.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlMainCard.BackColor = Color.FromArgb(CByte(28), CByte(34), CByte(43))
        pnlMainCard.Controls.Add(btnContinue)
        pnlMainCard.Controls.Add(pnlChecksContainer)
        pnlMainCard.Controls.Add(lblChecksHeader)
        pnlMainCard.Controls.Add(pnlStatusBanner)
        pnlMainCard.Controls.Add(pnlInputRow)
        pnlMainCard.Controls.Add(lblFolderHint)
        pnlMainCard.Controls.Add(lblSectionTitle)
        pnlMainCard.Location = New Point(24, 108)
        pnlMainCard.Name = "pnlMainCard"
        pnlMainCard.Padding = New Padding(22)
        pnlMainCard.Size = New Size(672, 376)
        pnlMainCard.TabIndex = 1
        ' 
        ' btnContinue
        ' 
        btnContinue.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnContinue.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnContinue.Cursor = Cursors.Hand
        btnContinue.Enabled = False
        btnContinue.FlatAppearance.BorderSize = 0
        btnContinue.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(217), CByte(119), CByte(6))
        btnContinue.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(251), CByte(191), CByte(36))
        btnContinue.FlatStyle = FlatStyle.Flat
        btnContinue.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnContinue.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        btnContinue.Location = New Point(490, 318)
        btnContinue.Name = "btnContinue"
        btnContinue.Size = New Size(160, 40)
        btnContinue.TabIndex = 6
        btnContinue.Text = "Continue  →"
        btnContinue.UseVisualStyleBackColor = False
        ' 
        ' pnlChecksContainer
        ' 
        pnlChecksContainer.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlChecksContainer.BackColor = Color.FromArgb(CByte(22), CByte(27), CByte(34))
        pnlChecksContainer.Controls.Add(lblCheckXtreme)
        pnlChecksContainer.Controls.Add(lblCheckLauncher)
        pnlChecksContainer.Controls.Add(lblCheckMod)
        pnlChecksContainer.Controls.Add(lblCheckEngine)
        pnlChecksContainer.Location = New Point(22, 200)
        pnlChecksContainer.Name = "pnlChecksContainer"
        pnlChecksContainer.Padding = New Padding(14, 10, 14, 10)
        pnlChecksContainer.Size = New Size(628, 104)
        pnlChecksContainer.TabIndex = 5
        ' 
        ' lblCheckXtreme
        ' 
        lblCheckXtreme.AutoSize = True
        lblCheckXtreme.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCheckXtreme.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCheckXtreme.Location = New Point(14, 73)
        lblCheckXtreme.Name = "lblCheckXtreme"
        lblCheckXtreme.Size = New Size(281, 15)
        lblCheckXtreme.TabIndex = 3
        lblCheckXtreme.Text = "•  Xtreme V6 / NST Mod Files (nst_* configs/plugins)"
        ' 
        ' lblCheckLauncher
        ' 
        lblCheckLauncher.AutoSize = True
        lblCheckLauncher.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCheckLauncher.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCheckLauncher.Location = New Point(14, 52)
        lblCheckLauncher.Name = "lblCheckLauncher"
        lblCheckLauncher.Size = New Size(273, 15)
        lblCheckLauncher.TabIndex = 2
        lblCheckLauncher.Text = "•  Xtreme Launcher (Launcher.exe / CSXtreme.exe)"
        ' 
        ' lblCheckMod
        ' 
        lblCheckMod.AutoSize = True
        lblCheckMod.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCheckMod.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCheckMod.Location = New Point(14, 31)
        lblCheckMod.Name = "lblCheckMod"
        lblCheckMod.Size = New Size(261, 15)
        lblCheckMod.TabIndex = 1
        lblCheckMod.Text = "•  Mod & AMX Mod X (cstrike\addons\amxmodx)"
        ' 
        ' lblCheckEngine
        ' 
        lblCheckEngine.AutoSize = True
        lblCheckEngine.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCheckEngine.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblCheckEngine.Location = New Point(14, 10)
        lblCheckEngine.Name = "lblCheckEngine"
        lblCheckEngine.Size = New Size(145, 15)
        lblCheckEngine.TabIndex = 0
        lblCheckEngine.Text = "•  Half-Life Engine (hl.exe)"
        ' 
        ' lblChecksHeader
        ' 
        lblChecksHeader.AutoSize = True
        lblChecksHeader.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblChecksHeader.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblChecksHeader.Location = New Point(22, 178)
        lblChecksHeader.Name = "lblChecksHeader"
        lblChecksHeader.Size = New Size(133, 15)
        lblChecksHeader.TabIndex = 4
        lblChecksHeader.Text = "VERIFICATION CHECKS"
        ' 
        ' pnlStatusBanner
        ' 
        pnlStatusBanner.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlStatusBanner.BackColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        pnlStatusBanner.Controls.Add(lblStatusMessage)
        pnlStatusBanner.Controls.Add(lblStatusIcon)
        pnlStatusBanner.Location = New Point(22, 120)
        pnlStatusBanner.Name = "pnlStatusBanner"
        pnlStatusBanner.Size = New Size(628, 42)
        pnlStatusBanner.TabIndex = 3
        ' 
        ' lblStatusMessage
        ' 
        lblStatusMessage.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        lblStatusMessage.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatusMessage.ForeColor = Color.FromArgb(CByte(203), CByte(213), CByte(225))
        lblStatusMessage.Location = New Point(40, 0)
        lblStatusMessage.Name = "lblStatusMessage"
        lblStatusMessage.Size = New Size(576, 42)
        lblStatusMessage.TabIndex = 1
        lblStatusMessage.Text = "Waiting for folder selection..."
        lblStatusMessage.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStatusIcon
        ' 
        lblStatusIcon.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStatusIcon.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblStatusIcon.Location = New Point(10, 0)
        lblStatusIcon.Name = "lblStatusIcon"
        lblStatusIcon.Size = New Size(28, 42)
        lblStatusIcon.TabIndex = 0
        lblStatusIcon.Text = "•"
        lblStatusIcon.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlInputRow
        ' 
        pnlInputRow.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlInputRow.Controls.Add(btnBrowse)
        pnlInputRow.Controls.Add(pnlTextBoxBorder)
        pnlInputRow.Location = New Point(22, 68)
        pnlInputRow.Name = "pnlInputRow"
        pnlInputRow.Size = New Size(628, 38)
        pnlInputRow.TabIndex = 2
        ' 
        ' btnBrowse
        ' 
        btnBrowse.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBrowse.BackColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        btnBrowse.Cursor = Cursors.Hand
        btnBrowse.FlatAppearance.BorderSize = 0
        btnBrowse.FlatAppearance.MouseDownBackColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnBrowse.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(63), CByte(79), CByte(102))
        btnBrowse.FlatStyle = FlatStyle.Flat
        btnBrowse.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBrowse.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        btnBrowse.Location = New Point(516, 0)
        btnBrowse.Name = "btnBrowse"
        btnBrowse.Size = New Size(112, 38)
        btnBrowse.TabIndex = 1
        btnBrowse.Text = "Browse..."
        btnBrowse.UseVisualStyleBackColor = False
        ' 
        ' pnlTextBoxBorder
        ' 
        pnlTextBoxBorder.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlTextBoxBorder.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        pnlTextBoxBorder.Controls.Add(txtFolderPath)
        pnlTextBoxBorder.Location = New Point(0, 0)
        pnlTextBoxBorder.Name = "pnlTextBoxBorder"
        pnlTextBoxBorder.Padding = New Padding(10, 8, 10, 6)
        pnlTextBoxBorder.Size = New Size(506, 38)
        pnlTextBoxBorder.TabIndex = 0
        ' 
        ' txtFolderPath
        ' 
        txtFolderPath.BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        txtFolderPath.BorderStyle = BorderStyle.None
        txtFolderPath.Dock = DockStyle.Fill
        txtFolderPath.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFolderPath.ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        txtFolderPath.Location = New Point(10, 8)
        txtFolderPath.Name = "txtFolderPath"
        txtFolderPath.PlaceholderText = "e.g. C:\Games\Counter-Strike Xtreme V6"
        txtFolderPath.Size = New Size(486, 18)
        txtFolderPath.TabIndex = 0
        ' 
        ' lblFolderHint
        ' 
        lblFolderHint.AutoSize = True
        lblFolderHint.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFolderHint.ForeColor = Color.FromArgb(CByte(148), CByte(163), CByte(184))
        lblFolderHint.Location = New Point(22, 41)
        lblFolderHint.Name = "lblFolderHint"
        lblFolderHint.Size = New Size(419, 15)
        lblFolderHint.TabIndex = 1
        lblFolderHint.Text = "Browse to or paste the root folder containing hl.exe, Launcher.exe, and cstrike."
        ' 
        ' lblSectionTitle
        ' 
        lblSectionTitle.AutoSize = True
        lblSectionTitle.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSectionTitle.ForeColor = Color.FromArgb(CByte(245), CByte(158), CByte(11))
        lblSectionTitle.Location = New Point(22, 20)
        lblSectionTitle.Name = "lblSectionTitle"
        lblSectionTitle.Size = New Size(173, 15)
        lblSectionTitle.TabIndex = 0
        lblSectionTitle.Text = "GAME INSTALLATION FOLDER"
        ' 
        ' folderBrowserDialog
        ' 
        folderBrowserDialog.Description = "Select your Counter-Strike Xtreme V6 installation folder"
        folderBrowserDialog.ShowNewFolderButton = False
        folderBrowserDialog.UseDescriptionForTitle = True
        ' 
        ' validationTimer
        ' 
        validationTimer.Interval = 250
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(18), CByte(22), CByte(28))
        ClientSize = New Size(720, 508)
        Controls.Add(pnlMainCard)
        Controls.Add(pnlHeader)
        ForeColor = Color.FromArgb(CByte(241), CByte(245), CByte(249))
        MinimumSize = New Size(640, 500)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Counter-Strike Balancer — Xtreme V6"
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlMainCard.ResumeLayout(False)
        pnlMainCard.PerformLayout()
        pnlChecksContainer.ResumeLayout(False)
        pnlChecksContainer.PerformLayout()
        pnlStatusBanner.ResumeLayout(False)
        pnlInputRow.ResumeLayout(False)
        pnlTextBoxBorder.ResumeLayout(False)
        pnlTextBoxBorder.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents pnlAccentBar As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents pnlMainCard As Panel
    Friend WithEvents lblSectionTitle As Label
    Friend WithEvents lblFolderHint As Label
    Friend WithEvents pnlInputRow As Panel
    Friend WithEvents pnlTextBoxBorder As Panel
    Friend WithEvents txtFolderPath As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents pnlStatusBanner As Panel
    Friend WithEvents lblStatusIcon As Label
    Friend WithEvents lblStatusMessage As Label
    Friend WithEvents lblChecksHeader As Label
    Friend WithEvents pnlChecksContainer As Panel
    Friend WithEvents lblCheckEngine As Label
    Friend WithEvents lblCheckMod As Label
    Friend WithEvents lblCheckLauncher As Label
    Friend WithEvents lblCheckXtreme As Label
    Friend WithEvents btnContinue As Button
    Friend WithEvents folderBrowserDialog As FolderBrowserDialog
    Friend WithEvents validationTimer As Timer
End Class

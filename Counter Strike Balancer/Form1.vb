Imports System.IO

Public Class Form1
    Private Shared ReadOnly ColorBorderIdle As Color = Color.FromArgb(45, 54, 68)
    Private Shared ReadOnly ColorBorderValid As Color = Color.FromArgb(16, 185, 129)
    Private Shared ReadOnly ColorBorderInvalid As Color = Color.FromArgb(239, 68, 68)

    Private Shared ReadOnly ColorBannerIdleBg As Color = Color.FromArgb(30, 41, 59)
    Private Shared ReadOnly ColorBannerValidBg As Color = Color.FromArgb(19, 46, 38)
    Private Shared ReadOnly ColorBannerInvalidBg As Color = Color.FromArgb(47, 25, 28)

    Private Shared ReadOnly ColorTextMuted As Color = Color.FromArgb(148, 163, 184)
    Private Shared ReadOnly ColorTextValid As Color = Color.FromArgb(52, 211, 153)
    Private Shared ReadOnly ColorTextInvalid As Color = Color.FromArgb(248, 113, 113)

    Private Shared ReadOnly ColorAccentAmber As Color = Color.FromArgb(245, 158, 11)
    Private Shared ReadOnly ColorDisabledBg As Color = Color.FromArgb(51, 65, 85)
    Private Shared ReadOnly ColorDarkText As Color = Color.FromArgb(18, 22, 28)

    Private _activeBorderColor As Color = ColorBorderIdle
    Private _isFolderValid As Boolean = False
    Private _autoRedirectOnStartup As Boolean = True

    ''' <summary>
    ''' Gets whether the currently entered folder is a verified Counter-Strike Xtreme V6 installation.
    ''' </summary>
    Public ReadOnly Property IsValidXtremeV6Folder As Boolean
        Get
            Return _isFolderValid
        End Get
    End Property

    ''' <summary>
    ''' Gets the currently selected Counter-Strike Xtreme V6 folder path.
    ''' </summary>
    Public ReadOnly Property SelectedGameFolder As String
        Get
            Return txtFolderPath.Text.Trim().Trim(""""c)
        End Get
    End Property

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim savedPath = GameStorageService.LoadSavedGameFolder()
        If Not String.IsNullOrWhiteSpace(savedPath) Then
            txtFolderPath.Text = savedPath
            validationTimer.Stop()
            ValidateSelectedFolder(savedPath)
        End If
    End Sub

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If _autoRedirectOnStartup AndAlso _isFolderValid Then
            _autoRedirectOnStartup = False
            ProceedToMainForm()
        End If
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Dim currentPath = SelectedGameFolder
        If Directory.Exists(currentPath) Then
            folderBrowserDialog.InitialDirectory = currentPath
        End If

        If folderBrowserDialog.ShowDialog(Me) = DialogResult.OK Then
            txtFolderPath.Text = folderBrowserDialog.SelectedPath
            validationTimer.Stop()
            ValidateSelectedFolder(folderBrowserDialog.SelectedPath)
        End If
    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click
        If Not _isFolderValid Then
            Return
        End If

        ProceedToMainForm()
    End Sub

    Private Sub txtFolderPath_TextChanged(sender As Object, e As EventArgs) Handles txtFolderPath.TextChanged
        validationTimer.Stop()
        validationTimer.Start()
    End Sub

    Private Sub validationTimer_Tick(sender As Object, e As EventArgs) Handles validationTimer.Tick
        validationTimer.Stop()
        ValidateSelectedFolder(txtFolderPath.Text)
    End Sub

    Private Sub pnlMainCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlMainCard.Paint
        DrawBorder(pnlMainCard, e.Graphics, ColorBorderIdle)
    End Sub

    Private Sub pnlTextBoxBorder_Paint(sender As Object, e As PaintEventArgs) Handles pnlTextBoxBorder.Paint
        DrawBorder(pnlTextBoxBorder, e.Graphics, _activeBorderColor)
    End Sub

    Private Sub pnlChecksContainer_Paint(sender As Object, e As PaintEventArgs) Handles pnlChecksContainer.Paint
        DrawBorder(pnlChecksContainer, e.Graphics, ColorBorderIdle)
    End Sub

    Private Shared Sub DrawBorder(target As Control, graphics As Graphics, borderColor As Color)
        Using pen As New Pen(borderColor, 1)
            graphics.DrawRectangle(pen, 0, 0, target.Width - 1, target.Height - 1)
        End Using
    End Sub

    Private Sub ProceedToMainForm()
        Dim gameFolder = SelectedGameFolder

        Try
            Cursor = Cursors.WaitCursor
            GameStorageService.SaveGameFolder(gameFolder)
            GameStorageService.EnsureNstBackupExists(gameFolder)
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(
                Me,
                $"Could not save settings or create the NST backup folder:{Environment.NewLine}{ex.Message}",
                "Backup Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
            Return
        Finally
            Cursor = Cursors.Default
        End Try

        Dim mainForm As New MainForm(gameFolder)
        AddHandler mainForm.FormClosed,
            Sub(s, args)
                If mainForm.ChangeFolderRequested Then
                    _autoRedirectOnStartup = False
                    Me.Show()
                    Me.Activate()
                Else
                    Me.Close()
                End If
            End Sub

        Me.Hide()
        mainForm.Show()
    End Sub

    ''' <summary>
    ''' Validates that the given path points to a Counter-Strike Xtreme V6 installation and updates the UI.
    ''' </summary>
    Private Sub ValidateSelectedFolder(rawPath As String)
        Dim folderPath = If(rawPath, String.Empty).Trim().Trim(""""c)

        If String.IsNullOrWhiteSpace(folderPath) Then
            ResetValidationUi()
            Return
        End If

        Dim result = GameStorageService.ValidateGameFolder(folderPath)

        If Not result.DirectoryExists Then
            _isFolderValid = False
            UpdateContinueButtonState(False)
            SetStatusBanner(False, "✕", "Folder does not exist. Please check the path or browse again.")
            UpdateCheckLabel(lblCheckEngine, False, "Half-Life Engine (hl.exe)")
            UpdateCheckLabel(lblCheckMod, False, "Mod & AMX Mod X (cstrike\addons\amxmodx)")
            UpdateCheckLabel(lblCheckLauncher, False, "Xtreme Launcher (Launcher.exe / CSXtreme.exe)")
            UpdateCheckLabel(lblCheckXtreme, False, "Xtreme V6 / NST Mod Files (nst_* configs/plugins)")
            Return
        End If

        UpdateCheckLabel(lblCheckEngine, result.HasEngine, "Half-Life Engine (hl.exe)")
        UpdateCheckLabel(lblCheckMod, result.HasModAndAmx, "Mod & AMX Mod X (cstrike\addons\amxmodx)")
        UpdateCheckLabel(
            lblCheckLauncher,
            result.HasLauncher,
            If(result.HasLauncher, $"Xtreme Launcher ({result.LauncherName})", "Xtreme Launcher (Launcher.exe / CSXtreme.exe)")
        )
        UpdateCheckLabel(lblCheckXtreme, result.HasXtremeSignature, "Xtreme V6 / NST Mod Files (nst_* configs/plugins)")

        _isFolderValid = result.IsValid
        UpdateContinueButtonState(_isFolderValid)

        If _isFolderValid Then
            SetStatusBanner(True, "✓", "Verified: Counter-Strike Xtreme V6 installation detected. Click Continue to proceed.")
        Else
            Dim missingItems As New List(Of String)()
            If Not result.HasEngine Then missingItems.Add("hl.exe")
            If Not result.HasModAndAmx Then missingItems.Add("cstrike\addons\amxmodx")
            If Not result.HasLauncher Then missingItems.Add("Launcher.exe")
            If Not result.HasXtremeSignature Then missingItems.Add("NST/Xtreme V6 files")

            SetStatusBanner(
                False,
                "✕",
                $"Not a valid Counter-Strike Xtreme V6 folder (missing: {String.Join(", ", missingItems)})."
            )
        End If
    End Sub

    Private Sub ResetValidationUi()
        _isFolderValid = False
        UpdateContinueButtonState(False)
        _activeBorderColor = ColorBorderIdle
        pnlTextBoxBorder.Invalidate()

        pnlStatusBanner.BackColor = ColorBannerIdleBg
        lblStatusIcon.ForeColor = ColorTextMuted
        lblStatusIcon.Text = "•"
        lblStatusMessage.ForeColor = Color.FromArgb(203, 213, 225)
        lblStatusMessage.Text = "Waiting for folder selection..."

        ResetCheckLabel(lblCheckEngine, "Half-Life Engine (hl.exe)")
        ResetCheckLabel(lblCheckMod, "Mod & AMX Mod X (cstrike\addons\amxmodx)")
        ResetCheckLabel(lblCheckLauncher, "Xtreme Launcher (Launcher.exe / CSXtreme.exe)")
        ResetCheckLabel(lblCheckXtreme, "Xtreme V6 / NST Mod Files (nst_* configs/plugins)")
    End Sub

    Private Sub UpdateContinueButtonState(enabled As Boolean)
        btnContinue.Enabled = enabled
        btnContinue.BackColor = If(enabled, ColorAccentAmber, ColorDisabledBg)
        btnContinue.ForeColor = If(enabled, ColorDarkText, ColorTextMuted)
    End Sub

    Private Sub SetStatusBanner(isValid As Boolean, icon As String, message As String)
        _activeBorderColor = If(isValid, ColorBorderValid, ColorBorderInvalid)
        pnlTextBoxBorder.Invalidate()

        pnlStatusBanner.BackColor = If(isValid, ColorBannerValidBg, ColorBannerInvalidBg)
        lblStatusIcon.ForeColor = If(isValid, ColorTextValid, ColorTextInvalid)
        lblStatusIcon.Text = icon
        lblStatusMessage.ForeColor = If(isValid, ColorTextValid, ColorTextInvalid)
        lblStatusMessage.Text = message
    End Sub

    Private Shared Sub UpdateCheckLabel(label As Label, passed As Boolean, description As String)
        label.Text = If(passed, $"✓  {description}", $"✕  {description}")
        label.ForeColor = If(passed, ColorTextValid, ColorTextInvalid)
    End Sub

    Private Shared Sub ResetCheckLabel(label As Label, description As String)
        label.Text = $"•  {description}"
        label.ForeColor = ColorTextMuted
    End Sub
End Class

using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using SaturnData.Content.Cosmetics;
using SaturnData.Utilities;
using SaturnEdit.Systems;
using SaturnEdit.UndoRedo;
using SaturnEdit.UndoRedo.GenericOperations;

namespace SaturnEdit.Windows.Main.CosmeticsEditor.Tabs;

public partial class SystemSoundEditorView : UserControl
{
    public SystemSoundEditorView()
    {
        InitializeComponent();
    }

    private bool blockEvents = false;

#region System Event Handlers
    private void CosmeticBranch_OnOperationHistoryChanged(object? sender, EventArgs e)
    {
        if (CosmeticSystem.CosmeticItem is not SystemSound systemSound) return;
        Dispatcher.UIThread.Post(() =>
        {
            blockEvents = true;

            TextBoxArtist.Text = systemSound.Artist;

            TextBoxAudioAlertBadPath.Text = systemSound.AudioAlertBadPath;
            TextBoxAudioAlertGoodPath.Text = systemSound.AudioAlertGoodPath;
            TextBoxAudioLoginPath.Text = systemSound.AudioLoginPath;
            TextBoxAudioLoginCardSuccessPath.Text = systemSound.AudioLoginCardSuccessPath;
            TextBoxAudioLoginCardErrorPath.Text = systemSound.AudioLoginCardErrorPath;
            TextBoxAudioCycleModePath.Text = systemSound.AudioCycleModePath;
            TextBoxAudioCycleFolderPath.Text = systemSound.AudioCycleFolderPath;
            TextBoxAudioCycleSongPath.Text = systemSound.AudioCycleSongPath;
            TextBoxAudioCycleOptionPath.Text = systemSound.AudioCycleOptionPath;
            TextBoxAudioSelectOkPath.Text = systemSound.AudioSelectOkPath;
            TextBoxAudioSelectBackPath.Text = systemSound.AudioSelectBackPath;
            TextBoxAudioSelectDeniedPath.Text = systemSound.AudioSelectDeniedPath;
            TextBoxAudioSelectDecidePath.Text = systemSound.AudioSelectDecidePath;
            TextBoxAudioSelectPreviewSongPath.Text = systemSound.AudioSelectPreviewSongPath;
            TextBoxAudioSelectStartSongPath.Text = systemSound.AudioSelectStartSongPath;
            TextBoxAudioSelectStartSongAltPath.Text = systemSound.AudioSelectStartSongAltPath;
            TextBoxAudioFavoriteAddPath.Text = systemSound.AudioFavoriteAddPath;
            TextBoxAudioFavoriteRemovePath.Text = systemSound.AudioFavoriteRemovePath;
            TextBoxAudioLevelUpCountPath.Text = systemSound.AudioLevelUpCountPath;
            TextBoxAudioLevelUpCountEndPath.Text = systemSound.AudioLevelUpCountEndPath;
            TextBoxAudioGateCountPath.Text = systemSound.AudioGateCountPath;
            TextBoxAudioGateCountEndPath.Text = systemSound.AudioGateCountEndPath;
            TextBoxAudioItemGetPath.Text = systemSound.AudioItemGetPath;
            TextBoxAudioStageUpClearPath.Text = systemSound.AudioStageUpClearPath;
            TextBoxAudioResultScoreCountPath.Text = systemSound.AudioResultScoreCountPath;
            TextBoxAudioResultScoreCountEndPath.Text = systemSound.AudioResultScoreCountEndPath;
            TextBoxAudioResultRateBadPath.Text = systemSound.AudioResultRateBadPath;
            TextBoxAudioResultRateGoodPath.Text = systemSound.AudioResultRateGoodPath;
            TextBoxAudioRhythmGameReadyPath.Text = systemSound.AudioRhythmGameReadyPath;
            TextBoxAudioRhythmGameFailPath.Text = systemSound.AudioRhythmGameFailPath;
            TextBoxAudioRhythmGameClearPath.Text = systemSound.AudioRhythmGameClearPath;
            TextBoxAudioRhythmGameSpecialClearPath.Text = systemSound.AudioRhythmGameSpecialClearPath;
            TextBoxAudioTimerWarningPath.Text = systemSound.AudioTimerWarningPath;
            TextBoxAudioTextboxAppearPath.Text = systemSound.AudioTextboxAppearPath;
            TextBoxAudioWindmillSwitchPath.Text = systemSound.AudioWindmillSwitchPath;
            
            IconFileNotFoundWarningAudioAlertBad.IsVisible = systemSound.AudioAlertBadPath != "" && !File.Exists(systemSound.AudioAlertBadPath);
            IconFileNotFoundWarningAudioAlertGood.IsVisible = systemSound.AudioAlertGoodPath != "" && !File.Exists(systemSound.AudioAlertGoodPath);
            IconFileNotFoundWarningAudioLogin.IsVisible = systemSound.AudioLoginPath != "" && !File.Exists(systemSound.AudioLoginPath);
            IconFileNotFoundWarningAudioLoginCardSuccess.IsVisible = systemSound.AudioLoginCardSuccessPath != "" && !File.Exists(systemSound.AudioLoginCardSuccessPath);
            IconFileNotFoundWarningAudioLoginCardError.IsVisible = systemSound.AudioLoginCardErrorPath != "" && !File.Exists(systemSound.AudioLoginCardErrorPath);
            IconFileNotFoundWarningAudioCycleMode.IsVisible = systemSound.AudioCycleModePath != "" && !File.Exists(systemSound.AudioCycleModePath);
            IconFileNotFoundWarningAudioCycleFolder.IsVisible = systemSound.AudioCycleFolderPath != "" && !File.Exists(systemSound.AudioCycleFolderPath);
            IconFileNotFoundWarningAudioCycleSong.IsVisible = systemSound.AudioCycleSongPath != "" && !File.Exists(systemSound.AudioCycleSongPath);
            IconFileNotFoundWarningAudioCycleOption.IsVisible = systemSound.AudioCycleOptionPath != "" && !File.Exists(systemSound.AudioCycleOptionPath);
            IconFileNotFoundWarningAudioSelectOk.IsVisible = systemSound.AudioSelectOkPath != "" && !File.Exists(systemSound.AudioSelectOkPath);
            IconFileNotFoundWarningAudioSelectBack.IsVisible = systemSound.AudioSelectBackPath != "" && !File.Exists(systemSound.AudioSelectBackPath);
            IconFileNotFoundWarningAudioSelectDenied.IsVisible = systemSound.AudioSelectDeniedPath != "" && !File.Exists(systemSound.AudioSelectDeniedPath);
            IconFileNotFoundWarningAudioSelectDecide.IsVisible = systemSound.AudioSelectDecidePath != "" && !File.Exists(systemSound.AudioSelectDecidePath);
            IconFileNotFoundWarningAudioSelectPreviewSong.IsVisible = systemSound.AudioSelectPreviewSongPath != "" && !File.Exists(systemSound.AudioSelectPreviewSongPath);
            IconFileNotFoundWarningAudioSelectStartSong.IsVisible = systemSound.AudioSelectStartSongPath != "" && !File.Exists(systemSound.AudioSelectStartSongPath);
            IconFileNotFoundWarningAudioSelectStartSongAlt.IsVisible = systemSound.AudioSelectStartSongAltPath != "" && !File.Exists(systemSound.AudioSelectStartSongAltPath);
            IconFileNotFoundWarningAudioFavoriteAdd.IsVisible = systemSound.AudioFavoriteAddPath != "" && !File.Exists(systemSound.AudioFavoriteAddPath);
            IconFileNotFoundWarningAudioFavoriteRemove.IsVisible = systemSound.AudioFavoriteRemovePath != "" && !File.Exists(systemSound.AudioFavoriteRemovePath);
            IconFileNotFoundWarningAudioLevelUpCount.IsVisible = systemSound.AudioLevelUpCountPath != "" && !File.Exists(systemSound.AudioLevelUpCountPath);
            IconFileNotFoundWarningAudioLevelUpCountEnd.IsVisible = systemSound.AudioLevelUpCountEndPath != "" && !File.Exists(systemSound.AudioLevelUpCountEndPath);
            IconFileNotFoundWarningAudioGateCount.IsVisible = systemSound.AudioGateCountPath != "" && !File.Exists(systemSound.AudioGateCountPath);
            IconFileNotFoundWarningAudioGateCountEnd.IsVisible = systemSound.AudioGateCountEndPath != "" && !File.Exists(systemSound.AudioGateCountEndPath);
            IconFileNotFoundWarningAudioItemGet.IsVisible = systemSound.AudioItemGetPath != "" && !File.Exists(systemSound.AudioItemGetPath);
            IconFileNotFoundWarningAudioStageUpClear.IsVisible = systemSound.AudioStageUpClearPath != "" && !File.Exists(systemSound.AudioStageUpClearPath);
            IconFileNotFoundWarningAudioResultScoreCount.IsVisible = systemSound.AudioResultScoreCountPath != "" && !File.Exists(systemSound.AudioResultScoreCountPath);
            IconFileNotFoundWarningAudioResultScoreCountEnd.IsVisible = systemSound.AudioResultScoreCountEndPath != "" && !File.Exists(systemSound.AudioResultScoreCountEndPath);
            IconFileNotFoundWarningAudioResultRateBad.IsVisible = systemSound.AudioResultRateBadPath != "" && !File.Exists(systemSound.AudioResultRateBadPath);
            IconFileNotFoundWarningAudioResultRateGood.IsVisible = systemSound.AudioResultRateGoodPath != "" && !File.Exists(systemSound.AudioResultRateGoodPath);
            IconFileNotFoundWarningAudioRhythmGameReady.IsVisible = systemSound.AudioRhythmGameReadyPath != "" && !File.Exists(systemSound.AudioRhythmGameReadyPath);
            IconFileNotFoundWarningAudioRhythmGameFail.IsVisible = systemSound.AudioRhythmGameFailPath != "" && !File.Exists(systemSound.AudioRhythmGameFailPath);
            IconFileNotFoundWarningAudioRhythmGameClear.IsVisible = systemSound.AudioRhythmGameClearPath != "" && !File.Exists(systemSound.AudioRhythmGameClearPath);
            IconFileNotFoundWarningAudioRhythmGameSpecialClear.IsVisible = systemSound.AudioRhythmGameSpecialClearPath != "" && !File.Exists(systemSound.AudioRhythmGameSpecialClearPath);
            IconFileNotFoundWarningAudioTimerWarning.IsVisible = systemSound.AudioTimerWarningPath != "" && !File.Exists(systemSound.AudioTimerWarningPath);
            IconFileNotFoundWarningAudioTextboxAppear.IsVisible = systemSound.AudioTextboxAppearPath != "" && !File.Exists(systemSound.AudioTextboxAppearPath);
            IconFileNotFoundWarningAudioWindmillSwitch.IsVisible = systemSound.AudioWindmillSwitchPath != "" && !File.Exists(systemSound.AudioWindmillSwitchPath);
            
            blockEvents = false;
        });
    }
#endregion System Event Handlers

#region UI Event Handlers
    protected override void OnLoaded(RoutedEventArgs e)
    {
        UndoRedoSystem.CosmeticBranch.OperationHistoryChanged += CosmeticBranch_OnOperationHistoryChanged;
        CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
        
        base.OnLoaded(e);
    }
    
    protected override void OnUnloaded(RoutedEventArgs e)
    {
        UndoRedoSystem.CosmeticBranch.OperationHistoryChanged -= CosmeticBranch_OnOperationHistoryChanged;
        
        base.OnUnloaded(e);
    }
    
    private void TextBoxArtist_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (sender is not TextBox textBox) return;
        if (CosmeticSystem.CosmeticItem is not SystemSound systemSound) return;

        string oldValue = systemSound.Artist;
        string newValue = textBox.Text ?? "";
        if (oldValue == newValue)
        {
            // Refresh UI in case the file changed, but don't push unnecessary operation.
            CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
            return;
        }

        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(value => { systemSound.Artist = value; }, oldValue, newValue));
    }

    private void TextBoxPath_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (sender is not TextBox textBox) return;
        if (CosmeticSystem.CosmeticItem is not SystemSound systemSound) return;
        
        string oldValue = "";
        if (textBox == TextBoxAudioAlertBadPath) { oldValue = systemSound.AudioAlertBadPath; }
        else if (textBox == TextBoxAudioAlertGoodPath) { oldValue = systemSound.AudioAlertGoodPath; }
        else if (textBox == TextBoxAudioLoginPath) { oldValue = systemSound.AudioLoginPath; }
        else if (textBox == TextBoxAudioLoginCardSuccessPath) { oldValue = systemSound.AudioLoginCardSuccessPath; }
        else if (textBox == TextBoxAudioLoginCardErrorPath) { oldValue = systemSound.AudioLoginCardErrorPath; }
        else if (textBox == TextBoxAudioCycleModePath) { oldValue = systemSound.AudioCycleModePath; }
        else if (textBox == TextBoxAudioCycleFolderPath) { oldValue = systemSound.AudioCycleFolderPath; }
        else if (textBox == TextBoxAudioCycleSongPath) { oldValue = systemSound.AudioCycleSongPath; }
        else if (textBox == TextBoxAudioCycleOptionPath) { oldValue = systemSound.AudioCycleOptionPath; }
        else if (textBox == TextBoxAudioSelectOkPath) { oldValue = systemSound.AudioSelectOkPath; }
        else if (textBox == TextBoxAudioSelectBackPath) { oldValue = systemSound.AudioSelectBackPath; }
        else if (textBox == TextBoxAudioSelectDeniedPath) { oldValue = systemSound.AudioSelectDeniedPath; }
        else if (textBox == TextBoxAudioSelectDecidePath) { oldValue = systemSound.AudioSelectDecidePath; }
        else if (textBox == TextBoxAudioSelectPreviewSongPath) { oldValue = systemSound.AudioSelectPreviewSongPath; }
        else if (textBox == TextBoxAudioSelectStartSongPath) { oldValue = systemSound.AudioSelectStartSongPath; }
        else if (textBox == TextBoxAudioSelectStartSongAltPath) { oldValue = systemSound.AudioSelectStartSongAltPath; }
        else if (textBox == TextBoxAudioFavoriteAddPath) { oldValue = systemSound.AudioFavoriteAddPath; }
        else if (textBox == TextBoxAudioFavoriteRemovePath) { oldValue = systemSound.AudioFavoriteRemovePath; }
        else if (textBox == TextBoxAudioLevelUpCountPath) { oldValue = systemSound.AudioLevelUpCountPath; }
        else if (textBox == TextBoxAudioLevelUpCountEndPath) { oldValue = systemSound.AudioLevelUpCountEndPath; }
        else if (textBox == TextBoxAudioGateCountPath) { oldValue = systemSound.AudioGateCountPath; }
        else if (textBox == TextBoxAudioGateCountEndPath) { oldValue = systemSound.AudioGateCountEndPath; }
        else if (textBox == TextBoxAudioItemGetPath) { oldValue = systemSound.AudioItemGetPath; }
        else if (textBox == TextBoxAudioStageUpClearPath) { oldValue = systemSound.AudioStageUpClearPath; }
        else if (textBox == TextBoxAudioResultScoreCountPath) { oldValue = systemSound.AudioResultScoreCountPath; }
        else if (textBox == TextBoxAudioResultScoreCountEndPath) { oldValue = systemSound.AudioResultScoreCountEndPath; }
        else if (textBox == TextBoxAudioResultRateBadPath) { oldValue = systemSound.AudioResultRateBadPath; }
        else if (textBox == TextBoxAudioResultRateGoodPath) { oldValue = systemSound.AudioResultRateGoodPath; }
        else if (textBox == TextBoxAudioRhythmGameReadyPath) { oldValue = systemSound.AudioRhythmGameReadyPath; }
        else if (textBox == TextBoxAudioRhythmGameFailPath) { oldValue = systemSound.AudioRhythmGameFailPath; }
        else if (textBox == TextBoxAudioRhythmGameClearPath) { oldValue = systemSound.AudioRhythmGameClearPath; }
        else if (textBox == TextBoxAudioRhythmGameSpecialClearPath) { oldValue = systemSound.AudioRhythmGameSpecialClearPath; }
        else if (textBox == TextBoxAudioTimerWarningPath) { oldValue = systemSound.AudioTimerWarningPath; }
        else if (textBox == TextBoxAudioTextboxAppearPath) { oldValue = systemSound.AudioTextboxAppearPath; }
        else if (textBox == TextBoxAudioWindmillSwitchPath) { oldValue = systemSound.AudioWindmillSwitchPath; }
        
        string newValue = textBox.Text ?? "";
        if (oldValue == newValue)
        {
            // Refresh UI in case the file changed, but don't push unnecessary operation.
            CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
            return;
        }

        Action<string>? action = null;
        if (textBox == TextBoxAudioAlertBadPath) { action = value => { systemSound.AudioAlertBadPath = value; }; }
        else if (textBox == TextBoxAudioAlertGoodPath) { action = value => { systemSound.AudioAlertGoodPath = value; }; }
        else if (textBox == TextBoxAudioLoginPath) { action = value => { systemSound.AudioLoginPath = value; }; }
        else if (textBox == TextBoxAudioLoginCardSuccessPath) { action = value => { systemSound.AudioLoginCardSuccessPath = value; }; }
        else if (textBox == TextBoxAudioLoginCardErrorPath) { action = value => { systemSound.AudioLoginCardErrorPath = value; }; }
        else if (textBox == TextBoxAudioCycleModePath) { action = value => { systemSound.AudioCycleModePath = value; }; }
        else if (textBox == TextBoxAudioCycleFolderPath) { action = value => { systemSound.AudioCycleFolderPath = value; }; }
        else if (textBox == TextBoxAudioCycleSongPath) { action = value => { systemSound.AudioCycleSongPath = value; }; }
        else if (textBox == TextBoxAudioCycleOptionPath) { action = value => { systemSound.AudioCycleOptionPath = value; }; }
        else if (textBox == TextBoxAudioSelectOkPath) { action = value => { systemSound.AudioSelectOkPath = value; }; }
        else if (textBox == TextBoxAudioSelectBackPath) { action = value => { systemSound.AudioSelectBackPath = value; }; }
        else if (textBox == TextBoxAudioSelectDeniedPath) { action = value => { systemSound.AudioSelectDeniedPath = value; }; }
        else if (textBox == TextBoxAudioSelectDecidePath) { action = value => { systemSound.AudioSelectDecidePath = value; }; }
        else if (textBox == TextBoxAudioSelectPreviewSongPath) { action = value => { systemSound.AudioSelectPreviewSongPath = value; }; }
        else if (textBox == TextBoxAudioSelectStartSongPath) { action = value => { systemSound.AudioSelectStartSongPath = value; }; }
        else if (textBox == TextBoxAudioSelectStartSongAltPath) { action = value => { systemSound.AudioSelectStartSongAltPath = value; }; }
        else if (textBox == TextBoxAudioFavoriteAddPath) { action = value => { systemSound.AudioFavoriteAddPath = value; }; }
        else if (textBox == TextBoxAudioFavoriteRemovePath) { action = value => { systemSound.AudioFavoriteRemovePath = value; }; }
        else if (textBox == TextBoxAudioLevelUpCountPath) { action = value => { systemSound.AudioLevelUpCountPath = value; }; }
        else if (textBox == TextBoxAudioLevelUpCountEndPath) { action = value => { systemSound.AudioLevelUpCountEndPath = value; }; }
        else if (textBox == TextBoxAudioGateCountPath) { action = value => { systemSound.AudioGateCountPath = value; }; }
        else if (textBox == TextBoxAudioGateCountEndPath) { action = value => { systemSound.AudioGateCountEndPath = value; }; }
        else if (textBox == TextBoxAudioItemGetPath) { action = value => { systemSound.AudioItemGetPath = value; }; }
        else if (textBox == TextBoxAudioStageUpClearPath) { action = value => { systemSound.AudioStageUpClearPath = value; }; }
        else if (textBox == TextBoxAudioResultScoreCountPath) { action = value => { systemSound.AudioResultScoreCountPath = value; }; }
        else if (textBox == TextBoxAudioResultScoreCountEndPath) { action = value => { systemSound.AudioResultScoreCountEndPath = value; }; }
        else if (textBox == TextBoxAudioResultRateBadPath) { action = value => { systemSound.AudioResultRateBadPath = value; }; }
        else if (textBox == TextBoxAudioResultRateGoodPath) { action = value => { systemSound.AudioResultRateGoodPath = value; }; }
        else if (textBox == TextBoxAudioRhythmGameReadyPath) { action = value => { systemSound.AudioRhythmGameReadyPath = value; }; }
        else if (textBox == TextBoxAudioRhythmGameFailPath) { action = value => { systemSound.AudioRhythmGameFailPath = value; }; }
        else if (textBox == TextBoxAudioRhythmGameClearPath) { action = value => { systemSound.AudioRhythmGameClearPath = value; }; }
        else if (textBox == TextBoxAudioRhythmGameSpecialClearPath) { action = value => { systemSound.AudioRhythmGameSpecialClearPath = value; }; }
        else if (textBox == TextBoxAudioTimerWarningPath) { action = value => { systemSound.AudioTimerWarningPath = value; }; }
        else if (textBox == TextBoxAudioTextboxAppearPath) { action = value => { systemSound.AudioTextboxAppearPath = value; }; }
        else if (textBox == TextBoxAudioWindmillSwitchPath) { action = value => { systemSound.AudioWindmillSwitchPath = value; }; }
        
        if (action == null) return;

        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(action, oldValue, newValue));
    }

    private async void ButtonPickFile_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (blockEvents) return;
            if (sender is not Button button) return;
            if (CosmeticSystem.CosmeticItem is not SystemSound systemSound) return;

            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            string? oldAbsolutePath = null;
            string? oldLocalPath = null;

            if (button == ButtonAudioAlertBadPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.AlertBad];
                oldLocalPath = systemSound.AudioAlertBadPath;
            }
            else if (button == ButtonAudioAlertGoodPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.AlertGood];
                oldLocalPath = systemSound.AudioAlertGoodPath;
            }
            else if (button == ButtonAudioLoginPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.Login];
                oldLocalPath = systemSound.AudioLoginPath;
            }
            else if (button == ButtonAudioLoginCardSuccessPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.LoginCardSuccess];
                oldLocalPath = systemSound.AudioLoginCardSuccessPath;
            }
            else if (button == ButtonAudioLoginCardErrorPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.LoginCardError];
                oldLocalPath = systemSound.AudioLoginCardErrorPath;
            }
            else if (button == ButtonAudioCycleModePath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.CycleMode];
                oldLocalPath = systemSound.AudioCycleModePath;
            }
            else if (button == ButtonAudioCycleFolderPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.CycleFolder];
                oldLocalPath = systemSound.AudioCycleFolderPath;
            }
            else if (button == ButtonAudioCycleSongPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.CycleSong];
                oldLocalPath = systemSound.AudioCycleSongPath;
            }
            else if (button == ButtonAudioCycleOptionPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.CycleOption];
                oldLocalPath = systemSound.AudioCycleOptionPath;
            }
            else if (button == ButtonAudioSelectOkPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectOk];
                oldLocalPath = systemSound.AudioSelectOkPath;
            }
            else if (button == ButtonAudioSelectBackPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectBack];
                oldLocalPath = systemSound.AudioSelectBackPath;
            }
            else if (button == ButtonAudioSelectDeniedPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectDenied];
                oldLocalPath = systemSound.AudioSelectDeniedPath;
            }
            else if (button == ButtonAudioSelectDecidePath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectDecide];
                oldLocalPath = systemSound.AudioSelectDecidePath;
            }
            else if (button == ButtonAudioSelectPreviewSongPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectPreviewSong];
                oldLocalPath = systemSound.AudioSelectPreviewSongPath;
            }
            else if (button == ButtonAudioSelectStartSongPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectStartSong];
                oldLocalPath = systemSound.AudioSelectStartSongPath;
            }
            else if (button == ButtonAudioSelectStartSongAltPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.SelectStartSongAlt];
                oldLocalPath = systemSound.AudioSelectStartSongAltPath;
            }
            else if (button == ButtonAudioFavoriteAddPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.FavoriteAdd];
                oldLocalPath = systemSound.AudioFavoriteAddPath;
            }
            else if (button == ButtonAudioFavoriteRemovePath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.FavoriteRemove];
                oldLocalPath = systemSound.AudioFavoriteRemovePath;
            }
            else if (button == ButtonAudioLevelUpCountPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.LevelUpCount];
                oldLocalPath = systemSound.AudioLevelUpCountPath;
            }
            else if (button == ButtonAudioLevelUpCountEndPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.LevelUpCountEnd];
                oldLocalPath = systemSound.AudioLevelUpCountEndPath;
            }
            else if (button == ButtonAudioGateCountPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.GateCount];
                oldLocalPath = systemSound.AudioGateCountPath;
            }
            else if (button == ButtonAudioGateCountEndPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.GateCountEnd];
                oldLocalPath = systemSound.AudioGateCountEndPath;
            }
            else if (button == ButtonAudioItemGetPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.ItemGet];
                oldLocalPath = systemSound.AudioItemGetPath;
            }
            else if (button == ButtonAudioStageUpClearPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.StageUpClear];
                oldLocalPath = systemSound.AudioStageUpClearPath;
            }
            else if (button == ButtonAudioResultScoreCountPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.ResultScoreCount];
                oldLocalPath = systemSound.AudioResultScoreCountPath;
            }
            else if (button == ButtonAudioResultScoreCountEndPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.ResultScoreCountEnd];
                oldLocalPath = systemSound.AudioResultScoreCountEndPath;
            }
            else if (button == ButtonAudioResultRateBadPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.ResultRateBad];
                oldLocalPath = systemSound.AudioResultRateBadPath;
            }
            else if (button == ButtonAudioResultRateGoodPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.ResultRateGood];
                oldLocalPath = systemSound.AudioResultRateGoodPath;
            }
            else if (button == ButtonAudioRhythmGameReadyPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.RhythmGameReady];
                oldLocalPath = systemSound.AudioRhythmGameReadyPath;
            }
            else if (button == ButtonAudioRhythmGameFailPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.RhythmGameFail];
                oldLocalPath = systemSound.AudioRhythmGameFailPath;
            }
            else if (button == ButtonAudioRhythmGameClearPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.RhythmGameClear];
                oldLocalPath = systemSound.AudioRhythmGameClearPath;
            }
            else if (button == ButtonAudioRhythmGameSpecialClearPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.RhythmGameSpecialClear];
                oldLocalPath = systemSound.AudioRhythmGameSpecialClearPath;
            }
            else if (button == ButtonAudioTimerWarningPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.TimerWarning];
                oldLocalPath = systemSound.AudioTimerWarningPath;
            }
            else if (button == ButtonAudioTextboxAppearPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.TextboxAppear];
                oldLocalPath = systemSound.AudioTextboxAppearPath;
            }
            else if (button == ButtonAudioWindmillSwitchPath)
            {
                oldAbsolutePath = systemSound[SystemSoundType.WindmillSwitch];
                oldLocalPath = systemSound.AudioWindmillSwitchPath;
            }

            if (oldAbsolutePath == null) return;
            if (oldLocalPath == null) return;
            
            // Open file picker.
            IReadOnlyList<IStorageFile> files = await topLevel.StorageProvider.OpenFilePickerAsync(new()
            {
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new("Audio Files")
                    {
                        Patterns = ["*.wav", "*.mp3", "*.ogg", "*.flac"],
                    },
                ],
            });
            if (files.Count != 1) return;

            if (oldAbsolutePath == files[0].Path.LocalPath)
            {
                // Refresh UI in case the file changed, but don't push unnecessary operation.
                CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
                return;
            }

            Action<string>? action = null;
            if (button == ButtonAudioAlertBadPath) { action = value => { systemSound.AudioAlertBadPath = value; }; }
            else if (button == ButtonAudioAlertGoodPath) { action = value => { systemSound.AudioAlertGoodPath = value; }; }
            else if (button == ButtonAudioLoginPath) { action = value => { systemSound.AudioLoginPath = value; }; }
            else if (button == ButtonAudioLoginCardSuccessPath) { action = value => { systemSound.AudioLoginCardSuccessPath = value; }; }
            else if (button == ButtonAudioLoginCardErrorPath) { action = value => { systemSound.AudioLoginCardErrorPath = value; }; }
            else if (button == ButtonAudioCycleModePath) { action = value => { systemSound.AudioCycleModePath = value; }; }
            else if (button == ButtonAudioCycleFolderPath) { action = value => { systemSound.AudioCycleFolderPath = value; }; }
            else if (button == ButtonAudioCycleSongPath) { action = value => { systemSound.AudioCycleSongPath = value; }; }
            else if (button == ButtonAudioCycleOptionPath) { action = value => { systemSound.AudioCycleOptionPath = value; }; }
            else if (button == ButtonAudioSelectOkPath) { action = value => { systemSound.AudioSelectOkPath = value; }; }
            else if (button == ButtonAudioSelectBackPath) { action = value => { systemSound.AudioSelectBackPath = value; }; }
            else if (button == ButtonAudioSelectDeniedPath) { action = value => { systemSound.AudioSelectDeniedPath = value; }; }
            else if (button == ButtonAudioSelectDecidePath) { action = value => { systemSound.AudioSelectDecidePath = value; }; }
            else if (button == ButtonAudioSelectPreviewSongPath) { action = value => { systemSound.AudioSelectPreviewSongPath = value; }; }
            else if (button == ButtonAudioSelectStartSongPath) { action = value => { systemSound.AudioSelectStartSongPath = value; }; }
            else if (button == ButtonAudioSelectStartSongAltPath) { action = value => { systemSound.AudioSelectStartSongAltPath = value; }; }
            else if (button == ButtonAudioFavoriteAddPath) { action = value => { systemSound.AudioFavoriteAddPath = value; }; }
            else if (button == ButtonAudioFavoriteRemovePath) { action = value => { systemSound.AudioFavoriteRemovePath = value; }; }
            else if (button == ButtonAudioLevelUpCountPath) { action = value => { systemSound.AudioLevelUpCountPath = value; }; }
            else if (button == ButtonAudioLevelUpCountEndPath) { action = value => { systemSound.AudioLevelUpCountEndPath = value; }; }
            else if (button == ButtonAudioGateCountPath) { action = value => { systemSound.AudioGateCountPath = value; }; }
            else if (button == ButtonAudioGateCountEndPath) { action = value => { systemSound.AudioGateCountEndPath = value; }; }
            else if (button == ButtonAudioItemGetPath) { action = value => { systemSound.AudioItemGetPath = value; }; }
            else if (button == ButtonAudioStageUpClearPath) { action = value => { systemSound.AudioStageUpClearPath = value; }; }
            else if (button == ButtonAudioResultScoreCountPath) { action = value => { systemSound.AudioResultScoreCountPath = value; }; }
            else if (button == ButtonAudioResultScoreCountEndPath) { action = value => { systemSound.AudioResultScoreCountEndPath = value; }; }
            else if (button == ButtonAudioResultRateBadPath) { action = value => { systemSound.AudioResultRateBadPath = value; }; }
            else if (button == ButtonAudioResultRateGoodPath) { action = value => { systemSound.AudioResultRateGoodPath = value; }; }
            else if (button == ButtonAudioRhythmGameReadyPath) { action = value => { systemSound.AudioRhythmGameReadyPath = value; }; }
            else if (button == ButtonAudioRhythmGameFailPath) { action = value => { systemSound.AudioRhythmGameFailPath = value; }; }
            else if (button == ButtonAudioRhythmGameClearPath) { action = value => { systemSound.AudioRhythmGameClearPath = value; }; }
            else if (button == ButtonAudioRhythmGameSpecialClearPath) { action = value => { systemSound.AudioRhythmGameSpecialClearPath = value; }; }
            else if (button == ButtonAudioTimerWarningPath) { action = value => { systemSound.AudioTimerWarningPath = value; }; }
            else if (button == ButtonAudioTextboxAppearPath) { action = value => { systemSound.AudioTextboxAppearPath = value; }; }
            else if (button == ButtonAudioWindmillSwitchPath) { action = value => { systemSound.AudioWindmillSwitchPath = value; }; }
            
            if (action == null) return;
            
            if (systemSound.AbsoluteSourcePath == "")
            {
                // Define new source path.
                string newSourcePath = Path.Combine(Path.GetDirectoryName(files[0].Path.LocalPath) ?? "", $"system_music{SaturnFileExtensionList.SaturnContentFile}");

                GenericEditOperation<string> op0 = new(value => { systemSound.AbsoluteSourcePath = value; }, systemSound.AbsoluteSourcePath, newSourcePath);
                GenericEditOperation<string> op1 = new(action, oldLocalPath, Path.GetFileName(files[0].Path.LocalPath));

                UndoRedoSystem.CosmeticBranch.Push(new CompositeOperation([op0, op1]));
            }
            else
            {
                // Use existing root directory.
                string rootDirectoryPath = Path.GetDirectoryName(systemSound.AbsoluteSourcePath) ?? "";
                string filePath = files[0].Path.LocalPath;
    
                // Prompt user to move or copy the selected file if it's not in the root directory yet.
                (bool, string) result = await MainWindow.PromptFileMoveAndOverwrite(rootDirectoryPath, filePath);
                if (!result.Item1) return;

                UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(action, oldLocalPath, result.Item2));
            }
        }
        catch (Exception ex)
        {
            // don't throw
            LoggingSystem.WriteSessionLog(ex.ToString());
        }
    }
#endregion UI Event Handlers
}
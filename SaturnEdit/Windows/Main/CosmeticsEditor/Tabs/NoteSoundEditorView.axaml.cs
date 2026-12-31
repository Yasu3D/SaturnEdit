using System;
using System.Collections.Generic;
using System.Globalization;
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

public partial class NoteSoundEditorView : UserControl
{
    public NoteSoundEditorView()
    {
        InitializeComponent();
    }

    private bool blockEvents = false;
    
#region System Event Handlers
    private void CosmeticBranch_OnOperationHistoryChanged(object? sender, EventArgs e)
    {
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;
        Dispatcher.UIThread.Post(() =>
        {
            blockEvents = true;

            TextBoxArtist.Text = noteSound.Artist;

            TextBoxAudioClickPath.Text = noteSound.AudioClickPath;
            TextBoxAudioGuidePath.Text = noteSound.AudioGuidePath;
            TextBoxAudioTouchMarvelousPath.Text = noteSound.AudioTouchMarvelousPath;
            TextBoxAudioTouchGoodPath.Text = noteSound.AudioTouchGoodPath;
            TextBoxAudioSlideMarvelousPath.Text = noteSound.AudioSlideMarvelousPath;
            TextBoxAudioSlideGoodPath.Text = noteSound.AudioSlideGoodPath;
            TextBoxAudioSnapMarvelousPath.Text = noteSound.AudioSnapMarvelousPath;
            TextBoxAudioSnapGoodPath.Text = noteSound.AudioSnapGoodPath;
            TextBoxAudioHoldMarvelousPath.Text = noteSound.AudioHoldMarvelousPath;
            TextBoxAudioHoldGoodPath.Text = noteSound.AudioHoldGoodPath;
            TextBoxAudioHoldSurfaceMarvelousPath.Text = noteSound.AudioHoldSurfaceMarvelousPath;
            TextBoxAudioHoldSurfaceGoodPath.Text = noteSound.AudioHoldSurfaceGoodPath;
            TextBoxAudioChainPath.Text = noteSound.AudioChainPath;
            TextBoxAudioBonusMarvelousPath.Text = noteSound.AudioBonusMarvelousPath;
            TextBoxAudioBonusGreatPath.Text = noteSound.AudioBonusGreatPath;
            TextBoxAudioRPath.Text = noteSound.AudioRPath;
            TextBoxAudioDamagePath.Text = noteSound.AudioDamagePath;
            
            IconFileNotFoundWarningAudioClick.IsVisible = noteSound.AudioClickPath != "" && !File.Exists(noteSound.AbsoluteAudioClickPath);
            IconFileNotFoundWarningAudioGuide.IsVisible = noteSound.AudioGuidePath != "" && !File.Exists(noteSound.AbsoluteAudioGuidePath);
            IconFileNotFoundWarningAudioTouchMarvelous.IsVisible = noteSound.AudioTouchMarvelousPath != "" && !File.Exists(noteSound.AbsoluteAudioTouchMarvelousPath);
            IconFileNotFoundWarningAudioTouchGood.IsVisible = noteSound.AudioTouchGoodPath != "" && !File.Exists(noteSound.AbsoluteAudioTouchGoodPath);
            IconFileNotFoundWarningAudioSlideMarvelous.IsVisible = noteSound.AudioSlideMarvelousPath != "" && !File.Exists(noteSound.AbsoluteAudioSlideMarvelousPath);
            IconFileNotFoundWarningAudioSlideGood.IsVisible = noteSound.AudioSlideGoodPath != "" && !File.Exists(noteSound.AbsoluteAudioSlideGoodPath);
            IconFileNotFoundWarningAudioSnapMarvelous.IsVisible = noteSound.AudioSnapMarvelousPath != "" && !File.Exists(noteSound.AbsoluteAudioSnapMarvelousPath);
            IconFileNotFoundWarningAudioSnapGood.IsVisible = noteSound.AudioSnapGoodPath != "" && !File.Exists(noteSound.AbsoluteAudioSnapGoodPath);
            IconFileNotFoundWarningAudioHoldMarvelous.IsVisible = noteSound.AudioHoldMarvelousPath != "" && !File.Exists(noteSound.AbsoluteAudioHoldMarvelousPath);
            IconFileNotFoundWarningAudioHoldGood.IsVisible = noteSound.AudioHoldGoodPath != "" && !File.Exists(noteSound.AbsoluteAudioHoldGoodPath);
            IconFileNotFoundWarningAudioHold.IsVisible = noteSound.AudioHoldSurfaceMarvelousPath != "" && !File.Exists(noteSound.AbsoluteAudioHoldSurfaceMarvelousPath);
            IconFileNotFoundWarningAudioHoldSurfaceGood.IsVisible = noteSound.AudioHoldSurfaceGoodPath != "" && !File.Exists(noteSound.AbsoluteAudioHoldSurfaceGoodPath);
            IconFileNotFoundWarningAudioChain.IsVisible = noteSound.AudioChainPath != "" && !File.Exists(noteSound.AbsoluteAudioChainPath);
            IconFileNotFoundWarningAudioBonusMarvelous.IsVisible = noteSound.AudioBonusMarvelousPath != "" && !File.Exists(noteSound.AbsoluteAudioBonusMarvelousPath);
            IconFileNotFoundWarningAudioBonusGreat.IsVisible = noteSound.AudioBonusGreatPath != "" && !File.Exists(noteSound.AbsoluteAudioBonusGreatPath);
            IconFileNotFoundWarningAudioR.IsVisible = noteSound.AudioRPath != "" && !File.Exists(noteSound.AbsoluteAudioRPath);
            IconFileNotFoundWarningAudioDamage.IsVisible = noteSound.AudioDamagePath != "" && !File.Exists(noteSound.AbsoluteAudioDamagePath);

            TextBoxHoldSurfaceMarvelousLoopStartTime.Text   = (0.001f * noteSound.HoldMarvelousLoopBeginTime).ToString("0.000000", CultureInfo.InvariantCulture);
            TextBoxHoldSurfaceMarvelousLoopEndTime.Text     = (0.001f * noteSound.HoldMarvelousLoopEndTime).ToString("0.000000", CultureInfo.InvariantCulture);
            TextBoxHoldSurfaceGoodLoopStartTime.Text = (0.001f * noteSound.HoldGoodLoopBeginTime).ToString("0.000000", CultureInfo.InvariantCulture);
            TextBoxHoldSurfaceGoodLoopEndTime.Text   = (0.001f * noteSound.HoldGoodLoopEndTime).ToString("0.000000", CultureInfo.InvariantCulture);
            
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
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;
        
        string oldValue = noteSound.Artist;
        string newValue = textBox.Text ?? "";
        if (oldValue == newValue)
        {
            // Refresh UI in case the file changed, but don't push unnecessary operation.
            CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
            return;
        }
        
        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(value => { noteSound.Artist = value; }, oldValue, newValue));
    }
    
    private void TextBoxPath_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (sender is not TextBox textBox) return;
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;
        
        string oldValue = "";
        if      (textBox == TextBoxAudioTouchMarvelousPath)       { oldValue = noteSound.AudioTouchMarvelousPath; }
        else if (textBox == TextBoxAudioClickPath)                { oldValue = noteSound.AudioClickPath; }
        else if (textBox == TextBoxAudioGuidePath)                { oldValue = noteSound.AudioGuidePath; }
        else if (textBox == TextBoxAudioTouchGoodPath)            { oldValue = noteSound.AudioTouchGoodPath; }
        else if (textBox == TextBoxAudioSlideMarvelousPath)       { oldValue = noteSound.AudioSlideMarvelousPath; }
        else if (textBox == TextBoxAudioSlideGoodPath)            { oldValue = noteSound.AudioSlideGoodPath; }
        else if (textBox == TextBoxAudioSnapMarvelousPath)        { oldValue = noteSound.AudioSnapMarvelousPath; }
        else if (textBox == TextBoxAudioSnapGoodPath)             { oldValue = noteSound.AudioSnapGoodPath; }
        else if (textBox == TextBoxAudioHoldMarvelousPath)        { oldValue = noteSound.AudioHoldMarvelousPath; }
        else if (textBox == TextBoxAudioHoldGoodPath)             { oldValue = noteSound.AudioHoldGoodPath; }
        else if (textBox == TextBoxAudioHoldSurfaceMarvelousPath) { oldValue = noteSound.AudioHoldSurfaceMarvelousPath; }
        else if (textBox == TextBoxAudioHoldSurfaceGoodPath)      { oldValue = noteSound.AudioHoldSurfaceGoodPath; }
        else if (textBox == TextBoxAudioChainPath)                { oldValue = noteSound.AudioChainPath; }
        else if (textBox == TextBoxAudioBonusMarvelousPath)       { oldValue = noteSound.AudioBonusMarvelousPath; }
        else if (textBox == TextBoxAudioBonusGreatPath)           { oldValue = noteSound.AudioBonusGreatPath; }
        else if (textBox == TextBoxAudioRPath)                    { oldValue = noteSound.AudioRPath; }
        else if (textBox == TextBoxAudioDamagePath)               { oldValue = noteSound.AudioDamagePath; }
                
        string newValue = textBox.Text ?? "";
        if (oldValue == newValue)
        {
            // Refresh UI in case the file changed, but don't push unnecessary operation.
            CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
            return;
        }

        Action<string>? action = null;
        if      (textBox == TextBoxAudioTouchMarvelousPath)       { action = value => { noteSound.AudioTouchMarvelousPath = value; }; }
        else if (textBox == TextBoxAudioClickPath)                { action = value => { noteSound.AudioClickPath = value; }; }
        else if (textBox == TextBoxAudioGuidePath)                { action = value => { noteSound.AudioGuidePath = value; }; }
        else if (textBox == TextBoxAudioTouchGoodPath)            { action = value => { noteSound.AudioTouchGoodPath = value; }; }
        else if (textBox == TextBoxAudioSlideMarvelousPath)       { action = value => { noteSound.AudioSlideMarvelousPath = value; }; }
        else if (textBox == TextBoxAudioSlideGoodPath)            { action = value => { noteSound.AudioSlideGoodPath = value; }; }
        else if (textBox == TextBoxAudioSnapMarvelousPath)        { action = value => { noteSound.AudioSnapMarvelousPath = value; }; }
        else if (textBox == TextBoxAudioSnapGoodPath)             { action = value => { noteSound.AudioSnapGoodPath = value; }; }
        else if (textBox == TextBoxAudioHoldMarvelousPath)        { action = value => { noteSound.AudioHoldMarvelousPath = value; }; }
        else if (textBox == TextBoxAudioHoldGoodPath)             { action = value => { noteSound.AudioHoldGoodPath = value; }; }
        else if (textBox == TextBoxAudioHoldSurfaceMarvelousPath) { action = value => { noteSound.AudioHoldSurfaceMarvelousPath = value; }; }
        else if (textBox == TextBoxAudioHoldSurfaceGoodPath)      { action = value => { noteSound.AudioHoldSurfaceGoodPath = value; }; }
        else if (textBox == TextBoxAudioChainPath)                { action = value => { noteSound.AudioChainPath = value; }; }
        else if (textBox == TextBoxAudioBonusMarvelousPath)       { action = value => { noteSound.AudioBonusMarvelousPath = value; }; }
        else if (textBox == TextBoxAudioBonusGreatPath)           { action = value => { noteSound.AudioBonusGreatPath = value; }; }
        else if (textBox == TextBoxAudioRPath)                    { action = value => { noteSound.AudioRPath = value; }; }
        else if (textBox == TextBoxAudioDamagePath)               { action = value => { noteSound.AudioDamagePath = value; }; }

        if (action == null) return;
        
        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(action, oldValue, newValue));
    }

    private async void ButtonPickFile_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (blockEvents) return;
            if (sender is not Button button) return;
            if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;
            
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            string? oldAbsolutePath = null;
            string? oldLocalPath = null;
            if (button == ButtonAudioTouchMarvelousPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioTouchMarvelousPath;
                oldLocalPath = noteSound.AudioTouchMarvelousPath;
            }
            else if (button == ButtonAudioClickPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioClickPath;
                oldLocalPath = noteSound.AudioClickPath;
            }
            else if (button == ButtonAudioGuidePath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioGuidePath;
                oldLocalPath = noteSound.AudioGuidePath;
            }
            else if (button == ButtonAudioTouchGoodPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioTouchGoodPath;
                oldLocalPath = noteSound.AudioTouchGoodPath;
            }
            else if (button == ButtonAudioSlideMarvelousPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioSlideMarvelousPath;
                oldLocalPath = noteSound.AudioSlideMarvelousPath;
            }
            else if (button == ButtonAudioSlideGoodPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioSlideGoodPath;
                oldLocalPath = noteSound.AudioSlideGoodPath;
            }
            else if (button == ButtonAudioSnapMarvelousPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioSnapMarvelousPath;
                oldLocalPath = noteSound.AudioSnapMarvelousPath;
            }
            else if (button == ButtonAudioSnapGoodPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioSnapGoodPath;
                oldLocalPath = noteSound.AudioSnapGoodPath;
            }
            else if (button == ButtonAudioHoldMarvelousPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioHoldMarvelousPath;
                oldLocalPath = noteSound.AudioHoldMarvelousPath;
            }
            else if (button == ButtonAudioHoldGoodPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioHoldGoodPath;
                oldLocalPath = noteSound.AudioHoldGoodPath;
            }
            else if (button == ButtonAudioHoldSurfaceMarvelousPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioHoldSurfaceMarvelousPath;
                oldLocalPath = noteSound.AudioHoldSurfaceMarvelousPath;
            }
            else if (button == ButtonAudioHoldSurfaceGoodPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioHoldSurfaceGoodPath;
                oldLocalPath = noteSound.AudioHoldSurfaceGoodPath;
            }
            else if (button == ButtonAudioChainPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioChainPath;
                oldLocalPath = noteSound.AudioChainPath;
            }
            else if (button == ButtonAudioBonusMarvelousPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioBonusMarvelousPath;
                oldLocalPath = noteSound.AudioBonusMarvelousPath;
            }
            else if (button == ButtonAudioBonusGreatPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioBonusGreatPath;
                oldLocalPath = noteSound.AudioBonusGreatPath;
            }
            else if (button == ButtonAudioRPath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioRPath;
                oldLocalPath = noteSound.AudioRPath;
            }
            else if (button == ButtonAudioDamagePath)
            {
                oldAbsolutePath = noteSound.AbsoluteAudioDamagePath;
                oldLocalPath = noteSound.AudioDamagePath;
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
            if      (button == ButtonAudioTouchMarvelousPath)       { action = value => { noteSound.AudioTouchMarvelousPath = value; }; }
            else if (button == ButtonAudioClickPath)                { action = value => { noteSound.AudioClickPath = value; }; }
            else if (button == ButtonAudioGuidePath)                { action = value => { noteSound.AudioGuidePath = value; }; }
            else if (button == ButtonAudioTouchGoodPath)            { action = value => { noteSound.AudioTouchGoodPath = value; }; }
            else if (button == ButtonAudioSlideMarvelousPath)       { action = value => { noteSound.AudioSlideMarvelousPath = value; }; }
            else if (button == ButtonAudioSlideGoodPath)            { action = value => { noteSound.AudioSlideGoodPath = value; }; }
            else if (button == ButtonAudioSnapMarvelousPath)        { action = value => { noteSound.AudioSnapMarvelousPath = value; }; }
            else if (button == ButtonAudioSnapGoodPath)             { action = value => { noteSound.AudioSnapGoodPath = value; }; }
            else if (button == ButtonAudioHoldMarvelousPath)        { action = value => { noteSound.AudioHoldMarvelousPath = value; }; }
            else if (button == ButtonAudioHoldGoodPath)             { action = value => { noteSound.AudioHoldGoodPath = value; }; }
            else if (button == ButtonAudioHoldSurfaceMarvelousPath) { action = value => { noteSound.AudioHoldSurfaceMarvelousPath = value; }; }
            else if (button == ButtonAudioHoldSurfaceGoodPath)      { action = value => { noteSound.AudioHoldSurfaceGoodPath = value; }; }
            else if (button == ButtonAudioChainPath)                { action = value => { noteSound.AudioChainPath = value; }; }
            else if (button == ButtonAudioBonusMarvelousPath)       { action = value => { noteSound.AudioBonusMarvelousPath = value; }; }
            else if (button == ButtonAudioBonusGreatPath)           { action = value => { noteSound.AudioBonusGreatPath = value; }; }
            else if (button == ButtonAudioRPath)                    { action = value => { noteSound.AudioRPath = value; }; }
            else if (button == ButtonAudioDamagePath)               { action = value => { noteSound.AudioDamagePath = value; }; }

            if (action == null) return;
            
            if (noteSound.AbsoluteSourcePath == "")
            {
                // Define new source path.
                string newSourcePath = Path.Combine(Path.GetDirectoryName(files[0].Path.LocalPath) ?? "", $"note_sound{SaturnFileExtensionList.SaturnContentFile}");
                
                GenericEditOperation<string> op0 = new(value => { noteSound.AbsoluteSourcePath = value; }, noteSound.AbsoluteSourcePath, newSourcePath);
                GenericEditOperation<string> op1 = new(action, oldLocalPath, Path.GetFileName(files[0].Path.LocalPath));
                
                UndoRedoSystem.CosmeticBranch.Push(new CompositeOperation([op0, op1]));
            }
            else
            {
                // Use existing root directory.
                string rootDirectoryPath = Path.GetDirectoryName(noteSound.AbsoluteSourcePath) ?? "";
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
    
    private void TextBoxHoldSurfaceMarvelousLoopStartTime_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (TextBoxHoldSurfaceMarvelousLoopStartTime == null) return;
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;

        try
        {
            float oldValue = noteSound.HoldMarvelousLoopBeginTime;
            float newValue = 1000 * Convert.ToSingle(TextBoxHoldSurfaceMarvelousLoopStartTime.Text ?? "", CultureInfo.InvariantCulture);
            if (oldValue == newValue) return;

            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldMarvelousLoopBeginTime = value; }, oldValue, newValue));
        }
        catch (Exception ex)
        {
            // Reset Value
            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldMarvelousLoopBeginTime = value; }, noteSound.HoldMarvelousLoopBeginTime, 0));

            if (ex is not (FormatException or OverflowException))
            {
                LoggingSystem.WriteSessionLog(ex.ToString());
            }
        }
    }

    private void TextBoxHoldSurfaceMarvelousLoopEndTime_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (TextBoxHoldSurfaceMarvelousLoopEndTime == null) return;
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;

        try
        {
            float oldValue = noteSound.HoldMarvelousLoopEndTime;
            float newValue = 1000 * Convert.ToSingle(TextBoxHoldSurfaceMarvelousLoopEndTime.Text ?? "", CultureInfo.InvariantCulture);
            if (oldValue == newValue) return;

            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldMarvelousLoopEndTime = value; }, oldValue, newValue));
        }
        catch (Exception ex)
        {
            // Reset Value
            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldMarvelousLoopEndTime = value; }, noteSound.HoldMarvelousLoopEndTime, 0));

            if (ex is not (FormatException or OverflowException))
            {
                LoggingSystem.WriteSessionLog(ex.ToString());
            }
        }
    }

    private void TextBoxHoldSurfaceGoodLoopStartTime_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (TextBoxHoldSurfaceGoodLoopStartTime == null) return;
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;

        try
        {
            float oldValue = noteSound.HoldGoodLoopBeginTime;
            float newValue = 1000 * Convert.ToSingle(TextBoxHoldSurfaceGoodLoopStartTime.Text ?? "", CultureInfo.InvariantCulture);
            if (oldValue == newValue) return;

            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldGoodLoopBeginTime = value; }, oldValue, newValue));
        }
        catch (Exception ex)
        {
            // Reset Value
            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldGoodLoopBeginTime = value; }, noteSound.HoldGoodLoopBeginTime, 0));

            if (ex is not (FormatException or OverflowException))
            {
                LoggingSystem.WriteSessionLog(ex.ToString());
            }
        }
    }

    private void TextBoxHoldSurfaceGoodLoopEndTime_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (TextBoxHoldSurfaceGoodLoopEndTime == null) return;
        if (CosmeticSystem.CosmeticItem is not NoteSound noteSound) return;

        try
        {
            float oldValue = noteSound.HoldGoodLoopEndTime;
            float newValue = 1000 * Convert.ToSingle(TextBoxHoldSurfaceGoodLoopEndTime.Text ?? "", CultureInfo.InvariantCulture);
            if (oldValue == newValue) return;

            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldGoodLoopEndTime = value; }, oldValue, newValue));
        }
        catch (Exception ex)
        {
            // Reset Value
            UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<float>(value => { noteSound.HoldGoodLoopEndTime = value; }, noteSound.HoldGoodLoopEndTime, 0));

            if (ex is not (FormatException or OverflowException))
            {
                LoggingSystem.WriteSessionLog(ex.ToString());
            }
        }
    }
#endregion UI Event Handlers
}
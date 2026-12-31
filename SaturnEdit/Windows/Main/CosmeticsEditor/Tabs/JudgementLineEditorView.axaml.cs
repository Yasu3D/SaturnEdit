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
using SaturnEdit.Controls;
using SaturnEdit.Systems;
using SaturnEdit.UndoRedo;
using SaturnEdit.UndoRedo.GenericOperations;

namespace SaturnEdit.Windows.Main.CosmeticsEditor.Tabs;

public partial class JudgementLineColorEditorView : UserControl
{
    public JudgementLineColorEditorView()
    {
        InitializeComponent();
    }

    private bool blockEvents = false;
    
#region System Event Handlers
    private void CosmeticBranch_OnOperationHistoryChanged(object? sender, EventArgs e)
    {
        if (CosmeticSystem.CosmeticItem is not JudgementLineColor judgementLineColor) return;
        Dispatcher.UIThread.Post(() =>
        {
            blockEvents = true;
            
            TextBoxJudgementLineColorImagePath.Text = judgementLineColor.ImagePath;
            
            TextBoxSessionInfoColor.Text = $"{judgementLineColor.SessionInfoColor - 0xFF000000:X6}";
            TextBoxTopDisplayLabelColor.Text = $"{judgementLineColor.TopDisplayLabelColor - 0xFF000000:X6}";
            TextBoxTopDisplayValueAboveBestColor.Text = $"{judgementLineColor.TopDisplayValueAboveBestColor - 0xFF000000:X6}";
            TextBoxTopDisplayValueBelowBestColor.Text = $"{judgementLineColor.TopDisplayValueBelowBestColor - 0xFF000000:X6}";
            TextBoxTitleColor.Text = $"{judgementLineColor.TitleColor - 0xFF000000:X6}";
            
            ColorPickerSessionInfoColor.Color = judgementLineColor.SessionInfoColor;
            ColorPickerTopDisplayLabelColor.Color = judgementLineColor.TopDisplayLabelColor;
            ColorPickerTopDisplayValueAboveBestColor.Color = judgementLineColor.TopDisplayValueAboveBestColor;
            ColorPickerTopDisplayValueBelowBestColor.Color = judgementLineColor.TopDisplayValueBelowBestColor;
            ColorPickerTitleColor.Color = judgementLineColor.TitleColor;
            
            bool judgementLineColorExists = File.Exists(judgementLineColor.AbsoluteImagePath);
            IconFileNotFoundWarning.IsVisible = judgementLineColor.AbsoluteImagePath != "" && !judgementLineColorExists;
            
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

    private void TextBoxJudgementLineColorImagePath_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (CosmeticSystem.CosmeticItem is not JudgementLineColor judgementLineColor) return;
        
        string oldValue = judgementLineColor.ImagePath;
        string newValue = TextBoxJudgementLineColorImagePath.Text ?? "";
        if (oldValue == newValue)
        {
            // Refresh UI in case the file changed, but don't push unnecessary operation.
            CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
            return;
        }
        
        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(value => { judgementLineColor.ImagePath = value; }, oldValue, newValue));
    }

    private async void ButtonPickJudgementLineColorFile_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (blockEvents) return;
            if (CosmeticSystem.CosmeticItem is not JudgementLineColor judgementLineColor) return;
            
            TopLevel? topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;
            
            // Open file picker.
            IReadOnlyList<IStorageFile> files = await topLevel.StorageProvider.OpenFilePickerAsync(new()
            {
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new("Image Files")
                    {
                        Patterns = ["*.png", "*.jpeg*", "*.jpg"],
                    },
                ],
            });
            if (files.Count != 1) return;
            
            if (judgementLineColor.AbsoluteImagePath == files[0].Path.LocalPath)
            {
                // Refresh UI in case the file changed, but don't push unnecessary operation.
                CosmeticBranch_OnOperationHistoryChanged(null, EventArgs.Empty);
                return;
            }
            
            if (judgementLineColor.AbsoluteSourcePath == "")
            {
                // Define new source path.
                string newSourcePath = Path.Combine(Path.GetDirectoryName(files[0].Path.LocalPath) ?? "", $"judgement_line_color{SaturnFileExtensionList.SaturnContentFile}");

                GenericEditOperation<string> op0 = new(value => { judgementLineColor.AbsoluteSourcePath = value; }, judgementLineColor.AbsoluteSourcePath, newSourcePath);
                GenericEditOperation<string> op1 = new(value => { judgementLineColor.ImagePath = value; }, judgementLineColor.ImagePath, Path.GetFileName(files[0].Path.LocalPath));
                
                UndoRedoSystem.CosmeticBranch.Push(new CompositeOperation([op0, op1]));
            }
            else
            {
                // Use existing root directory.
                string rootDirectoryPath = Path.GetDirectoryName(judgementLineColor.AbsoluteSourcePath) ?? "";
                string filePath = files[0].Path.LocalPath;
    
                // Prompt user to move or copy the selected file if it's not in the root directory yet.
                (bool, string) result = await MainWindow.PromptFileMoveAndOverwrite(rootDirectoryPath, filePath);
                if (!result.Item1) return;

                UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<string>(value => { judgementLineColor.ImagePath = value; }, judgementLineColor.ImagePath, result.Item2));
            }
        }
        catch (Exception ex)
        {
            // don't throw
            LoggingSystem.WriteSessionLog(ex.ToString());
        }
    }
    
    private void TextBoxColor_OnLostFocus(object? sender, RoutedEventArgs e)
    {
        if (blockEvents) return;
        if (sender is not TextBox textBox) return;
        if (CosmeticSystem.CosmeticItem is not JudgementLineColor judgementLineColor) return;

        uint oldValue = 0xFFFFFFFF;
        if      (textBox == TextBoxSessionInfoColor) { oldValue = judgementLineColor.SessionInfoColor; }
        else if (textBox == TextBoxTopDisplayLabelColor) { oldValue = judgementLineColor.TopDisplayLabelColor; }
        else if (textBox == TextBoxTopDisplayValueAboveBestColor) { oldValue = judgementLineColor.TopDisplayValueAboveBestColor; }
        else if (textBox == TextBoxTopDisplayValueBelowBestColor) { oldValue = judgementLineColor.TopDisplayValueBelowBestColor; }
        else if (textBox == TextBoxTitleColor) { oldValue = judgementLineColor.TitleColor; }
        
        uint newValue = uint.TryParse(textBox.Text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint result) ? result + 0xFF000000 : 0xFFDDDDDD;
        if (oldValue == newValue) return;
        
        Action<uint>? action = null;
        if      (textBox == TextBoxSessionInfoColor) { action = value => { judgementLineColor.SessionInfoColor = value; }; }
        else if (textBox == TextBoxTopDisplayLabelColor) { action = value => { judgementLineColor.TopDisplayLabelColor = value; }; }
        else if (textBox == TextBoxTopDisplayValueAboveBestColor) { action = value => { judgementLineColor.TopDisplayValueAboveBestColor = value; }; }
        else if (textBox == TextBoxTopDisplayValueBelowBestColor) { action = value => { judgementLineColor.TopDisplayValueBelowBestColor = value; }; }
        else if (textBox == TextBoxTitleColor) { action = value => { judgementLineColor.TitleColor = value; }; }
        
        if (action == null) return;
        
        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<uint>(action, oldValue, newValue));
    }
    
    private void ColorPicker_OnColorPickFinished(object? sender, EventArgs e)
    {
        if (blockEvents) return;
        if (sender is not SaturnColorPicker colorPicker) return;
        if (CosmeticSystem.CosmeticItem is not JudgementLineColor judgementLineColor) return;

        uint oldValue = 0xFFFFFFFF;
        if      (colorPicker == ColorPickerSessionInfoColor) { oldValue = judgementLineColor.SessionInfoColor; }
        else if (colorPicker == ColorPickerTopDisplayLabelColor) { oldValue = judgementLineColor.TopDisplayLabelColor; }
        else if (colorPicker == ColorPickerTopDisplayValueAboveBestColor) { oldValue = judgementLineColor.TopDisplayValueAboveBestColor; }
        else if (colorPicker == ColorPickerTopDisplayValueBelowBestColor) { oldValue = judgementLineColor.TopDisplayValueBelowBestColor; }
        else if (colorPicker == ColorPickerTitleColor) { oldValue = judgementLineColor.TitleColor; }

        uint newValue = colorPicker.Color;
        if (oldValue == newValue) return;
        
        Action<uint>? action = null;
        if      (colorPicker == ColorPickerSessionInfoColor) { action = value => { judgementLineColor.SessionInfoColor = value; }; }
        else if (colorPicker == ColorPickerTopDisplayLabelColor) { action = value => { judgementLineColor.TopDisplayLabelColor = value; }; }
        else if (colorPicker == ColorPickerTopDisplayValueAboveBestColor) { action = value => { judgementLineColor.TopDisplayValueAboveBestColor = value; }; }
        else if (colorPicker == ColorPickerTopDisplayValueBelowBestColor) { action = value => { judgementLineColor.TopDisplayValueBelowBestColor = value; }; }
        else if (colorPicker == ColorPickerTitleColor) { action = value => { judgementLineColor.TitleColor = value; }; }
        
        if (action == null) return;
        
        UndoRedoSystem.CosmeticBranch.Push(new GenericEditOperation<uint>(action, oldValue, newValue));
    }
    
    private void ColorPicker_OnColorChanged(object? sender, EventArgs e)
    {
        if (blockEvents) return;
        if (sender is not SaturnColorPicker colorPicker) return;
        
        blockEvents = true;
        
        if      (colorPicker == ColorPickerSessionInfoColor) { TextBoxSessionInfoColor.Text = $"{ColorPickerSessionInfoColor.Color - 0xFF000000:X6}"; }
        else if (colorPicker == ColorPickerTopDisplayLabelColor) { TextBoxTopDisplayLabelColor.Text = $"{ColorPickerTopDisplayLabelColor.Color - 0xFF000000:X6}"; }
        else if (colorPicker == ColorPickerTopDisplayValueAboveBestColor) { TextBoxTopDisplayValueAboveBestColor.Text = $"{ColorPickerTopDisplayValueAboveBestColor.Color - 0xFF000000:X6}"; }
        else if (colorPicker == ColorPickerTopDisplayValueBelowBestColor) { TextBoxTopDisplayValueBelowBestColor.Text = $"{ColorPickerTopDisplayValueBelowBestColor.Color - 0xFF000000:X6}"; }
        else if (colorPicker == ColorPickerTitleColor) { TextBoxTitleColor.Text = $"{ColorPickerTitleColor.Color - 0xFF000000:X6}"; }
        
        blockEvents = false;
    }

#endregion UI Event Handlers
}
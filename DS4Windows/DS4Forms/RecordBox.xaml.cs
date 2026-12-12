/*
DS4Windows
Copyright (C) 2023  Travis Nickles

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;
using Xceed.Wpf.Toolkit;
using DS4WinWPF.DS4Forms.ViewModels;

namespace DS4WinWPF.DS4Forms
{
    /// <summary>
    /// Interaction logic for RecordBox.xaml
    /// </summary>
    public partial class RecordBox : UserControl
    {
        private RecordBoxViewModel recordBoxVM;
        public RecordBoxViewModel RecordBoxVM { get => recordBoxVM; }

        private bool saved;
        public bool Saved { get => saved; }

        public event EventHandler Save;
        public event EventHandler Cancel;

        private ColorPickerWindow colorDialog;
        private readonly DispatcherTimer ds4 = new DispatcherTimer();

        public RecordBox(int deviceNum, DS4Windows.DS4ControlSettings controlSettings, bool shift, bool showscan = true, bool repeatable = true)
        {
            InitializeComponent();

            recordBoxVM = new RecordBoxViewModel(deviceNum, controlSettings, shift, repeatable);
            mouseButtonsPanel.Visibility = Visibility.Hidden;
            extraConPanel.Visibility = Visibility.Hidden;
            macroModeCombo.IsEnabled = repeatable;
            if (!showscan)
            {
                useScanCode.Visibility = Visibility.Collapsed;
            }

            ds4.IsEnabled = false;
            ds4.Tick += Ds4_Tick;
            ds4.Interval = TimeSpan.FromMilliseconds(10);
            DataContext = recordBoxVM;
            SetupLateEvents();
            InitializeAdvancedEditor();
        }

        private void Ds4_Tick(object sender, EventArgs e)
        {
            ds4.Stop();

            recordBoxVM.ProcessDS4Tick();

            if (recordBoxVM.Recording)
            {
                ds4.Start();
            }
        }

        private void SetupLateEvents()
        {
            macroListBox.SelectionChanged += MacroListBox_SelectionChanged;
            recordBoxVM.MacroSteps.CollectionChanged += MacroSteps_CollectionChanged;
            Save += RecordBox_Save;
            Cancel += RecordBox_Cancel;
        }

        private void RecordBox_Cancel(object sender, EventArgs e)
        {
            recordBoxVM.RevertControlsSettings();
            ds4.Stop();
            ds4.Tick -= Ds4_Tick;
        }

        private void RecordBox_Save(object sender, EventArgs e)
        {
            recordBoxVM.RevertControlsSettings();
            ds4.Stop();
            ds4.Tick -= Ds4_Tick;
        }

        private void MacroSteps_CollectionChanged(object sender,
            System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (!recordBoxVM.Recording) RefreshEditorSummary();
            if (recordBoxVM.Recording && e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
            {
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    int count = recordBoxVM.MacroSteps.Count;
                    if (count > 0)
                    {
                        macroListBox.ScrollIntoView(recordBoxVM.MacroSteps[count - 1]);
                    }
                }));
            }
        }

        private void MacroListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!recordBoxVM.Recording && !editorUpdating)
            {
                if (recordBoxVM.MacroStepIndex >= 0 && recordBoxVM.MacroStepIndex < recordBoxVM.MacroSteps.Count)
                {
                    MacroStepItem item = recordBoxVM.MacroSteps[recordBoxVM.MacroStepIndex];
                    recordBtn.Content = $"Record Before {item.Step.Name}";
                }
                else
                {
                    recordBtn.Content = "Record";
                }

                if (recordBoxVM.EditMacroIndex > -1)
                {
                    UpdateDataRevertTemplate();
                }
                RefreshEditorSummary();
            }
        }

        private void MacroListBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!recordBoxVM.Recording)
            {
                recordBtn.Content = "Record";
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (recordBoxVM.EditMacroIndex > -1)
            {
                UpdateDataRevertTemplate();
            }

            saved = true;
            recordBoxVM.ExportMacro();
            DataContext = null;
            Save?.Invoke(this, EventArgs.Empty);
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DataContext = null;
            Cancel?.Invoke(this, EventArgs.Empty);
        }

        private void RecordBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!recordBoxVM.Recording)
            {
                FinishInlineEdit();
                recordingBefore = EditorValues();
                int[] selected = EditorSelection();
                if (replaceRecordingSelection.IsChecked == true && selected.Length > 0)
                {
                    if (selected[selected.Length - 1] - selected[0] + 1 != selected.Length)
                    {
                        System.Windows.MessageBox.Show("Select one contiguous range to replace.");
                        recordingBefore = null;
                        return;
                    }
                    int start = selected[0];
                    var values = recordingBefore.ToList();
                    values.RemoveRange(start, selected.Length);
                    RebuildEditor(values.ToArray(), start < values.Count ? new[] { start } : new int[0]);
                }
            }
            bool recording = recordBoxVM.Recording = !recordBoxVM.Recording;
            if (recording)
            {
                DS4Windows.Program.rootHub.recordingMacro = true;
                recordBtn.Content = "Stop";
                if (recordBoxVM.MacroStepIndex == -1)
                {
                    // Don't clear macro steps in RECORD button because nowadays there is a separate CLEAR button. RECORD btn without a selection appends new steps to existing macro sequence
                    //recordBoxVM.MacroSteps.Clear();
                }
                else
                {
                    recordBoxVM.AppendIndex = recordBoxVM.MacroStepIndex;
                }

                mouseButtonsPanel.Visibility = Visibility.Visible;
                if (recordBoxVM.RecordDelays)
                {
                    extraConPanel.Visibility = Visibility.Visible;
                }

                ds4.Start();
                Enable_Controls(false);
                recordBoxVM.Sw.Restart();
                this.Focus();
            }
            else
            {
                DS4Windows.Program.rootHub.recordingMacro = false;
                ds4.Stop();
                recordBtn.Content = "Record";
                mouseButtonsPanel.Visibility = Visibility.Hidden;
                extraConPanel.Visibility = Visibility.Hidden;
                recordBoxVM.Sw.Stop();

                if (recordBoxVM.Toggle4thMouse)
                {
                    FourMouseBtnAction();
                }
                if (recordBoxVM.Toggle5thMouse)
                {
                    FiveMouseBtnAction();
                }
                if (recordBoxVM.ToggleLightbar)
                {
                    ChangeLightbarAction();
                }
                if (recordBoxVM.ToggleRumble)
                {
                    ChangeRumbleAction();
                }

                // Close any inputs still held in the recorded segment, before leaving its insertion point.
                foreach (int code in recordBoxVM.KeysdownMap.Keys.ToArray())
                {
                    if (code >= 1 && code < 300)
                    {
                        string name;
                        if (code <= 255) name = KeyInterop.KeyFromVirtualKey(code).ToString();
                        else if (!DS4Windows.MacroParser.macroInputNames.TryGetValue(code, out name)) continue;
                        recordBoxVM.AddMacroStep(new DS4Windows.MacroStep(code, name,
                            DS4Windows.MacroStep.StepType.ActUp, code <= 255 ? DS4Windows.MacroStep.StepOutput.Key : DS4Windows.MacroStep.StepOutput.Button), true);
                    }
                }
                recordBoxVM.AppendIndex = -1;
                Enable_Controls(true);
                RememberEditorChange(recordingBefore);
                recordingBefore = null;
                recordBoxVM.KeysdownMap.Clear();
                recordBoxVM.ResetRecordingInputs();
                RebuildEditor(EditorValues(), new int[0]);
            }

            recordBoxVM.EditMacroIndex = -1;
            recordBoxVM.ToggleLightbar = false;
            recordBoxVM.ToggleRumble = false;
            changeLightBtn.Content = "Change Lightbar Color";
            addRumbleBtn.Content = "Add Rumble";
            recordBoxVM.MacroStepIndex = -1;
        }

        private void ClearStepsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!recordBoxVM.Recording)
            {
                FinishInlineEdit();
                ApplyEditor(new int[0], new int[0]);
            }
        }

        private void Enable_Controls(bool on)
        {
            macroListBox.IsEnabled = on;
            advancedTools.IsEnabled = on;
            recordDelaysCk.IsEnabled = on;
            saveBtn.IsEnabled = on;
            cancelBtn.IsEnabled = on;
            loadPresetBtn.IsEnabled = on;
            savePresetBtn.IsEnabled = on;
            macroModeCombo.IsEnabled = on && recordBoxVM.Repeatable;
            clearStepsBtn.IsEnabled = on;
            addWaitTimeBtn.IsEnabled = on;
        }

        private void ChangeLightbarAction()
        {
            bool light = recordBoxVM.ToggleLightbar = !recordBoxVM.ToggleLightbar;
            if (light)
            {
                changeLightBtn.Content = "Reset Lightbar Color";
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(1255255255, $"Lightbar Color: 255,255,255",
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Lightbar);
                recordBoxVM.AddMacroStep(step);
            }
            else
            {
                changeLightBtn.Content = "Change Lightbar Color";
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(1000000000, $"Reset Lightbar",
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Lightbar);
                recordBoxVM.AddMacroStep(step);
            }
        }

        private void ChangeLightBtn_Click(object sender, RoutedEventArgs e)
        {
            ChangeLightbarAction();
        }

        private void ChangeRumbleAction()
        {
            bool rumble = recordBoxVM.ToggleRumble = !recordBoxVM.ToggleRumble;
            if (rumble)
            {
                addRumbleBtn.Content = "Stop Rumble";
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(1255255, $"Rumble 255,255",
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Rumble);
                recordBoxVM.AddMacroStep(step);
            }
            else
            {
                addRumbleBtn.Content = "Add Rumble";
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(1000000, $"Stop Rumble",
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Rumble);
                recordBoxVM.AddMacroStep(step);
            }
        }

        private void AddRumbleBtn_Click(object sender, RoutedEventArgs e)
        {
            ChangeRumbleAction();
        }

        private void LoadPresetBtn_Click(object sender, RoutedEventArgs e)
        {
            loadPresetBtn.ContextMenu.IsOpen = true;
        }

        private void SavePresetBtn_Click(object sender, RoutedEventArgs e)
        {
            // Reset selected index of macro list before removing item source
            macroListBox.SelectedIndex = -1;

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.AddExtension = true;
            dialog.DefaultExt = ".txt";
            dialog.Filter = "Text Documents (*.txt)|*.txt";
            dialog.Title = "Select Export File";
            dialog.InitialDirectory = $"{DS4Windows.Global.appdatapath}\\Macros";
            if (dialog.ShowDialog() == true)
            {
                //recordBoxVM.MacroSteps.Clear();
                recordBoxVM.SavePreset(dialog.FileName);
            }
        }

        private void UserControl_KeyDown(object sender, KeyEventArgs e)
        {
            if (recordBoxVM.Recording)
            {
                Key tempKey = e.SystemKey == Key.None ? e.Key : e.SystemKey;
                int value = KeyInterop.VirtualKeyFromKey(tempKey);
                recordBoxVM.KeysdownMap.TryGetValue(value, out bool isdown);
                if (!isdown)
                {
                    DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, tempKey.ToString(),
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Key);
                    recordBoxVM.AddMacroStep(step);
                    recordBoxVM.KeysdownMap.Add(value, true);
                }

                e.Handled = true;
                //Console.WriteLine(e.Key);
                //Console.WriteLine(e.SystemKey);
            }

        }

        private void UserControl_KeyUp(object sender, KeyEventArgs e)
        {
            if (recordBoxVM.Recording)
            {
                Key tempKey = e.SystemKey == Key.None ? e.Key : e.SystemKey;
                int value = KeyInterop.VirtualKeyFromKey(tempKey);
                recordBoxVM.KeysdownMap.TryGetValue(value, out bool isdown);
                if (isdown)
                {
                    DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, tempKey.ToString(),
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Key);
                    recordBoxVM.AddMacroStep(step);
                    recordBoxVM.KeysdownMap.Remove(value);
                }
                else if (RecordBoxViewModel.KeydownOverrides.Contains(value))
                {
                    DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, tempKey.ToString(),
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Key);
                    recordBoxVM.AddMacroStep(step, ignoreDelay: true);

                    step = new DS4Windows.MacroStep(value, tempKey.ToString(),
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Key);
                    recordBoxVM.AddMacroStep(step, ignoreDelay: true);
                }

                e.Handled = true;
                //Console.WriteLine(e.Key);
                //Console.WriteLine(e.SystemKey);
            }
        }

        private void MacroListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (recordBoxVM.MacroStepIndex >= 0 && macroListBox.SelectedItems.Count == 1)
            {
                FinishInlineEdit();
                inlineBefore = EditorValues();
                MacroStepItem item = recordBoxVM.MacroSteps[recordBoxVM.MacroStepIndex];
                if (item.Step.ActType == DS4Windows.MacroStep.StepType.Wait)
                {
                    ListBoxItem lbitem = macroListBox.ItemContainerGenerator.ContainerFromIndex(recordBoxVM.MacroStepIndex)
                        as ListBoxItem;
                    lbitem.ContentTemplate = this.FindResource("EditTemplate") as DataTemplate;
                    recordBoxVM.EditMacroIndex = recordBoxVM.MacroStepIndex;
                }
                else if (item.Step.OutputType == DS4Windows.MacroStep.StepOutput.Rumble &&
                    item.Step.ActType == DS4Windows.MacroStep.StepType.ActDown)
                {
                    ListBoxItem lbitem = macroListBox.ItemContainerGenerator.ContainerFromIndex(recordBoxVM.MacroStepIndex)
                        as ListBoxItem;
                    lbitem.ContentTemplate = this.FindResource("EditRumbleTemplate") as DataTemplate;
                    recordBoxVM.EditMacroIndex = recordBoxVM.MacroStepIndex;
                }
                else if (item.Step.OutputType == DS4Windows.MacroStep.StepOutput.Lightbar &&
                    item.Step.ActType == DS4Windows.MacroStep.StepType.ActDown)
                {
                    colorDialog = new ColorPickerWindow();
                    colorDialog.Owner = Application.Current.MainWindow;
                    Color tempcolor = item.LightbarColorValue();
                    colorDialog.colorPicker.SelectedColor = tempcolor;
                    recordBoxVM.StartForcedColor(tempcolor);
                    colorDialog.ColorChanged += (sender2, color) =>
                    {
                        recordBoxVM.UpdateForcedColor(color);
                    };
                    colorDialog.ShowDialog();
                    recordBoxVM.EndForcedColor();
                    item.UpdateLightbarValue(colorDialog.colorPicker.SelectedColor.GetValueOrDefault());
                    RememberEditorChange(inlineBefore);
                    inlineBefore = null;
                    RefreshEditorSummary();

                    FocusNavigationDirection focusDirection = FocusNavigationDirection.Next;
                    TraversalRequest request = new TraversalRequest(focusDirection);
                    UIElement elementWithFocus = Keyboard.FocusedElement as UIElement;
                    elementWithFocus?.MoveFocus(request);
                }
            }
        }

        private void RevertListItemTemplate()
        {
            if (recordBoxVM.EditMacroIndex >= 0)
            {
                ListBoxItem lbitem = macroListBox.ItemContainerGenerator.ContainerFromIndex(recordBoxVM.EditMacroIndex)
                        as ListBoxItem;
                lbitem.ContentTemplate = this.FindResource("DisplayTemplate") as DataTemplate;
                recordBoxVM.EditMacroIndex = -1;
            }
        }

        private void UpdateDataRevertTemplate()
        {
            ListBoxItem lbitem = macroListBox.ItemContainerGenerator.ContainerFromIndex(recordBoxVM.EditMacroIndex)
                        as ListBoxItem;
            if (lbitem == null || recordBoxVM.EditMacroIndex >= recordBoxVM.MacroSteps.Count)
            {
                recordBoxVM.EditMacroIndex = -1;
                inlineBefore = null;
                return;
            }
            ContentPresenter contentPresenter = UtilMethods.FindVisualChild<ContentPresenter>(lbitem);
            if (contentPresenter == null)
            {
                recordBoxVM.EditMacroIndex = -1;
                inlineBefore = null;
                return;
            }
            DataTemplate oldDataTemplate = contentPresenter.ContentTemplate;

            MacroStepItem item = recordBoxVM.MacroSteps[recordBoxVM.EditMacroIndex];
            if (item.Step.ActType == DS4Windows.MacroStep.StepType.Wait)
            {
                IntegerUpDown integerUpDown = oldDataTemplate.FindName("waitIUD", contentPresenter) as IntegerUpDown;
                if (integerUpDown != null)
                {
                    BindingExpression bindExp = integerUpDown.GetBindingExpression(IntegerUpDown.ValueProperty);
                    bindExp.UpdateSource();
                }
            }
            else if (item.Step.OutputType == DS4Windows.MacroStep.StepOutput.Rumble)
            {
                IntegerUpDown heavyRumble = oldDataTemplate.FindName("heavyRumbleUD", contentPresenter) as IntegerUpDown;
                IntegerUpDown lightRumble = oldDataTemplate.FindName("lightRumbleUD", contentPresenter) as IntegerUpDown;
                if (heavyRumble != null && lightRumble != null)
                {
                    BindingExpression bindExp = heavyRumble.GetBindingExpression(IntegerUpDown.ValueProperty);
                    bindExp.UpdateSource();

                    bindExp = lightRumble.GetBindingExpression(IntegerUpDown.ValueProperty);
                    bindExp.UpdateSource();
                }
            }

            lbitem.ContentTemplate = this.FindResource("DisplayTemplate") as DataTemplate;
            recordBoxVM.EditMacroIndex = -1;
            RememberEditorChange(inlineBefore);
            inlineBefore = null;
            RefreshEditorSummary();
        }

        private void CycleProgPresetMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // Reset selected index of macro list before removing item source
            macroListBox.SelectedIndex = -1;

            FinishInlineEdit();
            ApplyEditor(new int[] {18, 9, 9, 18, 1300}, new int[0]);
        }

        private void LoadPresetFromFileMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // Reset selected index of macro list before removing item source
            macroListBox.SelectedIndex = -1;

            FinishInlineEdit();
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.AddExtension = true;
            dialog.DefaultExt = ".txt";
            dialog.Filter = "Text Documents (*.txt)|*.txt";
            dialog.Title = "Select Preset File";
            dialog.InitialDirectory = $"{DS4Windows.Global.appdatapath}\\Macros";
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string[] parts = System.IO.File.ReadAllText(dialog.FileName).Split('/');
                    int[] values = parts.Select(part => int.Parse(part)).ToArray();
                    if (values.Any(value => !DS4Windows.MacroParser.IsValidCode(value)))
                        throw new FormatException("Invalid macro code.");
                    ApplyEditor(values, new int[0]);
                }
                catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is OverflowException)
                {
                    System.Windows.MessageBox.Show("Could not import macro: " + ex.Message);
                }
            }

        }

        private void WaitIUD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                FinishInlineEdit();
                e.Handled = true;
            }
        }

        private void FourMouseBtnAction()
        {
            int value = 259;
            recordBoxVM.KeysdownMap.TryGetValue(value, out bool isdown);
            if (!isdown)
            {
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, DS4Windows.MacroParser.macroInputNames[value],
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Button);
                recordBoxVM.AddMacroStep(step);
                recordBoxVM.KeysdownMap.Add(value, true);
            }
            else
            {
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, DS4Windows.MacroParser.macroInputNames[value],
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Button);
                recordBoxVM.AddMacroStep(step);
                recordBoxVM.KeysdownMap.Remove(value);
            }
        }

        private void FourMouseBtn_Click(object sender, RoutedEventArgs e)
        {
            FourMouseBtnAction();
        }

        private void FiveMouseBtnAction()
        {
            int value = 260;
            recordBoxVM.KeysdownMap.TryGetValue(value, out bool isdown);
            if (!isdown)
            {
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, DS4Windows.MacroParser.macroInputNames[value],
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Button);
                recordBoxVM.AddMacroStep(step);
                recordBoxVM.KeysdownMap.Add(value, true);
            }
            else
            {
                DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, DS4Windows.MacroParser.macroInputNames[value],
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Button);
                recordBoxVM.AddMacroStep(step);
                recordBoxVM.KeysdownMap.Remove(value);
            }
        }

        private void FiveMouseBtn_Click(object sender, RoutedEventArgs e)
        {
            FiveMouseBtnAction();
        }

        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (recordBoxVM.Recording)
            {
                int value;
                switch (e.ChangedButton)
                {
                    case MouseButton.Left: value = 256; break;
                    case MouseButton.Right: value = 257; break;
                    case MouseButton.Middle: value = 258; break;
                    case MouseButton.XButton1: value = 259; break;
                    case MouseButton.XButton2: value = 260; break;
                    default: value = 0; break;
                }

                DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, DS4Windows.MacroParser.macroInputNames[value],
                            DS4Windows.MacroStep.StepType.ActDown, DS4Windows.MacroStep.StepOutput.Button);
                recordBoxVM.AddMacroStep(step);
                recordBoxVM.KeysdownMap.Add(value, true);
                e.Handled = true;
            }
        }

        private void UserControl_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (recordBoxVM.Recording)
            {
                int value;
                switch (e.ChangedButton)
                {
                    case MouseButton.Left: value = 256; break;
                    case MouseButton.Right: value = 257; break;
                    case MouseButton.Middle: value = 258; break;
                    case MouseButton.XButton1: value = 259; break;
                    case MouseButton.XButton2: value = 260; break;
                    default: value = 0; break;
                }

                DS4Windows.MacroStep step = new DS4Windows.MacroStep(value, DS4Windows.MacroParser.macroInputNames[value],
                            DS4Windows.MacroStep.StepType.ActUp, DS4Windows.MacroStep.StepOutput.Button);
                recordBoxVM.AddMacroStep(step);
                recordBoxVM.KeysdownMap.Remove(value);
                e.Handled = true;
            }
        }

        private void AddWaitTimeBtn_Click(object sender, RoutedEventArgs e)
        {
            InsertEditor(new int[] { 400 }, true);
        }

        // Editing works on the legacy codes. Reparse after structural edits so displayed
        // down/up states always agree with what the playback engine will actually do.
        private readonly List<int[]> editorUndo = new List<int[]>();
        private readonly List<int[]> editorRedo = new List<int[]>();
        private int[] editorClipboard = new int[0];
        private int[] recordingBefore;
        private int[] inlineBefore;
        private bool editorUpdating;

        private void InitializeAdvancedEditor()
        {
            var inputs = new List<KeyValuePair<int, string>>();
            foreach (var pair in DS4Windows.MacroParser.macroInputNames.OrderBy(pair => pair.Key))
            {
                if (DS4Windows.MacroParser.IsValidCode(pair.Key))
                    inputs.Add(pair);
            }
            for (int code = 1; code <= 255; code++)
            {
                Key key = KeyInterop.KeyFromVirtualKey(code);
                if (key != Key.None && KeyInterop.VirtualKeyFromKey(key) == code)
                    inputs.Add(new KeyValuePair<int, string>(code, key.ToString()));
            }
            editorInput.ItemsSource = inputs;
            editorInput.SelectedIndex = 0;
            RefreshEditorSummary();
        }

        private int[] EditorValues()
        {
            return recordBoxVM.MacroSteps.Select(item => item.Step.Value).ToArray();
        }

        private int[] EditorSelection()
        {
            return macroListBox.SelectedItems.Cast<MacroStepItem>()
                .Select(item => recordBoxVM.MacroSteps.IndexOf(item))
                .Where(index => index >= 0).OrderBy(index => index).ToArray();
        }

        private void FinishInlineEdit()
        {
            if (recordBoxVM.EditMacroIndex >= 0)
                UpdateDataRevertTemplate();
        }

        private void RefreshEditorSummary()
        {
            if (editorSummary == null || recordBoxVM == null || editorUpdating)
                return;
            int[] values = EditorValues();
            long duration = 0;
            foreach (var item in recordBoxVM.MacroSteps)
            {
                item.TimeLabel = duration.ToString() + " ms";
                int code = item.Step.Value;
                if (code >= 300 && code < 1000000) duration += code - 300;
            }
            var held = new HashSet<int>();
            foreach (int value in values.Where(value => value >= 0 && value < 300))
            {
                if (!held.Add(value)) held.Remove(value);
            }
            editorSummary.Text = string.Format("{0} steps | {1} ms | {2} selected | {3} input(s) held at end",
                values.Length, duration, macroListBox.SelectedItems.Count, held.Count);
        }

        private void RememberEditorChange(int[] before)
        {
            if (before == null || before.SequenceEqual(EditorValues())) return;
            editorUndo.Add(before);
            if (editorUndo.Count > 100) editorUndo.RemoveAt(0);
            editorRedo.Clear();
        }

        private void RebuildEditor(int[] values, int[] selection)
        {
            var parser = new DS4Windows.MacroParser(values);
            parser.LoadMacro();
            editorUpdating = true;
            try
            {
                macroListBox.UnselectAll();
                recordBoxVM.MacroSteps.Clear();
                foreach (var step in parser.MacroSteps)
                    recordBoxVM.MacroSteps.Add(new MacroStepItem(step));
                foreach (int index in selection)
                    if (index >= 0 && index < recordBoxVM.MacroSteps.Count)
                        macroListBox.SelectedItems.Add(recordBoxVM.MacroSteps[index]);
                if (selection.Length > 0 && selection[0] < recordBoxVM.MacroSteps.Count)
                    macroListBox.ScrollIntoView(recordBoxVM.MacroSteps[selection[0]]);
            }
            finally { editorUpdating = false; }
            RefreshEditorSummary();
            recordBtn.Content = macroListBox.SelectedItem is MacroStepItem selectedItem ? "Record Before " + selectedItem.Step.Name : "Record";
        }

        private void ApplyEditor(int[] values, int[] selection)
        {
            if (recordBoxVM.Recording) return;
            int[] before = EditorValues();
            if (before.SequenceEqual(values)) return;
            RebuildEditor(values, selection);
            RememberEditorChange(before);
        }

        private void InsertEditor(int[] insert, bool beforeSelection = false)
        {
            if (recordBoxVM.Recording || insert.Length == 0) return;
            FinishInlineEdit();
            int[] selected = EditorSelection();
            var values = EditorValues().ToList();
            int index = selected.Length == 0 ? values.Count :
                beforeSelection ? selected[0] : selected[selected.Length - 1] + 1;
            values.InsertRange(index, insert);
            ApplyEditor(values.ToArray(), Enumerable.Range(index, insert.Length).ToArray());
        }

        private void EditorUndo_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            if (recordBoxVM.Recording || editorUndo.Count == 0) return;
            int last = editorUndo.Count - 1;
            int[] target = editorUndo[last];
            editorRedo.Add(EditorValues());
            editorUndo.RemoveAt(last);
            RebuildEditor(target, new int[0]);
        }

        private void EditorRedo_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            if (recordBoxVM.Recording || editorRedo.Count == 0) return;
            int last = editorRedo.Count - 1;
            int[] target = editorRedo[last];
            editorUndo.Add(EditorValues());
            editorRedo.RemoveAt(last);
            RebuildEditor(target, new int[0]);
        }

        private void EditorCopy_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            int[] values = EditorValues();
            editorClipboard = EditorSelection().Select(index => values[index]).ToArray();
        }

        private void EditorPaste_Click(object sender, RoutedEventArgs e)
        {
            InsertEditor(editorClipboard);
        }

        private void EditorDuplicate_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            int[] values = EditorValues();
            InsertEditor(EditorSelection().Select(index => values[index]).ToArray());
        }

        private void EditorDelete_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            var selected = new HashSet<int>(EditorSelection());
            if (selected.Count == 0) return;
            var values = EditorValues().Where((value, index) => !selected.Contains(index)).ToArray();
            ApplyEditor(values, values.Length == 0 ? new int[0] : new[] { Math.Min(selected.Min(), values.Length - 1) });
        }

        private void MoveEditor(int direction)
        {
            FinishInlineEdit();
            int[] selected = EditorSelection();
            int[] values = EditorValues();
            if (selected.Length == 0 || (direction < 0 && selected[0] == 0) ||
                (direction > 0 && selected[selected.Length - 1] == values.Length - 1)) return;
            IEnumerable<int> order = direction < 0 ? selected : selected.Reverse();
            foreach (int index in order)
            {
                int other = index + direction;
                int temp = values[other];
                values[other] = values[index];
                values[index] = temp;
            }
            ApplyEditor(values, selected.Select(index => index + direction).ToArray());
        }

        private void EditorUp_Click(object sender, RoutedEventArgs e) { MoveEditor(-1); }
        private void EditorDown_Click(object sender, RoutedEventArgs e) { MoveEditor(1); }

        private int EditorWaitCode()
        {
            return 300 + Math.Max(0, Math.Min(999699, editorDuration.Value ?? 100));
        }

        private void EditorWait_Click(object sender, RoutedEventArgs e)
        {
            InsertEditor(new[] { EditorWaitCode() });
        }

        private void EditorEvent_Click(object sender, RoutedEventArgs e)
        {
            if (editorInput.SelectedValue is int)
                InsertEditor(new[] { (int)editorInput.SelectedValue });
        }

        private void EditorPress_Click(object sender, RoutedEventArgs e)
        {
            if (!(editorInput.SelectedValue is int)) return;
            FinishInlineEdit();
            int code = (int)editorInput.SelectedValue;
            int[] selection = EditorSelection();
            int[] values = EditorValues();
            int index = selection.Length == 0 ? values.Length : selection[selection.Length - 1] + 1;
            if (values.Take(index).Count(value => value == code) % 2 != 0)
            {
                System.Windows.MessageBox.Show("This input is already held at the insertion point. Release it first or insert a single event.");
                return;
            }
            InsertEditor(new[] { code, EditorWaitCode(), code });
        }

        private void EditorSetWaits_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            int[] values = EditorValues();
            int[] selected = EditorSelection();
            foreach (int index in selected)
                if (values[index] >= 300 && values[index] < 1000000)
                    values[index] = EditorWaitCode();
            ApplyEditor(values, selected);
        }

        private void EditorReplace_Click(object sender, RoutedEventArgs e)
        {
            FinishInlineEdit();
            if (!(editorInput.SelectedValue is int)) return;
            int[] values = EditorValues();
            int[] selected = EditorSelection();
            var inputs = new HashSet<int>(selected.Select(index => values[index]).Where(value => value < 300 && value >= 0));
            int target = (int)editorInput.SelectedValue;
            if (inputs.Count != 1) { System.Windows.MessageBox.Show("Select events of one input to replace throughout the macro."); return; }
            if (!inputs.Contains(target) && values.Contains(target))
            {
                System.Windows.MessageBox.Show("The replacement input is already used in this macro. Choose an unused input to preserve press/release pairs.");
                return;
            }
            for (int index = 0; index < values.Length; index++)
                if (inputs.Contains(values[index])) values[index] = target;
            ApplyEditor(values, selected);
        }


        private System.Windows.Point editorDragOrigin;
        private ListBoxItem editorDragItem;
        private int[] editorDragSelection;

        private ListBoxItem EditorItemAt(object source)
        {
            var element = source as DependencyObject;
            return element == null ? null : ItemsControl.ContainerFromElement(macroListBox, element) as ListBoxItem;
        }

        private void EditorList_MouseDown(object sender, MouseButtonEventArgs e)
        {
            editorDragItem = null;
            editorDragSelection = null;
            if (recordBoxVM == null || recordBoxVM.Recording || recordBoxVM.EditMacroIndex >= 0 ||
                Keyboard.Modifiers != ModifierKeys.None) return;
            editorDragItem = EditorItemAt(e.OriginalSource);
            if (editorDragItem == null) return;
            editorDragOrigin = e.GetPosition(macroListBox);
            if (editorDragItem.IsSelected) editorDragSelection = EditorSelection();
        }

        private void EditorList_MouseMove(object sender, MouseEventArgs e)
        {
            if (editorDragItem == null || e.LeftButton != MouseButtonState.Pressed ||
                recordBoxVM.Recording || recordBoxVM.EditMacroIndex >= 0) return;
            var point = e.GetPosition(macroListBox);
            if (Math.Abs(point.X - editorDragOrigin.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(point.Y - editorDragOrigin.Y) < SystemParameters.MinimumVerticalDragDistance) return;
            int[] selected = editorDragSelection ?? EditorSelection();
            editorDragItem = null;
            editorDragSelection = null;
            if (selected.Length == 0) return;
            var data = new DataObject("DS4Windows.MacroEditor.InternalMove", selected);
            DragDrop.DoDragDrop(macroListBox, data, DragDropEffects.Move);
        }

        private void EditorList_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = !recordBoxVM.Recording && e.Data.GetDataPresent("DS4Windows.MacroEditor.InternalMove")
                ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void EditorList_Drop(object sender, DragEventArgs e)
        {
            e.Handled = true;
            if (recordBoxVM.Recording || !e.Data.GetDataPresent("DS4Windows.MacroEditor.InternalMove")) return;
            var selected = e.Data.GetData("DS4Windows.MacroEditor.InternalMove") as int[];
            int[] values = EditorValues();
            if (selected == null || selected.Length == 0 || selected.Any(index => index < 0 || index >= values.Length)) return;
            var item = EditorItemAt(e.OriginalSource);
            int insertion = values.Length;
            if (item != null)
            {
                insertion = macroListBox.ItemContainerGenerator.IndexFromContainer(item);
                if (insertion < 0) return;
                if (e.GetPosition(item).Y >= item.ActualHeight / 2) insertion++;
            }
            var indices = new HashSet<int>(selected);
            int[] moving = selected.Distinct().OrderBy(index => index).Select(index => values[index]).ToArray();
            var remaining = values.Where((value, index) => !indices.Contains(index)).ToList();
            insertion -= indices.Count(index => index < insertion);
            remaining.InsertRange(insertion, moving);
            ApplyEditor(remaining.ToArray(), Enumerable.Range(insertion, moving.Length).ToArray());
        }

        private void EditorList_KeyDown(object sender, KeyEventArgs e)
        {
            if (recordBoxVM.Recording || recordBoxVM.EditMacroIndex >= 0) return;
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                switch (e.Key)
                {
                    case Key.Z: EditorUndo_Click(sender, e); break;
                    case Key.Y: EditorRedo_Click(sender, e); break;
                    case Key.C: EditorCopy_Click(sender, e); break;
                    case Key.V: EditorPaste_Click(sender, e); break;
                    case Key.D: EditorDuplicate_Click(sender, e); break;
                    default: return;
                }
            }
            else if (e.Key == Key.Delete) EditorDelete_Click(sender, e);
            else return;
            e.Handled = true;
        }
    }

    public class RecordBoxResourcePaths
    {
        public string LeftTouch { get => $"{DS4Windows.Global.RESOURCES_PREFIX}/left touch.png"; }
    }
}

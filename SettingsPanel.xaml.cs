using System;
using System.Windows;
using System.Windows.Controls;
using WinForms = System.Windows.Forms;

namespace SimhubDataLogger
{
    public partial class SettingsPanel : UserControl
    {
        private LoggerSettings _settings;
        private bool _suppress;

        public event Action SettingsChanged;

        public SettingsPanel()
        {
            InitializeComponent();
        }

        public void Bind(LoggerSettings settings)
        {
            _settings = settings;
            _suppress = true;
            txtOutputDir.Text = settings.OutputDirectory;
            _suppress = false;
        }

        public void UpdateCurrentFile(string path)
        {
            txtCurrentFile.Text = string.IsNullOrEmpty(path)
                ? "(none yet — starts on first completed lap)"
                : path;
        }

        private void TxtOutputDir_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_suppress || _settings == null) return;
            _settings.OutputDirectory = txtOutputDir.Text;
            SettingsChanged?.Invoke();
        }

        private void BtnBrowse_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new WinForms.FolderBrowserDialog())
            {
                dlg.Description = "Select output directory for SimHub data logs";
                dlg.SelectedPath = _settings?.OutputDirectory ?? "";
                dlg.ShowNewFolderButton = true;

                if (dlg.ShowDialog() == WinForms.DialogResult.OK)
                    txtOutputDir.Text = dlg.SelectedPath;
            }
        }
    }
}

using System.Diagnostics;

namespace WinFormsExplorer
{
    public partial class ExplorerUserControl : UserControl
    {
        // Public property to expose the current path
        public string CurrentPath
        {
            get { return addressBarTextBox.Text; }
            set
            {
                if( Directory.Exists(value) )
                {
                    addressBarTextBox.Text = value;
                    contentListView.PopulateContentPane(value);
                    UpdateStatusBar();

                    fileSystemTreeView.UpdateTreeView(value);
                }
                else
                {
                    // Handle invalid path, maybe show a message box
                    MessageBox.Show("Invalid path: " + value, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public ExplorerUserControl()
        {
            InitializeComponent();
            InitializeExplorer();
        }

        private void InitializeExplorer()
        {
            // Set initial path to C drive or a default user directory
            try
            {
                string initialPath = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer);
                if( Directory.Exists(initialPath) )
                    CurrentPath = initialPath; // This will trigger population
                else if( Directory.Exists("C:\\") )
                    CurrentPath = "C:\\";
            }
            catch( Exception ex )
            {
                MessageBox.Show($"Error initializing explorer: {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Hook up event handlers
            addressBarTextBox.KeyDown += AddressBarTextBox_KeyDown;
            backButton.Click += BackButton_Click;
            forwardButton.Click += ForwardButton_Click;
            upButton.Click += UpButton_Click;
            refreshButton.Click += RefreshButton_Click;

            contentListView.MouseDoubleClick += ContentListView_MouseDoubleClick;
            contentListView.SelectedIndexChanged += ContentListView_SelectedIndexChanged;

        }

        /// <summary>
        /// Updates the status bar with selected item count and total size.
        /// </summary>
        private void UpdateStatusBar()
        {
            int selectedCount = contentListView.SelectedItems.Count;
            long totalSize = 0;

            if( selectedCount > 0 )
            {
                foreach( ListViewItem item in contentListView.SelectedItems )
                {
                    try
                    {
                        string? fullPath = item.Tag as string;
                        if( File.Exists(fullPath) )
                        {
                            totalSize += new FileInfo(fullPath).Length;
                        }
                    }
                    catch( Exception )
                    {
                        // Ignore errors if file not found or access denied for size calculation
                    }
                }
                statusBarLabel.Text = $"{selectedCount} item(s) selected | {ListViewEx.FormatBytes(totalSize)}";
            }
            else
            {
                statusBarLabel.Text = $"{contentListView.Items.Count} item(s)";
            }
        }

        // --- Event Handlers ---

        private void AddressBarTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if( e.KeyCode == Keys.Enter )
            {
                string path = addressBarTextBox.Text;
                if( Directory.Exists(path) )
                {
                    CurrentPath = path;
                }
                else
                {
                    MessageBox.Show("The path does not exist.", "Invalid Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                e.Handled = true; // Prevent beep sound
                e.SuppressKeyPress = true; // Suppress further key processing
            }
        }

        private void BackButton_Click(object? sender, EventArgs e)
        {
            // Basic history management: needs a stack of visited paths
            // For now, no actual history implemented, just a placeholder
            MessageBox.Show("Back functionality not yet implemented.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ForwardButton_Click(object? sender, EventArgs e)
        {
            // Basic history management: needs a stack of visited paths
            // For now, no actual history implemented, just a placeholder
            MessageBox.Show("Forward functionality not yet implemented.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpButton_Click(object? sender, EventArgs e)
        {
            try
            {
                DirectoryInfo currentDir = new(CurrentPath);
                if( currentDir.Parent != null )
                {
                    CurrentPath = currentDir.Parent.FullName;
                }
                else
                {
                    // Already at the root of a drive
                    MessageBox.Show("Already at the root.", "Navigation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch( Exception ex )
            {
                MessageBox.Show($"Error navigating up: {ex.Message}", "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            contentListView.PopulateContentPane(CurrentPath);
            UpdateStatusBar();
        }

        private void FileSystemTreeView_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if( e.Node != null && e.Node.Tag != null )
            {
                string? selectedPath = e.Node.Tag as string;
                if( Directory.Exists(selectedPath) )
                {
                    CurrentPath = selectedPath;
                }
            }
        }

        private void ContentListView_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if( contentListView.SelectedItems.Count == 1 )
            {
                ListViewItem selectedItem = contentListView.SelectedItems[0];
                string? fullPath = selectedItem.Tag as string;

                if( Directory.Exists(fullPath) )
                {
                    CurrentPath = fullPath; // Navigate to directory
                }
                else if( File.Exists(fullPath) )
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
                    }
                    catch( Exception ex )
                    {
                        MessageBox.Show($"Could not open file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ContentListView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateStatusBar();
        }

        private void ButtonExplorer_Click(object sender, EventArgs e)
        {
            TryOpenFolderInExplorer(CurrentPath);
        }
        public static bool TryOpenFolderInExplorer(string folderPath)
        {
            try
            {
                if( string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath) )
                {
                    return false;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = folderPath,
                    UseShellExecute = true
                });

                return true;
            }
            catch
            {
                return false;
            }
        }
    }

}

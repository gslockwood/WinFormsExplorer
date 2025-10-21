
using System.Diagnostics;
using WinFormsExplorer.Utilities;

namespace WinFormsExplorer
{
    public class TreeViewEx : TreeView
    {
        public TreeViewEx()
        {
            ImageList = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = new Size(16, 16),
                TransparentColor = Color.Transparent
            };

            Icon? driveIcon = StockIconsIconHelper.GetDriveIcon(StockIconsIconHelper.DriveIconType.Fixed, true);
            if( driveIcon != null )
                ImageList.Images.Add(driveIcon);

            Icon? closedFolderIcon = StockIconsIconHelper.GetWindowsFolderIcon(true, false);
            if( closedFolderIcon != null )
                ImageList.Images.Add(closedFolderIcon);

            Icon? openFolderIcon = StockIconsIconHelper.GetDriveIcon(StockIconsIconHelper.DriveIconType.CDROM, true);
            if( openFolderIcon != null )
                ImageList.Images.Add(openFolderIcon);

        }

        protected override void OnBeforeExpand(TreeViewCancelEventArgs e)
        {
            if( e.Node == null || e.Node.Nodes.Count == 0 ) return;
            // This is a simplified lazy loading. A more robust solution would
            // check if nodes were already loaded.
            if( e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "Loading..." )
            {
                e.Node.Nodes.Clear(); // Clear placeholder
                string? path = e.Node.Tag as string;
                if( Directory.Exists(path) )
                {
                    try
                    {
                        foreach( DirectoryInfo dir in new DirectoryInfo(path).GetDirectories() )
                        {
                            if( !dir.Attributes.HasFlag(FileAttributes.Hidden) && !dir.Attributes.HasFlag(FileAttributes.System) )
                            {
                                TreeNode folderNode = new(dir.Name)
                                {
                                    Tag = dir.FullName
                                };
                                folderNode.Nodes.Add("Loading..."); // Add placeholder for sub-folders

                                //folderNode.ImageIndex = 0; // Assuming index 0 for folder icon in treeViewImageList

                                if( folderNode.IsExpanded )
                                    folderNode.ImageIndex = 2;
                                else
                                    folderNode.ImageIndex = 1; // Assuming index 1 for drive icon in treeViewImageList


                                folderNode.SelectedImageIndex = 0;
                                e.Node.Nodes.Add(folderNode);
                            }
                        }
                    }
                    catch( UnauthorizedAccessException )
                    {
                        // Handle permission denied silently for tree view expansion
                    }
                    catch( Exception ex )
                    {
                        Debug.WriteLine($"Error expanding tree node for {path}: {ex.Message}");
                    }
                }

                base.OnBeforeExpand(e);

            }

        }
        protected override void OnAfterCollapse(TreeViewEventArgs e)
        {
            base.OnAfterCollapse(e);

            Adjust(e.Node);
        }

        protected override void OnAfterExpand(TreeViewEventArgs e)
        {
            base.OnAfterExpand(e);

            Adjust(e.Node);
        }

        private static void Adjust(TreeNode? node)
        {
            if( node == null || node.Nodes.Count == 0 ) return;
            if( node.Text.Contains(":\\") ) return;

            if( node.IsExpanded )
                node.ImageIndex = 2;
            else
                node.ImageIndex = 1;
        }



        /// <summary>
        /// Updates the TreeView to show the currently selected path.
        /// </summary>
        /// <param name="path"></param>
        internal void UpdateTreeView(string path)
        {
            // This method needs to expand the tree view to the current path.
            // This can be complex for a full implementation, for simplicity
            // we'll just ensure the root drives are populated.
            if( Nodes.Count == 0 )
            {
                PopulateTreeView();
            }

            // Attempt to find and select the node corresponding to the path
            // This is a simplified approach; a more robust one would involve
            // recursively finding or expanding nodes.
            foreach( TreeNode driveNode in Nodes )
            {
                driveNode.ImageIndex = 0;

                if( path.StartsWith((string)driveNode.Tag, StringComparison.OrdinalIgnoreCase) )
                {
                    driveNode.Expand(); // Expand the drive node
                    // Further logic to expand subfolders if needed
                    // For example, if path is C:\Users\Public, you'd want to expand C: then Users, then Public.
                    // This involves splitting the path and traversing the TreeView.
                    break;
                }
            }
        }
        /// <summary>
        /// Populates the TreeView with drives and initial folders.
        /// </summary>
        private void PopulateTreeView()
        {
            Nodes.Clear();
            foreach( DriveInfo drive in DriveInfo.GetDrives() )
            {
                if( drive.IsReady )
                {
                    TreeNode driveNode = new(drive.Name)
                    {
                        Tag = drive.RootDirectory.FullName // Store full path in Tag
                    };
                    driveNode.Nodes.Add("Loading..."); // Placeholder for lazy loading

                    driveNode.ImageIndex = 0;

                    driveNode.SelectedImageIndex = 1;
                    Nodes.Add(driveNode);
                }
            }

        }
    }


    public class ListViewEx : ListView
    {
        private readonly ImageList myImageList;

        public ListViewEx()
        {
            myImageList = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = new Size(16, 16),
                TransparentColor = Color.Transparent
            };

            SmallImageList = myImageList;
            LargeImageList = myImageList;

            ResetImageList();

        }

        private void ResetImageList()
        {
            myImageList.Images.Clear();

            Icon? closedFolderIcon = StockIconsIconHelper.GetWindowsFolderIcon(true, false);
            if( closedFolderIcon != null )
            {
                myImageList.Images.Add(closedFolderIcon);
            }
            Icon? genericIcon = StockIconsIconHelper.GetGenericFileIcon(true);
            if( genericIcon != null )
            {
                myImageList.Images.Add(genericIcon);
            }
        }

        public void PopulateContentPane(string path)
        {
            Items.Clear();
            ResetImageList();
            try
            {
                DirectoryInfo currentDir = new(path);

                // Add directories first
                foreach( DirectoryInfo dir in currentDir.GetDirectories() )
                {
                    if( !dir.Attributes.HasFlag(FileAttributes.Hidden) && !dir.Attributes.HasFlag(FileAttributes.System) )
                    {
                        ListViewItem item = new(dir.Name);
                        item.SubItems.Add(dir.LastWriteTime.ToShortDateString() + " " + dir.LastWriteTime.ToShortTimeString());
                        item.SubItems.Add("File Folder");
                        item.SubItems.Add(""); // Size
                        item.Tag = dir.FullName; // Store full path in Tag
                        item.ImageIndex = 0;

                        Items.Add(item);
                    }
                }

                // Add files
                foreach( FileInfo file in currentDir.GetFiles() )
                {
                    if( !file.Attributes.HasFlag(FileAttributes.Hidden) && !file.Attributes.HasFlag(FileAttributes.System) )
                    {
                        ListViewItem item = new(file.Name);
                        item.SubItems.Add(file.LastWriteTime.ToShortDateString() + " " + file.LastWriteTime.ToShortTimeString());
                        item.SubItems.Add(file.Extension); // Or get description from system
                        item.SubItems.Add(FormatBytes(file.Length));
                        item.Tag = file.FullName; // Store full path in Tag
                        Items.Add(item);

                        try
                        {
                            Icon? fileIcon = StockIconsIconHelper.GetFileIcon(file.FullName, true);
                            if( fileIcon != null )
                            {
                                myImageList.Images.Add(file.Name.ToLowerInvariant(), fileIcon); // Add with key
                                item.ImageIndex = myImageList.Images.Count - 1;
                            }
                            else
                            {
                            }
                        }
                        catch( Exception ex )
                        {
                            Debug.WriteLine($"Error extracting icon for {file.Name}: {ex.Message}");
                        }

                    }
                }

                Debug.WriteLine(myImageList.Images.Count);

                //UpdateStatusBar();
                //
            }
            catch( UnauthorizedAccessException )
            {
                MessageBox.Show("Access to this folder is denied.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Optionally navigate back to the previous valid path
            }
            catch( Exception ex )
            {
                MessageBox.Show($"Error accessing folder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static string FormatBytes(long bytes)
        {
            string[] Suffix = ["B", "KB", "MB", "GB", "TB"];
            int i = 0;
            double dblSByte = bytes;
            while( Math.Round(dblSByte / 1024) >= 1 )
            {
                dblSByte /= 1024;
                i++;
            }
            return string.Format("{0:0.##} {1}", dblSByte, Suffix[i]);
        }

    }

}

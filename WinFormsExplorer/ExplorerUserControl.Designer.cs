namespace WinFormsExplorer
{
    partial class ExplorerUserControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if( disposing && ( components != null ) )
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableLayoutPanel1 = new TableLayoutPanel();
            addressBarPanel = new Panel();
            refreshButton = new Button();
            upButton = new Button();
            forwardButton = new Button();
            backButton = new Button();
            addressBarTextBox = new TextBox();
            toolbarPanel = new FlowLayoutPanel();
            newFolderButton = new Button();
            copyButton = new Button();
            pasteButton = new Button();
            deleteButton = new Button();
            mainSplitContainer = new SplitContainer();
            fileSystemTreeView = new TreeViewEx();
            contentListView = new ListViewEx();
            columnHeaderName = new ColumnHeader();
            columnHeaderDateModified = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            statusBar = new StatusStrip();
            statusBarLabel = new ToolStripStatusLabel();
            buttonExplorer = new Button();
            tableLayoutPanel1.SuspendLayout();
            addressBarPanel.SuspendLayout();
            toolbarPanel.SuspendLayout();
            ( (System.ComponentModel.ISupportInitialize)mainSplitContainer ).BeginInit();
            mainSplitContainer.Panel1.SuspendLayout();
            mainSplitContainer.Panel2.SuspendLayout();
            mainSplitContainer.SuspendLayout();
            statusBar.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(addressBarPanel, 0, 0);
            tableLayoutPanel1.Controls.Add(toolbarPanel, 0, 1);
            tableLayoutPanel1.Controls.Add(mainSplitContainer, 0, 2);
            tableLayoutPanel1.Controls.Add(statusBar, 0, 3);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tableLayoutPanel1.Size = new Size(933, 519);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // addressBarPanel
            // 
            addressBarPanel.Controls.Add(refreshButton);
            addressBarPanel.Controls.Add(upButton);
            addressBarPanel.Controls.Add(forwardButton);
            addressBarPanel.Controls.Add(backButton);
            addressBarPanel.Controls.Add(addressBarTextBox);
            addressBarPanel.Dock = DockStyle.Fill;
            addressBarPanel.Location = new Point(4, 3);
            addressBarPanel.Margin = new Padding(4, 3, 4, 3);
            addressBarPanel.Name = "addressBarPanel";
            addressBarPanel.Size = new Size(925, 34);
            addressBarPanel.TabIndex = 0;
            // 
            // refreshButton
            // 
            refreshButton.Anchor =  AnchorStyles.Top  |  AnchorStyles.Right ;
            refreshButton.Location = new Point(847, 2);
            refreshButton.Margin = new Padding(4, 3, 4, 3);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(76, 27);
            refreshButton.TabIndex = 4;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = true;
            // 
            // upButton
            // 
            upButton.Location = new Point(105, 2);
            upButton.Margin = new Padding(4, 3, 4, 3);
            upButton.Name = "upButton";
            upButton.Size = new Size(41, 27);
            upButton.TabIndex = 3;
            upButton.Text = "↑";
            upButton.UseVisualStyleBackColor = true;
            // 
            // forwardButton
            // 
            forwardButton.Location = new Point(57, 2);
            forwardButton.Margin = new Padding(4, 3, 4, 3);
            forwardButton.Name = "forwardButton";
            forwardButton.Size = new Size(41, 27);
            forwardButton.TabIndex = 2;
            forwardButton.Text = "→";
            forwardButton.UseVisualStyleBackColor = true;
            // 
            // backButton
            // 
            backButton.Location = new Point(9, 2);
            backButton.Margin = new Padding(4, 3, 4, 3);
            backButton.Name = "backButton";
            backButton.Size = new Size(41, 27);
            backButton.TabIndex = 1;
            backButton.Text = "←";
            backButton.UseVisualStyleBackColor = true;
            // 
            // addressBarTextBox
            // 
            addressBarTextBox.Anchor =   AnchorStyles.Top  |  AnchorStyles.Left   |  AnchorStyles.Right ;
            addressBarTextBox.Location = new Point(153, 5);
            addressBarTextBox.Margin = new Padding(4, 3, 4, 3);
            addressBarTextBox.Name = "addressBarTextBox";
            addressBarTextBox.Size = new Size(687, 23);
            addressBarTextBox.TabIndex = 0;
            // 
            // toolbarPanel
            // 
            toolbarPanel.Controls.Add(newFolderButton);
            toolbarPanel.Controls.Add(copyButton);
            toolbarPanel.Controls.Add(pasteButton);
            toolbarPanel.Controls.Add(deleteButton);
            toolbarPanel.Controls.Add(buttonExplorer);
            toolbarPanel.Dock = DockStyle.Fill;
            toolbarPanel.Location = new Point(4, 43);
            toolbarPanel.Margin = new Padding(4, 3, 4, 3);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Size = new Size(925, 34);
            toolbarPanel.TabIndex = 1;
            // 
            // newFolderButton
            // 
            newFolderButton.Location = new Point(4, 3);
            newFolderButton.Margin = new Padding(4, 3, 4, 3);
            newFolderButton.Name = "newFolderButton";
            newFolderButton.Size = new Size(88, 27);
            newFolderButton.TabIndex = 0;
            newFolderButton.Text = "New Folder";
            newFolderButton.UseVisualStyleBackColor = true;
            // 
            // copyButton
            // 
            copyButton.Location = new Point(100, 3);
            copyButton.Margin = new Padding(4, 3, 4, 3);
            copyButton.Name = "copyButton";
            copyButton.Size = new Size(88, 27);
            copyButton.TabIndex = 1;
            copyButton.Text = "Copy";
            copyButton.UseVisualStyleBackColor = true;
            // 
            // pasteButton
            // 
            pasteButton.Location = new Point(196, 3);
            pasteButton.Margin = new Padding(4, 3, 4, 3);
            pasteButton.Name = "pasteButton";
            pasteButton.Size = new Size(88, 27);
            pasteButton.TabIndex = 2;
            pasteButton.Text = "Paste";
            pasteButton.UseVisualStyleBackColor = true;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(292, 3);
            deleteButton.Margin = new Padding(4, 3, 4, 3);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(88, 27);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = true;
            // 
            // mainSplitContainer
            // 
            mainSplitContainer.Dock = DockStyle.Fill;
            mainSplitContainer.Location = new Point(4, 83);
            mainSplitContainer.Margin = new Padding(4, 3, 4, 3);
            mainSplitContainer.Name = "mainSplitContainer";
            // 
            // mainSplitContainer.Panel1
            // 
            mainSplitContainer.Panel1.Controls.Add(fileSystemTreeView);
            // 
            // mainSplitContainer.Panel2
            // 
            mainSplitContainer.Panel2.Controls.Add(contentListView);
            mainSplitContainer.Size = new Size(925, 404);
            mainSplitContainer.SplitterDistance = 307;
            mainSplitContainer.SplitterWidth = 5;
            mainSplitContainer.TabIndex = 2;
            // 
            // fileSystemTreeView
            // 
            fileSystemTreeView.Dock = DockStyle.Fill;
            fileSystemTreeView.ImageIndex = 0;
            fileSystemTreeView.Location = new Point(0, 0);
            fileSystemTreeView.Margin = new Padding(4, 3, 4, 3);
            fileSystemTreeView.Name = "fileSystemTreeView";
            fileSystemTreeView.SelectedImageIndex = 0;
            fileSystemTreeView.Size = new Size(307, 404);
            fileSystemTreeView.TabIndex = 0;
            fileSystemTreeView.AfterSelect +=  FileSystemTreeView_AfterSelect ;
            // 
            // contentListView
            // 
            contentListView.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderDateModified, columnHeaderType, columnHeaderSize });
            contentListView.Dock = DockStyle.Fill;
            contentListView.Location = new Point(0, 0);
            contentListView.Margin = new Padding(4, 3, 4, 3);
            contentListView.Name = "contentListView";
            contentListView.Size = new Size(613, 404);
            contentListView.TabIndex = 0;
            contentListView.UseCompatibleStateImageBehavior = false;
            contentListView.View = View.Details;
            // 
            // columnHeaderName
            // 
            columnHeaderName.Text = "Name";
            columnHeaderName.Width = 200;
            // 
            // columnHeaderDateModified
            // 
            columnHeaderDateModified.Text = "Date Modified";
            columnHeaderDateModified.Width = 150;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Type";
            columnHeaderType.Width = 100;
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Size";
            columnHeaderSize.Width = 80;
            // 
            // statusBar
            // 
            statusBar.Items.AddRange(new ToolStripItem[] { statusBarLabel });
            statusBar.Location = new Point(0, 497);
            statusBar.Name = "statusBar";
            statusBar.Padding = new Padding(1, 0, 16, 0);
            statusBar.Size = new Size(933, 22);
            statusBar.TabIndex = 3;
            statusBar.Text = "statusStrip1";
            // 
            // statusBarLabel
            // 
            statusBarLabel.Name = "statusBarLabel";
            statusBarLabel.Size = new Size(91, 17);
            statusBarLabel.Text = "0 items selected";
            // 
            // buttonExplorer
            // 
            buttonExplorer.Location = new Point(388, 3);
            buttonExplorer.Margin = new Padding(4, 3, 4, 3);
            buttonExplorer.Name = "buttonExplorer";
            buttonExplorer.Size = new Size(88, 27);
            buttonExplorer.TabIndex = 4;
            buttonExplorer.Text = "Explorer";
            buttonExplorer.UseVisualStyleBackColor = true;
            buttonExplorer.Click +=  ButtonExplorer_Click ;
            // 
            // ExplorerUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ExplorerUserControl";
            Size = new Size(933, 519);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            addressBarPanel.ResumeLayout(false);
            addressBarPanel.PerformLayout();
            toolbarPanel.ResumeLayout(false);
            mainSplitContainer.Panel1.ResumeLayout(false);
            mainSplitContainer.Panel2.ResumeLayout(false);
            ( (System.ComponentModel.ISupportInitialize)mainSplitContainer ).EndInit();
            mainSplitContainer.ResumeLayout(false);
            statusBar.ResumeLayout(false);
            statusBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel addressBarPanel;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button upButton;
        private System.Windows.Forms.Button forwardButton;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.TextBox addressBarTextBox;
        private System.Windows.Forms.FlowLayoutPanel toolbarPanel;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button pasteButton;
        private System.Windows.Forms.Button copyButton;
        private System.Windows.Forms.Button newFolderButton;
        private System.Windows.Forms.SplitContainer mainSplitContainer;
        private TreeViewEx fileSystemTreeView;
        private ListViewEx contentListView;
        private System.Windows.Forms.StatusStrip statusBar;
        private System.Windows.Forms.ToolStripStatusLabel statusBarLabel;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderDateModified;
        private System.Windows.Forms.ColumnHeader columnHeaderType;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private Button buttonExplorer;
    }

}
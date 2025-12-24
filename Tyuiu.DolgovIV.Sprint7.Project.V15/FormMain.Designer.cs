namespace Tyuiu.DolgovIV.Sprint7.Project.V15
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tabControlMain = new TabControl();
            tabPageContracts = new TabPage();
            splitContainerContracts = new SplitContainer();
            dataGridViewContracts = new DataGridView();
            panelContractsTools = new Panel();
            groupBoxContractsSearch = new GroupBox();
            button1 = new Button();
            textBoxSearchContracts = new TextBox();
            labelSearchContracts = new Label();
            groupBoxContractsFile = new GroupBox();
            buttonAddFileContracts = new Button();
            buttonSaveFileContracts = new Button();
            groupBoxContractsEdit = new GroupBox();
            buttonRefreshContracts = new Button();
            buttonEditRowContracts = new Button();
            buttonDelRowContracts = new Button();
            buttonAddRowContracts = new Button();
            tabPageStaff = new TabPage();
            splitContainerStaff = new SplitContainer();
            dataGridViewStaff = new DataGridView();
            panelStaffTools = new Panel();
            groupBoxStaffSearch = new GroupBox();
            buttonSearchStaff = new Button();
            textBoxSearchStaff = new TextBox();
            labelSearchStaff = new Label();
            groupBoxStaffFile = new GroupBox();
            buttonAddFileStaff = new Button();
            buttonSaveFileStaff = new Button();
            groupBoxStaffEdit = new GroupBox();
            buttonRefreshStaff = new Button();
            buttonEditRowStaff = new Button();
            buttonDelRowStaff = new Button();
            buttonAddRowStaff = new Button();
            tabPageStatistics = new TabPage();
            splitContainerStats = new SplitContainer();
            panelLeftStats = new Panel();
            groupBoxContractsStats = new GroupBox();
            labelMinSum = new Label();
            labelMaxSum = new Label();
            labelAvgSum = new Label();
            labelTotalSum = new Label();
            labelTotalContracts = new Label();
            groupBoxStaffStats = new GroupBox();
            labelMinSalary = new Label();
            labelMaxSalary = new Label();
            labelAvgSalary = new Label();
            labelTotalStaff = new Label();
            panelRightStats = new Panel();
            groupBoxCharts = new GroupBox();
            chartSalary = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartContractTypes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            menuStripMain = new MenuStrip();
            toolStripMenuItemFile = new ToolStripMenuItem();
            toolStripMenuItemOpenFile = new ToolStripMenuItem();
            toolStripMenuItemContracts = new ToolStripMenuItem();
            toolStripMenuItemStaff = new ToolStripMenuItem();
            toolStripMenuItemSaveFile = new ToolStripMenuItem();
            toolStripMenuItemContracts1 = new ToolStripMenuItem();
            toolStripMenuItemStaff1 = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripMenuItemCertificate = new ToolStripMenuItem();
            toolStripMenuItemAbout = new ToolStripMenuItem();
            toolStripMenuItemHelp = new ToolStripMenuItem();
            openFileDialogContracts = new OpenFileDialog();
            saveFileDialogContracts = new SaveFileDialog();
            openFileDialogStaff = new OpenFileDialog();
            saveFileDialogStaff = new SaveFileDialog();
            toolTipMain = new ToolTip(components);
            tabControlMain.SuspendLayout();
            tabPageContracts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerContracts).BeginInit();
            splitContainerContracts.Panel1.SuspendLayout();
            splitContainerContracts.Panel2.SuspendLayout();
            splitContainerContracts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts).BeginInit();
            panelContractsTools.SuspendLayout();
            groupBoxContractsSearch.SuspendLayout();
            groupBoxContractsFile.SuspendLayout();
            groupBoxContractsEdit.SuspendLayout();
            tabPageStaff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerStaff).BeginInit();
            splitContainerStaff.Panel1.SuspendLayout();
            splitContainerStaff.Panel2.SuspendLayout();
            splitContainerStaff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStaff).BeginInit();
            panelStaffTools.SuspendLayout();
            groupBoxStaffSearch.SuspendLayout();
            groupBoxStaffFile.SuspendLayout();
            groupBoxStaffEdit.SuspendLayout();
            tabPageStatistics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerStats).BeginInit();
            splitContainerStats.Panel1.SuspendLayout();
            splitContainerStats.Panel2.SuspendLayout();
            splitContainerStats.SuspendLayout();
            panelLeftStats.SuspendLayout();
            groupBoxContractsStats.SuspendLayout();
            groupBoxStaffStats.SuspendLayout();
            panelRightStats.SuspendLayout();
            groupBoxCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSalary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartContractTypes).BeginInit();
            menuStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlMain.Controls.Add(tabPageContracts);
            tabControlMain.Controls.Add(tabPageStaff);
            tabControlMain.Controls.Add(tabPageStatistics);
            tabControlMain.Location = new Point(0, 24);
            tabControlMain.Margin = new Padding(4, 3, 4, 3);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1144, 652);
            tabControlMain.TabIndex = 0;
            // 
            // tabPageContracts
            // 
            tabPageContracts.Controls.Add(splitContainerContracts);
            tabPageContracts.Location = new Point(4, 24);
            tabPageContracts.Margin = new Padding(4, 3, 4, 3);
            tabPageContracts.Name = "tabPageContracts";
            tabPageContracts.Padding = new Padding(4, 3, 4, 3);
            tabPageContracts.Size = new Size(1136, 624);
            tabPageContracts.TabIndex = 0;
            tabPageContracts.Text = "Договоры";
            tabPageContracts.UseVisualStyleBackColor = true;
            // 
            // splitContainerContracts
            // 
            splitContainerContracts.Dock = DockStyle.Fill;
            splitContainerContracts.Location = new Point(4, 3);
            splitContainerContracts.Margin = new Padding(4, 3, 4, 3);
            splitContainerContracts.Name = "splitContainerContracts";
            splitContainerContracts.Orientation = Orientation.Horizontal;
            // 
            // splitContainerContracts.Panel1
            // 
            splitContainerContracts.Panel1.Controls.Add(dataGridViewContracts);
            // 
            // splitContainerContracts.Panel2
            // 
            splitContainerContracts.Panel2.Controls.Add(panelContractsTools);
            splitContainerContracts.Size = new Size(1128, 618);
            splitContainerContracts.SplitterDistance = 466;
            splitContainerContracts.SplitterWidth = 5;
            splitContainerContracts.TabIndex = 0;
            // 
            // dataGridViewContracts
            // 
            dataGridViewContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewContracts.Dock = DockStyle.Fill;
            dataGridViewContracts.Location = new Point(0, 0);
            dataGridViewContracts.Margin = new Padding(4, 3, 4, 3);
            dataGridViewContracts.Name = "dataGridViewContracts";
            dataGridViewContracts.Size = new Size(1128, 466);
            dataGridViewContracts.TabIndex = 0;
            dataGridViewContracts.CellContentClick += dataGridViewContracts_CellContentClick;
            // 
            // panelContractsTools
            // 
            panelContractsTools.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            panelContractsTools.Controls.Add(groupBoxContractsSearch);
            panelContractsTools.Controls.Add(groupBoxContractsFile);
            panelContractsTools.Controls.Add(groupBoxContractsEdit);
            panelContractsTools.Location = new Point(0, -7);
            panelContractsTools.Margin = new Padding(4, 3, 4, 3);
            panelContractsTools.Name = "panelContractsTools";
            panelContractsTools.Size = new Size(1132, 146);
            panelContractsTools.TabIndex = 0;
            // 
            // groupBoxContractsSearch
            // 
            groupBoxContractsSearch.Controls.Add(button1);
            groupBoxContractsSearch.Controls.Add(textBoxSearchContracts);
            groupBoxContractsSearch.Controls.Add(labelSearchContracts);
            groupBoxContractsSearch.Location = new Point(642, 41);
            groupBoxContractsSearch.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsSearch.Name = "groupBoxContractsSearch";
            groupBoxContractsSearch.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsSearch.Size = new Size(485, 69);
            groupBoxContractsSearch.TabIndex = 2;
            groupBoxContractsSearch.TabStop = false;
            groupBoxContractsSearch.Text = "Поиск";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Location = new Point(328, 22);
            button1.Name = "button1";
            button1.Size = new Size(119, 31);
            button1.TabIndex = 3;
            button1.Text = "Найти";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonSearchContracts_Click;
            // 
            // textBoxSearchContracts
            // 
            textBoxSearchContracts.Location = new Point(12, 37);
            textBoxSearchContracts.Margin = new Padding(4, 3, 4, 3);
            textBoxSearchContracts.Name = "textBoxSearchContracts";
            textBoxSearchContracts.Size = new Size(268, 23);
            textBoxSearchContracts.TabIndex = 1;
            // 
            // labelSearchContracts
            // 
            labelSearchContracts.AutoSize = true;
            labelSearchContracts.Location = new Point(12, 19);
            labelSearchContracts.Margin = new Padding(4, 0, 4, 0);
            labelSearchContracts.Name = "labelSearchContracts";
            labelSearchContracts.Size = new Size(99, 15);
            labelSearchContracts.TabIndex = 0;
            labelSearchContracts.Text = "Поиск по тексту:";
            // 
            // groupBoxContractsFile
            // 
            groupBoxContractsFile.Controls.Add(buttonAddFileContracts);
            groupBoxContractsFile.Controls.Add(buttonSaveFileContracts);
            groupBoxContractsFile.Location = new Point(16, 41);
            groupBoxContractsFile.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsFile.Name = "groupBoxContractsFile";
            groupBoxContractsFile.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsFile.Size = new Size(233, 69);
            groupBoxContractsFile.TabIndex = 1;
            groupBoxContractsFile.TabStop = false;
            groupBoxContractsFile.Text = "Файл";
            // 
            // buttonAddFileContracts
            // 
            buttonAddFileContracts.Location = new Point(23, 29);
            buttonAddFileContracts.Margin = new Padding(4, 3, 4, 3);
            buttonAddFileContracts.Name = "buttonAddFileContracts";
            buttonAddFileContracts.Size = new Size(88, 34);
            buttonAddFileContracts.TabIndex = 1;
            buttonAddFileContracts.Text = "Загрузить";
            toolTipMain.SetToolTip(buttonAddFileContracts, "Загрузить файл");
            buttonAddFileContracts.UseVisualStyleBackColor = true;
            buttonAddFileContracts.Click += buttonAddFileContracts_Click;
            // 
            // buttonSaveFileContracts
            // 
            buttonSaveFileContracts.Enabled = false;
            buttonSaveFileContracts.Location = new Point(122, 29);
            buttonSaveFileContracts.Margin = new Padding(4, 3, 4, 3);
            buttonSaveFileContracts.Name = "buttonSaveFileContracts";
            buttonSaveFileContracts.Size = new Size(88, 34);
            buttonSaveFileContracts.TabIndex = 0;
            buttonSaveFileContracts.Text = "Сохранить";
            toolTipMain.SetToolTip(buttonSaveFileContracts, "Сохранить данные в файл");
            buttonSaveFileContracts.UseVisualStyleBackColor = true;
            buttonSaveFileContracts.Click += buttonSaveFileContracts_Click;
            // 
            // groupBoxContractsEdit
            // 
            groupBoxContractsEdit.Controls.Add(buttonRefreshContracts);
            groupBoxContractsEdit.Controls.Add(buttonEditRowContracts);
            groupBoxContractsEdit.Controls.Add(buttonDelRowContracts);
            groupBoxContractsEdit.Controls.Add(buttonAddRowContracts);
            groupBoxContractsEdit.Location = new Point(257, 41);
            groupBoxContractsEdit.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsEdit.Name = "groupBoxContractsEdit";
            groupBoxContractsEdit.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsEdit.Size = new Size(373, 69);
            groupBoxContractsEdit.TabIndex = 0;
            groupBoxContractsEdit.TabStop = false;
            groupBoxContractsEdit.Text = "Редактирование данных";
            // 
            // buttonRefreshContracts
            // 
            buttonRefreshContracts.Enabled = false;
            buttonRefreshContracts.Location = new Point(271, 29);
            buttonRefreshContracts.Margin = new Padding(4, 3, 4, 3);
            buttonRefreshContracts.Name = "buttonRefreshContracts";
            buttonRefreshContracts.Size = new Size(94, 34);
            buttonRefreshContracts.TabIndex = 3;
            buttonRefreshContracts.Text = "Обновить";
            toolTipMain.SetToolTip(buttonRefreshContracts, "Обновить данные");
            buttonRefreshContracts.UseVisualStyleBackColor = true;
            buttonRefreshContracts.Click += buttonRefreshContracts_Click;
            // 
            // buttonEditRowContracts
            // 
            buttonEditRowContracts.Enabled = false;
            buttonEditRowContracts.Location = new Point(162, 29);
            buttonEditRowContracts.Margin = new Padding(4, 3, 4, 3);
            buttonEditRowContracts.Name = "buttonEditRowContracts";
            buttonEditRowContracts.Size = new Size(101, 34);
            buttonEditRowContracts.TabIndex = 2;
            buttonEditRowContracts.Text = "Редактировать";
            toolTipMain.SetToolTip(buttonEditRowContracts, "Включить режим редактирования");
            buttonEditRowContracts.UseVisualStyleBackColor = true;
            buttonEditRowContracts.Click += buttonEditRowContracts_Click;
            // 
            // buttonDelRowContracts
            // 
            buttonDelRowContracts.Enabled = false;
            buttonDelRowContracts.Location = new Point(84, 29);
            buttonDelRowContracts.Margin = new Padding(4, 3, 4, 3);
            buttonDelRowContracts.Name = "buttonDelRowContracts";
            buttonDelRowContracts.Size = new Size(70, 34);
            buttonDelRowContracts.TabIndex = 1;
            buttonDelRowContracts.Text = "Удалить";
            toolTipMain.SetToolTip(buttonDelRowContracts, "Удалить строку");
            buttonDelRowContracts.UseVisualStyleBackColor = true;
            buttonDelRowContracts.Click += buttonDelRowContracts_Click;
            // 
            // buttonAddRowContracts
            // 
            buttonAddRowContracts.Enabled = false;
            buttonAddRowContracts.Location = new Point(6, 29);
            buttonAddRowContracts.Margin = new Padding(4, 3, 4, 3);
            buttonAddRowContracts.Name = "buttonAddRowContracts";
            buttonAddRowContracts.Size = new Size(70, 34);
            buttonAddRowContracts.TabIndex = 0;
            buttonAddRowContracts.Text = "Добавить";
            toolTipMain.SetToolTip(buttonAddRowContracts, "Добавить пустую строку");
            buttonAddRowContracts.UseVisualStyleBackColor = true;
            buttonAddRowContracts.Click += buttonAddRowContracts_Click;
            // 
            // tabPageStaff
            // 
            tabPageStaff.Controls.Add(splitContainerStaff);
            tabPageStaff.Location = new Point(4, 24);
            tabPageStaff.Margin = new Padding(4, 3, 4, 3);
            tabPageStaff.Name = "tabPageStaff";
            tabPageStaff.Padding = new Padding(4, 3, 4, 3);
            tabPageStaff.Size = new Size(1136, 624);
            tabPageStaff.TabIndex = 1;
            tabPageStaff.Text = "Сотрудники";
            tabPageStaff.UseVisualStyleBackColor = true;
            // 
            // splitContainerStaff
            // 
            splitContainerStaff.Dock = DockStyle.Fill;
            splitContainerStaff.Location = new Point(4, 3);
            splitContainerStaff.Margin = new Padding(4, 3, 4, 3);
            splitContainerStaff.Name = "splitContainerStaff";
            splitContainerStaff.Orientation = Orientation.Horizontal;
            // 
            // splitContainerStaff.Panel1
            // 
            splitContainerStaff.Panel1.Controls.Add(dataGridViewStaff);
            // 
            // splitContainerStaff.Panel2
            // 
            splitContainerStaff.Panel2.Controls.Add(panelStaffTools);
            splitContainerStaff.Size = new Size(1128, 618);
            splitContainerStaff.SplitterDistance = 466;
            splitContainerStaff.SplitterWidth = 5;
            splitContainerStaff.TabIndex = 0;
            // 
            // dataGridViewStaff
            // 
            dataGridViewStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStaff.Dock = DockStyle.Fill;
            dataGridViewStaff.Location = new Point(0, 0);
            dataGridViewStaff.Margin = new Padding(4, 3, 4, 3);
            dataGridViewStaff.Name = "dataGridViewStaff";
            dataGridViewStaff.Size = new Size(1128, 466);
            dataGridViewStaff.TabIndex = 0;
            // 
            // panelStaffTools
            // 
            panelStaffTools.Controls.Add(groupBoxStaffSearch);
            panelStaffTools.Controls.Add(groupBoxStaffFile);
            panelStaffTools.Controls.Add(groupBoxStaffEdit);
            panelStaffTools.Dock = DockStyle.Fill;
            panelStaffTools.Location = new Point(0, 0);
            panelStaffTools.Margin = new Padding(4, 3, 4, 3);
            panelStaffTools.Name = "panelStaffTools";
            panelStaffTools.Size = new Size(1128, 147);
            panelStaffTools.TabIndex = 0;
            // 
            // groupBoxStaffSearch
            // 
            groupBoxStaffSearch.Controls.Add(buttonSearchStaff);
            groupBoxStaffSearch.Controls.Add(textBoxSearchStaff);
            groupBoxStaffSearch.Controls.Add(labelSearchStaff);
            groupBoxStaffSearch.Location = new Point(642, 41);
            groupBoxStaffSearch.Margin = new Padding(4, 3, 4, 3);
            groupBoxStaffSearch.Name = "groupBoxStaffSearch";
            groupBoxStaffSearch.Padding = new Padding(4, 3, 4, 3);
            groupBoxStaffSearch.Size = new Size(485, 69);
            groupBoxStaffSearch.TabIndex = 2;
            groupBoxStaffSearch.TabStop = false;
            groupBoxStaffSearch.Text = "Поиск";
            // 
            // buttonSearchStaff
            // 
            buttonSearchStaff.Location = new Point(328, 22);
            buttonSearchStaff.Name = "buttonSearchStaff";
            buttonSearchStaff.Size = new Size(119, 31);
            buttonSearchStaff.TabIndex = 2;
            buttonSearchStaff.Text = "Найти";
            buttonSearchStaff.UseVisualStyleBackColor = true;
            buttonSearchStaff.Click += buttonSearchStaff_Click;
            // 
            // textBoxSearchStaff
            // 
            textBoxSearchStaff.Location = new Point(12, 37);
            textBoxSearchStaff.Margin = new Padding(4, 3, 4, 3);
            textBoxSearchStaff.Name = "textBoxSearchStaff";
            textBoxSearchStaff.Size = new Size(268, 23);
            textBoxSearchStaff.TabIndex = 1;
            // 
            // labelSearchStaff
            // 
            labelSearchStaff.AutoSize = true;
            labelSearchStaff.Location = new Point(12, 19);
            labelSearchStaff.Margin = new Padding(4, 0, 4, 0);
            labelSearchStaff.Name = "labelSearchStaff";
            labelSearchStaff.Size = new Size(99, 15);
            labelSearchStaff.TabIndex = 0;
            labelSearchStaff.Text = "Поиск по тексту:";
            // 
            // groupBoxStaffFile
            // 
            groupBoxStaffFile.Controls.Add(buttonAddFileStaff);
            groupBoxStaffFile.Controls.Add(buttonSaveFileStaff);
            groupBoxStaffFile.Location = new Point(16, 41);
            groupBoxStaffFile.Margin = new Padding(4, 3, 4, 3);
            groupBoxStaffFile.Name = "groupBoxStaffFile";
            groupBoxStaffFile.Padding = new Padding(4, 3, 4, 3);
            groupBoxStaffFile.Size = new Size(233, 69);
            groupBoxStaffFile.TabIndex = 1;
            groupBoxStaffFile.TabStop = false;
            groupBoxStaffFile.Text = "Файл";
            // 
            // buttonAddFileStaff
            // 
            buttonAddFileStaff.Location = new Point(23, 29);
            buttonAddFileStaff.Margin = new Padding(4, 3, 4, 3);
            buttonAddFileStaff.Name = "buttonAddFileStaff";
            buttonAddFileStaff.Size = new Size(88, 34);
            buttonAddFileStaff.TabIndex = 1;
            buttonAddFileStaff.Text = "Загрузить";
            toolTipMain.SetToolTip(buttonAddFileStaff, "Загрузить файл");
            buttonAddFileStaff.UseVisualStyleBackColor = true;
            buttonAddFileStaff.Click += buttonAddFileStaff_Click;
            // 
            // buttonSaveFileStaff
            // 
            buttonSaveFileStaff.Enabled = false;
            buttonSaveFileStaff.Location = new Point(122, 29);
            buttonSaveFileStaff.Margin = new Padding(4, 3, 4, 3);
            buttonSaveFileStaff.Name = "buttonSaveFileStaff";
            buttonSaveFileStaff.Size = new Size(88, 34);
            buttonSaveFileStaff.TabIndex = 0;
            buttonSaveFileStaff.Text = "Сохранить";
            toolTipMain.SetToolTip(buttonSaveFileStaff, "Сохранить данные в файл");
            buttonSaveFileStaff.UseVisualStyleBackColor = true;
            buttonSaveFileStaff.Click += buttonSaveFileStaff_Click;
            // 
            // groupBoxStaffEdit
            // 
            groupBoxStaffEdit.Controls.Add(buttonRefreshStaff);
            groupBoxStaffEdit.Controls.Add(buttonEditRowStaff);
            groupBoxStaffEdit.Controls.Add(buttonDelRowStaff);
            groupBoxStaffEdit.Controls.Add(buttonAddRowStaff);
            groupBoxStaffEdit.Location = new Point(261, 41);
            groupBoxStaffEdit.Margin = new Padding(4, 3, 4, 3);
            groupBoxStaffEdit.Name = "groupBoxStaffEdit";
            groupBoxStaffEdit.Padding = new Padding(4, 3, 4, 3);
            groupBoxStaffEdit.Size = new Size(373, 69);
            groupBoxStaffEdit.TabIndex = 0;
            groupBoxStaffEdit.TabStop = false;
            groupBoxStaffEdit.Text = "Редактирование данных";
            // 
            // buttonRefreshStaff
            // 
            buttonRefreshStaff.Enabled = false;
            buttonRefreshStaff.Location = new Point(271, 29);
            buttonRefreshStaff.Margin = new Padding(4, 3, 4, 3);
            buttonRefreshStaff.Name = "buttonRefreshStaff";
            buttonRefreshStaff.Size = new Size(94, 34);
            buttonRefreshStaff.TabIndex = 3;
            buttonRefreshStaff.Text = "Обновить";
            toolTipMain.SetToolTip(buttonRefreshStaff, "Обновить данные");
            buttonRefreshStaff.UseVisualStyleBackColor = true;
            buttonRefreshStaff.Click += buttonRefreshStaff_Click;
            // 
            // buttonEditRowStaff
            // 
            buttonEditRowStaff.Enabled = false;
            buttonEditRowStaff.Location = new Point(162, 29);
            buttonEditRowStaff.Margin = new Padding(4, 3, 4, 3);
            buttonEditRowStaff.Name = "buttonEditRowStaff";
            buttonEditRowStaff.Size = new Size(101, 34);
            buttonEditRowStaff.TabIndex = 2;
            buttonEditRowStaff.Text = "Редактировать";
            toolTipMain.SetToolTip(buttonEditRowStaff, "Включить режим редактирования");
            buttonEditRowStaff.UseVisualStyleBackColor = true;
            buttonEditRowStaff.Click += buttonEditRowStaff_Click;
            // 
            // buttonDelRowStaff
            // 
            buttonDelRowStaff.Enabled = false;
            buttonDelRowStaff.Location = new Point(84, 29);
            buttonDelRowStaff.Margin = new Padding(4, 3, 4, 3);
            buttonDelRowStaff.Name = "buttonDelRowStaff";
            buttonDelRowStaff.Size = new Size(70, 34);
            buttonDelRowStaff.TabIndex = 1;
            buttonDelRowStaff.Text = "Удалить";
            toolTipMain.SetToolTip(buttonDelRowStaff, "Удалить строку");
            buttonDelRowStaff.UseVisualStyleBackColor = true;
            buttonDelRowStaff.Click += buttonDelRowStaff_Click;
            // 
            // buttonAddRowStaff
            // 
            buttonAddRowStaff.Enabled = false;
            buttonAddRowStaff.Location = new Point(6, 29);
            buttonAddRowStaff.Margin = new Padding(4, 3, 4, 3);
            buttonAddRowStaff.Name = "buttonAddRowStaff";
            buttonAddRowStaff.Size = new Size(70, 34);
            buttonAddRowStaff.TabIndex = 0;
            buttonAddRowStaff.Text = "Добавить";
            toolTipMain.SetToolTip(buttonAddRowStaff, "Добавить строку");
            buttonAddRowStaff.UseVisualStyleBackColor = true;
            buttonAddRowStaff.Click += buttonAddRowStaff_Click;
            // 
            // tabPageStatistics
            // 
            tabPageStatistics.Controls.Add(splitContainerStats);
            tabPageStatistics.Location = new Point(4, 24);
            tabPageStatistics.Margin = new Padding(4, 3, 4, 3);
            tabPageStatistics.Name = "tabPageStatistics";
            tabPageStatistics.Padding = new Padding(4, 3, 4, 3);
            tabPageStatistics.Size = new Size(1136, 624);
            tabPageStatistics.TabIndex = 2;
            tabPageStatistics.Text = "Статистика";
            tabPageStatistics.UseVisualStyleBackColor = true;
            // 
            // splitContainerStats
            // 
            splitContainerStats.Dock = DockStyle.Fill;
            splitContainerStats.Location = new Point(4, 3);
            splitContainerStats.Margin = new Padding(4, 3, 4, 3);
            splitContainerStats.Name = "splitContainerStats";
            // 
            // splitContainerStats.Panel1
            // 
            splitContainerStats.Panel1.Controls.Add(panelLeftStats);
            // 
            // splitContainerStats.Panel2
            // 
            splitContainerStats.Panel2.Controls.Add(panelRightStats);
            splitContainerStats.Size = new Size(1128, 618);
            splitContainerStats.SplitterDistance = 371;
            splitContainerStats.SplitterWidth = 5;
            splitContainerStats.TabIndex = 0;
            // 
            // panelLeftStats
            // 
            panelLeftStats.Controls.Add(groupBoxContractsStats);
            panelLeftStats.Controls.Add(groupBoxStaffStats);
            panelLeftStats.Dock = DockStyle.Fill;
            panelLeftStats.Location = new Point(0, 0);
            panelLeftStats.Margin = new Padding(4, 3, 4, 3);
            panelLeftStats.Name = "panelLeftStats";
            panelLeftStats.Size = new Size(371, 618);
            panelLeftStats.TabIndex = 0;
            // 
            // groupBoxContractsStats
            // 
            groupBoxContractsStats.Controls.Add(labelMinSum);
            groupBoxContractsStats.Controls.Add(labelMaxSum);
            groupBoxContractsStats.Controls.Add(labelAvgSum);
            groupBoxContractsStats.Controls.Add(labelTotalSum);
            groupBoxContractsStats.Controls.Add(labelTotalContracts);
            groupBoxContractsStats.Dock = DockStyle.Top;
            groupBoxContractsStats.Location = new Point(0, 0);
            groupBoxContractsStats.Margin = new Padding(4, 3, 4, 3);
            groupBoxContractsStats.Name = "groupBoxContractsStats";
            groupBoxContractsStats.Padding = new Padding(4, 3, 4, 3);
            groupBoxContractsStats.Size = new Size(371, 288);
            groupBoxContractsStats.TabIndex = 0;
            groupBoxContractsStats.TabStop = false;
            groupBoxContractsStats.Text = "Статистика по договорам";
            // 
            // labelMinSum
            // 
            labelMinSum.AutoSize = true;
            labelMinSum.Location = new Point(12, 185);
            labelMinSum.Margin = new Padding(4, 0, 4, 0);
            labelMinSum.Name = "labelMinSum";
            labelMinSum.Size = new Size(163, 15);
            labelMinSum.TabIndex = 4;
            labelMinSum.Text = "Минимальная сумма: 0 руб.";
            // 
            // labelMaxSum
            // 
            labelMaxSum.AutoSize = true;
            labelMaxSum.Location = new Point(12, 150);
            labelMaxSum.Margin = new Padding(4, 0, 4, 0);
            labelMaxSum.Name = "labelMaxSum";
            labelMaxSum.Size = new Size(167, 15);
            labelMaxSum.TabIndex = 3;
            labelMaxSum.Text = "Максимальная сумма: 0 руб.";
            // 
            // labelAvgSum
            // 
            labelAvgSum.AutoSize = true;
            labelAvgSum.Location = new Point(12, 115);
            labelAvgSum.Margin = new Padding(4, 0, 4, 0);
            labelAvgSum.Name = "labelAvgSum";
            labelAvgSum.Size = new Size(130, 15);
            labelAvgSum.TabIndex = 2;
            labelAvgSum.Text = "Средняя сумма: 0 руб.";
            // 
            // labelTotalSum
            // 
            labelTotalSum.AutoSize = true;
            labelTotalSum.Location = new Point(12, 81);
            labelTotalSum.Margin = new Padding(4, 0, 4, 0);
            labelTotalSum.Name = "labelTotalSum";
            labelTotalSum.Size = new Size(123, 15);
            labelTotalSum.TabIndex = 1;
            labelTotalSum.Text = "Общая сумма: 0 руб.";
            // 
            // labelTotalContracts
            // 
            labelTotalContracts.AutoSize = true;
            labelTotalContracts.Location = new Point(12, 46);
            labelTotalContracts.Margin = new Padding(4, 0, 4, 0);
            labelTotalContracts.Name = "labelTotalContracts";
            labelTotalContracts.Size = new Size(111, 15);
            labelTotalContracts.TabIndex = 0;
            labelTotalContracts.Text = "Всего договоров: 0";
            // 
            // groupBoxStaffStats
            // 
            groupBoxStaffStats.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxStaffStats.Controls.Add(labelMinSalary);
            groupBoxStaffStats.Controls.Add(labelMaxSalary);
            groupBoxStaffStats.Controls.Add(labelAvgSalary);
            groupBoxStaffStats.Controls.Add(labelTotalStaff);
            groupBoxStaffStats.Location = new Point(0, 328);
            groupBoxStaffStats.Margin = new Padding(4, 3, 4, 3);
            groupBoxStaffStats.Name = "groupBoxStaffStats";
            groupBoxStaffStats.Padding = new Padding(4, 3, 4, 3);
            groupBoxStaffStats.Size = new Size(373, 285);
            groupBoxStaffStats.TabIndex = 1;
            groupBoxStaffStats.TabStop = false;
            groupBoxStaffStats.Text = "Статистика по сотрудникам";
            // 
            // labelMinSalary
            // 
            labelMinSalary.AutoSize = true;
            labelMinSalary.Location = new Point(12, 150);
            labelMinSalary.Margin = new Padding(4, 0, 4, 0);
            labelMinSalary.Name = "labelMinSalary";
            labelMinSalary.Size = new Size(163, 15);
            labelMinSalary.TabIndex = 3;
            labelMinSalary.Text = "Минимальный оклад: 0 руб.";
            // 
            // labelMaxSalary
            // 
            labelMaxSalary.AutoSize = true;
            labelMaxSalary.Location = new Point(12, 115);
            labelMaxSalary.Margin = new Padding(4, 0, 4, 0);
            labelMaxSalary.Name = "labelMaxSalary";
            labelMaxSalary.Size = new Size(167, 15);
            labelMaxSalary.TabIndex = 2;
            labelMaxSalary.Text = "Максимальный оклад: 0 руб.";
            // 
            // labelAvgSalary
            // 
            labelAvgSalary.AutoSize = true;
            labelAvgSalary.Location = new Point(12, 81);
            labelAvgSalary.Margin = new Padding(4, 0, 4, 0);
            labelAvgSalary.Name = "labelAvgSalary";
            labelAvgSalary.Size = new Size(128, 15);
            labelAvgSalary.TabIndex = 1;
            labelAvgSalary.Text = "Средний оклад: 0 руб.";
            // 
            // labelTotalStaff
            // 
            labelTotalStaff.AutoSize = true;
            labelTotalStaff.Location = new Point(12, 46);
            labelTotalStaff.Margin = new Padding(4, 0, 4, 0);
            labelTotalStaff.Name = "labelTotalStaff";
            labelTotalStaff.Size = new Size(123, 15);
            labelTotalStaff.TabIndex = 0;
            labelTotalStaff.Text = "Всего сотрудников: 0";
            // 
            // panelRightStats
            // 
            panelRightStats.Controls.Add(groupBoxCharts);
            panelRightStats.Dock = DockStyle.Fill;
            panelRightStats.Location = new Point(0, 0);
            panelRightStats.Margin = new Padding(4, 3, 4, 3);
            panelRightStats.Name = "panelRightStats";
            panelRightStats.Size = new Size(752, 618);
            panelRightStats.TabIndex = 0;
            // 
            // groupBoxCharts
            // 
            groupBoxCharts.Controls.Add(chartSalary);
            groupBoxCharts.Controls.Add(chartContractTypes);
            groupBoxCharts.Dock = DockStyle.Fill;
            groupBoxCharts.Location = new Point(0, 0);
            groupBoxCharts.Margin = new Padding(4, 3, 4, 3);
            groupBoxCharts.Name = "groupBoxCharts";
            groupBoxCharts.Padding = new Padding(4, 3, 4, 3);
            groupBoxCharts.Size = new Size(752, 618);
            groupBoxCharts.TabIndex = 0;
            groupBoxCharts.TabStop = false;
            groupBoxCharts.Text = "Графики";
            // 
            // chartSalary
            // 
            chartSalary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chartArea1.Name = "ChartArea1";
            chartSalary.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartSalary.Legends.Add(legend1);
            chartSalary.Location = new Point(4, 324);
            chartSalary.Margin = new Padding(4, 3, 4, 3);
            chartSalary.Name = "chartSalary";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Должность";
            chartSalary.Series.Add(series1);
            chartSalary.Size = new Size(744, 288);
            chartSalary.TabIndex = 2;
            chartSalary.Text = "chart1";
            // 
            // chartContractTypes
            // 
            chartArea2.Name = "ChartArea1";
            chartContractTypes.ChartAreas.Add(chartArea2);
            chartContractTypes.Dock = DockStyle.Top;
            legend2.Name = "Legend1";
            chartContractTypes.Legends.Add(legend2);
            chartContractTypes.Location = new Point(4, 19);
            chartContractTypes.Margin = new Padding(4, 3, 4, 3);
            chartContractTypes.Name = "chartContractTypes";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Вид договора";
            chartContractTypes.Series.Add(series2);
            chartContractTypes.Size = new Size(744, 288);
            chartContractTypes.TabIndex = 0;
            chartContractTypes.Text = "chart1";
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new ToolStripItem[] { toolStripMenuItemFile, toolStripMenuItemCertificate });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Padding = new Padding(7, 2, 0, 2);
            menuStripMain.Size = new Size(1144, 24);
            menuStripMain.TabIndex = 1;
            menuStripMain.Text = "menuStrip1";
            menuStripMain.ItemClicked += menuStripMain_ItemClicked;
            // 
            // toolStripMenuItemFile
            // 
            toolStripMenuItemFile.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemOpenFile, toolStripMenuItemSaveFile, toolStripSeparator1 });
            toolStripMenuItemFile.Name = "toolStripMenuItemFile";
            toolStripMenuItemFile.Size = new Size(48, 20);
            toolStripMenuItemFile.Text = "Файл";
            // 
            // toolStripMenuItemOpenFile
            // 
            toolStripMenuItemOpenFile.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemContracts, toolStripMenuItemStaff });
            toolStripMenuItemOpenFile.Name = "toolStripMenuItemOpenFile";
            toolStripMenuItemOpenFile.Size = new Size(164, 22);
            toolStripMenuItemOpenFile.Text = "Открыть файл";
            // 
            // toolStripMenuItemContracts
            // 
            toolStripMenuItemContracts.Name = "toolStripMenuItemContracts";
            toolStripMenuItemContracts.Size = new Size(140, 22);
            toolStripMenuItemContracts.Text = "Договоры";
            toolStripMenuItemContracts.Click += buttonAddFileContracts_Click;
            // 
            // toolStripMenuItemStaff
            // 
            toolStripMenuItemStaff.Name = "toolStripMenuItemStaff";
            toolStripMenuItemStaff.Size = new Size(140, 22);
            toolStripMenuItemStaff.Text = "Сотрудники";
            toolStripMenuItemStaff.Click += buttonAddFileStaff_Click;
            // 
            // toolStripMenuItemSaveFile
            // 
            toolStripMenuItemSaveFile.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemContracts1, toolStripMenuItemStaff1 });
            toolStripMenuItemSaveFile.Name = "toolStripMenuItemSaveFile";
            toolStripMenuItemSaveFile.Size = new Size(164, 22);
            toolStripMenuItemSaveFile.Text = "Сохранить файл";
            // 
            // toolStripMenuItemContracts1
            // 
            toolStripMenuItemContracts1.Name = "toolStripMenuItemContracts1";
            toolStripMenuItemContracts1.Size = new Size(140, 22);
            toolStripMenuItemContracts1.Text = "Договоры";
            toolStripMenuItemContracts1.Click += buttonSaveFileContracts_Click;
            // 
            // toolStripMenuItemStaff1
            // 
            toolStripMenuItemStaff1.Name = "toolStripMenuItemStaff1";
            toolStripMenuItemStaff1.Size = new Size(140, 22);
            toolStripMenuItemStaff1.Text = "Сотрудники";
            toolStripMenuItemStaff1.Click += buttonSaveFileStaff_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(161, 6);
            // 
            // toolStripMenuItemCertificate
            // 
            toolStripMenuItemCertificate.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemAbout, toolStripMenuItemHelp });
            toolStripMenuItemCertificate.Name = "toolStripMenuItemCertificate";
            toolStripMenuItemCertificate.Size = new Size(65, 20);
            toolStripMenuItemCertificate.Text = "Справка";
            // 
            // toolStripMenuItemAbout
            // 
            toolStripMenuItemAbout.Name = "toolStripMenuItemAbout";
            toolStripMenuItemAbout.Size = new Size(221, 22);
            toolStripMenuItemAbout.Text = "О программе";
            toolStripMenuItemAbout.Click += ToolStripMenuItemHelp_Click;
            // 
            // toolStripMenuItemHelp
            // 
            toolStripMenuItemHelp.Name = "toolStripMenuItemHelp";
            toolStripMenuItemHelp.Size = new Size(221, 22);
            toolStripMenuItemHelp.Text = "Руководство пользователя";
            toolStripMenuItemHelp.Click += ToolStripMenuItemCertificate_Click;
            // 
            // openFileDialogContracts
            // 
            openFileDialogContracts.FileName = "openFileDialog1";
            // 
            // saveFileDialogContracts
            // 
            saveFileDialogContracts.DefaultExt = "csv";
            saveFileDialogContracts.FileName = "contracts.csv";
            saveFileDialogContracts.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            // 
            // openFileDialogStaff
            // 
            openFileDialogStaff.FileName = "openFileDialog1";
            // 
            // saveFileDialogStaff
            // 
            saveFileDialogStaff.DefaultExt = "csv";
            saveFileDialogStaff.FileName = "employees.csv";
            saveFileDialogStaff.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            // 
            // toolTipMain
            // 
            toolTipMain.Popup += toolTipMain_Popup;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 676);
            Controls.Add(tabControlMain);
            Controls.Add(menuStripMain);
            MainMenuStrip = menuStripMain;
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(1160, 715);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Договорная деятельность организации";
            Load += FormMain_Load;
            tabControlMain.ResumeLayout(false);
            tabPageContracts.ResumeLayout(false);
            splitContainerContracts.Panel1.ResumeLayout(false);
            splitContainerContracts.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerContracts).EndInit();
            splitContainerContracts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewContracts).EndInit();
            panelContractsTools.ResumeLayout(false);
            groupBoxContractsSearch.ResumeLayout(false);
            groupBoxContractsSearch.PerformLayout();
            groupBoxContractsFile.ResumeLayout(false);
            groupBoxContractsEdit.ResumeLayout(false);
            tabPageStaff.ResumeLayout(false);
            splitContainerStaff.Panel1.ResumeLayout(false);
            splitContainerStaff.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerStaff).EndInit();
            splitContainerStaff.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewStaff).EndInit();
            panelStaffTools.ResumeLayout(false);
            groupBoxStaffSearch.ResumeLayout(false);
            groupBoxStaffSearch.PerformLayout();
            groupBoxStaffFile.ResumeLayout(false);
            groupBoxStaffEdit.ResumeLayout(false);
            tabPageStatistics.ResumeLayout(false);
            splitContainerStats.Panel1.ResumeLayout(false);
            splitContainerStats.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerStats).EndInit();
            splitContainerStats.ResumeLayout(false);
            panelLeftStats.ResumeLayout(false);
            groupBoxContractsStats.ResumeLayout(false);
            groupBoxContractsStats.PerformLayout();
            groupBoxStaffStats.ResumeLayout(false);
            groupBoxStaffStats.PerformLayout();
            panelRightStats.ResumeLayout(false);
            groupBoxCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartSalary).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartContractTypes).EndInit();
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageContracts;
        private System.Windows.Forms.TabPage tabPageStaff;
        private System.Windows.Forms.TabPage tabPageStatistics;
        private System.Windows.Forms.SplitContainer splitContainerContracts;
        private System.Windows.Forms.DataGridView dataGridViewContracts;
        private System.Windows.Forms.Panel panelContractsTools;
        private System.Windows.Forms.GroupBox groupBoxContractsFile;
        private System.Windows.Forms.Button buttonAddFileContracts;
        private System.Windows.Forms.Button buttonSaveFileContracts;
        private System.Windows.Forms.GroupBox groupBoxContractsEdit;
        private System.Windows.Forms.Button buttonRefreshContracts;
        private System.Windows.Forms.Button buttonEditRowContracts;
        private System.Windows.Forms.Button buttonDelRowContracts;
        private System.Windows.Forms.Button buttonAddRowContracts;
        private System.Windows.Forms.GroupBox groupBoxContractsSearch;
        private System.Windows.Forms.TextBox textBoxSearchContracts;
        private System.Windows.Forms.Label labelSearchContracts;
        private System.Windows.Forms.SplitContainer splitContainerStaff;
        private System.Windows.Forms.DataGridView dataGridViewStaff;
        private System.Windows.Forms.Panel panelStaffTools;
        private System.Windows.Forms.GroupBox groupBoxStaffSearch;
        private System.Windows.Forms.TextBox textBoxSearchStaff;
        private System.Windows.Forms.Label labelSearchStaff;
        private System.Windows.Forms.GroupBox groupBoxStaffFile;
        private System.Windows.Forms.Button buttonAddFileStaff;
        private System.Windows.Forms.Button buttonSaveFileStaff;
        private System.Windows.Forms.GroupBox groupBoxStaffEdit;
        private System.Windows.Forms.Button buttonRefreshStaff;
        private System.Windows.Forms.Button buttonEditRowStaff;
        private System.Windows.Forms.Button buttonDelRowStaff;
        private System.Windows.Forms.Button buttonAddRowStaff;
        private System.Windows.Forms.SplitContainer splitContainerStats;
        private System.Windows.Forms.Panel panelLeftStats;
        private System.Windows.Forms.GroupBox groupBoxContractsStats;
        private System.Windows.Forms.Label labelMinSum;
        private System.Windows.Forms.Label labelMaxSum;
        private System.Windows.Forms.Label labelAvgSum;
        private System.Windows.Forms.Label labelTotalSum;
        private System.Windows.Forms.Label labelTotalContracts;
        private System.Windows.Forms.GroupBox groupBoxStaffStats;
        private System.Windows.Forms.Label labelMinSalary;
        private System.Windows.Forms.Label labelMaxSalary;
        private System.Windows.Forms.Label labelAvgSalary;
        private System.Windows.Forms.Label labelTotalStaff;
        private System.Windows.Forms.Panel panelRightStats;
        private System.Windows.Forms.GroupBox groupBoxCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartContractTypes;
        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemFile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemOpenFile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemContracts;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemStaff;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSaveFile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemContracts1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemStaff1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemCertificate;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAbout;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemHelp;
        private System.Windows.Forms.OpenFileDialog openFileDialogContracts;
        private System.Windows.Forms.SaveFileDialog saveFileDialogContracts;
        private System.Windows.Forms.OpenFileDialog openFileDialogStaff;
        private System.Windows.Forms.SaveFileDialog saveFileDialogStaff;
        private System.Windows.Forms.ToolTip toolTipMain;
        private Button button1;
        private Button buttonSearchStaff;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalary;
    }
}





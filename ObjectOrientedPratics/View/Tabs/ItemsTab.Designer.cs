namespace ObjectOrientedPratics.View.Tabs
{
    partial class ItemsTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            SplitContainerForItems = new SplitContainer();
            ItemsListBox = new ListBox();
            LabelForItems = new Label();
            panel1 = new Panel();
            RemoveButton = new Button();
            AddButton = new Button();
            panel4 = new Panel();
            LabelForDescription = new Label();
            DescriptionTextBox = new TextBox();
            panel3 = new Panel();
            LabelForName = new Label();
            NameTextBox = new TextBox();
            panel2 = new Panel();
            CostTextBox = new TextBox();
            LabelForCost = new Label();
            IDTextBox = new TextBox();
            LabelForID = new Label();
            LabelForSelectedItem = new Label();
            ((System.ComponentModel.ISupportInitialize)SplitContainerForItems).BeginInit();
            SplitContainerForItems.Panel1.SuspendLayout();
            SplitContainerForItems.Panel2.SuspendLayout();
            SplitContainerForItems.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // SplitContainerForItems
            // 
            SplitContainerForItems.Dock = DockStyle.Fill;
            SplitContainerForItems.Location = new Point(0, 0);
            SplitContainerForItems.Name = "SplitContainerForItems";
            // 
            // SplitContainerForItems.Panel1
            // 
            SplitContainerForItems.Panel1.Controls.Add(ItemsListBox);
            SplitContainerForItems.Panel1.Controls.Add(LabelForItems);
            SplitContainerForItems.Panel1.Controls.Add(panel1);
            // 
            // SplitContainerForItems.Panel2
            // 
            SplitContainerForItems.Panel2.Controls.Add(panel4);
            SplitContainerForItems.Panel2.Controls.Add(panel3);
            SplitContainerForItems.Panel2.Controls.Add(panel2);
            SplitContainerForItems.Panel2.Controls.Add(IDTextBox);
            SplitContainerForItems.Panel2.Controls.Add(LabelForID);
            SplitContainerForItems.Panel2.Controls.Add(LabelForSelectedItem);
            SplitContainerForItems.Size = new Size(597, 429);
            SplitContainerForItems.SplitterDistance = 199;
            SplitContainerForItems.TabIndex = 0;
            // 
            // ItemsListBox
            // 
            ItemsListBox.Dock = DockStyle.Fill;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.ItemHeight = 15;
            ItemsListBox.Location = new Point(0, 15);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(199, 362);
            ItemsListBox.TabIndex = 10;
            ItemsListBox.SelectedIndexChanged += ItemsListBox_SelectedIndexChanged;
            // 
            // LabelForItems
            // 
            LabelForItems.AutoSize = true;
            LabelForItems.Dock = DockStyle.Top;
            LabelForItems.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelForItems.Location = new Point(0, 0);
            LabelForItems.Name = "LabelForItems";
            LabelForItems.Size = new Size(39, 15);
            LabelForItems.TabIndex = 9;
            LabelForItems.Text = "Items";
            // 
            // panel1
            // 
            panel1.Controls.Add(RemoveButton);
            panel1.Controls.Add(AddButton);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 377);
            panel1.Name = "panel1";
            panel1.Size = new Size(199, 52);
            panel1.TabIndex = 9;
            // 
            // RemoveButton
            // 
            RemoveButton.Location = new Point(67, 3);
            RemoveButton.Name = "RemoveButton";
            RemoveButton.Size = new Size(58, 37);
            RemoveButton.TabIndex = 3;
            RemoveButton.Text = "Remove";
            RemoveButton.UseVisualStyleBackColor = true;
            RemoveButton.Click += RemoveButton_Click;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(3, 3);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(58, 37);
            AddButton.TabIndex = 2;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(LabelForDescription);
            panel4.Controls.Add(DescriptionTextBox);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 216);
            panel4.Name = "panel4";
            panel4.Size = new Size(394, 110);
            panel4.TabIndex = 11;
            // 
            // LabelForDescription
            // 
            LabelForDescription.AutoSize = true;
            LabelForDescription.Dock = DockStyle.Top;
            LabelForDescription.Location = new Point(0, 0);
            LabelForDescription.Name = "LabelForDescription";
            LabelForDescription.Size = new Size(70, 15);
            LabelForDescription.TabIndex = 7;
            LabelForDescription.Text = "Description:";
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Dock = DockStyle.Bottom;
            DescriptionTextBox.Location = new Point(0, 18);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(394, 92);
            DescriptionTextBox.TabIndex = 8;
            DescriptionTextBox.TextChanged += DescriptionTextBox_TextChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(LabelForName);
            panel3.Controls.Add(NameTextBox);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 116);
            panel3.Name = "panel3";
            panel3.Size = new Size(394, 100);
            panel3.TabIndex = 10;
            // 
            // LabelForName
            // 
            LabelForName.AutoSize = true;
            LabelForName.Dock = DockStyle.Top;
            LabelForName.Location = new Point(0, 0);
            LabelForName.Name = "LabelForName";
            LabelForName.Size = new Size(42, 15);
            LabelForName.TabIndex = 5;
            LabelForName.Text = "Name:";
            LabelForName.Click += LabelForName_Click;
            // 
            // NameTextBox
            // 
            NameTextBox.BackColor = SystemColors.Window;
            NameTextBox.Dock = DockStyle.Bottom;
            NameTextBox.Location = new Point(0, 34);
            NameTextBox.Multiline = true;
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(394, 66);
            NameTextBox.TabIndex = 6;
            NameTextBox.TextChanged += NameTextBox_TextChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(CostTextBox);
            panel2.Controls.Add(LabelForCost);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 55);
            panel2.Name = "panel2";
            panel2.Size = new Size(394, 61);
            panel2.TabIndex = 9;
            // 
            // CostTextBox
            // 
            CostTextBox.Location = new Point(47, 20);
            CostTextBox.Name = "CostTextBox";
            CostTextBox.Size = new Size(180, 23);
            CostTextBox.TabIndex = 4;
            CostTextBox.TextChanged += CostTextBox_TextChanged;
            // 
            // LabelForCost
            // 
            LabelForCost.AutoSize = true;
            LabelForCost.Location = new Point(7, 23);
            LabelForCost.Name = "LabelForCost";
            LabelForCost.Size = new Size(34, 15);
            LabelForCost.TabIndex = 2;
            LabelForCost.Text = "Cost:";
            // 
            // IDTextBox
            // 
            IDTextBox.Location = new Point(47, 26);
            IDTextBox.Name = "IDTextBox";
            IDTextBox.ReadOnly = true;
            IDTextBox.Size = new Size(100, 23);
            IDTextBox.TabIndex = 3;
            // 
            // LabelForID
            // 
            LabelForID.AutoSize = true;
            LabelForID.Dock = DockStyle.Top;
            LabelForID.Location = new Point(0, 15);
            LabelForID.Name = "LabelForID";
            LabelForID.Padding = new Padding(20, 15, 0, 10);
            LabelForID.Size = new Size(41, 40);
            LabelForID.TabIndex = 1;
            LabelForID.Text = "ID:";
            // 
            // LabelForSelectedItem
            // 
            LabelForSelectedItem.AutoSize = true;
            LabelForSelectedItem.Dock = DockStyle.Top;
            LabelForSelectedItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelForSelectedItem.Location = new Point(0, 0);
            LabelForSelectedItem.Name = "LabelForSelectedItem";
            LabelForSelectedItem.Size = new Size(86, 15);
            LabelForSelectedItem.TabIndex = 0;
            LabelForSelectedItem.Text = "Selected Item";
            // 
            // ItemsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SplitContainerForItems);
            Name = "ItemsTab";
            Size = new Size(597, 429);
            SplitContainerForItems.Panel1.ResumeLayout(false);
            SplitContainerForItems.Panel1.PerformLayout();
            SplitContainerForItems.Panel2.ResumeLayout(false);
            SplitContainerForItems.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SplitContainerForItems).EndInit();
            SplitContainerForItems.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer SplitContainerForItems;
        private Label LabelForSelectedItem;
        private Label LabelForName;
        private TextBox CostTextBox;
        private TextBox IDTextBox;
        private Label LabelForCost;
        private Label LabelForID;
        private TextBox DescriptionTextBox;
        private Label LabelForDescription;
        private TextBox NameTextBox;
        private Button RemoveButton;
        private Button AddButton;
        private Panel panel1;
        private ListBox ItemsListBox;
        private Label LabelForItems;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
    }
}

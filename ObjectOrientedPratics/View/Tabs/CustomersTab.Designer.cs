namespace ObjectOrientedPratics.View.Tabs
{
    partial class CustomersTab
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
            splitContainerForCustomers = new SplitContainer();
            panel5 = new Panel();
            CustomerRemoveButton = new Button();
            CustomerAddButon = new Button();
            CustomersListBox = new ListBox();
            LabelCustomers = new Label();
            CustomerAdressTextBox = new RichTextBox();
            CustomerLabelForAdress = new Label();
            panel4 = new Panel();
            panel1 = new Panel();
            panel3 = new Panel();
            CustomerFullNameTextBox = new TextBox();
            panel2 = new Panel();
            CustomerLabelForFullName = new Label();
            CustomerIDTextBox = new TextBox();
            CustomerLabelForID = new Label();
            LabelForCustomers = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainerForCustomers).BeginInit();
            splitContainerForCustomers.Panel1.SuspendLayout();
            splitContainerForCustomers.Panel2.SuspendLayout();
            splitContainerForCustomers.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainerForCustomers
            // 
            splitContainerForCustomers.Dock = DockStyle.Fill;
            splitContainerForCustomers.Location = new Point(0, 0);
            splitContainerForCustomers.Name = "splitContainerForCustomers";
            // 
            // splitContainerForCustomers.Panel1
            // 
            splitContainerForCustomers.Panel1.Controls.Add(panel5);
            splitContainerForCustomers.Panel1.Controls.Add(CustomersListBox);
            splitContainerForCustomers.Panel1.Controls.Add(LabelCustomers);
            // 
            // splitContainerForCustomers.Panel2
            // 
            splitContainerForCustomers.Panel2.Controls.Add(CustomerAdressTextBox);
            splitContainerForCustomers.Panel2.Controls.Add(CustomerLabelForAdress);
            splitContainerForCustomers.Panel2.Controls.Add(panel4);
            splitContainerForCustomers.Panel2.Controls.Add(panel1);
            splitContainerForCustomers.Panel2.Controls.Add(CustomerIDTextBox);
            splitContainerForCustomers.Panel2.Controls.Add(CustomerLabelForID);
            splitContainerForCustomers.Panel2.Controls.Add(LabelForCustomers);
            splitContainerForCustomers.Panel2.Paint += splitContainerForCustomers_Panel2_Paint;
            splitContainerForCustomers.Size = new Size(846, 546);
            splitContainerForCustomers.SplitterDistance = 282;
            splitContainerForCustomers.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.Controls.Add(CustomerRemoveButton);
            panel5.Controls.Add(CustomerAddButon);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(0, 446);
            panel5.Name = "panel5";
            panel5.Size = new Size(282, 100);
            panel5.TabIndex = 0;
            // 
            // CustomerRemoveButton
            // 
            CustomerRemoveButton.Location = new Point(103, 3);
            CustomerRemoveButton.Name = "CustomerRemoveButton";
            CustomerRemoveButton.Size = new Size(102, 51);
            CustomerRemoveButton.TabIndex = 3;
            CustomerRemoveButton.Text = "Remove";
            CustomerRemoveButton.UseVisualStyleBackColor = true;
            CustomerRemoveButton.Click += CustomerRemoveButton_Click;
            // 
            // CustomerAddButon
            // 
            CustomerAddButon.Location = new Point(3, 3);
            CustomerAddButon.Name = "CustomerAddButon";
            CustomerAddButon.Size = new Size(94, 51);
            CustomerAddButon.TabIndex = 2;
            CustomerAddButon.Text = "Add";
            CustomerAddButon.UseVisualStyleBackColor = true;
            // 
            // CustomersListBox
            // 
            CustomersListBox.Dock = DockStyle.Fill;
            CustomersListBox.FormattingEnabled = true;
            CustomersListBox.ItemHeight = 15;
            CustomersListBox.Location = new Point(0, 15);
            CustomersListBox.Name = "CustomersListBox";
            CustomersListBox.Size = new Size(282, 531);
            CustomersListBox.TabIndex = 1;
            // 
            // LabelCustomers
            // 
            LabelCustomers.AutoSize = true;
            LabelCustomers.Dock = DockStyle.Top;
            LabelCustomers.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelCustomers.Location = new Point(0, 0);
            LabelCustomers.Name = "LabelCustomers";
            LabelCustomers.Size = new Size(66, 15);
            LabelCustomers.TabIndex = 0;
            LabelCustomers.Text = "Customers";
            // 
            // CustomerAdressTextBox
            // 
            CustomerAdressTextBox.Dock = DockStyle.Fill;
            CustomerAdressTextBox.Location = new Point(0, 109);
            CustomerAdressTextBox.Name = "CustomerAdressTextBox";
            CustomerAdressTextBox.Size = new Size(560, 283);
            CustomerAdressTextBox.TabIndex = 8;
            CustomerAdressTextBox.Text = "";
            CustomerAdressTextBox.TextChanged += CustomerAdressTextBox_TextChanged;
            // 
            // CustomerLabelForAdress
            // 
            CustomerLabelForAdress.AutoSize = true;
            CustomerLabelForAdress.Dock = DockStyle.Top;
            CustomerLabelForAdress.Location = new Point(0, 94);
            CustomerLabelForAdress.Name = "CustomerLabelForAdress";
            CustomerLabelForAdress.Size = new Size(45, 15);
            CustomerLabelForAdress.TabIndex = 7;
            CustomerLabelForAdress.Text = "Adress:";
            // 
            // panel4
            // 
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 392);
            panel4.Name = "panel4";
            panel4.Size = new Size(560, 154);
            panel4.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(560, 24);
            panel1.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.Controls.Add(CustomerFullNameTextBox);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(97, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(463, 24);
            panel3.TabIndex = 1;
            // 
            // CustomerFullNameTextBox
            // 
            CustomerFullNameTextBox.Dock = DockStyle.Fill;
            CustomerFullNameTextBox.Location = new Point(0, 0);
            CustomerFullNameTextBox.Name = "CustomerFullNameTextBox";
            CustomerFullNameTextBox.Size = new Size(463, 23);
            CustomerFullNameTextBox.TabIndex = 5;
            CustomerFullNameTextBox.TextChanged += CustomerFullNameTextBox_TextChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(CustomerLabelForFullName);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(97, 24);
            panel2.TabIndex = 0;
            // 
            // CustomerLabelForFullName
            // 
            CustomerLabelForFullName.AutoSize = true;
            CustomerLabelForFullName.Dock = DockStyle.Top;
            CustomerLabelForFullName.Location = new Point(0, 0);
            CustomerLabelForFullName.Name = "CustomerLabelForFullName";
            CustomerLabelForFullName.Size = new Size(64, 15);
            CustomerLabelForFullName.TabIndex = 2;
            CustomerLabelForFullName.Text = "Full Name:";
            // 
            // CustomerIDTextBox
            // 
            CustomerIDTextBox.Location = new Point(97, 33);
            CustomerIDTextBox.Name = "CustomerIDTextBox";
            CustomerIDTextBox.ReadOnly = true;
            CustomerIDTextBox.Size = new Size(233, 23);
            CustomerIDTextBox.TabIndex = 4;
            // 
            // CustomerLabelForID
            // 
            CustomerLabelForID.AutoSize = true;
            CustomerLabelForID.Dock = DockStyle.Top;
            CustomerLabelForID.Location = new Point(0, 15);
            CustomerLabelForID.Name = "CustomerLabelForID";
            CustomerLabelForID.Padding = new Padding(20, 20, 0, 20);
            CustomerLabelForID.Size = new Size(41, 55);
            CustomerLabelForID.TabIndex = 1;
            CustomerLabelForID.Text = "ID:";
            // 
            // LabelForCustomers
            // 
            LabelForCustomers.AutoSize = true;
            LabelForCustomers.Dock = DockStyle.Top;
            LabelForCustomers.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelForCustomers.Location = new Point(0, 0);
            LabelForCustomers.Name = "LabelForCustomers";
            LabelForCustomers.Size = new Size(113, 15);
            LabelForCustomers.TabIndex = 0;
            LabelForCustomers.Text = "Selected Customer";
            // 
            // CustomersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            Controls.Add(splitContainerForCustomers);
            Name = "CustomersTab";
            Size = new Size(846, 546);
            splitContainerForCustomers.Panel1.ResumeLayout(false);
            splitContainerForCustomers.Panel1.PerformLayout();
            splitContainerForCustomers.Panel2.ResumeLayout(false);
            splitContainerForCustomers.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerForCustomers).EndInit();
            splitContainerForCustomers.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainerForCustomers;
        private Label LabelCustomers;
        private ListBox CustomersListBox;
        private Button CustomerRemoveButton;
        private Button CustomerAddButon;
        private Label LabelForCustomers;
        private Label CustomerLabelForFullName;
        private Label CustomerLabelForID;
        private TextBox CustomerFullNameTextBox;
        private TextBox CustomerIDTextBox;
        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private Panel panel4;
        private Label CustomerLabelForAdress;
        private Panel panel5;
        private RichTextBox CustomerAdressTextBox;
    }
}

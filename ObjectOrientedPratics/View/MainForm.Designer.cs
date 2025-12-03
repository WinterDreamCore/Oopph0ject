namespace ObjectOrientedPratics
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TabsControl = new TabControl();
            Items = new TabPage();
            itemsTab1 = new View.Tabs.ItemsTab();
            CustomerPage2 = new TabPage();
            customersTab1 = new View.Tabs.CustomersTab();
            TabsControl.SuspendLayout();
            Items.SuspendLayout();
            CustomerPage2.SuspendLayout();
            SuspendLayout();
            // 
            // TabsControl
            // 
            TabsControl.Controls.Add(Items);
            TabsControl.Controls.Add(CustomerPage2);
            TabsControl.Dock = DockStyle.Fill;
            TabsControl.Location = new Point(0, 0);
            TabsControl.Name = "TabsControl";
            TabsControl.SelectedIndex = 0;
            TabsControl.Size = new Size(800, 450);
            TabsControl.TabIndex = 0;
            // 
            // Items
            // 
            Items.Controls.Add(itemsTab1);
            Items.Location = new Point(4, 24);
            Items.Name = "Items";
            Items.Padding = new Padding(3);
            Items.Size = new Size(792, 422);
            Items.TabIndex = 0;
            Items.Text = "Items";
            Items.UseVisualStyleBackColor = true;
            // 
            // itemsTab1
            // 
            itemsTab1.Dock = DockStyle.Fill;
            itemsTab1.Location = new Point(3, 3);
            itemsTab1.Name = "itemsTab1";
            itemsTab1.Size = new Size(786, 416);
            itemsTab1.TabIndex = 0;
            itemsTab1.Load += itemsTab1_Load;
            // 
            // CustomerPage2
            // 
            CustomerPage2.Controls.Add(customersTab1);
            CustomerPage2.Location = new Point(4, 24);
            CustomerPage2.Name = "CustomerPage2";
            CustomerPage2.Padding = new Padding(3);
            CustomerPage2.Size = new Size(792, 422);
            CustomerPage2.TabIndex = 1;
            CustomerPage2.Text = "Customers";
            CustomerPage2.UseVisualStyleBackColor = true;
            // 
            // customersTab1
            // 
            customersTab1.AutoSize = true;
            customersTab1.Dock = DockStyle.Fill;
            customersTab1.Location = new Point(3, 3);
            customersTab1.Name = "customersTab1";
            customersTab1.Size = new Size(786, 416);
            customersTab1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TabsControl);
            Name = "MainForm";
            Text = "Object Oriented Practics";
            Load += MainForm_Load;
            TabsControl.ResumeLayout(false);
            Items.ResumeLayout(false);
            CustomerPage2.ResumeLayout(false);
            CustomerPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl TabsControl;
        private TabPage Items;
        private TabPage CustomerPage2;
        private View.Tabs.ItemsTab itemsTab1;
        private View.Tabs.CustomersTab customersTab1;
    }
}

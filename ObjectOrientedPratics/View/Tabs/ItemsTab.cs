using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ObjectOrientedPratics.Model;
using ObjectOrientedPratics.Services;

namespace ObjectOrientedPratics.View.Tabs
{
    public partial class ItemsTab : UserControl
    {
        private BindingList<Item> items = new BindingList<Item>();
        private Item tempItem = new Item("", "", 0);
        private bool isEditing = false;

        public ItemsTab()
        {
            InitializeComponent();
            ItemsListBox.DataSource = items;
            ItemsListBox.DisplayMember = "Name";
            ClearFields();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                Item newItem = new Item(tempItem.Name, tempItem.Info, tempItem.Cost);
                items.Add(newItem);

                ClearFields();


                ItemsListBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                items.RemoveAt(ItemsListBox.SelectedIndex);
                ClearFields();
            }
        }

        private void CostTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isEditing) return;

            if (string.IsNullOrWhiteSpace(CostTextBox.Text))
            {
                CostTextBox.BackColor = Color.LightCoral;
                return;
            }

            try
            {
                if (float.TryParse(CostTextBox.Text, out float cost))
                {
                    tempItem.Cost = cost;
                    CostTextBox.BackColor = Color.White;
                }
                else
                {
                    CostTextBox.BackColor = Color.LightCoral;
                }
            }
            catch (Exception)
            {
                CostTextBox.BackColor = Color.LightCoral;
            }
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isEditing) return;

            try
            {
                tempItem.Name = NameTextBox.Text;
                NameTextBox.BackColor = Color.White;
            }
            catch (Exception)
            {
                NameTextBox.BackColor = Color.LightCoral;
            }
        }

        private void DescriptionTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isEditing) return;

            try
            {
                tempItem.Info = DescriptionTextBox.Text;
                DescriptionTextBox.BackColor = Color.White;
            }
            catch (Exception)
            {
                DescriptionTextBox.BackColor = Color.LightCoral;
            }
        }

        private void LabelForName_Click(object sender, EventArgs e)
        {

        }

        private void ItemsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                isEditing = true;

                try
                {
                    int index = ItemsListBox.SelectedIndex;
                    Item selectedItem = items[index];

                    IDTextBox.Text = selectedItem.Id.ToString();
                    CostTextBox.Text = selectedItem.Cost.ToString();
                    DescriptionTextBox.Text = selectedItem.Info;
                    NameTextBox.Text = selectedItem.Name;

                    tempItem.Name = selectedItem.Name;
                    tempItem.Info = selectedItem.Info;
                    tempItem.Cost = selectedItem.Cost;

                    NameTextBox.BackColor = Color.White;
                    DescriptionTextBox.BackColor = Color.White;
                    CostTextBox.BackColor = Color.White;
                }
                finally
                {
                    isEditing = false;
                }
            }
            else
            {
                ClearFields();
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (ItemsListBox.SelectedIndex != -1)
            {
                try
                {
                    int index = ItemsListBox.SelectedIndex;
                    Item selectedItem = items[index];

                    selectedItem.Name = tempItem.Name;
                    selectedItem.Info = tempItem.Info;
                    selectedItem.Cost = tempItem.Cost;

                    ItemsListBox.Refresh();

                    MessageBox.Show("Товар успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка обновления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для обновления", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearFields()
        {
            tempItem = new Item("", "", 0);
            NameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            CostTextBox.Text = "";
            IDTextBox.Text = "";


            NameTextBox.BackColor = Color.White;
            DescriptionTextBox.BackColor = Color.White;
            CostTextBox.BackColor = Color.White;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
            ItemsListBox.SelectedIndex = -1;
        }
    }
}
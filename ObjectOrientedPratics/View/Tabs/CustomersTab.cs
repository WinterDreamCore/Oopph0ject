using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ObjectOrientedPratics.Model;

namespace ObjectOrientedPratics.View.Tabs
{
    public partial class CustomersTab : UserControl
    {
        private BindingList<Customer> customers = new BindingList<Customer>();
        private Customer tempCustomer = new Customer("", "");
        private bool isEditing = false;

        public CustomersTab()
        {
            InitializeComponent();
            CustomersListBox.DataSource = customers;
            CustomersListBox.DisplayMember = "FullName";


            ClearFields();
        }

        private void CustomerAddButton_Click(object sender, EventArgs e)
        {
            try
            {

                Customer newCustomer = new Customer(tempCustomer.FullName, tempCustomer.Address);
                customers.Add(newCustomer);


                ClearFields();


                CustomersListBox.SelectedIndex = -1;

                MessageBox.Show("Покупатель успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomerRemoveButton_Click(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить покупателя?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    customers.RemoveAt(CustomersListBox.SelectedIndex);
                    ClearFields();
                }
            }
            else
            {
                MessageBox.Show("Выберите покупателя для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CustomerFullNameTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isEditing) return;

            try
            {
                tempCustomer.FullName = CustomerFullNameTextBox.Text;
                CustomerFullNameTextBox.BackColor = Color.White;

                if (CustomersListBox.SelectedIndex != -1)
                {
                    customers[CustomersListBox.SelectedIndex].FullName = CustomerFullNameTextBox.Text;
                    CustomersListBox.Refresh(); 
                }
            }
            catch (Exception)
            {
                CustomerFullNameTextBox.BackColor = Color.LightCoral;
            }
        }

        private void CustomerAdressTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isEditing) return;

            try
            {
                tempCustomer.Address = CustomerAdressTextBox.Text;
                CustomerAdressTextBox.BackColor = Color.White;


                if (CustomersListBox.SelectedIndex != -1)
                {
                    customers[CustomersListBox.SelectedIndex].Address = CustomerAdressTextBox.Text;
                }
            }
            catch (Exception)
            {
                CustomerAdressTextBox.BackColor = Color.LightCoral;
            }
        }

        private void CustomersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                isEditing = true;

                try
                {
                    int index = CustomersListBox.SelectedIndex;
                    Customer selectedCustomer = customers[index];


                    CustomerAdressTextBox.Text = selectedCustomer.Address;
                    CustomerFullNameTextBox.Text = selectedCustomer.FullName;
                    CustomerIDTextBox.Text = selectedCustomer.Id.ToString();


                    tempCustomer.FullName = selectedCustomer.FullName;
                    tempCustomer.Address = selectedCustomer.Address;


                    CustomerFullNameTextBox.BackColor = Color.White;
                    CustomerAdressTextBox.BackColor = Color.White;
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

        private void UpdateCustomerButton_Click(object sender, EventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                try
                {
                    int index = CustomersListBox.SelectedIndex;
                    Customer selectedCustomer = customers[index];


                    selectedCustomer.FullName = tempCustomer.FullName;
                    selectedCustomer.Address = tempCustomer.Address;


                    CustomersListBox.Refresh();

                    MessageBox.Show("Данные покупателя обновлены!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка обновления",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите покупателя для обновления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearCustomerButton_Click(object sender, EventArgs e)
        {
            ClearFields();
            CustomersListBox.SelectedIndex = -1;
        }

        private void ClearFields()
        {
            tempCustomer = new Customer("", "");
            CustomerFullNameTextBox.Text = "";
            CustomerAdressTextBox.Text = "";
            CustomerIDTextBox.Text = "";


            CustomerFullNameTextBox.BackColor = Color.White;
            CustomerAdressTextBox.BackColor = Color.White;
        }

        private void splitContainerForCustomers_Panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
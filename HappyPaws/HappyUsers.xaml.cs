using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HappyPaws
{
    public partial class HappyUsers : Window
    {
        public HappyUsers()
        {
            InitializeComponent();
            Costomer.InitializeDatabase();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var costomers = Costomer.GetCostomers();
            ProductsGrid.ItemsSource = costomers;
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Costomer selectedUser)
            {
                NameTextBox.Text = selectedUser.Name;
                Orders.Text = selectedUser.OrdersCompleted.ToString();
                Contact_Tex_Box.Text = selectedUser.Contact;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Costomer costomer = new Costomer
            {
                Name = NameTextBox.Text,
                OrdersCompleted = int.Parse(Orders.Text),
                Contact = Contact_Tex_Box.Text
            };
            costomer.Add();
            LoadUsers();
            ClearInputs();
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Costomer selectedUser)
            {
                selectedUser.Name = NameTextBox.Text;
                if (int.TryParse(Orders.Text, out int orders))
                {
                    selectedUser.OrdersCompleted = orders;
                }
                else
                {
                    MessageBox.Show("Invalid number of orders.");
                    return;
                }
                selectedUser.Contact = Contact_Tex_Box.Text;
                selectedUser.Update();
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please select a user to update.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Costomer selectedUser)  
            {
                Costomer.Delete(selectedUser.Id);
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }

        private void ClearInputs()
        {
            NameTextBox.Text = "";
            Orders.Text = "";
            Contact_Tex_Box.Text = "";
        }
    }
}

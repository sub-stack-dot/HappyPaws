// Products.xaml.csmy
using System.Windows;
using System.Windows.Controls;

namespace HappyPaws
{
    public partial class Products : Window // Correct: Matches Products.xaml
    {
        public Products()
        {
            InitializeComponent();
            Product.InitializeDatabase();
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = Product.GetProducts();
           
            ProductsGrid.ItemsSource = products;
        }


        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (ProductsGrid.SelectedItem == null)
            //{
            //    MessageBox.Show("No item selected.");
            //    return;
            //}

            if (ProductsGrid.SelectedItem is Product selectedProduct)
            {
                NameTextBox.Text = selectedProduct.Name;
                PriceTextBox.Text = selectedProduct.Price.ToString();
                StockTextBox.Text = selectedProduct.Stock.ToString();
            }
            //else
            //{
            //    MessageBox.Show("Selected item is not a Product.");
            //}
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Product product = new Product // Correct: Creating a single Product instance
            {
                Name = NameTextBox.Text,
                Price = decimal.Parse(PriceTextBox.Text),
                Stock = int.Parse(StockTextBox.Text)
            };
            product.Add();
            LoadProducts();
            ClearInputs();
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product selectedProduct) // Correct: Product is the model type
            {
                selectedProduct.Name = NameTextBox.Text;
                selectedProduct.Price = decimal.Parse(PriceTextBox.Text);
                selectedProduct.Stock = int.Parse(StockTextBox.Text);
                selectedProduct.Update();
                LoadProducts();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please select a product to update.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product selectedProduct) // Correct: Product is the model type
            {
                Product.Delete(selectedProduct.Id); // Correct: Static method on Product class
                LoadProducts();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Please select a product to delete.");
            }
        }
        private void NavigateToUsersButton_Click(object sender, RoutedEventArgs e)
        {
            HappyUsers usersWindow = new HappyUsers(); // Create an instance of HappyUsers window
            usersWindow.Show();  // Show the window
            this.Close();
        }


        private void ClearInputs()
        {
            NameTextBox.Text = "";
            PriceTextBox.Text = "";
            StockTextBox.Text = "";
        }
    }
}
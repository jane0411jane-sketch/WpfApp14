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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp14
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<Product> products = new List<Product>();

            products.Add(new Product()
            {
                ProdName = "Бананы",
                ProdPrice = 100,
                ProdImage = "Data/Бананы.jpg",
                ProductCategory = ProductCategorys.Food
            });

            products.Add(new Product()
            {
                ProdName = "Кокосы",
                ProdPrice =700,
                ProdImage = "Data/Кокосы.jpg",
                ProductCategory = ProductCategorys.Food
            });

            products.Add(new Product()
            {
                ProdName = "Ананасы",
                ProdPrice = 510,
                ProdImage = "Data/Ананасы.jpg",
                ProductCategory = ProductCategorys.Food
            });

            products.Add(new Product()
            {
                ProdName = "Пылесос",
                ProdPrice = 18900,
                ProdImage = "Data/Пылесос.jpg",
                ProductCategory = ProductCategorys.Appliances
            });

            products.Add(new Product()
            {
                ProdName = "Утюг",
                ProdPrice = 6300,
                ProdImage = "Data/Утюг.jpg",
                ProductCategory = ProductCategorys.Appliances
            });

            products.Add(new Product()
            {
                ProdName = "Стиральная машина",
                ProdPrice = 49000,
                ProdImage = "Data/Стиральная машина.jpg",
                ProductCategory = ProductCategorys.Appliances
            });

            listBox.ItemsSource = products;
        }
    }
}

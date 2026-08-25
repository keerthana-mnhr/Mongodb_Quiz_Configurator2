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
using Quiz_Configurator.Models;

namespace Quiz_Configurator.Dialogs
{
    
    public partial class PackOptionDialog : Window
    {
        public Category? SelectedCategory => CategoryComboBox.SelectedItem as Category;

        public PackOptionDialog()
        {
            InitializeComponent();
        }

        public void SetCategories(IEnumerable<Category> categories, Category? selectedCategory)
        {
            CategoryComboBox.ItemsSource = categories.ToList();
            CategoryComboBox.SelectedItem = selectedCategory;
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
     
            if (string.IsNullOrWhiteSpace(PackName.Text))
            {
                MessageBox.Show("Pack name cannot be empty.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

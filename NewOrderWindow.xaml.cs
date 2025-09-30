using MySql.Data.MySqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace shop
{
  public partial class NewOrderWindow : Window
  {
    private string connectionStr;
    public NewOrderWindow(string connectionStr)
    {
      InitializeComponent();
      this.connectionStr = connectionStr;
      datePicker.SelectedDate = DateTime.Now;
      Load();
    }

    private void Load()
    {
      try
      {
        using var connection = new MySqlConnection(connectionStr);
        connection.Open();

        string sql = @"
          SELECT
          * FROM customers
          WHERE is_active = true
        ";
        var adapter = new MySqlDataAdapter(sql, connection);
        var table = new DataTable();
        adapter.Fill(table);
        customerCombo.ItemsSource = table.DefaultView;

        connection.Close();
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    private void NumbersOnly(object sender, TextCompositionEventArgs e)
    {
      if (!char.IsDigit(e.Text, e.Text.Length - 1) || (((TextBox)sender).Text.Length == 0 && e.Text == "0"))
      {
        e.Handled = true;
      }
    }

    private void SaveOrder(object sender, RoutedEventArgs e)
    {
      if(customerCombo.SelectedValue == null || string.IsNullOrWhiteSpace(productTextBox.Text) || string.IsNullOrWhiteSpace(quantityTextBox.Text))
      {
        MessageBox.Show("Please fill out the fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        return;
      }

      try
      {
        using var connection = new MySqlConnection(connectionStr);
        connection.Open();

        string sql = @"
          INSERT INTO orders (customer_id, product, quantity, order_date, delivered)
          VALUES (@customer_id, @product, @quantity, @order_date, @delivered)
        ";
        var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@customer_id", customerCombo.SelectedValue);
        command.Parameters.AddWithValue("@product", productTextBox.Text);
        command.Parameters.AddWithValue("@quantity", int.Parse(quantityTextBox.Text));
        command.Parameters.AddWithValue("@order_date", datePicker.SelectedDate!.Value.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@delivered", deliveredCheckBox.IsChecked);
        command.ExecuteNonQuery();

        connection.Close();

        DialogResult = true;
        Close();
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }
  }
}

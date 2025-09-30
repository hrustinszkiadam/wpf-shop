using MySql.Data.MySqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace shop
{
  public partial class MainWindow : Window
  {
    private string connectionStr = "server=localhost;user=petrik;database=shop;port=3306;password=;";
    public MainWindow()
    {
      InitializeComponent();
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
          c.name as 'Ügyfél neve',
          o.product as 'Termék neve',
          o.quantity as 'Mennyiség',
          DATE_FORMAT(o.order_date, '%Y-%m-%d') as 'Rendelés dátuma',
          o.delivered as 'Kiszállítva'
          FROM orders o
          JOIN customers c ON o.customer_id = c.id
          ORDER BY o.order_date
        ";
        var adapter = new MySqlDataAdapter(sql, connection);
        var table = new DataTable();
        adapter.Fill(table);
        ordersDatagrid.ItemsSource = table.DefaultView;

        connection.Close();
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        Application.Current.Shutdown();
      }
    }

    private void NewOrder(object sender, RoutedEventArgs e)
    {
      Window orderWindow = new NewOrderWindow(connectionStr)
      {
        Owner = this
      };
      orderWindow.ShowDialog();
      Load();
    }

    private void SaveChangedRow(object sender, DataGridRowEditEndingEventArgs e)
    {
      if (e.EditAction != DataGridEditAction.Commit) return;

      var rowView = (DataRowView)e.Row.Item;
      if (rowView == null) return;

      ordersDatagrid.Dispatcher.BeginInvoke(new Action(() =>
      {
        ordersDatagrid.CommitEdit(DataGridEditingUnit.Row, true);
        UpdateRow(rowView);
        Load();
      }), DispatcherPriority.Background);
    }

    private void UpdateRow(DataRowView rowView)
    {
      if (rowView == null) return;

      try
      {
        using var connection = new MySqlConnection(connectionStr);
        connection.Open();
        string updateSql = @"
          UPDATE orders o
          JOIN customers c ON o.customer_id = c.id
          SET o.delivered = @delivered,
              o.quantity = @quantity
          WHERE c.name = @customerName
            AND o.product = @product
            AND DATE(o.order_date) = @orderDate
        ";
        using var cmd = new MySqlCommand(updateSql, connection);
        cmd.Parameters.AddWithValue("@delivered", rowView["Kiszállítva"]);
        cmd.Parameters.AddWithValue("@quantity", rowView["Mennyiség"]);
        cmd.Parameters.AddWithValue("@customerName", rowView["Ügyfél neve"]);
        cmd.Parameters.AddWithValue("@product", rowView["Termék neve"]);
        cmd.Parameters.AddWithValue("@orderDate", rowView["Rendelés dátuma"]);
        cmd.ExecuteNonQuery();
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    private void DeleteRow(object sender, RoutedEventArgs e)
    {
      if (ordersDatagrid.SelectedItem == null) return;
      MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this order?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
      if (result != MessageBoxResult.Yes) return;

      var rowView = (DataRowView)ordersDatagrid.SelectedItem;
      if (rowView == null) return;

      try
      {
        using var connection = new MySqlConnection(connectionStr);
        connection.Open();
        string deleteSql = @"
          DELETE o FROM orders o
          JOIN customers c ON o.customer_id = c.id
          WHERE c.name = @customerName
            AND o.product = @product
            AND o.quantity = @quantity
            AND DATE(o.order_date) = @orderDate
        ";
        using var cmd = new MySqlCommand(deleteSql, connection);
        cmd.Parameters.AddWithValue("@customerName", rowView["Ügyfél neve"]);
        cmd.Parameters.AddWithValue("@product", rowView["Termék neve"]);
        cmd.Parameters.AddWithValue("@orderDate", rowView["Rendelés dátuma"]);
        cmd.Parameters.AddWithValue("@quantity", rowView["Mennyiség"]);
        cmd.ExecuteNonQuery();
        Load();
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }
  }
}
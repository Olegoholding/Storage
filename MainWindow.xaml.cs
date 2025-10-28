using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace Storage
{

    public partial class MainWindow : Window
    {
        MySqlConnection conn;
        MySqlCommand cmd;
        MySqlDataAdapter adapter;
        string Tag;
        string Uid;
        string Command;
        public MainWindow()
        {
            InitializeComponent();
            DateBlock.Text = DateTime.UtcNow.ToString();
        }
        readonly string connStr = "Server = 95.183.12.18; Port = 3306; Database = sklad; user = oleg";
        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
           Application.Current.Resources["Current"] = (ThemeComboBox.SelectedIndex == 0) ?
           (SolidColorBrush)Application.Current.Resources["LightTheme"] :
           (SolidColorBrush)Application.Current.Resources["DarkTheme"];
        public void InsertData(string TableName, string Command, DataView DataView)
        {
            var DataSet = new DataSet();
            var DataTable = DataView.Table;
            DataTable.TableName = TableName;
            DataSet.Tables.Add(DataTable);
            try
            {
                using (conn = new MySqlConnection(connStr))
                {
                    adapter = new MySqlDataAdapter();
                    adapter.SelectCommand = new MySqlCommand(Command, conn);
                    var builder = new MySqlCommandBuilder(adapter);

                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.Update(DataSet, TableName);
                }
                DataSet.Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void DltBtn_Click(object sender, RoutedEventArgs e)
        {
            int ID = 0;
            try
            {
                using (conn = new MySqlConnection(connStr))
                {
                    var cellContent = DataGrid.Columns[0].GetCellContent(DataGrid.SelectedItem);
                    if (cellContent is TextBlock textBlock)
                    {
                        ID = int.Parse(textBlock.Text);
                    }
                    string quer = $"DELETE FROM {Tag} WHERE Номер = {ID}";
                    cmd = new MySqlCommand(quer, conn);
                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            DataGrid.ItemsSource = LoadData(Command).DefaultView;
        }
        public DataTable LoadData(string Command)
        {
            DataTable DataTable = new DataTable();
            using (conn = new MySqlConnection($"{connStr}"))
            {
                try
                {
                    conn.Open();
                    using (cmd = new MySqlCommand($"{Command}", conn))
                    {
                        adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(DataTable);
                    }
                    conn.Close();
                    return DataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.HResult.ToString());
                    return DataTable;
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Tag = button.Tag.ToString();
            Uid = button.Uid;

            SrcBlock.Text = $"Поиск по {Uid}";

            if (Tag == "СписокТовара")
            {
                Command = "SELECT СписокТовара.Номер AS 'Номер', Поставщики.Название AS 'Поставщик', Кладовщики.Название AS 'Склад', НазваниеТовара, Цена FROM СписокТовара " +
                            "LEFT JOIN Поставщики ON Поставщики.Номер = СписокТовара.Поставщик " +
                            "LEFT JOIN Кладовщики ON Кладовщики.Номер = СписокТовара.Склад";
            }
            else
            {
                Command = $"SELECT * FROM {Tag}";
            }
            DataGrid.ItemsSource = LoadData(Command).DefaultView;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            InsertData($"{Tag}", $"Select * From {Tag}", (DataView)DataGrid.ItemsSource);
            DataGrid.ItemsSource = LoadData(Command).DefaultView;
        }

        private void SrcBtn_Click(object sender, RoutedEventArgs e) => DataGrid.ItemsSource = LoadData($"Select * From {Tag} where {Uid} = '{SrcBox.Text}'").DefaultView;
    }
}

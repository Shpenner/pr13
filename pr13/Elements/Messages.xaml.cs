using pr13.Classes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace pr13.Elements
{
    public partial class Messages : UserControl
    {
        public MessagesContext ThisMessage;

        public Messages(MessagesContext messages)
        {
            InitializeComponent();
            ThisMessage = messages;
            Message.Text = messages.Message;
            Date.Text = messages.Create.ToString("dd.MM.yyyy");
        }

        private void EditMessage(object sender, RoutedEventArgs e)
        {
            if (Editor.Visibility == Visibility.Collapsed)
            {
                Editor.Text = ThisMessage.Message;
                Message.Visibility = Visibility.Collapsed;
                Editor.Visibility = Visibility.Visible;
                CancelButton.Visibility = Visibility.Visible;
                EditButton.Content = "Сохранить";
                Editor.Focus();
                Editor.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(Editor.Text))
            {
                MessageBox.Show("Введите текст сообщения.");
                return;
            }

            ThisMessage.Message = Editor.Text.Trim();
            Message.Text = ThisMessage.Message;
            CloseEdit();
        }

        private void CancelEdit(object sender, RoutedEventArgs e)
        {
            CloseEdit();
        }

        private void CloseEdit()
        {
            Editor.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;
            Message.Visibility = Visibility.Visible;
            EditButton.Content = "Изменить";
        }

        private void DeleteMessage(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2) return;
            ThisMessage.Delete();
            MainWindow.mainWindow.parentMessage.Children.Remove(this);
        }
    }
}

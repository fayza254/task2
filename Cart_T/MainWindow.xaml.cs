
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
using Cart_T.data;
using Cart_T.model;
namespace Cart_T
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Context con = new Context();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void submit_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textbox1.Text) && !string.IsNullOrWhiteSpace(textbox2.Text))
            {
                string user = textbox1.Text.Trim();
                string pass = textbox2.Text.Trim();

                using (var cont = new Context())
                {
                    var users = cont.Customer.FirstOrDefault(s => s.Cname == user && s.Cpassword == pass);
                    if (users != null)
                    {
                        Customercart customer = new Customercart(users.CID);
                        customer.Show();
                        this.Close();
                    }
                    else
                    {
                        block.Text = "Invalid Username or password";
                    }
                }
            }
            else
            {
                MessageBox.Show("Insert All Data Please");
            }
        }

    }
}


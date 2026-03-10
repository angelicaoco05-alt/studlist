using System.Linq.Expressions;
using System.Net.Http.Headers;

namespace WinFormsApp16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtuser.Text.Trim();
            string password = txtpass.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = " SELECT COUNT (*)  FROM student_list where username=@usernameValue and password=@passwordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@usernameValue", username);
                cmd.Parameters.AddWithValue("@passwordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                    MessageBox.Show("Wrong username or password");

                else

                {
                    MessageBox.Show("Login Successfully");
                    new register_n_studlist().Show();
                    this.Hide();

                }



            }
            catch
            {
                MessageBox.Show("Somethign Went Wrong");
            }
            finally
            {
                db.Close();
            }
            }
        }
    }



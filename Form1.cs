using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MobileStockCapture
{
    public partial class Form1 : Form
    {
        SqlConnection conn = new SqlConnection(
            "Data Source=.;Initial Catalog=MobileDB;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }

        // ADD BUTTON
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text;
            string make = txtMake.Text;
            int quantity = Convert.ToInt32(txtQuantity.Text);

            string query = "INSERT INTO tblMobilePhones VALUES('" +
                            code + "','" +
                            make + "'," +
                            quantity + ")";

            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            lblOutput.Text = "Record Added";
        }

        // DELETE BUTTON
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text;

            string query = "DELETE FROM tblMobilePhones WHERE MobileCode='" +
                            code + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();

            int rows = cmd.ExecuteNonQuery();

            conn.Close();

            if (rows > 0)
            {
                lblOutput.Text = "Record Found";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        // FIND BUTTON
        private void btnFind_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text;

            string query = "SELECT * FROM tblMobilePhones WHERE MobileCode='" +
                            code + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                lblOutput.Text = "Record Deleted";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }

            conn.Close();
        }
    }
}

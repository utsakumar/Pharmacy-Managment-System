using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace finalProject_pharmacy_managment_system_
{
    public partial class ProductHandle : UserControl
    {
        public DataAccess Da { get; set; }
        public string Idhold
        {
            get;
            set;
        }
        public ProductHandle()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        private void PopulateGridView(string sql = "select* from Product;")
        {
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvproduct.AutoGenerateColumns = false;
            this.dgvproduct.DataSource = ds.Tables[0];
        }

        private void ProductHandle_Load(object sender, EventArgs e)
        {

        }

        private void btnshow_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvproduct_DoubleClick(object sender, EventArgs e)
        {
            this.txtName.Text = this.dgvproduct.CurrentRow.Cells[0].Value.ToString();
            this.txtCompanyName.Text = this.dgvproduct.CurrentRow.Cells[1].Value.ToString();
            this.txtQuantity.Text = this.dgvproduct.CurrentRow.Cells[2].Value.ToString();
            this.txtPrice.Text = this.dgvproduct.CurrentRow.Cells[3].Value.ToString();


        }

        private void btnQuantityPlus_Click(object sender, EventArgs e)
        {
            int quantity = Convert.ToInt32(this.txtQuantity.Text);
            quantity = quantity + 1;
            this.txtQuantity.Text = quantity.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int quantity = Convert.ToInt32(this.txtQuantity.Text);
            if (quantity <= 0)
            {
                MessageBox.Show(
                     "Sorry, the quantity cannot go below zero.\nPlease enter a valid non‑negative number.",
                     "Warning: Invalid Operation",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Warning);
                quantity = 0;
                this.txtQuantity.Text = quantity.ToString();


            }
            else
            {
                quantity = quantity - 1;
                this.txtQuantity.Text = quantity.ToString();
            }

        }
        private bool IsValid()
        {
            if (string.IsNullOrEmpty(this.txtName.Text) ||
                string.IsNullOrEmpty(this.txtCompanyName.Text) ||
                string.IsNullOrEmpty(this.txtQuantity.Text) ||
                string.IsNullOrEmpty(this.txtPrice.Text))
                return false;
            else
                return true;
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Step 1: Validate
                if (!this.IsValid())
                {
                    MessageBox.Show("Please fill all the required fields.");
                    return;
                }

                if (this.dgvproduct.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to update.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

               
                string sql = @"
UPDATE Product
SET 
    Name = '" + this.txtName.Text + @"',
    CompanyName = '" + this.txtCompanyName.Text + @"',
    Quantity = " + Convert.ToInt32(this.txtQuantity.Text) + @",
    Price = " + Convert.ToDouble(this.txtPrice.Text) + @"
WHERE 
    Name = '" + this.dgvproduct.CurrentRow.Cells[0].Value.ToString() + @"';
";




                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Product updated successfully.");
                else
                    MessageBox.Show("Update failed.");

               
                this.PopulateGridView();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred:\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvproduct.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                string currentName = this.dgvproduct.CurrentRow.Cells[0].Value.ToString();

                        string sql = @"
                    DELETE FROM Product
                WHERE Name = '" + currentName + @"';
                        ";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Product deleted successfully.");
                else
                    MessageBox.Show("Delete failed.");

                this.PopulateGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred:\n" + ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValid())
                {
                    MessageBox.Show("Please fill all the required fields.");
                    return;
                }

                string name = this.txtName.Text;
                string company = this.txtCompanyName.Text;
                int quantity = Convert.ToInt32(this.txtQuantity.Text);
                double price = Convert.ToDouble(this.txtPrice.Text);

                string checkQuery = "SELECT * FROM Product WHERE Name = '" + name + "';";
                DataSet ds = this.Da.ExecuteQuery(checkQuery);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    MessageBox.Show("This product already exists. You can update it.");
                    return;
                }

                string insertQuery = @"
                INSERT INTO Product (Name, CompanyName, Quantity, Price)
                VALUES ('" + name + "', '" + company + "', " + quantity + ", " + price + ");";

                int count = this.Da.ExecuteDMLQuery(insertQuery);

                if (count == 1)
                    MessageBox.Show("Product inserted successfully.");
                else
                    MessageBox.Show("Insert failed.");

                this.PopulateGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred:\n" + ex.Message);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.txtCompanyName.Text = "";
            this.txtName.Text = "";
            this.txtQuantity.Text = "";
            this.txtPrice.Text = "";
        }
    }
}

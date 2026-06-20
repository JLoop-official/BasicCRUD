using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Basic_CRUD
{
    public partial class Basic_CRUD : Form
    {
        
        //Global declaration of connection to the database
        DatabaseConnection datacon = new DatabaseConnection();
        DataTable datatab = new DataTable();
        public Basic_CRUD()
        {
            InitializeComponent();

            //Applying the read only for the Municipality and Province so that the textboxex will not be active for
            //editing or adding an information
            ID.ReadOnly = false;
            FN.ReadOnly = false;
            MN.ReadOnly = false;
            LN.ReadOnly = false;
            ZIP.ReadOnly = false;
            Barangay.ReadOnly = false;
            Municipality.ReadOnly = true;
            Province.ReadOnly = true;

            data_from_user();
            data_from_address();
        }


        //We will make a method to call or show all data of the users from the database to the datagrid view
        public void data_from_user()
        {
            datatab = datacon.recSQL("SELECT `ID Number`, CONCAT(`First Name`,' ',`Middle Name`,' ',`Last Name`) AS " +
                "   'Full Name', `ZIP Code`, `Barangay` FROM `user`");
            Add_newUser_dataGridView.DataSource = datatab;
        }


        //We will make a method to call or show all data of the address from the database to the datagrid view
        public void data_from_address()
        {
            datatab = datacon.recSQL("SELECT * FROM `address`");
            Add_newAddress_dataGridView.DataSource = datatab;
        }

        // We create a clear_text method, where all the text on the texboxes will be cleared once the it was called
        public void clear_text()
        {
            ID.Clear();
            FN.Clear();
            MN.Clear();
            LN.Clear();
            ZIP.Clear();
            Barangay.Clear();
            Municipality.Clear();
            Province.Clear();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            //we create a local database connection so that we can search the data on the address table and user table at the
            //same time without any complication
            DatabaseConnection datacon1 = new DatabaseConnection();
            DataTable datatab1 = new DataTable();

            // since we have a global delcaration on connecting to the database, we will use it first to search the
            //specific data on the user table.
            datatab = datacon.recSQL("SELECT * FROM `user` WHERE `ID Number` LIKE '%" + Search.Text+"%' ");
            
            // here we will use now our local declaration on connecting to the database and use it to search all
            //the specific data on address table
            datatab1 = datacon1.recSQL("SELECT * FROM `address` WHERE `ZIP Code` LIKE '%" + Search.Text+"%'");          
            
            // once all the data was searched we are now going to load all of them on our data grid views.

            Add_newUser_dataGridView.DataSource = datatab;
            Add_newAddress_dataGridView.DataSource = datatab1;


            // we are going to set the text below on the search box
            Search.Text = "Search Name, Address, ID";
        }


        // on the add button we will add a new user or we can add a new address
        private void btnAdd_Click(object sender, EventArgs e)
        {
         
            //we made a condition that if the following read only was false and the municipality and province was true
            // the blocks of code will execute
            if (ID.ReadOnly == false &&
            FN.ReadOnly == false &&
            MN.ReadOnly == false &&
            LN.ReadOnly == false &&
            ZIP.ReadOnly == false &&
            Barangay.ReadOnly == false &&
            Municipality.ReadOnly == true &&
            Province.ReadOnly == true)
            {
                //once the above condition was satisfied the user will be prompted if he want to add a new data to the database
                if (MessageBox.Show("Do you want to add this data?", "Add Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    //if the above condition was accepted we will add a new user to the database
                    // we are going to try to add the data on the database
                    try
                    {
                        datatab = datacon.recSQL("INSERT INTO `user`(`ID Number`, `First Name`, `Middle Name`, `Last Name`, " +
                            "`ZIP Code`, `Barangay`) VALUES ('" + ID.Text + "','" + FN.Text + "','" + MN.Text + "','" + LN.Text + "'," +
                            "'" + ZIP.Text + "','" + Barangay.Text + "')");
                        //once the above query was satisfied a message box will be prompted again and show the following codes
                        //below
                        MessageBox.Show("Data added to the database", "Data Added", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    // if theres was an error on adding a data we will catch the error and show a message box
                    //containg the error details
                    catch (Exception exception)
                    {
                        MessageBox.Show("Data can't be added because ZIP Code Doesn't exist", "Warning", MessageBoxButtons.OK, 
                            MessageBoxIcon.Warning);
                    }
                   
                    //if the blocks of codes above became success we will clear the text on the textboxes by calling the
                    //clear_text method
                    clear_text();
                }
            }

            //if the if statement above was not met the statements on else will be executed
            else
            {
                //once the above condition was satisfied the user will be prompted if he want to add a new data to the database
                if (MessageBox.Show("Do you want to add this data?", "Add Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) 
                    == DialogResult.Yes)
                {
                    //once the above query was satisfied a message box will be prompted again and show the following codes
                    //below
                    datatab = datacon.recSQL("INSERT INTO `address`(`ZIP Code`, `Municipality`, `Province`) VALUES ('" + ZIP.Text + "'," +
                        "'" + Municipality.Text + "','" + Province.Text + "')");

                    //if the blocks of codes above became success we will clear the text on the textboxes by calling the
                    //clear_text method
                    MessageBox.Show("Data added to the database", "Data Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear_text();
                }
            }

            //we will call the all the data's on our database by using  the method or calling the method that we created.
            data_from_user();
            data_from_address();
        }


        // Since we cannot add a new data at the same time on the address and users account because there will be a complication
        //on our primary keys we will only active the ID,First Name, Middle Name, Last Name, ZIP Code, and Barangay if the
        //new user botton was clicked.
        private void NewUser_Click(object sender, EventArgs e)
        {
            ID.ReadOnly = false;
            FN.ReadOnly = false;
            MN.ReadOnly = false;
            LN.ReadOnly = false;
            ZIP.ReadOnly = false;
            Barangay.ReadOnly = false;
            Municipality.ReadOnly = true;
            Province.ReadOnly = true;
            MessageBox.Show("You can now add new user", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            data_from_address();
            data_from_user();
        }


        // Since we cannot add a new data at the same time on the address and users account because there will be a complication
        //on our primary keys we will only active the ZIP Code, Municipality, and Province if the
        //new address botton was clicked.
        private void NewAddress_Click(object sender, EventArgs e)
        {
            ID.ReadOnly = true;
            FN.ReadOnly = true;
            MN.ReadOnly = true;
            LN.ReadOnly = true;
            ZIP.ReadOnly = false;
            Barangay.ReadOnly = true;
            Municipality.ReadOnly = false;
            Province.ReadOnly = false;
            MessageBox.Show("You can now add new address", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            data_from_address();
            data_from_user();
        }



       
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //we made a condition that if the following read only was false and the municipality and province was true
            // the blocks of code will execute

            if (ID.ReadOnly == false &&
            FN.ReadOnly == false &&
            MN.ReadOnly == false &&
            LN.ReadOnly == false &&
            ZIP.ReadOnly == false &&
            Barangay.ReadOnly == false &&
            Municipality.ReadOnly == true &&
            Province.ReadOnly == true)
            {
                // Before the user makes an update on the database, he will be prompted if he wants to update the data
                if (MessageBox.Show("Do you want to update this data?", "Data Updated", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {

                    // this will update the data of the user with the ID that was on the ID textbox
                    try
                    {
                        datatab = datacon.recSQL("UPDATE `user` SET `ID Number`='" + ID.Text + "',`First Name`='" + FN.Text + "'," +
                            "`Middle Name`='" + MN.Text + "',`Last Name`='" + LN.Text + "',`ZIP Code`='" + ZIP.Text + "'," +
                            "`Barangay`='" + Barangay.Text + "' WHERE `ID Number`='" + ID.Text + "'");

                        //if the blocks of codes above became success we will clear the text on the textboxes by calling the
                        //clear_text method
                        MessageBox.Show("Data updated on the database", "Data Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show("Data must be complete", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    clear_text();
                }
            }

            //if the condition above wasn't met the blocks of codes on the else statement will execute
            else
            {
                // Before the user makes an update on the database, he will be prompted if he wants to update the data
                if (MessageBox.Show("Do you want to Update this data?", "Data Updated", MessageBoxButtons.YesNo, MessageBoxIcon.Question) 
                    == DialogResult.Yes)
                {
                    try
                    {
                        // this will update the data of address in ZIP CODE that was on the ZIP  textbox
                        datatab = datacon.recSQL("UPDATE `address` SET `ZIP Code`='" + ZIP.Text + "'," +
                            "`Municipality`='" + Municipality.Text + "',`Province`='" + Province.Text + "' WHERE `ZIP Code`='" + ZIP.Text + "'");

                        //if the blocks of codes above became success we will clear the text on the textboxes by calling the
                        //clear_text method
                        MessageBox.Show("Data updated on the database", "Data Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show("Data must be complete", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    clear_text();
                }
            }

            //we will call the all the data's on our database by using  the method or calling the method that we created.
            data_from_user();
            data_from_address();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            //we made a condition that if the following read only was false and the municipality and province was true
            // the blocks of code will execute
       
            if (ID.ReadOnly == false &&
            FN.ReadOnly == false &&
            MN.ReadOnly == false &&
            LN.ReadOnly == false &&
            ZIP.ReadOnly == false &&
            Barangay.ReadOnly == false &&
            Municipality.ReadOnly == true &&
            Province.ReadOnly == true)
            {
                // once the above statement was satisfied the if statement below will execute
                if (MessageBox.Show("Do you want to delete this data?", "Data Deleted", MessageBoxButtons.YesNo, MessageBoxIcon.Question) 
                    == DialogResult.Yes)
                {
                    // this will delete the data on the user table where the ID was same on the ID textbox
                    datatab = datacon.recSQL("DELETE FROM `user` WHERE `ID Number`='" + ID.Text + "'");

                    //if the blocks of codes above became success we will clear the text on the textboxes by calling the
                    //clear_text method
                    MessageBox.Show("Data has been deleted on the database", "Data Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear_text();
                }
            }

            //if the code above wasn't satisfy the else statement will execute
            else
            {
                // the user will be prompted if he want ot delete the data
                if (MessageBox.Show("Do you want to delete this data?", "Data Deleted", MessageBoxButtons.YesNo, MessageBoxIcon.Question) 
                    == DialogResult.Yes)
                {
                   // since we cannot delete the address if it is in use on the users table we will try first to
                   // delete the data on the address table
                    try
                        {
                        datatab = datacon.recSQL("DELETE FROM `address` WHERE `ZIP Code`='" + ZIP.Text + "'");
                        MessageBox.Show("Data has been deleted on the database", "Data Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    //if the try method above wasn't satisfied we will catch the error and show a message box that contains
                    // a warning that the data can't be delete because it was in use
                    catch (Exception exception)
                    {
                        MessageBox.Show("Data can't be delete because it is in use", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // we will clear again the data on the textboxes after the codes above was done
                    clear_text();
                }
            }

            //we will call the all the data's on our database by using  the method or calling the method that we created.
            data_from_user();
            data_from_address();
        }


        private void Add_newUser_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // once the row on datagrid view of user, the text on the id number will be placed to
            // the id textbox
            ID.Text = Add_newUser_dataGridView.CurrentRow.Cells["ID Number"].Value.ToString();
        }

        private void Add_newAddress_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // once the row on datagrid view of address, the text on the Zip code will be placed to
            // the Zip textbox
            ZIP.Text = Add_newAddress_dataGridView.CurrentRow.Cells["ZIP Code"].Value.ToString();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bitmap = new Bitmap(this.Add_newUser_dataGridView.Width, this.Add_newUser_dataGridView.Height);
            Add_newUser_dataGridView.DrawToBitmap(bitmap, new Rectangle(0, 0, this.Add_newUser_dataGridView.Width, 
                this.Add_newUser_dataGridView.Height));
          

            e.Graphics.DrawImage(bitmap, 250, 150);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }
    }
}

namespace Basic_CRUD
{
    partial class Basic_CRUD
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Basic_CRUD));
            this.Add_newUser_dataGridView = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.NewAddress = new System.Windows.Forms.Button();
            this.NewUser = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ZIP = new System.Windows.Forms.TextBox();
            this.ID = new System.Windows.Forms.TextBox();
            this.Province = new System.Windows.Forms.TextBox();
            this.Municipality = new System.Windows.Forms.TextBox();
            this.Barangay = new System.Windows.Forms.TextBox();
            this.LN = new System.Windows.Forms.TextBox();
            this.MN = new System.Windows.Forms.TextBox();
            this.FN = new System.Windows.Forms.TextBox();
            this.Search = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Add_newAddress_dataGridView = new System.Windows.Forms.DataGridView();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)(this.Add_newUser_dataGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Add_newAddress_dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // Add_newUser_dataGridView
            // 
            this.Add_newUser_dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Add_newUser_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Add_newUser_dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Add_newUser_dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.Add_newUser_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Add_newUser_dataGridView.Location = new System.Drawing.Point(477, 11);
            this.Add_newUser_dataGridView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Add_newUser_dataGridView.Name = "Add_newUser_dataGridView";
            this.Add_newUser_dataGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.Add_newUser_dataGridView.Size = new System.Drawing.Size(720, 411);
            this.Add_newUser_dataGridView.TabIndex = 0;
            this.Add_newUser_dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Add_newUser_dataGridView_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.NewAddress);
            this.groupBox1.Controls.Add(this.NewUser);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.ZIP);
            this.groupBox1.Controls.Add(this.ID);
            this.groupBox1.Controls.Add(this.Province);
            this.groupBox1.Controls.Add(this.Municipality);
            this.groupBox1.Controls.Add(this.Barangay);
            this.groupBox1.Controls.Add(this.LN);
            this.groupBox1.Controls.Add(this.MN);
            this.groupBox1.Controls.Add(this.FN);
            this.groupBox1.Controls.Add(this.Search);
            this.groupBox1.Controls.Add(this.btnPrint);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnUpdate);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(468, 837);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CRUD";
            // 
            // NewAddress
            // 
            this.NewAddress.Location = new System.Drawing.Point(264, 46);
            this.NewAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.NewAddress.Name = "NewAddress";
            this.NewAddress.Size = new System.Drawing.Size(152, 35);
            this.NewAddress.TabIndex = 24;
            this.NewAddress.Text = "New Address";
            this.NewAddress.UseVisualStyleBackColor = true;
            this.NewAddress.Click += new System.EventHandler(this.NewAddress_Click);
            // 
            // NewUser
            // 
            this.NewUser.Location = new System.Drawing.Point(56, 46);
            this.NewUser.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.NewUser.Name = "NewUser";
            this.NewUser.Size = new System.Drawing.Size(152, 35);
            this.NewUser.TabIndex = 23;
            this.NewUser.Text = "New User";
            this.NewUser.UseVisualStyleBackColor = true;
            this.NewUser.Click += new System.EventHandler(this.NewUser_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(260, 402);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 20);
            this.label5.TabIndex = 22;
            this.label5.Text = "Province";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(260, 343);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 20);
            this.label6.TabIndex = 21;
            this.label6.Text = "Municipality";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(260, 285);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "Barangay";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(260, 226);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 20);
            this.label8.TabIndex = 19;
            this.label8.Text = "ZIP Code";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 403);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "Last Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(51, 343);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 20);
            this.label3.TabIndex = 17;
            this.label3.Text = "Middle Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 285);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "First Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 226);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "ID";
            // 
            // ZIP
            // 
            this.ZIP.Location = new System.Drawing.Point(264, 251);
            this.ZIP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ZIP.Name = "ZIP";
            this.ZIP.Size = new System.Drawing.Size(150, 26);
            this.ZIP.TabIndex = 13;
            // 
            // ID
            // 
            this.ID.Location = new System.Drawing.Point(56, 251);
            this.ID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(150, 26);
            this.ID.TabIndex = 12;
            // 
            // Province
            // 
            this.Province.Location = new System.Drawing.Point(264, 425);
            this.Province.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Province.Name = "Province";
            this.Province.Size = new System.Drawing.Size(150, 26);
            this.Province.TabIndex = 11;
            // 
            // Municipality
            // 
            this.Municipality.Location = new System.Drawing.Point(264, 368);
            this.Municipality.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Municipality.Name = "Municipality";
            this.Municipality.Size = new System.Drawing.Size(150, 26);
            this.Municipality.TabIndex = 10;
            // 
            // Barangay
            // 
            this.Barangay.Location = new System.Drawing.Point(264, 309);
            this.Barangay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Barangay.Name = "Barangay";
            this.Barangay.Size = new System.Drawing.Size(150, 26);
            this.Barangay.TabIndex = 9;
            // 
            // LN
            // 
            this.LN.Location = new System.Drawing.Point(56, 425);
            this.LN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.LN.Name = "LN";
            this.LN.Size = new System.Drawing.Size(150, 26);
            this.LN.TabIndex = 8;
            // 
            // MN
            // 
            this.MN.Location = new System.Drawing.Point(56, 368);
            this.MN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MN.Name = "MN";
            this.MN.Size = new System.Drawing.Size(150, 26);
            this.MN.TabIndex = 7;
            // 
            // FN
            // 
            this.FN.Location = new System.Drawing.Point(56, 309);
            this.FN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.FN.Name = "FN";
            this.FN.Size = new System.Drawing.Size(150, 26);
            this.FN.TabIndex = 6;
            // 
            // Search
            // 
            this.Search.Location = new System.Drawing.Point(39, 111);
            this.Search.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(402, 26);
            this.Search.TabIndex = 5;
            this.Search.Text = "Search ID NUmber/ZIP Code";
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(264, 548);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(152, 57);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "PRINT";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(160, 151);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(147, 35);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "SEARCH";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(264, 486);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(152, 57);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(56, 548);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(152, 57);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(56, 486);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(152, 57);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "ADD";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pictureBox1.Image = global::Basic_CRUD.Properties.Resources.wall;
            this.pictureBox1.Location = new System.Drawing.Point(4, 578);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(460, 254);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // Add_newAddress_dataGridView
            // 
            this.Add_newAddress_dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Add_newAddress_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.Add_newAddress_dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.Add_newAddress_dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.Add_newAddress_dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            this.Add_newAddress_dataGridView.Location = new System.Drawing.Point(477, 425);
            this.Add_newAddress_dataGridView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Add_newAddress_dataGridView.Name = "Add_newAddress_dataGridView";
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Add_newAddress_dataGridView.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.Add_newAddress_dataGridView.Size = new System.Drawing.Size(720, 408);
            this.Add_newAddress_dataGridView.TabIndex = 2;
            this.Add_newAddress_dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Add_newAddress_dataGridView_CellContentClick);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // Basic_CRUD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1198, 837);
            this.Controls.Add(this.Add_newAddress_dataGridView);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.Add_newUser_dataGridView);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Basic_CRUD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Basic CRUD";
            ((System.ComponentModel.ISupportInitialize)(this.Add_newUser_dataGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Add_newAddress_dataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView Add_newUser_dataGridView;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox Search;
        private System.Windows.Forms.TextBox ZIP;
        private System.Windows.Forms.TextBox ID;
        private System.Windows.Forms.TextBox Province;
        private System.Windows.Forms.TextBox Municipality;
        private System.Windows.Forms.TextBox Barangay;
        private System.Windows.Forms.TextBox LN;
        private System.Windows.Forms.TextBox MN;
        private System.Windows.Forms.TextBox FN;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button NewAddress;
        private System.Windows.Forms.Button NewUser;
        private System.Windows.Forms.DataGridView Add_newAddress_dataGridView;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
    }
}


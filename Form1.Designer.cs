namespace Assignment_10._3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            carGrid = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtVIN = new TextBox();
            txtModel = new TextBox();
            txtYear = new TextBox();
            txtPrice = new TextBox();
            cmbMake = new ComboBox();
            btnAddNew = new Button();
            btnUpdateSelected = new Button();
            btnRemove = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)carGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(385, 96);
            label1.Name = "label1";
            label1.Size = new Size(221, 21);
            label1.TabIndex = 0;
            label1.Text = "Vehicle Information System";
            // 
            // carGrid
            // 
            carGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            carGrid.Location = new Point(100, 138);
            carGrid.Name = "carGrid";
            carGrid.Size = new Size(542, 161);
            carGrid.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(661, 146);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 2;
            label2.Text = "VIN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(661, 180);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 3;
            label3.Text = "Make";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(661, 214);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 4;
            label4.Text = "Model";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(661, 249);
            label5.Name = "label5";
            label5.Size = new Size(29, 15);
            label5.TabIndex = 5;
            label5.Text = "Year";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(661, 284);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 6;
            label6.Text = "Price";
            // 
            // txtVIN
            // 
            txtVIN.Location = new Point(785, 145);
            txtVIN.Name = "txtVIN";
            txtVIN.Size = new Size(194, 23);
            txtVIN.TabIndex = 1;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(785, 211);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(194, 23);
            txtModel.TabIndex = 3;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(785, 246);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(194, 23);
            txtYear.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(785, 281);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(194, 23);
            txtPrice.TabIndex = 5;
            // 
            // cmbMake
            // 
            cmbMake.FormattingEnabled = true;
            cmbMake.Location = new Point(784, 177);
            cmbMake.Name = "cmbMake";
            cmbMake.Size = new Size(195, 23);
            cmbMake.TabIndex = 2;
            // 
            // btnAddNew
            // 
            btnAddNew.Location = new Point(112, 320);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(151, 23);
            btnAddNew.TabIndex = 7;
            btnAddNew.Text = "Add New";
            btnAddNew.UseVisualStyleBackColor = true;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // btnUpdateSelected
            // 
            btnUpdateSelected.Location = new Point(292, 320);
            btnUpdateSelected.Name = "btnUpdateSelected";
            btnUpdateSelected.Size = new Size(151, 23);
            btnUpdateSelected.TabIndex = 8;
            btnUpdateSelected.Text = "Update Selected Item";
            btnUpdateSelected.UseVisualStyleBackColor = true;
            btnUpdateSelected.Click += btnUpdateSelected_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(476, 320);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(151, 23);
            btnRemove.TabIndex = 9;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(884, 320);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 23);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(784, 320);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(95, 23);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 533);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(btnUpdateSelected);
            Controls.Add(btnAddNew);
            Controls.Add(cmbMake);
            Controls.Add(txtPrice);
            Controls.Add(txtYear);
            Controls.Add(txtModel);
            Controls.Add(txtVIN);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(carGrid);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)carGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView carGrid;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtVIN;
        private TextBox txtModel;
        private TextBox txtYear;
        private TextBox txtPrice;
        private ComboBox cmbMake;
        private Button btnAddNew;
        private Button btnUpdateSelected;
        private Button btnRemove;
        private Button btnUpdate;
        private Button btnAdd;
    }
}

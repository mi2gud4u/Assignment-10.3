using System.Xml.Linq;

namespace Assignment_10._3
{
    public partial class Form1 : Form
    {
        CRUD cRUD = new CRUD();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            carGrid.DataSource = cRUD.ListCars();
            carGrid.Columns["Id"].Visible = false;
            cmbMake.DataSource = Enum.GetValues(typeof(CarMake));
            cmbMake.SelectedIndex = -1;
            btnAdd.Visible = false;
            btnUpdate.Visible = false;

        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            txtVIN.Clear();
            cmbMake.SelectedIndex = -1;
            txtModel.Clear();
            txtYear.Clear();
            txtPrice.Clear();
            btnAdd.Visible = true;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtVIN.Text) && !string.IsNullOrEmpty(txtModel.Text) && cmbMake.SelectedIndex != -1)
            {
                Car newCar = new Car();
                newCar.Id = (cRUD.ListCars().Max(x => x.Id) + 1);
                newCar.VIN = txtVIN.Text;
                newCar.Make = (CarMake)cmbMake.SelectedItem;
                newCar.Model = txtModel.Text;
                newCar.Year = int.Parse(txtYear.Text);
                newCar.Price = double.Parse(txtPrice.Text);
                cRUD.AddCar(newCar);
                carGrid.DataSource = cRUD.ListCars();
                btnAdd.Visible = false;
            }
            else
            {
                MessageBox.Show("Please fill all fields");
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Confirm Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                var id = (int)carGrid.CurrentRow.Cells["Id"].Value;
                cRUD.DeleteCar(id);
                carGrid.DataSource = cRUD.ListCars();
            }
        }

        private void btnUpdateSelected_Click(object sender, EventArgs e)
        {
            var id = (int)(carGrid.CurrentRow.Cells["Id"].Value);
            var car = cRUD.GetCar(id);
            if (car != null)
            {
                txtVIN.Text = car.VIN;
                cmbMake.SelectedItem = car.Make;
                txtModel.Text = car.Model;
                txtYear.Text = car.Year.ToString();
                txtPrice.Text = car.Price.ToString();
                btnUpdate.Visible = true;

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtVIN.Text) && !string.IsNullOrEmpty(txtModel.Text) && cmbMake.SelectedIndex != -1)
            {
                var carToUpdate = cRUD.GetCar((int)(carGrid.CurrentRow.Cells["Id"].Value));
                carToUpdate.VIN = txtVIN.Text;
                carToUpdate.Make = (CarMake)cmbMake.SelectedItem;
                carToUpdate.Model = txtModel.Text;
                carToUpdate.Year = int.Parse(txtYear.Text);
                carToUpdate.Price = double.Parse(txtPrice.Text);
                cRUD.UpdateCar((int)(carGrid.CurrentRow.Cells["Id"].Value), carToUpdate);
                carGrid.DataSource = cRUD.ListCars();
                btnUpdate.Visible = false;
            }
            else
            {
                MessageBox.Show("Please fill all fields");
            }
        }
    }
}

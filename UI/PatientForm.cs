using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.UI
{
    public class PatientForm : Form
    {
        private HospitalManager _manager;
        private DataGridView dgvPatients;
        private TextBox txtId, txtFirstName, txtLastName, txtPhone, txtAddress, txtSearch;
        private ComboBox cmbBloodType;
        private DateTimePicker dtpDob;
        private Button btnAdd, btnUpdate, btnDelete, btnSearch;
        private PictureBox pbNurse;

        public PatientForm(HospitalManager manager)
        {
            _manager = manager;
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Hasta Yönetimi";
            this.Size = new Size(1200, 900);
            this.StartPosition = FormStartPosition.CenterParent;
            int startX = 50;
            int y = 20;

            this.Controls.Add(new Label { Text = "TC Kimlik:", Location = new Point(startX, y), AutoSize = true });
            txtId = new TextBox { Location = new Point(startX + 120, y), Width = 300 };
            this.Controls.Add(txtId);

            y += 40;
            this.Controls.Add(new Label { Text = "Ad:", Location = new Point(startX, y), AutoSize = true });
            txtFirstName = new TextBox { Location = new Point(startX + 120, y), Width = 300 };
            this.Controls.Add(txtFirstName);

            y += 40;
            this.Controls.Add(new Label { Text = "Soyad:", Location = new Point(startX, y), AutoSize = true });
            txtLastName = new TextBox { Location = new Point(startX + 120, y), Width = 300 };
            this.Controls.Add(txtLastName);

            y += 40;
            this.Controls.Add(new Label { Text = "Telefon:", Location = new Point(startX, y), AutoSize = true });
            txtPhone = new TextBox { Location = new Point(startX + 120, y), Width = 300 };
            this.Controls.Add(txtPhone);

            y += 40;
            this.Controls.Add(new Label { Text = "Doğum:", Location = new Point(startX, y), AutoSize = true });
            dtpDob = new DateTimePicker { Location = new Point(startX + 120, y), Width = 300, Format = DateTimePickerFormat.Short };
            this.Controls.Add(dtpDob);

            y += 40;
            this.Controls.Add(new Label { Text = "Kan Grubu:", Location = new Point(startX, y), AutoSize = true });
            cmbBloodType = new ComboBox { Location = new Point(startX + 120, y), Width = 300 };
            cmbBloodType.Items.AddRange(new string[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "0+", "0-" });
            this.Controls.Add(cmbBloodType);

            y += 40;
            this.Controls.Add(new Label { Text = "Adres:", Location = new Point(startX, y), AutoSize = true });
            txtAddress = new TextBox { Location = new Point(startX + 120, y), Width = 300, Multiline = true, Height = 60 };
            this.Controls.Add(txtAddress);
            y += 80;
            btnAdd = new Button { Text = "➕ Ekle", Location = new Point(startX, y), Size = new Size(130, 45) };
            btnAdd.Click += BtnAdd_Click;
            btnUpdate = new Button { Text = "🔄 Güncelle", Location = new Point(startX + 140, y), Size = new Size(130, 45) };
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete = new Button { Text = "🗑️ Sil", Location = new Point(startX + 280, y), Size = new Size(130, 45) };
            btnDelete.Click += BtnDelete_Click;

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            y += 60;
            this.Controls.Add(new Label { Text = "Arama:", Location = new Point(startX, y + 10), AutoSize = true });
            txtSearch = new TextBox { Location = new Point(startX + 120, y + 8), Width = 180 };
            btnSearch = new Button { Text = "🔍 Ara", Location = new Point(startX + 310, y), Size = new Size(100, 40) };
            btnSearch.Click += BtnSearch_Click;
            this.Controls.Add(txtSearch);
            this.Controls.Add(btnSearch);
            try {
                pbNurse = new PictureBox {
                    Image = Image.FromFile(@"Assets\patient.png"),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(550, 20),
                    Size = new Size(600, 420),
                    BackColor = Color.Transparent
                };
                this.Controls.Add(pbNurse);
            } catch { }
            y += 70;
            dgvPatients = new DataGridView
            {
                Location = new Point(30, y),
                Size = new Size(1120, 320),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvPatients.SelectionChanged += DgvPatients_SelectionChanged;
            this.Controls.Add(dgvPatients);
        }

        private void LoadData()
        {
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = _manager.Patients;
            if (dgvPatients.Columns.Count > 0)
            {
                dgvPatients.Columns["Id"].HeaderText = "TC Kimlik No";
                dgvPatients.Columns["FirstName"].HeaderText = "Adı";
                dgvPatients.Columns["LastName"].HeaderText = "Soyadı";
                dgvPatients.Columns["FullName"].Visible = false;
                dgvPatients.Columns["Phone"].HeaderText = "Telefon";
                dgvPatients.Columns["DateOfBirth"].HeaderText = "Doğum Tarihi";
                dgvPatients.Columns["BloodType"].HeaderText = "Kan Grubu";
                dgvPatients.Columns["Address"].HeaderText = "Adres";
            }
        }

        private void ClearForm()
        {
            txtId.Clear(); txtFirstName.Clear(); txtLastName.Clear();
            txtPhone.Clear(); txtAddress.Clear(); cmbBloodType.SelectedIndex = -1;
            dtpDob.Value = DateTime.Now;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
                    throw new Exception("TC ve Ad alanları zorunludur.");

                Patient newPatient = new Patient(txtId.Text, txtFirstName.Text, txtLastName.Text, txtPhone.Text, dtpDob.Value, cmbBloodType.Text, txtAddress.Text);
                _manager.AddPatient(newPatient);
                LoadData();
                ClearForm();
                MessageBox.Show("Hasta başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(txtId.Text)) throw new Exception("Lütfen güncellenecek hastayı seçin.");
                
                Patient updatedPatient = new Patient(txtId.Text, txtFirstName.Text, txtLastName.Text, txtPhone.Text, dtpDob.Value, cmbBloodType.Text, txtAddress.Text);
                _manager.UpdatePatient(updatedPatient);
                LoadData();
                MessageBox.Show("Hasta başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(txtId.Text)) throw new Exception("Lütfen silinecek hastayı seçin.");
                
                DialogResult result = MessageBox.Show("Hastayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(result == DialogResult.Yes)
                {
                    _manager.DeletePatient(txtId.Text);
                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            dgvPatients.DataSource = null;
            dgvPatients.DataSource = _manager.SearchPatients(txtSearch.Text);
        }

        private void DgvPatients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count > 0)
            {
                var patient = dgvPatients.SelectedRows[0].DataBoundItem as Patient;
                if(patient != null)
                {
                    txtId.Text = patient.Id;
                    txtFirstName.Text = patient.FirstName;
                    txtLastName.Text = patient.LastName;
                    txtPhone.Text = patient.Phone;
                    dtpDob.Value = patient.DateOfBirth;
                    cmbBloodType.Text = patient.BloodType;
                    txtAddress.Text = patient.Address;
                }
            }
        }
    }
}

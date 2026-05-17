using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.UI
{
    public class DoctorForm : Form
    {
        private HospitalManager _manager;
        private DataGridView dgvDoctors;
        private TextBox txtId, txtFirstName, txtLastName, txtPhone, txtSpecialization, txtRoom;
        private Button btnAdd;
        private PictureBox pbNurse;

        public DoctorForm(HospitalManager manager)
        {
            _manager = manager;
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Doktor Yönetimi";
            this.Size = new Size(1200, 900);
            this.StartPosition = FormStartPosition.CenterParent;
            int startX = 50;
            int y = 20;

            this.Controls.Add(new Label { Text = "Sicil No:", Location = new Point(startX, y), AutoSize = true });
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
            this.Controls.Add(new Label { Text = "Uzmanlık:", Location = new Point(startX, y), AutoSize = true });
            txtSpecialization = new TextBox { Location = new Point(startX + 120, y), Width = 300 };
            this.Controls.Add(txtSpecialization);

            y += 40;
            this.Controls.Add(new Label { Text = "Oda No:", Location = new Point(startX, y), AutoSize = true });
            txtRoom = new TextBox { Location = new Point(startX + 120, y), Width = 300 };
            this.Controls.Add(txtRoom);
            y += 60;
            btnAdd = new Button { Text = "👨‍⚕️ Doktor Ekle", Location = new Point(startX, y), Size = new Size(200, 50) };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);
            try {
                pbNurse = new PictureBox {
                    Image = Image.FromFile(@"Assets\doctor.png"),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(550, 20),
                    Size = new Size(600, 420),
                    BackColor = Color.Transparent
                };
                this.Controls.Add(pbNurse);
            } catch { }
            dgvDoctors = new DataGridView
            {
                Location = new Point(30, 470),
                Size = new Size(1120, 350),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvDoctors);
        }

        private void LoadData()
        {
            dgvDoctors.DataSource = null;
            dgvDoctors.DataSource = _manager.Doctors;
            if (dgvDoctors.Columns.Count > 0)
            {
                dgvDoctors.Columns["Id"].HeaderText = "Sicil No";
                dgvDoctors.Columns["FirstName"].HeaderText = "Doktor Adı";
                dgvDoctors.Columns["LastName"].HeaderText = "Soyadı";
                dgvDoctors.Columns["FullName"].Visible = false;
                dgvDoctors.Columns["Phone"].HeaderText = "Tel No";
                dgvDoctors.Columns["Specialization"].HeaderText = "Uzmanlık Alanı";
                dgvDoctors.Columns["RoomNumber"].HeaderText = "Oda Numarası";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
                    throw new Exception("Sicil No ve Ad alanları zorunludur.");

                Doctor newDoctor = new Doctor(txtId.Text, txtFirstName.Text, txtLastName.Text, txtPhone.Text, txtSpecialization.Text, txtRoom.Text);
                _manager.AddDoctor(newDoctor);
                LoadData();
                MessageBox.Show("Doktor eklendi. " + newDoctor.DisplayInfo(), "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

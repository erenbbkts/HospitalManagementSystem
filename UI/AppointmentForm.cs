using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.UI
{
    public class AppointmentForm : Form
    {
        private HospitalManager _manager;
        private DataGridView dgvAppointments;
        private ComboBox cmbPatients, cmbDoctors;
        private DateTimePicker dtpDate;
        private TextBox txtNotes;
        private Button btnAdd;
        private PictureBox pbNurse;

        public AppointmentForm(HospitalManager manager)
        {
            _manager = manager;
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Randevu Yönetimi";
            this.Size = new Size(1200, 900);
            this.StartPosition = FormStartPosition.CenterParent;
            int startX = 50;
            int y = 20;

            this.Controls.Add(new Label { Text = "Hasta Seç:", Location = new Point(startX, y), AutoSize = true });
            cmbPatients = new ComboBox { Location = new Point(startX + 120, y), Width = 350, DisplayMember = "FullName", ValueMember = "Id" };
            this.Controls.Add(cmbPatients);

            y += 50;
            this.Controls.Add(new Label { Text = "Doktor Seç:", Location = new Point(startX, y), AutoSize = true });
            cmbDoctors = new ComboBox { Location = new Point(startX + 120, y), Width = 350, DisplayMember = "FullName", ValueMember = "Id" };
            this.Controls.Add(cmbDoctors);

            y += 50;
            this.Controls.Add(new Label { Text = "Tarih/Saat:", Location = new Point(startX, y), AutoSize = true });
            dtpDate = new DateTimePicker { Location = new Point(startX + 120, y), Width = 350, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };
            this.Controls.Add(dtpDate);

            y += 50;
            this.Controls.Add(new Label { Text = "Notlar:", Location = new Point(startX, y), AutoSize = true });
            txtNotes = new TextBox { Location = new Point(startX + 120, y), Width = 350, Multiline = true, Height = 80 };
            this.Controls.Add(txtNotes);
            y += 100;
            btnAdd = new Button { Text = "📅 Randevu Oluştur", Location = new Point(startX, y), Size = new Size(250, 50) };
            btnAdd.Click += BtnAdd_Click;
            this.Controls.Add(btnAdd);
            try {
                pbNurse = new PictureBox {
                    Image = Image.FromFile(@"Assets\hospital.png"),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(600, 20),
                    Size = new Size(500, 420),
                    BackColor = Color.Transparent
                };
                this.Controls.Add(pbNurse);
            } catch { }
            dgvAppointments = new DataGridView
            {
                Location = new Point(30, 470),
                Size = new Size(1120, 350),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvAppointments);
        }

        private void LoadData()
        {
            cmbPatients.DataSource = _manager.Patients.ToArray();
            cmbDoctors.DataSource = _manager.Doctors.ToArray();
            
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = _manager.Appointments;
            if (dgvAppointments.Columns.Count > 0)
            {
                dgvAppointments.Columns["Id"].HeaderText = "Randevu No";
                dgvAppointments.Columns["PatientId"].HeaderText = "Hasta TC";
                dgvAppointments.Columns["DoctorId"].HeaderText = "Doktor Sicil No";
                dgvAppointments.Columns["AppointmentDate"].HeaderText = "Randevu Tarihi";
                dgvAppointments.Columns["Notes"].HeaderText = "Notlar";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPatients.SelectedValue == null || cmbDoctors.SelectedValue == null)
                    throw new Exception("Lütfen hasta ve doktor seçiniz.");

                Appointment app = new Appointment
                {
                    PatientId = cmbPatients.SelectedValue.ToString(),
                    DoctorId = cmbDoctors.SelectedValue.ToString(),
                    AppointmentDate = dtpDate.Value,
                    Notes = txtNotes.Text
                };

                _manager.CreateAppointment(app);
                LoadData();
                MessageBox.Show("Randevu başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

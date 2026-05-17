using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalManagementSystem.Services;

namespace HospitalManagementSystem.UI
{
    public class DashboardForm : Form
    {
        private Button btnPatients, btnDoctors, btnAppointments, btnBeds, btnER, btnBilling;
        private Label lblStats, lblTitle;
        private Panel pnlHospital;
        public HospitalManager Manager { get; private set; }

        public DashboardForm()
        {
            Manager = new HospitalManager();
            InitializeComponent();
            ThemeManager.ApplyTheme(this);
            UpdateStats();
        }

        private void InitializeComponent()
        {
            this.Text = "Hastane Yönetim Sistemi - Dashboard";
            this.Size = new Size(1100, 950);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle = new Label { Text = "🏥 MERKEZİ HASTANE YÖNETİM SİSTEMİ", Font = new Font("Arial", 22, FontStyle.Bold), Location = new Point(40, 40), AutoSize = true };
            int btnX = 80;
            int btnY = 130;
            int gap = 90;
            Size btnSize = new Size(350, 70);

            btnPatients = new Button { Text = "👥 Hasta Yönetimi", Location = new Point(btnX, btnY), Size = btnSize };
            btnPatients.Click += (s, e) => { new PatientForm(Manager).ShowDialog(); UpdateStats(); };

            btnY += gap;
            btnDoctors = new Button { Text = "👨‍⚕️ Doktor Yönetimi", Location = new Point(btnX, btnY), Size = btnSize };
            btnDoctors.Click += (s, e) => { new DoctorForm(Manager).ShowDialog(); UpdateStats(); };

            btnY += gap;
            btnAppointments = new Button { Text = "📅 Randevu Yönetimi", Location = new Point(btnX, btnY), Size = btnSize };
            btnAppointments.Click += (s, e) => { new AppointmentForm(Manager).ShowDialog(); UpdateStats(); };

            btnY += gap;
            btnBeds = new Button { Text = "🛏️ Odalar ve Yataklar", Location = new Point(btnX, btnY), Size = btnSize };
            btnBeds.Click += (s, e) => { new SimpleListForm("Odalar ve Yataklar", Manager.Beds, @"Assets\bed.png").ShowDialog(); UpdateStats(); };

            btnY += gap;
            btnER = new Button { Text = "🚑 Acil Servis Durumu", Location = new Point(btnX, btnY), Size = btnSize };
            btnER.Click += (s, e) => { new SimpleListForm("Acil Servis", Manager.Emergencies, @"Assets\ambulance.png").ShowDialog(); UpdateStats(); };

            btnY += gap;
            btnBilling = new Button { Text = "💳 Fatura ve Vezne", Location = new Point(btnX, btnY), Size = btnSize };
            btnBilling.Click += (s, e) => { new SimpleListForm("Fatura ve Vezne", Manager.Bills, @"Assets\bill.png").ShowDialog(); UpdateStats(); };
            lblStats = new Label { Location = new Point(80, btnY + 100), AutoSize = true, Font = new Font("Arial", 14, FontStyle.Italic) };
            pnlHospital = new Panel { Location = new Point(500, 100), Size = new Size(550, 650) };
            pnlHospital.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                Brush whiteBrush = new SolidBrush(Color.WhiteSmoke);
                Brush whiteShadow = new SolidBrush(Color.LightGray);
                Brush redBrush = new SolidBrush(Color.Crimson);
                Brush windowBrush = new SolidBrush(Color.LightSkyBlue);
                Brush grassBrush = new SolidBrush(Color.MediumSeaGreen);
                Pen darkPen = new Pen(Color.FromArgb(30, 40, 60), 2);

                int hX = 120;
                int hY = 150;
                g.FillRectangle(grassBrush, 0, hY + 400, 550, 50);
                g.FillRectangle(new SolidBrush(Color.DarkGray), hX + 50, hY + 400, 200, 50);
                g.FillRectangle(whiteShadow, hX - 90, hY + 150, 100, 250);
                g.FillRectangle(whiteBrush, hX - 90, hY + 150, 80, 250);
                g.FillRectangle(redBrush, hX - 100, hY + 130, 100, 20);
                g.DrawRectangle(darkPen, hX - 90, hY + 150, 80, 250);
                g.FillRectangle(whiteShadow, hX + 290, hY + 150, 100, 250);
                g.FillRectangle(whiteBrush, hX + 290, hY + 150, 80, 250);
                g.FillRectangle(redBrush, hX + 280, hY + 130, 100, 20);
                g.DrawRectangle(darkPen, hX + 290, hY + 150, 80, 250);
                g.FillRectangle(whiteShadow, hX, hY, 320, 400);
                g.FillRectangle(whiteBrush, hX, hY, 300, 400);
                g.DrawRectangle(darkPen, hX, hY, 300, 400);
                g.FillRectangle(redBrush, hX, hY + 50, 300, 15);
                g.FillRectangle(redBrush, hX, hY + 380, 300, 20);
                Point[] roof = { new Point(hX - 20, hY), new Point(hX + 150, hY - 90), new Point(hX + 320, hY) };
                g.FillPolygon(redBrush, roof);
                g.DrawPolygon(darkPen, roof);
                g.FillRectangle(whiteBrush, hX + 110, hY - 60, 80, 80); 
                g.DrawRectangle(darkPen, hX + 110, hY - 60, 80, 80);
                g.FillRectangle(redBrush, hX + 140, hY - 50, 20, 60);
                g.FillRectangle(redBrush, hX + 120, hY - 30, 60, 20);
                for(int i = 0; i < 4; i++) {
                    g.FillRectangle(windowBrush, hX - 70, hY + 170 + (i * 50), 40, 30);
                    g.DrawRectangle(darkPen, hX - 70, hY + 170 + (i * 50), 40, 30);
                }
                for(int i = 0; i < 4; i++) {
                    g.FillRectangle(windowBrush, hX + 310, hY + 170 + (i * 50), 40, 30);
                    g.DrawRectangle(darkPen, hX + 310, hY + 170 + (i * 50), 40, 30);
                }
                for(int i = 0; i < 5; i++) {
                    for(int j = 0; j < 4; j++) {
                        g.FillRectangle(windowBrush, hX + 35 + (j * 60), hY + 80 + (i * 50), 40, 35);
                        g.DrawRectangle(darkPen, hX + 35 + (j * 60), hY + 80 + (i * 50), 40, 35);
                    }
                }
                Brush doorBrush = new SolidBrush(Color.LightCyan);
                g.FillRectangle(new SolidBrush(Color.Gray), hX + 80, hY + 330, 140, 70);
                g.FillRectangle(doorBrush, hX + 100, hY + 340, 100, 60);
                g.DrawLine(darkPen, hX + 150, hY + 340, hX + 150, hY + 400);
                g.FillRectangle(whiteBrush, hX + 80, hY + 330, 15, 70);
                g.DrawRectangle(darkPen, hX + 80, hY + 330, 15, 70);
                g.FillRectangle(whiteBrush, hX + 205, hY + 330, 15, 70);
                g.DrawRectangle(darkPen, hX + 205, hY + 330, 15, 70);
                g.FillRectangle(redBrush, hX + 70, hY + 310, 160, 20);
                g.DrawRectangle(darkPen, hX + 70, hY + 310, 160, 20);
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnPatients);
            this.Controls.Add(btnDoctors);
            this.Controls.Add(btnAppointments);
            this.Controls.Add(btnBeds);
            this.Controls.Add(btnER);
            this.Controls.Add(btnBilling);
            this.Controls.Add(lblStats);
            this.Controls.Add(pnlHospital);
        }

        private void UpdateStats()
        {
            lblStats.Text = $"📊 CANLI İSTATİSTİKLER:\n\nKayıtlı Hasta: {Manager.Patients.Count}\nKayıtlı Doktor: {Manager.Doctors.Count}\nAktif Randevular: {Manager.GetTotalActiveAppointments()}";
        }
    }
}

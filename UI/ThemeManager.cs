using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.UI
{
    public static class ThemeManager
    {
        public static Color DarkBackground1 = Color.FromArgb(10, 25, 47);
        public static Color DarkBackground2 = Color.FromArgb(17, 34, 64);
        public static Color DarkPanel = Color.FromArgb(23, 42, 69);
        public static Color TextColor = Color.FromArgb(204, 214, 246);
        public static Color TextAccent = Color.FromArgb(100, 255, 218);
        public static Color ButtonColor = Color.FromArgb(29, 78, 216);
        public static Color ButtonHoverColor = Color.FromArgb(37, 99, 235);

        public static void ApplyTheme(Form form)
        {
            form.BackColor = DarkBackground1;
            form.ForeColor = TextColor;
            form.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(form.ClientRectangle, DarkBackground1, DarkBackground2, 45F))
                {
                    e.Graphics.FillRectangle(brush, form.ClientRectangle);
                }
            };

            foreach (Control control in form.Controls)
            {
                ApplyThemeToControl(control);
            }
        }

        private static void ApplyThemeToControl(Control control)
        {
            if (control is Panel)
            {
                control.BackColor = Color.Transparent;
            }
            else if (control is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                if (lbl.Font.Size > 12)
                    lbl.ForeColor = TextAccent;
                else
                    lbl.ForeColor = TextColor;
            }
            else if (control is Button btn)
            {
                btn.BackColor = ButtonColor;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font(btn.Font, FontStyle.Bold);
                btn.Resize += (s, e) => {
                    System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                    int d = 15;
                    path.AddPolygon(new Point[] {
                        new Point(d, 0),
                        new Point(btn.Width - d, 0),
                        new Point(btn.Width, d),
                        new Point(btn.Width, btn.Height - d),
                        new Point(btn.Width - d, btn.Height),
                        new Point(d, btn.Height),
                        new Point(0, btn.Height - d),
                        new Point(0, d)
                    });
                    btn.Region = new Region(path);
                };
                btn.Width += 1; btn.Width -= 1;
                btn.MouseEnter += (s, e) => { btn.BackColor = ButtonHoverColor; };
                btn.MouseLeave += (s, e) => { btn.BackColor = ButtonColor; };
            }
            else if (control is TextBox txt)
            {
                txt.BackColor = DarkPanel;
                txt.ForeColor = TextColor;
                txt.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox cmb)
            {
                cmb.BackColor = DarkPanel;
                cmb.ForeColor = TextColor;
                cmb.FlatStyle = FlatStyle.Flat;
            }
            else if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = DarkPanel;
                dgv.ForeColor = TextColor;
                dgv.GridColor = TextAccent;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 38, 60);
                dgv.RowsDefaultCellStyle.BackColor = DarkPanel;
                dgv.RowsDefaultCellStyle.SelectionBackColor = TextAccent;
                dgv.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
                dgv.RowTemplate.Height = 45;
                dgv.RowHeadersVisible = false;
                
                dgv.ColumnHeadersDefaultCellStyle.BackColor = DarkBackground2;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextAccent;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
                dgv.ColumnHeadersHeight = 50;
                
                dgv.EnableHeadersVisualStyles = false;
                dgv.BorderStyle = BorderStyle.None;
                dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            }

            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }
    }
}

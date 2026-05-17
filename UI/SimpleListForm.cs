using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.UI
{
    public class SimpleListForm : Form
    {
        private ListBox listBox;
        private TextBox txtInput;
        private Button btnAdd, btnRemove;
        private List<string> _items;
        private PictureBox pbImage;

        public SimpleListForm(string title, List<string> items, string imagePath)
        {
            this.Text = title;
            _items = items;
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblTitle = new Label { Text = title + " Yönetimi", Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            this.Controls.Add(lblTitle);

            txtInput = new TextBox { Location = new Point(30, 80), Width = 350, Font = new Font("Arial", 12) };
            
            btnAdd = new Button { Text = "➕ Ekle", Location = new Point(400, 75), Size = new Size(120, 40) };
            btnAdd.Click += (s, e) => {
                if(!string.IsNullOrWhiteSpace(txtInput.Text)){
                    _items.Add(txtInput.Text);
                    RefreshList();
                    txtInput.Clear();
                    MessageBox.Show("Başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            listBox = new ListBox { Location = new Point(30, 140), Size = new Size(490, 450), Font = new Font("Arial", 12) };
            
            btnRemove = new Button { Text = "🗑️ Sil", Location = new Point(30, 600), Size = new Size(150, 45) };
            btnRemove.Click += (s, e) => {
                if(listBox.SelectedIndex >= 0){
                    _items.RemoveAt(listBox.SelectedIndex);
                    RefreshList();
                } else {
                    MessageBox.Show("Lütfen silmek için listeden bir öğe seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            try {
                pbImage = new PictureBox {
                    Image = Image.FromFile(imagePath),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(550, 80),
                    Size = new Size(500, 500),
                    BackColor = Color.Transparent
                };
                this.Controls.Add(pbImage);
            } catch { }

            this.Controls.Add(txtInput);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnRemove);
            this.Controls.Add(listBox);

            ThemeManager.ApplyTheme(this);
            RefreshList();
        }

        private void RefreshList()
        {
            listBox.Items.Clear();
            foreach (var item in _items) listBox.Items.Add(item);
        }
    }
}

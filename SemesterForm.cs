using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuizSystemUI
{
    public partial class SemesterForm : Form
    {
        private string currentYear;
        private Form parentForm;
        private Button btnSemester1, btnSemester2, btnBack;
        private Label lblTitle;
        private Panel mainPanel;

        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color backColor = ColorTranslator.FromHtml("#E74C3C");
        Color backHoverColor = ColorTranslator.FromHtml("#C0392B");

        public SemesterForm(string year, Form parent)
        {
            InitializeComponent();
            currentYear = year;
            parentForm = parent;
            SetupControls();
        }

        private void SetupControls()
        {
           
            this.Text = $"{currentYear} - Quiz System";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = backgroundColor;

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor
            };
            this.Controls.Add(mainPanel);

           
            lblTitle = new Label
            {
                Text = $"{currentYear} - Select Semester",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true
            };

            btnSemester1 = CreateSemesterButton("First Semester", "Semester1");
            btnSemester2 = CreateSemesterButton("Second Semester", "Semester2");

           
            btnBack = new Button
            {
                Text = "Back",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(100, 40),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = backHoverColor;
            btnBack.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#A93226");

         
            btnSemester1.Click += SemesterButton_Click;
            btnSemester2.Click += SemesterButton_Click;
            btnBack.Click += (s, e) => { parentForm.Show(); this.Close(); };

            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(btnSemester1);
            mainPanel.Controls.Add(btnSemester2);
            mainPanel.Controls.Add(btnBack);

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();
        }

        private Button CreateSemesterButton(string text, string tag)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 50),
                BackColor = defaultColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Tag = tag,
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = selectedColor;

            return btn;
        }

        private void CenterControls()
        {
            if (mainPanel == null) return;

            int centerX = mainPanel.Width / 2;
            lblTitle.Location = new Point(centerX - lblTitle.Width / 2, 60);

            var buttons = mainPanel.Controls.OfType<Button>().Where(b => b != btnBack).ToList();
            int spacing = 30; 
            int totalHeight = buttons.Sum(b => b.Height) + spacing * (buttons.Count - 1);
            int startY = (mainPanel.Height - totalHeight) / 2 + 20;

            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i].Location = new Point(centerX - buttons[i].Width / 2, startY);
                startY += buttons[i].Height + spacing;
            }

            btnBack.Location = new Point(
                mainPanel.Width - btnBack.Width - 30,
                mainPanel.Height - btnBack.Height - 30
            );
        }

        private void SemesterButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            string selectedSemester = clickedButton.Tag.ToString();

            clickedButton.BackColor = selectedColor;
            clickedButton.ForeColor = Color.White;
            clickedButton.Refresh();
            System.Threading.Thread.Sleep(100);

            MainForm mainForm = new MainForm(currentYear, selectedSemester, this);
            mainForm.Show();
            this.Hide();
        }

        private void SemesterForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
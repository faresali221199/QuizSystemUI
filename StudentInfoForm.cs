using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizSystemUI
{
    public partial class StudentInfoForm : Form
    {
        private Button btnStart, btnExit;
        private Label lblTitle, lblName, lblYear, lblSection;
        private TextBox txtName, txtSection;
        private ComboBox cmbYear;

        public static string StudentName { get; private set; }
        public static string StudentYear { get; private set; }
        public static string StudentSection { get; private set; }

        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color exitColor = ColorTranslator.FromHtml("#E74C3C");
        Color exitHoverColor = ColorTranslator.FromHtml("#C0392B");

        public StudentInfoForm()
        {
            InitializeComponent();
            SetupControls();

           
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

           
            this.Load += (s, e) => CenterAllControls();
            this.Resize += (s, e) => CenterAllControls();
        }

        private void SetupControls()
        {
           
            this.BackColor = backgroundColor;

           
            lblTitle = new Label
            {
                Text = "Student Information",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter
            };

           
            Font labelFont = new Font("Segoe UI", 12, FontStyle.Regular);

            lblName = new Label
            {
                Text = "Full Name:",
                Font = labelFont,
                ForeColor = textColor,
                AutoSize = true
            };

            lblYear = new Label
            {
                Text = "Academic Year:",
                Font = labelFont,
                ForeColor = textColor,
                AutoSize = true
            };

            lblSection = new Label
            {
                Text = "Section:",
                Font = labelFont,
                ForeColor = textColor,
                AutoSize = true
            };

            // Input Fields
            txtName = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(300, 36),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textColor
            };
            txtName.Enter += (s, e) => { txtName.BackColor = Color.FromArgb(240, 248, 255); };
            txtName.Leave += (s, e) => { txtName.BackColor = Color.White; };

            cmbYear = new ComboBox
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(300, 36),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                ForeColor = textColor,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbYear.Items.AddRange(new string[] { "First Year", "Second Year", "Third Year", "Fourth Year" });
            cmbYear.SelectedIndex = 1;
            cmbYear.Enter += (s, e) => { cmbYear.BackColor = Color.FromArgb(240, 248, 255); };
            cmbYear.Leave += (s, e) => { cmbYear.BackColor = Color.White; };

            txtSection = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(300, 36),
                Text = "1",
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textColor
            };
            txtSection.Enter += (s, e) => { txtSection.BackColor = Color.FromArgb(240, 248, 255); };
            txtSection.Leave += (s, e) => { txtSection.BackColor = Color.White; };

            
            btnStart = new Button
            {
                Text = "Start Quiz System",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(300, 50),
                BackColor = defaultColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatAppearance.MouseOverBackColor = hoverColor;
            btnStart.FlatAppearance.MouseDownBackColor = selectedColor;

           
            btnExit = new Button
            {
                Text = "Exit",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(100, 40),
                BackColor = exitColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatAppearance.MouseOverBackColor = exitHoverColor;
            btnExit.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#A93226");

            
            btnStart.Click += BtnStart_Click;
            btnExit.Click += (s, e) => this.Close();

           
            Controls.AddRange(new Control[] { lblTitle, lblName, txtName, lblYear, cmbYear,
                                            lblSection, txtSection, btnStart, btnExit });
        }

        private void CenterAllControls()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

          
            lblTitle.Location = new Point((formWidth - lblTitle.Width) / 2, 60);

            int centerX = (formWidth - 300) / 2; 
            int startY = (formHeight - 450) / 2;

            lblName.Location = new Point(centerX, startY);
            txtName.Location = new Point(centerX, startY + 35);

            lblYear.Location = new Point(centerX, startY + 90);
            cmbYear.Location = new Point(centerX, startY + 125);

            lblSection.Location = new Point(centerX, startY + 180);
            txtSection.Location = new Point(centerX, startY + 215);


            btnStart.Location = new Point(centerX, startY + 280);
            btnExit.Location = new Point(formWidth - btnExit.Width - 30, formHeight - btnExit.Height - 30);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter your name!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSection.Text))
            {
                MessageBox.Show("Please enter your section!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSection.Focus();
                return;
            }

            StudentName = txtName.Text.Trim();
            StudentYear = cmbYear.SelectedItem.ToString();
            StudentSection = txtSection.Text.Trim();

            YearSelectionForm yearForm = new YearSelectionForm();
            yearForm.Show();
            this.Hide();
        }

        private void StudentInfoForm_Load(object sender, EventArgs e)
        {
            
        }
    }
}
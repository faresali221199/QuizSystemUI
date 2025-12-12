using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizSystemUI
{
    public partial class YearSelectionForm : Form
    {
        private Button btnYear1, btnYear2, btnYear3, btnYear4, btnExit;
        private Label lblTitle;

        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color exitColor = ColorTranslator.FromHtml("#E74C3C");
        Color exitHoverColor = ColorTranslator.FromHtml("#C0392B");

        public YearSelectionForm()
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
                Text = "Select Academic Year",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter
            };

            
            btnYear1 = CreateYearButton("First Year", "Year1");
            btnYear2 = CreateYearButton("Second Year", "Year2");
            btnYear3 = CreateYearButton("Third Year", "Year3");
            btnYear4 = CreateYearButton("Fourth Year", "Year4");

            btnExit = new Button
            {
                Text = "Back to Student Info",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(180, 40),
                BackColor = exitColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatAppearance.MouseOverBackColor = exitHoverColor;
            btnExit.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#A93226");

           
            btnYear1.Click += YearButton_Click;
            btnYear2.Click += YearButton_Click;
            btnYear3.Click += YearButton_Click;
            btnYear4.Click += YearButton_Click;

            btnExit.Click += (s, e) =>
            {
                StudentInfoForm studentForm = new StudentInfoForm();
                studentForm.Show();
                this.Close();
            };

            Controls.AddRange(new Control[] { lblTitle, btnYear1, btnYear2, btnYear3, btnYear4, btnExit });
        }

        private Button CreateYearButton(string text, string tag)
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

        private void CenterAllControls()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

          
            lblTitle.Location = new Point((formWidth - lblTitle.Width) / 2, 60);

           
            int centerX = (formWidth - btnYear1.Width) / 2;
            int spacing = 20;
            int totalHeight = 4 * btnYear1.Height + 3 * spacing;
            int startY = (formHeight - totalHeight) / 2;

            btnYear1.Location = new Point(centerX, startY);
            btnYear2.Location = new Point(centerX, startY + btnYear1.Height + spacing);
            btnYear3.Location = new Point(centerX, startY + 2 * (btnYear1.Height + spacing));
            btnYear4.Location = new Point(centerX, startY + 3 * (btnYear1.Height + spacing));

            btnExit.Location = new Point(formWidth - btnExit.Width - 30, formHeight - btnExit.Height - 30);
        }

        private void YearButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            string selectedYear = clickedButton.Tag.ToString();

            SemesterForm semesterForm = new SemesterForm(selectedYear, this);
            semesterForm.Show();
            this.Hide();
        }

        private void YearSelectionForm_Load(object sender, EventArgs e)
        {
          
        }
    }
}
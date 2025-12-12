using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuizSystemUI
{
    public partial class MainForm : Form
    {
        private string currentYear, currentSemester;
        private Form parentForm;
        private QuizManager quizManager;
        private Button btnDataStructures, btnComputerOrg, btnElectronics,
                      btnSignalProcessing, btnElectromagneticFields, btnIndustrialSafety, btnBack;
        private Label lblTitle, lblStatus;
        private Panel mainPanel;

        
        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color backColor = ColorTranslator.FromHtml("#E74C3C");
        Color backHoverColor = ColorTranslator.FromHtml("#C0392B");
        Color successColor = ColorTranslator.FromHtml("#27AE60");
        Color errorColor = ColorTranslator.FromHtml("#E74C3C");

        public MainForm(string year, string semester, Form parent)
        {
            InitializeComponent();
            currentYear = year;
            currentSemester = semester;
            parentForm = parent;
            quizManager = new QuizManager();
            SetupControls();
        }

        private void SetupControls()
        {
            
            this.Text = $"Quiz System - {currentYear} {currentSemester}";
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
                Text = $"{currentYear} - {currentSemester} Subjects",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true
            };

         
            lblStatus = new Label
            {
                Text = $"Folder Status: {(quizManager.CheckFolderExists() ? "Ready" : "Not Found")}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = quizManager.CheckFolderExists() ? successColor : errorColor,
                AutoSize = true
            };


            if (currentYear == "Year2" && currentSemester == "Semester1")
            {
                CreateSubjectButtons();
            }
            else
            {
                Label lblNoSubjects = new Label
                {
                    Text = "No subjects available for this semester",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = textColor,
                    AutoSize = true
                };
                mainPanel.Controls.Add(lblNoSubjects);
            }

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
            btnBack.Click += (s, e) => { parentForm.Show(); this.Close(); };

            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(lblStatus);
            mainPanel.Controls.Add(btnBack);

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();
        }

        private void CreateSubjectButtons()
        {
            btnDataStructures = CreateSubjectButton("Data Structures");
            btnComputerOrg = CreateSubjectButton("Computer Organization");
            btnElectronics = CreateSubjectButton("Electronics Engineering 2");
            btnSignalProcessing = CreateSubjectButton("Signal Processing");
            btnElectromagneticFields = CreateSubjectButton("Electromagnetic Fields");
            btnIndustrialSafety = CreateSubjectButton("Industrial Safety");

            mainPanel.Controls.AddRange(new Button[] {
                btnDataStructures, btnComputerOrg, btnElectronics,
                btnSignalProcessing, btnElectromagneticFields, btnIndustrialSafety
            });

            btnDataStructures.Click += SubjectButton_Click;
            btnComputerOrg.Click += SubjectButton_Click;
            btnElectronics.Click += SubjectButton_Click;
            btnSignalProcessing.Click += SubjectButton_Click;
            btnElectromagneticFields.Click += SubjectButton_Click;
            btnIndustrialSafety.Click += SubjectButton_Click;
        }

        private Button CreateSubjectButton(string subjectName)
        {
            Button btn = new Button
            {
                Text = subjectName,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(280, 45),
                BackColor = defaultColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Tag = subjectName,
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

          
            lblStatus.Location = new Point(centerX - lblStatus.Width / 2, lblTitle.Bottom + 15);

            var subjectButtons = mainPanel.Controls.OfType<Button>()
                .Where(b => b.Tag != null && b.Tag.ToString().Contains(" "))
                .ToList();

            if (subjectButtons.Count > 0)
            {
               
                int spacing = 15;
                int totalHeight = subjectButtons.Sum(b => b.Height) + spacing * (subjectButtons.Count - 1);
                int startY = (mainPanel.Height - totalHeight) / 2 + 30;

                foreach (var btn in subjectButtons)
                {
                    btn.Location = new Point(centerX - btn.Width / 2, startY);
                    startY += btn.Height + spacing;
                }
            }
            else
            {

                var lblNoSubjects = mainPanel.Controls.OfType<Label>()
                    .FirstOrDefault(l => l.Text.Contains("No subjects"));

                if (lblNoSubjects != null)
                {
                    lblNoSubjects.Location = new Point(
                        centerX - lblNoSubjects.Width / 2,
                        mainPanel.Height / 2 - lblNoSubjects.Height / 2
                    );
                }
            }

            btnBack.Location = new Point(
                mainPanel.Width - btnBack.Width - 30,
                mainPanel.Height - btnBack.Height - 30
            );
        }

        private void SubjectButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            string selectedSubject = clickedButton.Tag.ToString();

         
            clickedButton.BackColor = selectedColor;
            clickedButton.ForeColor = Color.White;
            clickedButton.Refresh();
            System.Threading.Thread.Sleep(100);

            SubjectForm subjectForm = new SubjectForm(selectedSubject, quizManager, this);
            subjectForm.Show();
            this.Hide();
        }
    }
}
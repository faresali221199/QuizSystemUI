using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace QuizSystemUI
{
    public partial class ResultsForm : Form
    {
        private string currentSubject;
        private QuizManager quizManager;
        private ListBox lstResults;
        private Button btnClose, btnBack;
        private Label lblTitle, lblStudentInfo, lblEmptyMessage;
        private List<Score> scores;
        private Form previousForm;
        private Panel mainPanel;

        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color backColor = ColorTranslator.FromHtml("#E74C3C");
        Color backHoverColor = ColorTranslator.FromHtml("#C0392B");
        Color listBoxBgColor = ColorTranslator.FromHtml("#FFFFFF");
        Color listBoxTextColor = ColorTranslator.FromHtml("#2C3E50");
        Color infoColor = ColorTranslator.FromHtml("#27AE60");

        public ResultsForm(string subject, QuizManager manager, Form parentForm)
        {
            InitializeComponent();
            currentSubject = subject;
            quizManager = manager;
            previousForm = parentForm;
            LoadScores();
            SetupControls();
        }

        private void LoadScores()
        {
            try
            {
                scores = quizManager.LoadScores(currentSubject);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading scores: {ex.Message}", "Error");
                scores = new List<Score>();
            }
        }

        private void SetupControls()
        {
   
            this.Text = $"{currentSubject} - Results - {StudentInfoForm.StudentName}";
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
                Text = $"{currentSubject} - Previous Scores 📊",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true,
                RightToLeft = RightToLeft.No
            };

        
            lblStudentInfo = new Label
            {
                Text = $"👤 Student: {StudentInfoForm.StudentName} | 🎓 Year: {StudentInfoForm.StudentYear} | 📚 Section: {StudentInfoForm.StudentSection}",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = infoColor,
                AutoSize = true,
                RightToLeft = RightToLeft.No
            };

    
            lstResults = new ListBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(700, 350),
                BackColor = listBoxBgColor,
                ForeColor = listBoxTextColor,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.No
            };

            LoadResultsIntoListBox();

            btnClose = new Button
            {
                Text = "Close",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(100, 40),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = backHoverColor;
            btnClose.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#A93226");

            btnBack = new Button
            {
                Text = "Back",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(100, 40),
                BackColor = defaultColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = hoverColor;
            btnBack.FlatAppearance.MouseDownBackColor = selectedColor;

            lblEmptyMessage = new Label
            {
                Text = "📝 No scores found for this subject. Complete a quiz to see results here!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true,
                RightToLeft = RightToLeft.No,
                Visible = false
            };

            
            btnClose.Click += (s, e) => this.Close();
            btnBack.Click += (s, e) => { this.Close(); previousForm?.Show(); };

            mainPanel.Controls.AddRange(new Control[] {
                lblTitle, lblStudentInfo, lstResults, lblEmptyMessage, btnClose, btnBack
            });

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();
        }

        private void LoadResultsIntoListBox()
        {
            lstResults.Items.Clear();

            if (scores.Count == 0)
            {
                lblEmptyMessage.Visible = true;
                lstResults.Visible = false;
                return;
            }

            foreach (var score in scores)
            {
                double percentage = (double)score.Correct / score.Total * 100;
                string dateStr = score.Date.ToString("yyyy-MM-dd HH:mm");

                string studentName = !string.IsNullOrEmpty(score.StudentName) ?
                    score.StudentName : StudentInfoForm.StudentName;

                string performanceIcon = GetPerformanceIcon(percentage);
                string lectureInfo = score.LectureNumber > 0 ? $"- Lecture {score.LectureNumber}" : "";

                string resultText = $"{performanceIcon} {dateStr} - {studentName} {lectureInfo} - {score.Correct}/{score.Total} ({percentage:F1}%)";

                if (score.WrongQuestions != null && score.WrongQuestions.Count > 0)
                {
                    resultText += $" ❌ [{string.Join(",", score.WrongQuestions)}]";
                }

                lstResults.Items.Add(resultText);
            }
        }

        private string GetPerformanceIcon(double percentage)
        {
            if (percentage >= 90) return "🏆"; 
            if (percentage >= 80) return "⭐"; 
            if (percentage >= 70) return "👍"; 
            if (percentage >= 60) return "✅"; 
            return "📝"; 
        }

        private void CenterControls()
        {
            if (mainPanel == null) return;

            int centerX = mainPanel.Width / 2;
            int startY = 60;

            
            lblTitle.Location = new Point(centerX - lblTitle.Width / 2, startY);
            startY += lblTitle.Height + 15;

      
            lblStudentInfo.Location = new Point(centerX - lblStudentInfo.Width / 2, startY);
            startY += lblStudentInfo.Height + 30;

            if (lstResults.Visible)
            {
                lstResults.Location = new Point(centerX - lstResults.Width / 2, startY);
                startY += lstResults.Height + 40;
            }
            else
            {
               
                lblEmptyMessage.Location = new Point(centerX - lblEmptyMessage.Width / 2, startY + 50);
                startY += lblEmptyMessage.Height + 80;
            }

           
            int buttonY = mainPanel.Height - 100;
            int totalButtonsWidth = btnClose.Width + btnBack.Width + 40;
            int buttonsStartX = centerX - totalButtonsWidth / 2;

            btnClose.Location = new Point(buttonsStartX, buttonY);
            btnBack.Location = new Point(buttonsStartX + btnClose.Width + 40, buttonY);

            Button btnExit = new Button
            {
                Text = "Exit",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(100, 40),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatAppearance.MouseOverBackColor = backHoverColor;
            btnExit.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#A93226");
            btnExit.Click += (s, e) => Application.Exit();
            btnExit.Location = new Point(mainPanel.Width - 130, mainPanel.Height - 50);

           
            if (!mainPanel.Controls.Contains(btnExit))
                mainPanel.Controls.Add(btnExit);
        }
    }
}
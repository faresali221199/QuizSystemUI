using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace QuizSystemUI
{
    public partial class QuizSelectionForm : Form
    {
        private string currentSubject;
        private QuizManager quizManager;
        private ListBox lstLectures;
        private Button btnStartQuiz, btnBack;
        private Label lblTitle;
        private List<Lecture> lectures;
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

        public QuizSelectionForm(string subject, QuizManager manager, Form parentForm)
        {
            InitializeComponent();
            currentSubject = subject;
            quizManager = manager;
            previousForm = parentForm;
            LoadLectures();
            SetupControls();
        }

        private void LoadLectures()
        {
            lectures = quizManager.LoadSubjectLectures(currentSubject);
            if (lectures == null) lectures = new List<Lecture>();
        }

        private void SetupControls()
        {
           
            this.Text = $"Select Lecture - {currentSubject}";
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
                Text = $"Select {currentSubject} Lecture",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true
            };

            lstLectures = new ListBox
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(600, 400),
                BackColor = listBoxBgColor,
                ForeColor = listBoxTextColor,
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = SelectionMode.One
            };

            foreach (var lecture in lectures)
            {
               
                string displayText = $" Lecture {lecture.LectureNumber} - ({lecture.Questions?.Count} questions)";
                lstLectures.Items.Add(new LectureItem(displayText, lecture.Subject));
            }

            if (lectures.Count > 0) lstLectures.SelectedIndex = 0;

            
            btnStartQuiz = CreateActionButton("Start Quiz", lectures.Count > 0);

          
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

            btnStartQuiz.Click += BtnStartQuiz_Click;
            btnBack.Click += (s, e) => { this.Close(); previousForm.Show(); };

            mainPanel.Controls.AddRange(new Control[] { lblTitle, lstLectures, btnStartQuiz, btnBack });

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();
        }

        private Button CreateActionButton(string text, bool enabled)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(200, 50),
                BackColor = defaultColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = enabled
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = enabled ? hoverColor : defaultColor;
            btn.FlatAppearance.MouseDownBackColor = enabled ? selectedColor : defaultColor;

            return btn;
        }

        private void CenterControls()
        {
            if (mainPanel == null) return;

            int centerX = mainPanel.Width / 2;

           
            lblTitle.Location = new Point(centerX - lblTitle.Width / 2, 60);

           
            lstLectures.Location = new Point(centerX - lstLectures.Width / 2, lblTitle.Bottom + 40);

          
            int buttonY = lstLectures.Bottom + 40;

           
            btnStartQuiz.Location = new Point(centerX - btnStartQuiz.Width - 20, buttonY);

         
            btnBack.Location = new Point(centerX + 20, buttonY);

            if (lectures.Count == 0)
            {
                Label lblNoLectures = new Label
                {
                    Text = "No lectures available for this subject",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    ForeColor = textColor,
                    AutoSize = true,
                    Location = new Point(centerX - 200, lstLectures.Top + 50)
                };
                mainPanel.Controls.Add(lblNoLectures);
            }
        }

        private void QuizSelectionForm_Load(object sender, EventArgs e)
        {
            
        }

        private void BtnStartQuiz_Click(object sender, EventArgs e)
        {
            if (lstLectures.SelectedIndex >= 0 && lstLectures.SelectedIndex < lectures.Count)
            {
               
                btnStartQuiz.BackColor = selectedColor;
                btnStartQuiz.ForeColor = Color.White;
                btnStartQuiz.Refresh();
                System.Threading.Thread.Sleep(100);

                var selectedLecture = lectures[lstLectures.SelectedIndex];
                QuizForm quizForm = new QuizForm(selectedLecture, quizManager, this);
                quizForm.Show();
                this.Hide();
            }
        }

        private class LectureItem
        {
            public string DisplayText { get; set; }
            public string OriginalSubject { get; set; }

            public LectureItem(string displayText, string originalSubject)
            {
                DisplayText = displayText;
                OriginalSubject = originalSubject;
            }

            public override string ToString()
            {
                return DisplayText;
            }
        }
    }
}
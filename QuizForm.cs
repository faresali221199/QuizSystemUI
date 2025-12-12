using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace QuizSystemUI
{
    public partial class QuizForm : Form
    {
        private Lecture currentLecture;
        private QuizManager quizManager;
        private List<Question> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;
        private List<int> wrongQuestions = new List<int>();
        private Dictionary<int, string> userAnswers = new Dictionary<int, string>();
        private Form previousForm;

        private Panel mainPanel;
        private Label lblQuestionNumber, lblQuestion, lblProgress;
        private RadioButton[] optionButtons;
        private Button btnPrevious, btnNext, btnSubmit, btnBack;

  
        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color backColor = ColorTranslator.FromHtml("#E74C3C");
        Color backHoverColor = ColorTranslator.FromHtml("#C0392B");
        Color radioColor = ColorTranslator.FromHtml("#FFFFFF");
        Color radioHoverColor = ColorTranslator.FromHtml("#F7F9FC");

        public QuizForm(Lecture lecture, QuizManager manager, Form parentForm)
        {
            InitializeComponent();
            currentLecture = lecture;
            quizManager = manager;
            previousForm = parentForm;
            questions = quizManager.GetRandomQuestions(lecture, 10);
            SetupControls();
            ShowQuestion(0);
        }

        private void SetupControls()
        {
          
            this.Text = $"{currentLecture.Subject} - Quiz - {StudentInfoForm.StudentName}";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = backgroundColor;

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = backgroundColor
            };
            this.Controls.Add(mainPanel);

     
            lblProgress = new Label
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true
            };

            // Question Number Label
            lblQuestionNumber = new Label
            {
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = selectedColor,
                AutoSize = true
            };

            // Question Text Label
            lblQuestion = new Label
            {
                Font = new Font("Segoe UI", 14),
                Size = new Size(800, 120),
                AutoSize = false,
                ForeColor = textColor,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            
            optionButtons = new RadioButton[4];
            for (int i = 0; i < 4; i++)
            {
                optionButtons[i] = new RadioButton
                {
                    Font = new Font("Segoe UI", 13),
                    Size = new Size(800, 50),
                    Visible = false,
                    BackColor = radioColor,
                    ForeColor = textColor,
                    Cursor = Cursors.Hand,
                    Padding = new Padding(15, 10, 10, 10),
                    FlatStyle = FlatStyle.Flat
                };
                optionButtons[i].FlatAppearance.BorderSize = 1;
                optionButtons[i].FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

                optionButtons[i].CheckedChanged += Option_CheckedChanged;
                optionButtons[i].MouseEnter += (s, e) =>
                {
                    if (!((RadioButton)s).Checked)
                        ((RadioButton)s).BackColor = radioHoverColor;
                };
                optionButtons[i].MouseLeave += (s, e) =>
                {
                    if (!((RadioButton)s).Checked)
                        ((RadioButton)s).BackColor = radioColor;
                };
                optionButtons[i].CheckedChanged += (s, e) =>
                {
                    if (((RadioButton)s).Checked)
                        ((RadioButton)s).BackColor = Color.FromArgb(232, 244, 253);
                    else
                        ((RadioButton)s).BackColor = radioColor;
                };

                mainPanel.Controls.Add(optionButtons[i]);
            }

            btnPrevious = CreateNavigationButton("← Previous", defaultColor);
            btnNext = CreateNavigationButton("Next →", defaultColor);
            btnSubmit = CreateActionButton("Submit Quiz", defaultColor, false);
            btnBack = CreateBackButton();

            btnPrevious.Click += (s, e) => NavigateQuestion(-1);
            btnNext.Click += (s, e) => NavigateQuestion(1);
            btnSubmit.Click += BtnSubmit_Click;
            btnBack.Click += (s, e) => { this.Close(); previousForm.Show(); };

            mainPanel.Controls.AddRange(new Control[] {
                lblProgress, lblQuestionNumber, lblQuestion,
                btnPrevious, btnNext, btnSubmit, btnBack
            });

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();
        }

        private Button CreateNavigationButton(string text, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(150, 45),
                BackColor = color,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = selectedColor;

            return btn;
        }

        private Button CreateActionButton(string text, Color color, bool visible)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(180, 45),
                BackColor = color,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = visible,
                RightToLeft = RightToLeft.No
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = selectedColor;

            return btn;
        }

        private Button CreateBackButton()
        {
            Button btn = new Button
            {
                Text = "Back",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Size = new Size(100, 40),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                RightToLeft = RightToLeft.No
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = backHoverColor;
            btn.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml("#A93226");

            return btn;
        }

        private void Option_CheckedChanged(object sender, EventArgs e)
        {
            btnNext.Enabled = optionButtons.Any(rb => rb.Checked && rb.Visible);
            btnSubmit.Enabled = btnNext.Enabled;
        }

        private void ShowQuestion(int index)
        {
            if (index < 0 || index >= questions.Count) return;
            currentQuestionIndex = index;
            var question = questions[index];

            lblProgress.Text = $"📚 Progress: {index + 1}/{questions.Count} | 👤 Student: {StudentInfoForm.StudentName}";
            lblQuestionNumber.Text = $"Question {index + 1}";
            lblQuestion.Text = question.Text;

            int i = 0;
            foreach (var option in question.Options.OrderBy(x => x.Key))
            {
                if (i < 4)
                {
                    optionButtons[i].Text = $"{option.Key}. {option.Value}";
                    optionButtons[i].Checked = userAnswers.ContainsKey(index) && userAnswers[index] == option.Key;
                    optionButtons[i].Visible = true;
                    i++;
                }
            }
            for (int j = i; j < 4; j++) optionButtons[j].Visible = false;

            btnPrevious.Enabled = (index > 0);
            btnNext.Enabled = false;
            btnSubmit.Visible = (index == questions.Count - 1);
            btnSubmit.Enabled = false;

            CenterControls();
        }

        private void NavigateQuestion(int direction)
        {
            SaveCurrentAnswer();
            ShowQuestion(currentQuestionIndex + direction);
        }

        private void SaveCurrentAnswer()
        {
            for (int i = 0; i < 4; i++)
            {
                if (optionButtons[i].Checked && optionButtons[i].Visible)
                {
                    userAnswers[currentQuestionIndex] = optionButtons[i].Text.Split('.')[0].Trim();
                    break;
                }
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            btnSubmit.BackColor = selectedColor;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Refresh();
            System.Threading.Thread.Sleep(100);

            SaveCurrentAnswer();
            CalculateResults();
            ShowResults();
        }

        private void CalculateResults()
        {
            score = 0;
            wrongQuestions.Clear();
            for (int i = 0; i < questions.Count; i++)
            {
                string userAnswer = userAnswers.ContainsKey(i) ? userAnswers[i] : null;
                string correctAnswer = questions[i].CorrectAnswer;
                if (userAnswer == correctAnswer)
                    score++;
                else
                    wrongQuestions.Add(i + 1);
            }
        }

        private void ShowResults()
        {
            double percentage = (double)score / questions.Count * 100;
            string performance = GetPerformanceMessage(percentage);

            string resultMessage = $@"🎓 Student Information:
Name: {StudentInfoForm.StudentName}
Year: {StudentInfoForm.StudentYear}  
Section: {StudentInfoForm.StudentSection}

📊 Quiz Results:
Subject: {currentLecture.Subject}
Lecture: Lecture {currentLecture.LectureNumber}

Final Score: {score}/{questions.Count}
Percentage: {percentage:F1}%
Performance: {performance}";

            if (wrongQuestions.Count > 0)
            {
                resultMessage += "\n\n📝 Questions you got wrong:\n" + new string('═', 50) + "\n";
                foreach (var qNum in wrongQuestions)
                {
                    var wrongQ = questions[qNum - 1];
                    string userAnswer = userAnswers.ContainsKey(qNum - 1) ? userAnswers[qNum - 1] : "No answer";
                    string correctAnswerText = wrongQ.Options.ContainsKey(wrongQ.CorrectAnswer) ? wrongQ.Options[wrongQ.CorrectAnswer] : "Unknown";
                    resultMessage += $"\n❌ Question {qNum}: {wrongQ.Text}\n   Your answer: {userAnswer}\n   ✅ Correct: {wrongQ.CorrectAnswer}. {correctAnswerText}\n" + new string('─', 50) + "\n";
                }
            }
            else
            {
                resultMessage += "\n\n🎉 Perfect score! All answers are correct!";
            }

            quizManager.SaveScore(new Score
            {
                StudentName = StudentInfoForm.StudentName,
                StudentYear = StudentInfoForm.StudentYear,
                StudentSection = StudentInfoForm.StudentSection,
                Subject = currentLecture.Subject,
                LectureNumber = currentLecture.LectureNumber,
                Correct = score,
                Total = questions.Count,
                WrongQuestions = wrongQuestions,
                Date = DateTime.Now
            });

            resultMessage += $"\n\n✅ Score saved for {StudentInfoForm.StudentName}!";

            MessageBox.Show(resultMessage, $"🎯 Quiz Results - {StudentInfoForm.StudentName}", MessageBoxButtons.OK);
            this.Close();
            previousForm.Show();
        }

        private string GetPerformanceMessage(double percentage)
        {
            if (percentage >= 90) return "Excellent! 🎉";
            if (percentage >= 80) return "Very Good! 👍";
            if (percentage >= 70) return "Good Job! 😊";
            if (percentage >= 60) return "Keep Practicing! 💪";
            return "Don't Give Up! Review the material and try again. 📚";
        }

        private void CenterControls()
        {
            if (mainPanel == null) return;

            int centerX = mainPanel.Width / 2;
            int startY = 80;

            lblProgress.Location = new Point(centerX - lblProgress.Width / 2, startY);
            startY += lblProgress.Height + 30;

            lblQuestionNumber.Location = new Point(centerX - lblQuestionNumber.Width / 2, startY);
            startY += lblQuestionNumber.Height + 20;

            lblQuestion.Location = new Point(centerX - 400, startY);
            startY += lblQuestion.Height + 30;

            foreach (var rb in optionButtons)
            {
                if (rb.Visible)
                {
                    rb.Location = new Point(centerX - 400, startY);
                    startY += rb.Height + 15;
                }
            }

            startY += 40;

          
            int buttonSpacing = 20;
            int totalButtonsWidth = btnPrevious.Width + btnNext.Width + btnSubmit.Width + btnBack.Width + (buttonSpacing * 3);
            int buttonsStartX = centerX - (totalButtonsWidth / 2);

            btnPrevious.Location = new Point(buttonsStartX, startY);
            btnNext.Location = new Point(buttonsStartX + btnPrevious.Width + buttonSpacing, startY);
            btnSubmit.Location = new Point(buttonsStartX + btnPrevious.Width + btnNext.Width + (buttonSpacing * 2), startY);
            btnBack.Location = new Point(buttonsStartX + btnPrevious.Width + btnNext.Width + btnSubmit.Width + (buttonSpacing * 3), startY);
        }
    }
}
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuizSystemUI
{
    public partial class SubjectForm : Form
    {
        private string currentSubject;
        private QuizManager quizManager;
        private Form parentForm;
        private Button btnSolveQuiz, btnShowResults, btnBack;
        private Label lblSubject;
        private Panel mainPanel;

        Color defaultColor = ColorTranslator.FromHtml("#D6EAF8");
        Color hoverColor = ColorTranslator.FromHtml("#AED6F1");
        Color selectedColor = ColorTranslator.FromHtml("#5DADE2");
        Color textColor = ColorTranslator.FromHtml("#154360");
        Color backgroundColor = ColorTranslator.FromHtml("#F0F7FF");
        Color backColor = ColorTranslator.FromHtml("#E74C3C");
        Color backHoverColor = ColorTranslator.FromHtml("#C0392B");

        public SubjectForm(string subject, QuizManager manager, Form parent)
        {
            InitializeComponent();
            currentSubject = subject;
            quizManager = manager;
            parentForm = parent;
            SetupControls();
        }

        private void SetupControls()
        {
            
            this.Text = $"{currentSubject} - Quiz System";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = backgroundColor;

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor
            };
            this.Controls.Add(mainPanel);

            
            lblSubject = new Label
            {
                Text = currentSubject,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = textColor,
                AutoSize = true
            };
 
            btnSolveQuiz = CreateActionButton("Solve Quiz");
            btnShowResults = CreateActionButton("Show Results");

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

           
            btnSolveQuiz.Click += (s, e) => OpenQuizSelection();
            btnShowResults.Click += (s, e) => OpenResults();
            btnBack.Click += (s, e) => { parentForm.Show(); this.Close(); };

            mainPanel.Controls.AddRange(new Control[] { lblSubject, btnSolveQuiz, btnShowResults, btnBack });

            this.Load += (s, e) => CenterControls();
            this.Resize += (s, e) => CenterControls();
        }

        private Button CreateActionButton(string text)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(280, 50),
                BackColor = defaultColor,
                ForeColor = textColor,
                FlatStyle = FlatStyle.Flat,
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
            int spacing = 30;
            int startY = (mainPanel.Height - 250) / 2; 

           
            lblSubject.Location = new Point(centerX - lblSubject.Width / 2, startY);
            startY += lblSubject.Height + spacing * 2; 

            
            btnSolveQuiz.Location = new Point(centerX - btnSolveQuiz.Width / 2, startY);
            startY += btnSolveQuiz.Height + spacing;

           
            btnShowResults.Location = new Point(centerX - btnShowResults.Width / 2, startY);

          
            btnBack.Location = new Point(
                mainPanel.Width - btnBack.Width - 30,
                mainPanel.Height - btnBack.Height - 30
            );
        }

        private void SubjectForm_Load(object sender, EventArgs e)
        {
           
        }

        private void OpenQuizSelection()
        {
            
            btnSolveQuiz.BackColor = selectedColor;
            btnSolveQuiz.ForeColor = Color.White;
            btnSolveQuiz.Refresh();
            System.Threading.Thread.Sleep(100);

            QuizSelectionForm selectionForm = new QuizSelectionForm(currentSubject, quizManager, this);
            selectionForm.Show();
            this.Hide();
        }

        private void OpenResults()
        {
            
            btnShowResults.BackColor = selectedColor;
            btnShowResults.ForeColor = Color.White;
            btnShowResults.Refresh();
            System.Threading.Thread.Sleep(100);

            ResultsForm resultsForm = new ResultsForm(currentSubject, quizManager, this);
            resultsForm.Show();
            this.Hide();
        }
    }
}
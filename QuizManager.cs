using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace QuizSystemUI
{
    public class QuizManager
    {
        public string DownloadsPath { get; set; } = @"E:\Downloads\APP";
        public string ScoreFile => Path.Combine(DownloadsPath, "ScoreBoard.json");

        public bool CheckFolderExists()
        {
            return Directory.Exists(DownloadsPath);
        }

        public List<string> GetAvailableSubjects()
        {
            return new List<string>
            {
                "Data Structures",
                "Computer Organization",
                "Electronics Engineering 2",
                "Signal Processing",
                "Electromagnetic Fields",
                "Industrial Safety"
            };
        }

        public List<Lecture> LoadSubjectLectures(string subject)
        {
            var lectures = new List<Lecture>();

            try
            {
                if (!Directory.Exists(DownloadsPath))
                {
                    MessageBox.Show($"Folder not found: {DownloadsPath}");
                    return lectures;
                }

       
                string[] allJsonFiles = Directory.GetFiles(DownloadsPath, "*.json")
                    .Where(f => !f.EndsWith("ScoreBoard.json"))
                    .ToArray();

                if (allJsonFiles.Length == 0)
                {
                    MessageBox.Show($"No JSON files found in {DownloadsPath}");
                    return lectures;
                }

            
                foreach (string filePath in allJsonFiles)
                {
                    try
                    {
                        string json = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
                        Lecture lecture = JsonConvert.DeserializeObject<Lecture>(json);

                        if (lecture?.Subject != null && lecture.Subject.StartsWith(subject))
                        {
                            lectures.Add(lecture);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error reading file {Path.GetFileName(filePath)}: {ex.Message}");
                        continue;
                    }
                }

                if (lectures.Count == 0)
                {
                    MessageBox.Show($"No quizzes found for {subject}.\nMake sure 'Subject' in JSON files starts with '{subject}'");
                }
                else
                {
                    MessageBox.Show($"Found {lectures.Count} lectures with total {lectures.Sum(l => l.Questions?.Count ?? 0)} questions");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading lectures: {ex.Message}");
            }

            return lectures;
        }

        public List<Question> GetRandomQuestions(Lecture lecture, int count = 10)
        {
            if (lecture.Questions == null || lecture.Questions.Count == 0)
                return new List<Question>();

            var random = new Random();
            return lecture.Questions
                .OrderBy(x => random.Next())
                .Take(Math.Min(count, lecture.Questions.Count))
                .ToList();
        }

        public void SaveScore(Score newScore)
        {
            try
            {
                List<Score> scores = new List<Score>();

                if (File.Exists(ScoreFile))
                {
                    string oldJson = File.ReadAllText(ScoreFile, System.Text.Encoding.UTF8);
                    scores = JsonConvert.DeserializeObject<List<Score>>(oldJson) ?? new List<Score>();
                }

              
                if (string.IsNullOrEmpty(newScore.StudentName))
                {
                    newScore.StudentName = StudentInfoForm.StudentName;
                    newScore.StudentYear = StudentInfoForm.StudentYear;
                    newScore.StudentSection = StudentInfoForm.StudentSection;
                }

                scores.Add(newScore);

                scores = scores.OrderByDescending(s => s.Date).ToList();

                string newJson = JsonConvert.SerializeObject(scores, Formatting.Indented);
                File.WriteAllText(ScoreFile, newJson, System.Text.Encoding.UTF8);

                MessageBox.Show($"Score saved for {newScore.StudentName}!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving score: {ex.Message}");
            }
        }

        public List<Score> LoadScores(string subject = null)
        {
            try
            {
                if (!File.Exists(ScoreFile))
                    return new List<Score>();

                string json = File.ReadAllText(ScoreFile, System.Text.Encoding.UTF8);
                var allScores = JsonConvert.DeserializeObject<List<Score>>(json);

                if (subject != null)
                    return allScores?.Where(s => s.Subject.StartsWith(subject)).ToList() ?? new List<Score>();

                return allScores ?? new List<Score>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading scores: {ex.Message}");
                return new List<Score>();
            }
        }

        public List<Score> LoadStudentScores(string studentName)
        {
            try
            {
                var allScores = LoadScores();
                return allScores?.Where(s => s.StudentName == studentName).ToList() ?? new List<Score>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student scores: {ex.Message}");
                return new List<Score>();
            }
        }

        public List<Score> LoadStudentSubjectScores(string studentName, string subject)
        {
            try
            {
                var allScores = LoadScores();
                return allScores?.Where(s => s.StudentName == studentName && s.Subject.StartsWith(subject)).ToList() ?? new List<Score>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student subject scores: {ex.Message}");
                return new List<Score>();
            }
        }
    }
}
using CybersecurityAwarenessBotGUI;
using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessBotGUI
{
    public class QuizQuestion
    {
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public int CorrectIndex { get; set; }
        public string Explanation { get; set; }
        public bool IsTrueFalse { get; set; }
    }

    public class QuizManager
    {
        private List<QuizQuestion> questions;
        private int currentIndex = 0;
        private int score = 0;
        public bool IsActive { get; private set; } = false;

        public QuizManager()
        {
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            
            questions = new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What should you do if you receive an email asking for your password?",
                    Options = new List<string> { "A) Reply with your password", "B) Delete the email", "C) Report it as phishing", "D) Ignore it" },
                    CorrectIndex = 2,
                    Explanation = "Always report phishing emails. Never share your password!",
                    IsTrueFalse = false
                },
                new QuizQuestion
                {
                    Question = "True or False: Using the same password for all accounts is safe.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "False! Always use unique passwords for each account.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What does HTTPS mean in a website URL?",
                    Options = new List<string> { "A) The site is fast", "B) The site is secure", "C) The site is free", "D) The site is popular" },
                    CorrectIndex = 1,
                    Explanation = "HTTPS means the connection is encrypted and secure.",
                    IsTrueFalse = false
                },
                new QuizQuestion
                {
                    Question = "True or False: Public WiFi is safe for online banking.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "False! Public WiFi is not secure. Use a VPN or mobile data.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What is Two-Factor Authentication (2FA)?",
                    Options = new List<string> { "A) Two passwords", "B) Extra security layer", "C) Two usernames", "D) Two emails" },
                    CorrectIndex = 1,
                    Explanation = "2FA adds an extra security layer beyond just a password.",
                    IsTrueFalse = false
                },
                new QuizQuestion
                {
                    Question = "True or False: You should update your software regularly.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 0,
                    Explanation = "True! Updates patch security vulnerabilities.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What is phishing?",
                    Options = new List<string> { "A) A type of fishing", "B) A cyber attack using fake emails", "C) A password method", "D) A firewall type" },
                    CorrectIndex = 1,
                    Explanation = "Phishing uses fake emails to steal personal information.",
                    IsTrueFalse = false
                },
                new QuizQuestion
                {
                    Question = "True or False: A VPN protects your privacy online.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 0,
                    Explanation = "True! A VPN encrypts your connection and hides your IP address.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What is malware?",
                    Options = new List<string> { "A) Good software", "B) Malicious software", "C) Old software", "D) Free software" },
                    CorrectIndex = 1,
                    Explanation = "Malware is malicious software designed to damage or gain access to systems.",
                    IsTrueFalse = false
                },
                new QuizQuestion
                {
                    Question = "True or False: You should click all links in emails from unknown senders.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 1,
                    Explanation = "False! Never click links from unknown senders as they may be malicious.",
                    IsTrueFalse = true
                },
                new QuizQuestion
                {
                    Question = "What is a strong password?",
                    Options = new List<string> { "A) Your name", "B) 123456", "C) Mix of letters numbers and symbols", "D) Your birthday" },
                    CorrectIndex = 2,
                    Explanation = "A strong password uses uppercase lowercase numbers and symbols.",
                    IsTrueFalse = false
                },
                new QuizQuestion
                {
                    Question = "True or False: Antivirus software should be kept updated.",
                    Options = new List<string> { "A) True", "B) False" },
                    CorrectIndex = 0,
                    Explanation = "True! Updated antivirus protects against the latest threats.",
                    IsTrueFalse = true
                }
            };
        }

        public void StartQuiz()
        {
            IsActive = true;
            currentIndex = 0;
            score = 0;
            ActivityLog.Log("Quiz started");
        }

        public QuizQuestion GetCurrentQuestion()
        {
            if (currentIndex < questions.Count)
                return questions[currentIndex];
            return null;
        }

        public string AnswerQuestion(int answerIndex)
        {
            QuizQuestion q = questions[currentIndex];
            string result;

            if (answerIndex == q.CorrectIndex)
            {
                score++;
                result = $"Correct!\n{q.Explanation}";
                ActivityLog.Log($"Quiz: Question {currentIndex + 1} answered correctly");
            }
            else
            {
                result = $"Wrong! The correct answer was: {q.Options[q.CorrectIndex]}\n{q.Explanation}";
                ActivityLog.Log($"Quiz: Question {currentIndex + 1} answered incorrectly");
            }

            currentIndex++;
            return result;
        }

        public bool IsFinished()
        {
            return currentIndex >= questions.Count;
        }

        public string GetFinalScore()
        {
            IsActive = false;
            string feedback;

            if (score >= 10)
                feedback = "Outstanding! You are a cybersecurity pro!";
            else if (score >= 7)
                feedback = "Great job! You know your cybersecurity!";
            else if (score >= 5)
                feedback = "Good effort! Keep learning to stay safe!";
            else
                feedback = "Keep learning! Cybersecurity is important!";

            ActivityLog.Log($"Quiz completed. Score: {score}/{questions.Count}");
            return $"Quiz Complete!\nYour score: {score}/{questions.Count}\n{feedback}";
        }

        public int GetCurrentQuestionNumber()
        {
            return currentIndex + 1;
        }

        public int GetTotalQuestions()
        {
            return questions.Count;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MinimalEditDistanceUI
{
    public class Form1 : Form
    {
        // === MED costs ===
        private const int INS_COST = 1;
        private const int DEL_COST = 1;
        private const int SUB_COST = 2;

        // === UI controls ===
        private TextBox txtInput;
        private Button btnFind;
        private Button btnLoadFile;
        private ListBox lstSuggestions;
        private Label lblStatus;
        private Label lblInfo;

        // === Data ===
        private List<string> vocabulary = new List<string>();
        private string currentVocabPath = null;

        public Form1()
        {
            InitializeComponent();
            if (File.Exists("C:\\Users\\sinaa\\source\\repos\\MED\\vocabulary_tr.txt"))
            {
                LoadVocabulary("C:\\Users\\sinaa\\source\\repos\\MED\\vocabulary_tr.txt");
                lblStatus.Text = $"Vocabulary loaded: {vocabulary.Count} words. ({Path.GetFileName("vocabulary_tr.txt")})";
            }
            else
            {
                lblStatus.Text = "No vocabulary loaded. Please choose a file.";
            }
        }

        private void InitializeComponent()
        {
            this.txtInput = new TextBox();
            this.btnFind = new Button();
            this.btnLoadFile = new Button();
            this.lstSuggestions = new ListBox();
            this.lblStatus = new Label();
            this.lblInfo = new Label();

            // === FORM ===
            this.Text = "Minimal Edit Distance - Turkish Vocabulary";
            this.Width = 1100;   // bigger window
            this.Height = 700;   // bigger window
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 12);  // larger font

            // === INPUT TEXTBOX ===
            this.txtInput.Left = 30;
            this.txtInput.Top = 30;
            this.txtInput.Width = 450;
            this.txtInput.Height = 35;

            // === FIND BUTTON ===
            this.btnFind.Left = 500;
            this.btnFind.Top = 28;
            this.btnFind.Width = 200;
            this.btnFind.Height = 40;
            this.btnFind.Text = "Find Suggestions";
            this.btnFind.Click += BtnFind_Click;

            // === LOAD FILE BUTTON ===
            this.btnLoadFile.Left = 720;
            this.btnLoadFile.Top = 28;
            this.btnLoadFile.Width = 250;
            this.btnLoadFile.Height = 40;
            this.btnLoadFile.Text = "Load Vocabulary...";
            this.btnLoadFile.Click += BtnLoadFile_Click;

            // === STATUS LABEL ===
            this.lblStatus.Left = 30;
            this.lblStatus.Top = 80;
            this.lblStatus.Width = 1000;

            // === SUGGESTION LIST ===
            this.lstSuggestions.Left = 30;
            this.lstSuggestions.Top = 120;
            this.lstSuggestions.Width = 950;
            this.lstSuggestions.Height = 450;

            // === INFO LABEL ===
            this.lblInfo.Left = 30;
            this.lblInfo.Top = 590;
            this.lblInfo.Width = 900;

            // === Add controls ===
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.btnLoadFile);
            this.Controls.Add(this.lstSuggestions);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblInfo);
        }


        // ======================
        //  Load vocabulary file
        // ======================
        private void BtnLoadFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Turkish vocabulary file";
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";


                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentVocabPath = ofd.FileName;
                    LoadVocabulary(currentVocabPath);
                }
            }
        }

        private void LoadVocabulary(string vocabFile)
        {
            try
            {
                if (!File.Exists(vocabFile))
                {
                    lblStatus.Text = $"File not found: {vocabFile}";
                    MessageBox.Show(
                        $"Dictionary file '{vocabFile}' not found.",
                        "File not found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // ✅ Read as UTF-8 so Turkish characters are correct
                vocabulary = File.ReadAllLines(vocabFile, Encoding.UTF8)
                                 .Select(line => line.Trim())
                                 .Where(line => !string.IsNullOrWhiteSpace(line))
                                 .Distinct(StringComparer.CurrentCultureIgnoreCase)
                                 .ToList();

                lblStatus.Text = $"Vocabulary loaded: {vocabulary.Count} words. ({Path.GetFileName(vocabFile)})";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error loading vocabulary.";
                MessageBox.Show("Error loading vocabulary: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        // ======================
        //  Button click handler
        // ======================
        private void BtnFind_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a word.", "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (vocabulary == null || vocabulary.Count == 0)
            {
                MessageBox.Show("Please load a vocabulary file first.", "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nearest = GetNearestWords(input, vocabulary, 5);
            lstSuggestions.Items.Clear();

            foreach (var (word, distance) in nearest)
            {
                lstSuggestions.Items.Add($"{word}    (MED = {distance})");
            }

            bool exists = vocabulary.Contains(input, StringComparer.CurrentCultureIgnoreCase);
            lblInfo.Text = exists
                ? $"{input} is in the dictionary."
                : $"{input} is NOT in the dictionary. Showing nearest words.";
        }

        // ========================================
        //  Get k nearest words using MED function
        // ========================================
        private List<(string word, int distance)> GetNearestWords(
            string inputWord,
            List<string> vocab,
            int k)
        {
            var results = new List<(string word, int distance)>();

            foreach (var dictWord in vocab)
            {
                if (string.IsNullOrWhiteSpace(dictWord))
                    continue;

                var (distance, _) = FindMinimumEditDistance(inputWord, dictWord);
                if (distance == 0)
                    continue;
                results.Add((dictWord, distance));
            }

            return results
                .OrderBy(r => r.distance)
                .ThenBy(r => r.word)
                .Take(k)
                .ToList();
        }

        // ========================================
        //  YOUR ORIGINAL MED ALGORITHM (UNCHANGED)
        // ========================================
        static (int, List<(string, string, string)>) FindMinimumEditDistance(string sourceString, string targetString)
        {
            // Create a dp matrix of dimension (targetString + 1) x (sourceString + 1)
            int[,] dp = new int[targetString.Length + 1, sourceString.Length + 1];

            // Initialize the required values of the matrix
            for (int i = 1; i <= targetString.Length; i++)
            {
                dp[i, 0] = dp[i - 1, 0] + INS_COST;
            }
            for (int i = 1; i <= sourceString.Length; i++)
            {
                dp[0, i] = dp[0, i - 1] + DEL_COST;
            }

            // Maintain the record of operations done
            List<(string operation, string char1, string char2)> operationsPerformed =
                new List<(string, string, string)>();

            // Build the matrix following the algorithm
            for (int i = 1; i <= targetString.Length; i++)
            {
                for (int j = 1; j <= sourceString.Length; j++)
                {
                    if (sourceString[j - 1] == targetString[i - 1])
                    {
                        dp[i, j] = dp[i - 1, j - 1];
                    }
                    else
                    {
                        dp[i, j] = Math.Min(
                            dp[i - 1, j] + INS_COST,
                            Math.Min(
                                dp[i - 1, j - 1] + SUB_COST,
                                dp[i, j - 1] + DEL_COST));
                    }
                }
            }

            // Initialization for backtracking
            int row = targetString.Length;
            int col = sourceString.Length;

            // Backtrack to record the operation performed
            while (row != 0 && col != 0)
            {
                if (targetString[row - 1] == sourceString[col - 1])
                {
                    row--;
                    col--;
                }
                else
                {
                    if (dp[row, col] == dp[row - 1, col - 1] + SUB_COST)
                    {
                        operationsPerformed.Add(("SUBSTITUTE",
                            sourceString[col - 1].ToString(),
                            targetString[row - 1].ToString()));
                        row--;
                        col--;
                    }
                    else if (dp[row, col] == dp[row - 1, col] + INS_COST)
                    {
                        operationsPerformed.Add(("INSERT",
                            targetString[row - 1].ToString(), ""));
                        row--;
                    }
                    else
                    {
                        operationsPerformed.Add(("DELETE",
                            sourceString[col - 1].ToString(), ""));
                        col--;
                    }
                }
            }

            while (col != 0)
            {
                operationsPerformed.Add(("DELETE", sourceString[col - 1].ToString(), ""));
                col--;
            }

            while (row != 0)
            {
                operationsPerformed.Add(("INSERT", targetString[row - 1].ToString(), ""));
                row--;
            }

            operationsPerformed.Reverse();
            return (dp[targetString.Length, sourceString.Length], operationsPerformed);
        }
    }
}

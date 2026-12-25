using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Wordle.Desktop
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _client = new HttpClient();
        private string _token = "";
        private int _currentGameId = 0;
        private int _currentRow = 0;
        private Label[,] _gridLabels = new Label[6, 5];

        private const string BaseUrl = "https://localhost:7083";

        public Form1()
        {
            InitializeComponent();
            InitializeWordleGrid();
        }

        private void InitializeWordleGrid()
        {
            pnlGame.Controls.Clear();
            int size = 40;
            int margin = 5;

            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    Label lbl = new Label
                    {
                        Size = new Size(size, size),
                        Location = new Point(c * (size + margin), r * (size + margin)),
                        BorderStyle = BorderStyle.FixedSingle,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Arial", 14, FontStyle.Bold),
                        BackColor = Color.White
                    };
                    _gridLabels[r, c] = lbl;
                    pnlGame.Controls.Add(lbl);
                }
            }
        }

        // ================== ავტორიზაცია და რეგისტრაცია ==================
        private async void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("გთხოვთ შეავსოთ ველები!");
                return;
            }

            var data = new { Email = txtEmail.Text, Password = txtPassword.Text };
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _client.PostAsync($"{BaseUrl}/api/account/register", content);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("რეგისტრაცია წარმატებით დასრულდა! ახლა გაიარეთ ავტორიზაცია.");
                }
                else
                {
                    MessageBox.Show("რეგისტრაცია ჩავარდა. მომხმარებელი უკვე არსებობს.");
                }
            }
            catch (Exception ex) { MessageBox.Show("კავშირის შეცდომა: " + ex.Message); }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("გთხოვთ შეავსოთ ველები!");
                return;
            }

            var data = new { Email = txtEmail.Text, Password = txtPassword.Text };
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _client.PostAsync($"{BaseUrl}/api/account/login", content);
                if (response.IsSuccessStatusCode)
                {
                    var resJson = await response.Content.ReadAsStringAsync();
                    var authData = JsonConvert.DeserializeObject<LoginResponse>(resJson);

                    _token = authData!.Token;
                    _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

                    MessageBox.Show("ავტორიზაცია წარმატებულია!");
                    SwitchToGameUI();
                    StartNewGame();
                }
                else
                {
                    MessageBox.Show("არასწორი ელ-ფოსტა ან პაროლი!");
                }
            }
            catch (Exception ex) { MessageBox.Show("კავშირის შეცდომა: " + ex.Message); }
        }

        private void SwitchToGameUI()
        {
            grpAuth.Visible = false;

            pnlGame.Visible = true;
            txtInput.Visible = true;
            btnSubmitGuess.Visible = true;
            btnShowStats.Visible = true;

        }

        // ================== თამაშის ლოგიკა ==================
        private async void StartNewGame()
        {
            try
            {
                _currentRow = 0;
                InitializeWordleGrid();
                txtInput.Text = "";

                var response = await _client.PostAsync($"{BaseUrl}/api/games/start", null);
                if (response.IsSuccessStatusCode)
                {
                    var resJson = await response.Content.ReadAsStringAsync();
                    var game = JsonConvert.DeserializeObject<GameStartResponse>(resJson);
                    _currentGameId = game!.Id;
                }
                else
                {
                    MessageBox.Show("თამაშის დაწყება ვერ მოხერხდა.");
                }
            }
            catch (Exception ex) { MessageBox.Show("შეცდომა: " + ex.Message); }
        }

        private async void btnSubmitGuess_Click(object sender, EventArgs e)
        {
            string guessWord = txtInput.Text.Trim().ToUpper();
            if (guessWord.Length != 5)
            {
                MessageBox.Show("სიტყვა უნდა შედგებოდეს ზუსტად 5 ასოსგან!");
                return;
            }

            var json = JsonConvert.SerializeObject(guessWord);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _client.PostAsync($"{BaseUrl}/api/games/{_currentGameId}/guess", content);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("შეცდომა მოთხოვნის გაგზავნისას.");
                    return;
                }

                var resJson = await response.Content.ReadAsStringAsync();
                var guessResult = JsonConvert.DeserializeObject<GuessResponse>(resJson);

                for (int i = 0; i < 5; i++)
                {
                    _gridLabels[_currentRow, i].Text = guessWord[i].ToString();

                    if (guessResult!.Result[i] == "correct")
                        _gridLabels[_currentRow, i].BackColor = Color.LightGreen;
                    else if (guessResult.Result[i] == "present")
                        _gridLabels[_currentRow, i].BackColor = Color.Khaki;
                    else
                        _gridLabels[_currentRow, i].BackColor = Color.LightGray;
                }

                _currentRow++;
                txtInput.Text = "";

                if (guessResult.IsWin)
                {
                    MessageBox.Show("ყოვოჩაღ! თქვენ გამოიცანით სიტყვა! 🥳🎉");
                    StartNewGame();
                }
                else if (guessResult.AttemptsLeft == 0)
                {
                    MessageBox.Show("მცდელობები ამოიწურა! თქვენ წააგეთ. 😢 დაიწყება ახალი თამაში.");
                    StartNewGame();
                }
            }
            catch (Exception ex) { MessageBox.Show("შეცდომა: " + ex.Message); }
        }

        // ================== სტატისტიკა ==================
        private async void btnShowStats_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await _client.GetAsync($"{BaseUrl}/api/statistics");
                if (response.IsSuccessStatusCode)
                {
                    var resJson = await response.Content.ReadAsStringAsync();
                    var stats = JsonConvert.DeserializeObject<StatisticResponse>(resJson);

                    MessageBox.Show($"თქვენი მიმდინარე სტატისტიკა:\n\n" +
                                    $"🎮 ნათამაშები თამაშები: {stats!.GamesPlayed}\n" +
                                    $"🏆 მოგებები: {stats.Wins}\n" +
                                    $"🔥 მიმდინარე Streak: {stats.CurrentStreak}\n" +
                                    $"⭐ მაქსიმალური Streak: {stats.MaxStreak}\n" +
                                    $"💎 ჯამური ქულები: {stats.TotalPoints}", "Wordle სტატისტიკა");
                }
            }
            catch (Exception ex) { MessageBox.Show("სტატისტიკის წამოღება ვერ მოხერხდა: " + ex.Message); }
        }

        private void pnlGame_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
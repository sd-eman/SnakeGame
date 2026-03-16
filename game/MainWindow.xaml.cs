using System;
using System.Collections.Generic;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.System;

namespace game
{
    public sealed partial class MainWindow : Window
    {
        int size = 20;
        int speed = 150;
        bool showName = false;
        string playerName = "";

        Snake snake = new Snake();

        int foodX;
        int foodY;

        int direction = 3; 
        int score = 0;
        bool gameRunning = false;

        List<HighScore> highScores = new List<HighScore>();

        DispatcherTimer timer = new DispatcherTimer();
        Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            timer.Tick += GameLoop;
            this.Content.KeyDown += OnKeyPress;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                return;
            }

            // Get player name
            playerName = NameBox.Text;

            // Get show name setting
            if (ShowNameBox.IsChecked == true)
            {
                showName = true;
            }
            else
            {
                showName = false;
            }

            // Clear old game
            snake.X.Clear();
            snake.Y.Clear();
            score = 0;
            ScoreText.Text = "0";

            // Get speed from difficulty
            if (DifficultyBox.SelectedIndex == 0)
            {
                speed = 200; // Easy
            }
            else if (DifficultyBox.SelectedIndex == 1)
            {
                speed = 150; // Medium
            }
            else
            {
                speed = 100; // Hard
            }

            // Create snake - 3 segments in middle
            snake.X.Add(12);
            snake.Y.Add(10);
            snake.X.Add(11);
            snake.Y.Add(10);
            snake.X.Add(10);
            snake.Y.Add(10);

            // Create food
            foodX = random.Next(0, 25);
            foodY = random.Next(0, 20);

            // Start game
            direction = 3;
            gameRunning = true;
            timer.Interval = TimeSpan.FromMilliseconds(speed);
            timer.Start();

            // Hide start button
            StartButton.IsEnabled = false;
            NameBox.IsEnabled = false;
            DifficultyBox.IsEnabled = false;
            ShowNameBox.IsEnabled = false;
        }

        private void GameLoop(object sender, object e)
        {
            if (gameRunning == false)
            {
                return;
            }

            // Move snake body
            for (int i = snake.X.Count - 1; i > 0; i--)
            {
                snake.X[i] = snake.X[i - 1];
                snake.Y[i] = snake.Y[i - 1];
            }

            // Move head
            if (direction == 0)
            {
                snake.Y[0] = snake.Y[0] - 1; // Up
            }
            else if (direction == 1)
            {
                snake.Y[0] = snake.Y[0] + 1; // Down
            }
            else if (direction == 2)
            {
                snake.X[0] = snake.X[0] - 1; // Left
            }
            else if (direction == 3)
            {
                snake.X[0] = snake.X[0] + 1; // Right
            }

            // Check wall hit - canvas is 500x400, grid is 25x20
            if (snake.X[0] < 0)
            {
                GameOver();
                return;
            }
            if (snake.X[0] >= 25)
            {
                GameOver();
                return;
            }
            if (snake.Y[0] < 0)
            {
                GameOver();
                return;
            }
            if (snake.Y[0] >= 20)
            {
                GameOver();
                return;
            }

            // Check self hit
            for (int i = 1; i < snake.X.Count; i++)
            {
                if (snake.X[0] == snake.X[i] && snake.Y[0] == snake.Y[i])
                {
                    GameOver();
                    return;
                }
            }

            // Check food
            if (snake.X[0] == foodX && snake.Y[0] == foodY)
            {
                // Grow snake
                snake.X.Add(snake.X[snake.X.Count - 1]);
                snake.Y.Add(snake.Y[snake.Y.Count - 1]);

                // Add score
                score = score + 10;
                ScoreText.Text = score.ToString();

                // New food
                foodX = random.Next(0, 25);
                foodY = random.Next(0, 20);
            }

            // Draw everything
            DrawGame();
        }

        private void DrawGame()
        {
            GameCanvas.Children.Clear();

            // Draw border around play area
            Rectangle border = new Rectangle();
            border.Width = 500;
            border.Height = 400;
            border.Stroke = new SolidColorBrush(Colors.Yellow);
            border.StrokeThickness = 3;
            Canvas.SetLeft(border, 0);
            Canvas.SetTop(border, 0);
            GameCanvas.Children.Add(border);

            // Draw snake
            for (int i = 0; i < snake.X.Count; i++)
            {
                Rectangle part = new Rectangle();
                part.Width = size - 2;
                part.Height = size - 2;

                if (i == 0)
                {
                    part.Fill = new SolidColorBrush(Colors.LimeGreen); // Head
                }
                else
                {
                    part.Fill = new SolidColorBrush(Colors.Green); // Body
                }

                Canvas.SetLeft(part, snake.X[i] * size + 1);
                Canvas.SetTop(part, snake.Y[i] * size + 1);
                GameCanvas.Children.Add(part);

                // Show name on head
                if (i == 0 && showName == true)
                {
                    TextBlock nameText = new TextBlock();
                    nameText.Text = playerName;
                    nameText.Foreground = new SolidColorBrush(Colors.White);
                    nameText.FontSize = 12;
                    nameText.FontWeight = Microsoft.UI.Text.FontWeights.Bold;
                    Canvas.SetLeft(nameText, snake.X[i] * size);
                    Canvas.SetTop(nameText, snake.Y[i] * size - 18);
                    GameCanvas.Children.Add(nameText);
                }
            }

            // Draw food
            Ellipse foodCircle = new Ellipse();
            foodCircle.Width = size - 4;
            foodCircle.Height = size - 4;
            foodCircle.Fill = new SolidColorBrush(Colors.Red);
            Canvas.SetLeft(foodCircle, foodX * size + 2);
            Canvas.SetTop(foodCircle, foodY * size + 2);
            GameCanvas.Children.Add(foodCircle);
        }

        private async void GameOver()
        {
            gameRunning = false;
            timer.Stop();

            // Save score
            HighScore newScore = new HighScore();
            newScore.Name = playerName;
            newScore.Points = score;
            highScores.Add(newScore);

            // Sort scores - bubble sort
            for (int i = 0; i < highScores.Count - 1; i++)
            {
                for (int j = 0; j < highScores.Count - 1 - i; j++)
                {
                    if (highScores[j].Points < highScores[j + 1].Points)
                    {
                        HighScore temp = highScores[j];
                        highScores[j] = highScores[j + 1];
                        highScores[j + 1] = temp;
                    }
                }
            }

            // Keep top 5
            if (highScores.Count > 5)
            {
                for (int i = highScores.Count - 1; i >= 5; i--)
                {
                    highScores.RemoveAt(i);
                }
            }

            // Show scores
            string scoreText = "";
            for (int i = 0; i < highScores.Count; i++)
            {
                scoreText = scoreText + (i + 1) + ". " + highScores[i].Name + " - " + highScores[i].Points + "\n";
            }
            HighScoreText.Text = scoreText;

            // Show message
            var dialog = new ContentDialog();
            dialog.Title = "Game Over";
            dialog.Content = "Your score: " + score;
            dialog.CloseButtonText = "OK";
            dialog.XamlRoot = this.Content.XamlRoot;
            await dialog.ShowAsync();

            // Enable start
            StartButton.IsEnabled = true;
            NameBox.IsEnabled = true;
            DifficultyBox.IsEnabled = true;
            ShowNameBox.IsEnabled = true;
        }

        private void OnKeyPress(object sender, KeyRoutedEventArgs e)
        {
            if (gameRunning == false)
            {
                return;
            }

            // Arrow keys only
            if (e.Key == VirtualKey.Up)
            {
                if (direction != 1)
                {
                    direction = 0;
                }
            }
            else if (e.Key == VirtualKey.Down)
            {
                if (direction != 0)
                {
                    direction = 1;
                }
            }
            else if (e.Key == VirtualKey.Left)
            {
                if (direction != 3)
                {
                    direction = 2;
                }
            }
            else if (e.Key == VirtualKey.Right)
            {
                if (direction != 2)
                {
                    direction = 3;
                }
            }
        }
    }
}
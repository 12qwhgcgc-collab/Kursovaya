using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace SnakeGame
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer;
        private GameManager _gameManager;
        private bool _isPaused = false;
        private bool _isGameRunning = false;

        public MainWindow()
        {
            InitializeComponent();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(150);
            _timer.Tick += GameLoop;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();

            _gameManager = new GameManager(GameCanvas);
            _gameManager.StartGame();

            ScoreText.Text = "Очки: 0";
            _isPaused = false;
            _isGameRunning = true;

            this.Focus();
            Keyboard.Focus(this);

            _timer.Start();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isGameRunning) return;

            if (_timer.IsEnabled)
            {
                _timer.Stop();
                _isPaused = true;
            }
            else
            {
                _timer.Start();
                _isPaused = false;
            }
        }

        private void RecordsButton_Click(object sender, RoutedEventArgs e)
        {
            string records = RecordManager.GetRecordsText();
            MessageBox.Show(records, "Таблица рекордов");
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (_isPaused || !_isGameRunning)
                return;

            bool gameOver = _gameManager.Update();

            ScoreText.Text = $"Очки: {_gameManager.Score}";

            if (gameOver)
            {
                _timer.Stop();
                _isGameRunning = false;

                RecordManager.AddRecord(NameBox.Text, _gameManager.Score);
                MessageBox.Show("Игра окончена!");
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            _gameManager?.ChangeDirection(e.Key);
        }
    }
}
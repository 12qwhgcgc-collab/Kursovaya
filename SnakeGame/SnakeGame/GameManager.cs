using System;
using System.Windows.Controls;

namespace SnakeGame
{
    public class GameManager
    {
        private readonly Canvas _canvas;
        private Snake _snake;
        private Food _food;
        private Random _random = new Random();

        public int Score { get; private set; }

        public GameManager(Canvas canvas)
        {
            _canvas = canvas;
        }

        public void StartGame()
        {
            _canvas.Children.Clear();
            Score = 0;

            _snake = new Snake(_canvas);
            SpawnFood();
        }

        public bool Update()
        {
            _snake.Move();

            if (_snake.HeadX == _food.X && _snake.HeadY == _food.Y)
            {
                _snake.Grow();
                Score += _food.Points;
                SpawnFood();
            }

            return _snake.CheckCollision();
        }

        public void ChangeDirection(System.Windows.Input.Key key)
        {
            _snake.ChangeDirection(key);
        }

        private void SpawnFood()
        {
            if (_food != null)
                _canvas.Children.Remove(_food.Shape);

            int x = _random.Next(1, 18) * 20;
            int y = _random.Next(1, 23) * 20;

            _food = new Food(_canvas, x, y);
        }
    }
}
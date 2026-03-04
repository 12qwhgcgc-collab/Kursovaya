using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGame
{
    public class Snake
    {
        private readonly Canvas _canvas;
        private readonly List<Ellipse> _body = new();

        private enum Direction
        {
            Up, Down, Left, Right
        }

        private Direction _currentDirection = Direction.Right;

        private int _desiredLength = 1;
        private const int Step = 20;

        public int HeadX { get; private set; }
        public int HeadY { get; private set; }

        public Snake(Canvas canvas)
        {
            _canvas = canvas;
            HeadX = 200;
            HeadY = 200;

            CreateSegment(HeadX, HeadY);
        }

        public void Move()
        {
            switch (_currentDirection)
            {
                case Direction.Up: HeadY -= Step; break;
                case Direction.Down: HeadY += Step; break;
                case Direction.Left: HeadX -= Step; break;
                case Direction.Right: HeadX += Step; break;
            }

            CreateSegment(HeadX, HeadY);

            if (_body.Count > _desiredLength)
            {
                _canvas.Children.Remove(_body[0]);
                _body.RemoveAt(0);
            }
        }

        public void Grow()
        {
            _desiredLength++;
        }

        public void ChangeDirection(Key key)
        {
            switch (key)
            {
                case Key.Up:
                    if (_currentDirection != Direction.Down)
                        _currentDirection = Direction.Up;
                    break;
                case Key.Down:
                    if (_currentDirection != Direction.Up)
                        _currentDirection = Direction.Down;
                    break;
                case Key.Left:
                    if (_currentDirection != Direction.Right)
                        _currentDirection = Direction.Left;
                    break;
                case Key.Right:
                    if (_currentDirection != Direction.Left)
                        _currentDirection = Direction.Right;
                    break;
            }
        }

        public bool CheckCollision()
        {
            // Стены
            if (HeadX < 0 || HeadY < 0 || HeadX > 560 || HeadY > 460)
                return true;

            // Самоубийство
            var head = _body.Last();

            for (int i = 0; i < _body.Count - 1; i++)
            {
                if (Canvas.GetLeft(_body[i]) == Canvas.GetLeft(head) &&
                    Canvas.GetTop(_body[i]) == Canvas.GetTop(head))
                    return true;
            }

            return false;
        }

        private void CreateSegment(int x, int y)
        {
            Ellipse segment = new Ellipse
            {
                Width = Step,
                Height = Step,
                Fill = Brushes.LimeGreen
            };

            Canvas.SetLeft(segment, x);
            Canvas.SetTop(segment, y);

            _body.Add(segment);
            _canvas.Children.Add(segment);
        }
    }
}
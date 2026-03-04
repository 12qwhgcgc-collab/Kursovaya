using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SnakeGame
{
    public class Food
    {
        public int X { get; }
        public int Y { get; }
        public int Points { get; }
        public Ellipse Shape { get; }

        public Food(Canvas canvas, int x, int y)
        {
            X = x;
            Y = y;

            Random rand = new Random();
            int type = rand.Next(1, 4);

            Shape = new Ellipse
            {
                Width = 20,
                Height = 20
            };

            switch (type)
            {
                case 1:
                    Shape.Fill = Brushes.Red;
                    Points = 10;
                    break;

                case 2:
                    Shape.Fill = Brushes.Gold;
                    Points = 20;
                    break;

                case 3:
                    Shape.Fill = Brushes.DeepSkyBlue;
                    Points = 30;
                    break;
            }

            Canvas.SetLeft(Shape, X);
            Canvas.SetTop(Shape, Y);

            canvas.Children.Add(Shape);
        }
    }
}
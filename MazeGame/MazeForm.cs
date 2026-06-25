using System;
using System.Drawing;
using System.Windows.Forms;

namespace MazeGame
{
    public class MazeForm : Form
    {
        private const int CellSize = 35;

        private int playerRow;
        private int playerCol;

        private int exitRow;
        private int exitCol;

        private int score = 0;
        private int timeLeft = 60;

        private Random random = new Random();

        private Timer gameTimer;

        private Label lblScore;
        private Label lblTime;

        private int[,] maze;

        private int[][,] mazes =
        {
            new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,1,0,0,0,0,0,1,0,0,0,1},
                {1,0,1,0,1,0,1,1,1,0,1,0,1,0,1},
                {1,0,1,0,0,0,1,0,0,0,1,0,1,0,1},
                {1,0,1,1,1,0,1,0,1,1,1,0,1,0,1},
                {1,0,0,0,1,0,0,0,1,0,0,0,1,0,1},
                {1,1,1,0,1,1,1,0,1,0,1,1,1,0,1},
                {1,0,0,0,0,0,1,0,0,0,1,0,0,0,1},
                {1,0,1,1,1,0,1,1,1,0,1,1,1,0,1},
                {1,0,0,0,1,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            },

            new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,0,0,1,0,0,0,0,0,0,0,1},
                {1,0,1,1,1,0,1,0,1,1,1,1,1,0,1},
                {1,0,1,0,0,0,1,0,0,0,0,0,1,0,1},
                {1,0,1,0,1,1,1,1,1,1,1,0,1,0,1},
                {1,0,1,0,0,0,0,0,0,0,1,0,1,0,1},
                {1,0,1,1,1,1,1,1,1,0,1,0,1,0,1},
                {1,0,0,0,0,0,0,0,1,0,1,0,0,0,1},
                {1,1,1,1,1,1,1,0,1,0,1,1,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            },

            new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,0,0,0,0,1,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,0,1,0,1,1,1,0,1},
                {1,0,0,0,0,0,1,0,1,0,0,0,1,0,1},
                {1,0,1,1,1,0,1,0,1,1,1,0,1,0,1},
                {1,0,1,0,1,0,0,0,0,0,1,0,1,0,1},
                {1,0,1,0,1,1,1,1,1,0,1,0,1,0,1},
                {1,0,1,0,0,0,0,0,1,0,1,0,0,0,1},
                {1,0,1,1,1,1,1,0,1,0,1,1,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            },

            new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,0,1,0,0,0,1,0,0,0,0,1},
                {1,0,1,1,0,1,0,1,0,1,0,1,1,0,1},
                {1,0,1,0,0,0,0,1,0,0,0,0,1,0,1},
                {1,0,1,0,1,1,1,1,1,1,1,0,1,0,1},
                {1,0,1,0,0,0,0,0,0,0,1,0,1,0,1},
                {1,0,1,1,1,1,1,1,1,0,1,0,1,0,1},
                {1,0,0,0,0,0,0,0,1,0,1,0,0,0,1},
                {1,1,1,1,1,1,1,0,1,0,1,1,1,0,1},
                {1,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            },

            new int[,]
            {
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
                {1,0,0,0,1,0,0,0,0,0,0,0,1,0,1},
                {1,0,1,0,1,0,1,1,1,1,1,0,1,0,1},
                {1,0,1,0,0,0,0,0,0,0,1,0,0,0,1},
                {1,0,1,1,1,1,1,1,1,0,1,1,1,0,1},
                {1,0,0,0,0,0,0,0,1,0,0,0,1,0,1},
                {1,1,1,1,1,1,1,0,1,1,1,0,1,0,1},
                {1,0,0,0,0,0,1,0,0,0,1,0,0,0,1},
                {1,0,1,1,1,0,1,1,1,0,1,1,1,0,1},
                {1,0,0,0,1,0,0,0,0,0,0,0,0,0,1},
                {1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            }
        };

        public MazeForm()
        {
            Text = "Maze Escape";
            Width = 560;
            Height = 500;
            StartPosition = FormStartPosition.CenterScreen;

            DoubleBuffered = true;
            KeyPreview = true;

            lblScore = new Label();
            lblScore.Location = new Point(10, 10);
            lblScore.AutoSize = true;
            Controls.Add(lblScore);

            lblTime = new Label();
            lblTime.Location = new Point(120, 10);
            lblTime.AutoSize = true;
            Controls.Add(lblTime);

            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;

            KeyDown += MazeForm_KeyDown;

            StartNewGame();
        }

        private void StartNewGame()
        {
            maze = mazes[random.Next(mazes.Length)];

            playerRow = 1;
            playerCol = 1;

            exitRow = 9;
            exitCol = 13;

            timeLeft = 30;

            lblScore.Text = "Score: " + score;
            lblTime.Text = "Time: " + timeLeft;

            gameTimer.Start();

            Invalidate();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;

            lblTime.Text = "Time: " + timeLeft;

            if (timeLeft <= 0)
            {
                gameTimer.Stop();

                MessageBox.Show("Game Over!");

                score = 0;

                StartNewGame();
            }
        }

        private void MazeForm_KeyDown(object sender, KeyEventArgs e)
        {
            int newRow = playerRow;
            int newCol = playerCol;

            if (e.KeyCode == Keys.Up) newRow--;
            if (e.KeyCode == Keys.Down) newRow++;
            if (e.KeyCode == Keys.Left) newCol--;
            if (e.KeyCode == Keys.Right) newCol++;

            if (newRow >= 0 &&
                newRow < maze.GetLength(0) &&
                newCol >= 0 &&
                newCol < maze.GetLength(1) &&
                maze[newRow, newCol] == 0)
            {
                playerRow = newRow;
                playerCol = newCol;
            }

            if (playerRow == exitRow && playerCol == exitCol)
            {
                score += 100;

                MessageBox.Show("Maze Completed!");

                StartNewGame();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            int offsetY = 40;

            for (int row = 0; row < maze.GetLength(0); row++)
            {
                for (int col = 0; col < maze.GetLength(1); col++)
                {
                    Rectangle cell =
                        new Rectangle(
                            col * CellSize,
                            row * CellSize + offsetY,
                            CellSize,
                            CellSize);

                    if (maze[row, col] == 1)
                    {
                        g.FillRectangle(Brushes.Black, cell);
                    }
                    else
                    {
                        g.FillRectangle(Brushes.White, cell);
                        g.DrawRectangle(Pens.LightGray, cell);
                    }
                }
            }

            g.FillRectangle(
                Brushes.LimeGreen,
                exitCol * CellSize,
                exitRow * CellSize + offsetY,
                CellSize,
                CellSize);

            g.FillEllipse(
                Brushes.DodgerBlue,
                playerCol * CellSize + 5,
                playerRow * CellSize + offsetY + 5,
                CellSize - 10,
                CellSize - 10);
        }
    }
}
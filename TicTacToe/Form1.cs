namespace TicTacToe;

public partial class Form1 : Form
{
    private readonly FieldType[,] _board = new FieldType[3, 3];
    private readonly Button[,] _buttons = new Button[3, 3];
    private FieldType _currentPlayer = FieldType.Cross;
    private FieldType _robotPlayer = FieldType.Zero;
    private Label _statusLabel = null!;
    private Button _restartButton = null!;
    private bool _gameOver;

    public Form1()
    {
        InitializeComponent();
        InitializeGameField();
    }

    private void InitializeGameField()
    {
        const int cellSize = 90;
        const int margin = 15;
        const int startY = 50;

        _statusLabel = new Label
        {
            Text = "Player X's turn",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(margin, 10),
            Size = new Size(3 * cellSize + 10, 30)
        };
        Controls.Add(_statusLabel);

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                int r = row;
                int c = col;
                Button button = new Button
                {
                    Location = new Point(margin + col * (cellSize + 5), startY + row * (cellSize + 5)),
                    Size = new Size(cellSize, cellSize),
                    Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                    Tag = (r, c),
                    TabStop = false
                };
                button.Click += (s, e) => HandleCellClick(r, c);
                _buttons[row, col] = button;
                Controls.Add(button);
            }
        }

        _restartButton = new Button
        {
            Text = "Restart Game",
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Location = new Point(margin, startY + 3 * (cellSize + 5) + 10),
            Size = new Size(3 * cellSize + 10, 35)
        };
        _restartButton.Click += (s, e) => ResetGame();
        Controls.Add(_restartButton);
    }

    public bool PlaceMark(int row, int col)
    {
        if (_gameOver)
            return false;

        if (row < 0 || row >= 3 || col < 0 || col >= 3)
            return false;

        if (_board[row, col] != FieldType.None)
            return false;

        _board[row, col] = _currentPlayer;
        _buttons[row, col].Text = _currentPlayer == FieldType.Cross ? "X" : "O";

        if (CheckWin(_currentPlayer))
        {
            _gameOver = true;
            string winner = _currentPlayer == FieldType.Cross ? "Player X" : "Player O";
            _statusLabel.Text = $"{winner} wins!";
            return true;
        }

        if (IsBoardFull())
        {
            _gameOver = true;
            _statusLabel.Text = "Game ended in a draw!";
            return true;
        }

        _currentPlayer = _currentPlayer == FieldType.Cross ? FieldType.Zero : FieldType.Cross;
        _statusLabel.Text = $"Player {(_currentPlayer == FieldType.Cross ? "X" : "O")}'s turn";
        return true;
    }

    private void HandleCellClick(int row, int col)
    {
        if (_currentPlayer != _robotPlayer && PlaceMark(row, col))
        {
            if (!_gameOver && _currentPlayer == _robotPlayer)
            {
                MakeRobotMove();
            }
        }
    }

    public bool MakeRobotMove()
    {
        if (_gameOver || _currentPlayer != _robotPlayer)
            return false;

        var (bestRow, bestCol) = GetBestMove();
        if (bestRow == -1 || bestCol == -1)
            return false;

        return PlaceMark(bestRow, bestCol);
    }

    public (int row, int col) GetBestMove()
    {
        FieldType human = _robotPlayer == FieldType.Cross ? FieldType.Zero : FieldType.Cross;
        int bestScore = int.MinValue;
        (int row, int col) bestMove = (-1, -1);

        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (_board[r, c] == FieldType.None)
                {
                    _board[r, c] = _robotPlayer;
                    int score = Minimax(0, false, _robotPlayer, human);
                    _board[r, c] = FieldType.None;

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMove = (r, c);
                    }
                }
            }
        }

        return bestMove;
    }

    private int Minimax(int depth, bool isMaximizing, FieldType robot, FieldType human)
    {
        if (CheckWin(robot))
            return 10 - depth;
        if (CheckWin(human))
            return depth - 10;
        if (IsBoardFull())
            return 0;

        if (isMaximizing)
        {
            int maxEval = int.MinValue;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (_board[r, c] == FieldType.None)
                    {
                        _board[r, c] = robot;
                        int eval = Minimax(depth + 1, false, robot, human);
                        _board[r, c] = FieldType.None;
                        maxEval = Math.Max(maxEval, eval);
                    }
                }
            }
            return maxEval;
        }
        else
        {
            int minEval = int.MaxValue;
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (_board[r, c] == FieldType.None)
                    {
                        _board[r, c] = human;
                        int eval = Minimax(depth + 1, true, robot, human);
                        _board[r, c] = FieldType.None;
                        minEval = Math.Min(minEval, eval);
                    }
                }
            }
            return minEval;
        }
    }

    private bool CheckWin(FieldType player)
    {
        for (int i = 0; i < 3; i++)
        {
            if (_board[i, 0] == player && _board[i, 1] == player && _board[i, 2] == player)
                return true;
            if (_board[0, i] == player && _board[1, i] == player && _board[2, i] == player)
                return true;
        }

        if (_board[0, 0] == player && _board[1, 1] == player && _board[2, 2] == player)
            return true;

        if (_board[0, 2] == player && _board[1, 1] == player && _board[2, 0] == player)
            return true;

        return false;
    }

    private bool IsBoardFull()
    {
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (_board[r, c] == FieldType.None)
                    return false;
            }
        }
        return true;
    }

    public void ResetGame()
    {
        for (int r = 0; r < 3; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                _board[r, c] = FieldType.None;
                _buttons[r, c].Text = string.Empty;
            }
        }

        _currentPlayer = FieldType.Cross;
        _gameOver = false;
        _statusLabel.Text = "Player X's turn";
    }
}

public enum FieldType
{
    None,
    Zero,
    Cross
}
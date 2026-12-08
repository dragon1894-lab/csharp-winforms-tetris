using System;
using System.Drawing;
using System.Windows.Forms;

namespace tetris
{
    public partial class Form2 : Form
    {
        // 게임판은 세로 20칸, 가로 10칸이다.
        // 0은 빈칸이고 1부터 7까지는 고정된 블록의 종류를 뜻한다.
        int[,] game = new int[20, 10];

        // 일곱 가지 블록의 처음 모양이다.
        // 배열에서 1인 위치만 실제 블록 칸으로 사용한다.
        int[,] oBlock =
        {
            { 1, 1 },
            { 1, 1 }
        };

        int[,] iBlock =
        {
            { 1, 1, 1, 1 }
        };

        int[,] tBlock =
        {
            { 0, 1, 0 },
            { 1, 1, 1 }
        };

        int[,] lBlock =
        {
            { 0, 0, 1 },
            { 1, 1, 1 }
        };

        int[,] jBlock =
        {
            { 1, 0, 0 },
            { 1, 1, 1 }
        };

        int[,] sBlock =
        {
            { 0, 1, 1 },
            { 1, 1, 0 }
        };

        int[,] zBlock =
        {
            { 1, 1, 0 },
            { 0, 1, 1 }
        };

        // 현재 움직이는 블록과 다음에 나올 두 블록을 저장한다.
        int[,] block;
        int[,] nextBlock;
        int[,] nextBlock2;

        // HOLD에 저장된 블록이다. 처음에는 비어 있으므로 null을 사용한다.
        int[,]? holdBlock = null;

        // 블록 번호는 게임판에 저장할 값이며 색상을 구분할 때도 사용한다.
        int blockNumber;
        int nextBlockNumber;
        int nextBlockNumber2;
        int holdBlockNumber = 0;

        // 현재 블록의 게임판 위치이다.
        int blockX;
        int blockY;

        // 점수, 레벨, 지금까지 삭제한 줄 수를 저장한다.
        int score = 0;
        int level = 1;
        int totalLines = 0;

        // 이름은 Form1에서 전달받는다.
        string playerName;

        // 게임 종료 후 키 입력과 점수 저장이 반복되지 않게 한다.
        bool blockStop = false;
        bool gameOver = false;
        bool isPaused = false;

        // 블록이 바닥에 닿은 뒤 바로 고정하지 않고 3초 동안 조작할 수 있게 한다.
        bool lockDelayActive = false;
        const int lockDelayMilliseconds = 3000;
        System.Diagnostics.Stopwatch lockDelayWatch =
            new System.Diagnostics.Stopwatch();

        // 현재 블록이 고정되기 전까지 HOLD를 한 번만 사용하게 한다.
        bool canHold = true;

        Random random = new Random();

        public Form2(string player)
        {
            InitializeComponent();

            playerName = player;

            // Panel을 다시 그릴 때 발생하는 깜빡임을 줄인다.
            SetDoubleBuffered(panBoard);
            SetDoubleBuffered(panNext1);
            SetDoubleBuffered(panNext2);
            SetDoubleBuffered(panHold);

            // 현재 블록과 다음 블록 두 개를 미리 준비한다.
            blockNumber = random.Next(1, 8);
            nextBlockNumber = random.Next(1, 8);
            nextBlockNumber2 = random.Next(1, 8);

            block = GetBlock(blockNumber);
            nextBlock = GetBlock(nextBlockNumber);
            nextBlock2 = GetBlock(nextBlockNumber2);

            // 블록을 게임판 위쪽 가운데에 놓는다.
            // 세로 위치를 블록 높이만큼 음수로 두어 화면 위에서 들어오게 한다.
            blockX = (10 - block.GetLength(1)) / 2;
            blockY = -block.GetLength(0);

            UpdateScoreAndLevel();
            timer1.Start();
        }

        // Visual Studio 디자이너가 기본 생성자를 요구할 수 있으므로 남겨 둔다.
        public Form2() : this("PLAYER")
        {
        }

        // Panel의 숨겨진 DoubleBuffered 속성을 true로 바꾼다.
        private void SetDoubleBuffered(Panel panel)
        {
            typeof(Panel).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null,
                panel,
                new object[] { true }
            );
        }

        // 1부터 7까지의 번호에 맞는 블록 배열을 반환한다.
        private int[,] GetBlock(int number)
        {
            if (number == 1)
                return oBlock;
            else if (number == 2)
                return iBlock;
            else if (number == 3)
                return tBlock;
            else if (number == 4)
                return lBlock;
            else if (number == 5)
                return jBlock;
            else if (number == 6)
                return sBlock;
            else
                return zBlock;
        }

        // 블록 번호에 맞는 색상을 반환한다.
        private Brush GetBlockColor(int number)
        {
            if (number == 1)
                return Brushes.Yellow;       // O 블록
            else if (number == 2)
                return Brushes.DarkTurquoise; // I 블록 - 진하고 선명한 청록색
            else if (number == 3)
                return Brushes.Magenta;      // T 블록 - 배경과 잘 구분되는 밝은 자홍색
            else if (number == 4)
                return Brushes.Orange;       // L 블록
            else if (number == 5)
                return Brushes.Blue;         // J 블록
            else if (number == 6)
                return Brushes.LimeGreen;    // S 블록
            else
                return Brushes.Red;          // Z 블록
        }

        // 전달받은 블록을 boardX, boardY 위치에 놓을 수 있는지 검사한다.
        // 이동과 회전이 모두 사용하므로 특정 블록 크기에 묶이지 않는다.
        private bool CanPlace(int[,] checkBlock, int boardX, int boardY)
        {
            for (int i = 0; i < checkBlock.GetLength(0); i++)
            {
                for (int j = 0; j < checkBlock.GetLength(1); j++)
                {
                    if (checkBlock[i, j] == 0)
                        continue;

                    int checkX = boardX + j;
                    int checkY = boardY + i;

                    // 게임판의 왼쪽, 오른쪽, 바닥을 벗어나면 놓을 수 없다.
                    if (checkX < 0 || checkX >= 10 || checkY >= 20)
                        return false;

                    // 값이 0이 아니면 어떤 종류든 이미 고정된 블록이다.
                    if (checkY >= 0 && game[checkY, checkX] != 0)
                        return false;
                }
            }

            return true;
        }

        private bool CanDown()
        {
            return CanPlace(block, blockX, blockY + 1);
        }

        private bool CanLeft()
        {
            return CanPlace(block, blockX - 1, blockY);
        }

        private bool CanRight()
        {
            return CanPlace(block, blockX + 1, blockY);
        }

        private void panBoard_Paint(object sender, PaintEventArgs e)
        {
            int cell = 32;

            // 고정된 게임판과 격자를 그린다.
            for (int i = 0; i < 20; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    int x = cell * j;
                    int y = cell * i;

                    if (game[i, j] != 0)
                    {
                        e.Graphics.FillRectangle(
                            GetBlockColor(game[i, j]), x, y, cell, cell);
                    }

                    e.Graphics.DrawRectangle(Pens.DarkGray, x, y, cell, cell);
                }
            }

            // 게임 오버가 아니면 현재 움직이는 블록을 그린다.
            if (!gameOver)
            {
                // 현재 블록보다 먼저 착지 예상 위치를 테두리로 그린다.
                DrawGhostBlock(e.Graphics, cell);

                DrawBlock(e.Graphics, block, blockNumber,
                    blockX * cell, blockY * cell, cell);
            }

            // 일시정지 중임을 사용자가 바로 알 수 있도록 게임판 가운데에 표시한다.
            if (isPaused)
            {
                using (SolidBrush pauseBackground =
                    new SolidBrush(Color.FromArgb(170, Color.Black)))
                {
                    e.Graphics.FillRectangle(
                        pauseBackground, 0, 270, panBoard.Width, 100);
                }

                using (Font pauseFont = new Font("굴림", 24F, FontStyle.Bold))
                {
                    string pauseText = "PAUSED";
                    SizeF textSize = e.Graphics.MeasureString(pauseText, pauseFont);
                    float textX = (panBoard.Width - textSize.Width) / 2;
                    float textY = 295;

                    e.Graphics.DrawString(
                        pauseText, pauseFont, Brushes.White, textX, textY);
                }
            }
        }

        // 현재 블록이 그대로 내려갔을 때 멈추게 될 Y 위치를 계산한다.
        private int GetGhostY()
        {
            int ghostY = blockY;

            // 한 칸 아래에 놓을 수 있는 동안 예상 Y 위치만 증가시킨다.
            // 실제 blockY는 바꾸지 않으므로 현재 블록은 이동하지 않는다.
            while (CanPlace(block, blockX, ghostY + 1))
            {
                ghostY++;
            }

            return ghostY;
        }

        // 착지할 각 칸의 안쪽에 흰색 테두리를 그린다.
        private void DrawGhostBlock(Graphics graphics, int cell)
        {
            int ghostY = GetGhostY();

            using (Pen ghostPen = new Pen(Color.White, 2))
            {
                for (int i = 0; i < block.GetLength(0); i++)
                {
                    for (int j = 0; j < block.GetLength(1); j++)
                    {
                        if (block[i, j] == 0)
                            continue;

                        int x = (blockX + j) * cell;
                        int y = (ghostY + i) * cell;

                        // 현재 블록과 구분되도록 내부를 채우지 않고 테두리만 그린다.
                        graphics.DrawRectangle(
                            ghostPen, x + 3, y + 3, cell - 6, cell - 6);
                    }
                }
            }
        }

        // 현재 블록과 NEXT 블록을 같은 방식으로 그리는 공통 메서드이다.
        private void DrawBlock(Graphics graphics, int[,] drawBlock,
            int drawBlockNumber, int startX, int startY, int cell)
        {
            for (int i = 0; i < drawBlock.GetLength(0); i++)
            {
                for (int j = 0; j < drawBlock.GetLength(1); j++)
                {
                    if (drawBlock[i, j] == 0)
                        continue;

                    int x = startX + j * cell;
                    int y = startY + i * cell;

                    graphics.FillRectangle(
                        GetBlockColor(drawBlockNumber), x, y, cell, cell);
                    graphics.DrawRectangle(Pens.Black, x, y, cell, cell);
                }
            }
        }

        private void panNext1_Paint(object sender, PaintEventArgs e)
        {
            DrawNextBlock(e.Graphics, nextBlock, nextBlockNumber, panNext1);
        }

        private void panNext2_Paint(object sender, PaintEventArgs e)
        {
            DrawNextBlock(e.Graphics, nextBlock2, nextBlockNumber2, panNext2);
        }

        // HOLD가 비어 있으면 아무것도 그리지 않고,
        // 저장된 블록이 있으면 HOLD Panel의 가운데에 그린다.
        private void panHold_Paint(object sender, PaintEventArgs e)
        {
            if (holdBlock != null)
            {
                DrawNextBlock(e.Graphics, holdBlock, holdBlockNumber, panHold);
            }
        }

        private void DrawNextBlock(Graphics graphics, int[,] drawBlock,
            int drawBlockNumber, Panel panel)
        {
            int cell = 20;
            int blockWidth = drawBlock.GetLength(1) * cell;
            int blockHeight = drawBlock.GetLength(0) * cell;

            // NEXT Panel의 가운데에 그리기 위한 시작 위치이다.
            int startX = (panel.ClientSize.Width - blockWidth) / 2;
            int startY = (panel.ClientSize.Height - blockHeight) / 2;

            DrawBlock(graphics, drawBlock, drawBlockNumber, startX, startY, cell);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (gameOver || isPaused)
                return;

            if (CanDown())
            {
                // 옆으로 이동하여 다시 내려갈 수 있게 됐다면 기존 고정 대기를 취소한다.
                if (lockDelayActive)
                    CancelLockDelay();

                blockY++;

                // 이번 이동으로 바닥에 처음 닿았다면 그 순간부터 3초를 계산한다.
                if (!CanDown())
                    StartLockDelay();

                panBoard.Invalidate();
            }
            else
            {
                // 더 내려갈 수 없어도 바로 고정하지 않고 3초의 조작 시간을 준다.
                StartLockDelay();
            }
        }

        // 블록이 바닥이나 고정 블록에 처음 닿았을 때 3초 타이머를 시작한다.
        private void StartLockDelay()
        {
            // 이미 시간을 재고 있다면 좌우 키를 반복해도 3초를 다시 시작하지 않는다.
            if (lockDelayActive)
                return;

            lockDelayActive = true;
            lockDelayWatch.Restart();
            timerLock.Start();
        }

        // 블록이 다시 떨어질 수 있게 됐거나 새 블록이 나오면 고정 대기를 취소한다.
        private void CancelLockDelay()
        {
            lockDelayActive = false;
            timerLock.Stop();
            lockDelayWatch.Reset();
        }

        // 50ms마다 경과 시간을 확인하고 실제 플레이 시간이 3초가 되면 고정한다.
        private void timerLock_Tick(object sender, EventArgs e)
        {
            if (!lockDelayActive || gameOver || isPaused)
                return;

            if (lockDelayWatch.ElapsedMilliseconds < lockDelayMilliseconds)
                return;

            CancelLockDelay();

            // 3초가 끝났을 때 아래로 이동할 수 있으면 고정하지 않고 낙하를 계속한다.
            if (CanDown())
                return;

            PlaceCurrentBlock();
            panBoard.Invalidate();
        }

        // 좌우 이동이나 회전 후 바닥과의 접촉 상태를 다시 확인한다.
        private void UpdateLockDelayAfterMove()
        {
            if (CanDown())
            {
                if (lockDelayActive)
                    CancelLockDelay();
            }
            else
            {
                StartLockDelay();
            }
        }

        // Timer로 바닥에 도착한 경우와 스페이스바로 즉시 내린 경우가
        // 똑같은 고정, 줄 삭제, 점수 처리를 사용하도록 만든 공통 메서드이다.
        private void PlaceCurrentBlock()
        {
            // 스페이스바 고정 또는 3초 종료 후 남아 있는 대기 타이머를 정리한다.
            CancelLockDelay();

            // 더 내려갈 수 없는데 블록의 일부가 아직 0번째 줄 위에 있다면
            // 게임판의 위쪽을 넘어 쌓인 것이므로 이때 게임 오버로 처리한다.
            if (IsBlockAboveBoard())
            {
                EndGame();
                return;
            }

            FixBlock();

            // 블록 고정 점수와 줄 삭제 점수는 각각 더한다.
            score += 38;
            int deletedLines = DeleteCompleteLines();
            AddLineScore(deletedLines);

            // 10줄을 삭제할 때마다 레벨이 하나 올라간다.
            totalLines += deletedLines;
            level = totalLines / 10 + 1;
            UpdateScoreAndLevel();

            MakeNextBlock();
        }

        // 현재 블록의 실제 칸 중 게임판 0번째 줄 위에 남은 칸이 있는지 검사한다.
        private bool IsBlockAboveBoard()
        {
            for (int i = 0; i < block.GetLength(0); i++)
            {
                for (int j = 0; j < block.GetLength(1); j++)
                {
                    if (block[i, j] != 0 && blockY + i < 0)
                        return true;
                }
            }

            return false;
        }

        // 움직이던 블록을 game 배열에 블록 번호로 저장한다.
        private void FixBlock()
        {
            for (int i = 0; i < block.GetLength(0); i++)
            {
                for (int j = 0; j < block.GetLength(1); j++)
                {
                    if (block[i, j] != 0)
                    {
                        game[blockY + i, blockX + j] = blockNumber;
                    }
                }
            }
        }

        // 완성된 줄을 아래에서 위로 검사하고 삭제한 줄 수를 반환한다.
        private int DeleteCompleteLines()
        {
            int deletedLines = 0;

            for (int row = 19; row >= 0; row--)
            {
                bool fullLine = true;

                for (int column = 0; column < 10; column++)
                {
                    if (game[row, column] == 0)
                    {
                        fullLine = false;
                        break;
                    }
                }

                if (fullLine)
                {
                    deletedLines++;

                    // 삭제한 줄보다 위의 모든 줄을 한 칸씩 아래로 내린다.
                    for (int moveRow = row; moveRow > 0; moveRow--)
                    {
                        for (int column = 0; column < 10; column++)
                        {
                            game[moveRow, column] = game[moveRow - 1, column];
                        }
                    }

                    // 가장 위의 줄은 빈칸으로 만든다.
                    for (int column = 0; column < 10; column++)
                    {
                        game[0, column] = 0;
                    }

                    // 위에서 내려온 같은 줄을 다시 검사한다.
                    row++;
                }
            }

            return deletedLines;
        }

        // 한 번에 삭제한 줄 수에 따라 지정된 점수를 더한다.
        private void AddLineScore(int deletedLines)
        {
            if (deletedLines == 1)
                score += 130;
            else if (deletedLines == 2)
                score += 265;
            else if (deletedLines == 3)
                score += 450;
            else if (deletedLines >= 4)
                score += 700;
        }

        // NEXT 블록을 한 칸씩 앞으로 옮기고 새 블록 하나를 준비한다.
        private void MakeNextBlock()
        {
            blockNumber = nextBlockNumber;
            block = nextBlock;

            nextBlockNumber = nextBlockNumber2;
            nextBlock = nextBlock2;

            nextBlockNumber2 = random.Next(1, 8);
            nextBlock2 = GetBlock(nextBlockNumber2);

            blockX = (10 - block.GetLength(1)) / 2;
            blockY = -block.GetLength(0);

            // 이전 블록이 고정되었으므로 새 블록부터 HOLD를 다시 사용할 수 있다.
            canHold = true;

            panNext1.Invalidate();
            panNext2.Invalidate();
            panBoard.Invalidate();

            timer1.Interval = GetNormalInterval();
        }

        // C 키를 눌렀을 때 현재 블록을 HOLD에 저장하거나 서로 교환한다.
        private void HoldCurrentBlock()
        {
            // 이미 이번 블록에서 HOLD를 사용했다면 아무 작업도 하지 않는다.
            if (!canHold)
                return;

            // HOLD로 새 블록이 위에서 시작하므로 이전 블록의 고정 대기를 취소한다.
            CancelLockDelay();

            if (holdBlock == null)
            {
                // HOLD가 비어 있으면 현재 블록을 처음으로 저장한다.
                holdBlockNumber = blockNumber;
                holdBlock = GetBlock(holdBlockNumber);

                // 첫 번째 NEXT 블록을 현재 블록으로 가져온다.
                blockNumber = nextBlockNumber;
                block = nextBlock;

                // 두 번째 NEXT 블록을 앞으로 옮기고 새 NEXT 블록을 만든다.
                nextBlockNumber = nextBlockNumber2;
                nextBlock = nextBlock2;

                nextBlockNumber2 = random.Next(1, 8);
                nextBlock2 = GetBlock(nextBlockNumber2);
            }
            else
            {
                // HOLD에 블록이 있으면 현재 블록 번호와 HOLD 번호를 교환한다.
                int oldBlockNumber = blockNumber;
                blockNumber = holdBlockNumber;
                holdBlockNumber = oldBlockNumber;

                // 교환된 번호에 맞는 처음 모양의 블록을 가져온다.
                block = GetBlock(blockNumber);
                holdBlock = GetBlock(holdBlockNumber);
            }

            // 교환되어 나온 블록을 게임판 위쪽 가운데에서 시작하게 한다.
            blockX = (10 - block.GetLength(1)) / 2;
            blockY = -block.GetLength(0);

            // 이 블록이 바닥에 고정될 때까지 C 키를 다시 사용할 수 없다.
            canHold = false;

            panHold.Invalidate();
            panNext1.Invalidate();
            panNext2.Invalidate();
            panBoard.Invalidate();

            // HOLD로 교환한 블록도 화면 위에서부터 내려오며,
            // 더 내려오지 못한 채 위에 남을 때 PlaceCurrentBlock에서 게임 오버가 된다.
        }

        // 현재 블록을 시계 방향으로 90도 회전한다.
        private void RotateBlock()
        {
            int oldRows = block.GetLength(0);
            int oldColumns = block.GetLength(1);

            // 회전하면 행과 열의 크기가 서로 바뀐다.
            int[,] rotatedBlock = new int[oldColumns, oldRows];

            for (int i = 0; i < oldRows; i++)
            {
                for (int j = 0; j < oldColumns; j++)
                {
                    rotatedBlock[j, oldRows - 1 - i] = block[i, j];
                }
            }

            // 긴 I 블록이 벽 끝에 있을 때도 회전할 수 있도록
            // 현재 위치와 좌우 세 칸까지 차례로 검사한다.
            int[] moveX = { 0, -1, 1, -2, 2, -3, 3 };

            for (int i = 0; i < moveX.Length; i++)
            {
                if (CanPlace(rotatedBlock, blockX + moveX[i], blockY))
                {
                    blockX += moveX[i];
                    block = rotatedBlock;
                    break;
                }
            }
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            // Esc 키는 일시정지 중에도 다시 입력할 수 있어야 하므로 먼저 검사한다.
            if (e.KeyCode == Keys.Escape && !gameOver)
            {
                TogglePause();
                return;
            }

            // 일시정지 중에는 Esc 이외의 게임 조작을 모두 막는다.
            if (blockStop || gameOver || isPaused)
                return;

            if (e.KeyCode == Keys.Left && CanLeft())
            {
                blockX--;
                UpdateLockDelayAfterMove();
            }
            else if (e.KeyCode == Keys.Right && CanRight())
            {
                blockX++;
                UpdateLockDelayAfterMove();
            }
            else if (e.KeyCode == Keys.Down)
            {
                // 아래로 이동할 수 있으면 키를 누르는 순간 한 칸 내려간다.
                if (CanDown())
                {
                    blockY++;
                    UpdateLockDelayAfterMove();
                }

                // 키를 누르고 있는 동안에는 이후 자동 낙하도 빠르게 실행한다.
                timer1.Interval = Math.Min(100, GetNormalInterval());
            }
            else if (e.KeyCode == Keys.Up)
            {
                // 위 방향키로 블록을 시계 방향으로 회전한다.
                RotateBlock();
                UpdateLockDelayAfterMove();
            }
            else if (e.KeyCode == Keys.C)
            {
                // C 키로 현재 블록을 HOLD에 저장하거나 저장된 블록과 교환한다.
                HoldCurrentBlock();

                if (gameOver)
                    return;
            }
            else if (e.KeyCode == Keys.Space)
            {
                // 더 내려갈 수 있는 동안 Y 위치를 계속 증가시킨다.
                // 화면 애니메이션 없이 최종 위치까지 계산하므로 순간이동처럼 보인다.
                while (CanDown())
                {
                    blockY++;
                }

                // 바닥에 도착한 블록을 즉시 고정하고 다음 블록을 만든다.
                PlaceCurrentBlock();

                // 새 블록을 만들면서 게임 오버가 됐다면 아래 다시 그리기를 실행하지 않는다.
                if (gameOver)
                    return;
            }

            panBoard.Invalidate();
        }

        private void Form2_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && !gameOver && !isPaused)
            {
                timer1.Interval = GetNormalInterval();
            }
        }

        // Esc 키를 누를 때마다 일시정지 상태를 반대로 바꾼다.
        private void TogglePause()
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                timer1.Stop();

                // 일시정지 시간은 3초 고정 대기 시간에 포함하지 않는다.
                if (lockDelayActive)
                {
                    timerLock.Stop();
                    lockDelayWatch.Stop();
                }

                this.Text = "TETRIS - PAUSED";
            }
            else
            {
                // 재개할 때 현재 레벨에 맞는 정상 속도로 다시 시작한다.
                timer1.Interval = GetNormalInterval();
                timer1.Start();

                // 일시정지 전에 바닥에 닿아 있었다면 남은 시간부터 다시 센다.
                if (lockDelayActive)
                {
                    lockDelayWatch.Start();
                    timerLock.Start();
                }

                this.Text = "TETRIS";
            }

            panBoard.Invalidate();
        }

        // 레벨마다 자동 하강 간격을 130ms씩 줄인다.
        // 가장 빠른 간격은 100ms로 제한한다.
        private int GetNormalInterval()
        {
            return Math.Max(100, 1000 - (level - 1) * 130);
        }

        private void UpdateScoreAndLevel()
        {
            lbScore.Text = score.ToString();
            lbLevel.Text = level.ToString();
            timer1.Interval = GetNormalInterval();
        }

        private void EndGame()
        {
            gameOver = true;
            blockStop = true;
            timer1.Stop();
            CancelLockDelay();

            // 이름과 최종 점수를 rank.txt 파일에 저장한다.
            RankManager.AddRank(playerName, score);

            MessageBox.Show(
                playerName + "님의 점수는 " + score + "점입니다.",
                "게임 오버");

            // 게임 종료 후 순위 화면을 보여준다.
            Form3 form3 = new Form3();
            form3.ShowDialog();
            this.Close();
        }
    }
}

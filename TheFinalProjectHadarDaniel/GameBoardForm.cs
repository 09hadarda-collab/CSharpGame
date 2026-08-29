using System;
using System.Drawing;
using System.Windows.Forms;

namespace TheFinalProjectHadarDaniel
{
    public partial class GameBoardForm : Form
    {
        private Game game;                   // אחראי לניהול מצב המשחק
        private Setting setting;             
        private PictureBox lifeBrick = null; // לבנת חיים ייחודית
        private int spacing;                 // ריווח בין לבנים
        private int topOffset = 30;          // מרחק מהחלק העליון של המסך לשורת הלבנים הראשונה
        private int brickSize = 0;           // גודל לבנה בודדת
        private PictureBox ball;             
        private PictureBox paddle;           
        private bool paddleRight = false;    // האם מקש ימני נלחץ
        private bool paddleLeft = false;     // האם מקש שמאלי נלחץ
        private int ballVx = 2;              // מהירות אופקית של הכדור
        private int ballVy = -2;             // מהירות אנכית של הכדור
        private Label lblScore;              // הצגת ניקוד
        private Label lblBrickCount;         //  להצגת מספר לבנים שנותרו
        private Random rnd = new Random();   
        private string selectedLevel;        // סוג הלוח של הלבנים רגיל או פירמידה מתקדמת
        private Label lblLives;              // תווית להצגת מספר החיים
        private string shapeTypeColor;       // הצבע שנבחר לרקע
        public GameBoardForm(string level, string color)
        {
            InitializeComponent();
            selectedLevel = level;
            shapeTypeColor = color;
            InitializeLabels();
        }
        private void InitializeLabels() // אתחול התוויות (Labels)
        {
            lblScore = new Label();          // לניקוד
            lblScore.Width = 200;
            lblScore.Height = 30;
            lblScore.Font = new Font("Segoe UI", 15);
            lblScore.Top = 1;
            lblScore.Left = 250;

            lblBrickCount = new Label();     // למספר הלבנים
            lblBrickCount.Width = 200;
            lblBrickCount.Height = 30;
            lblBrickCount.Font = new Font("Segoe UI", 15);
            lblBrickCount.Top = 1;
            lblBrickCount.Left = 450;

            lblLives = new Label();          // למספר החיים
            lblLives.Width = 200;
            lblLives.Height = 30;
            lblLives.Font = new Font("Segoe UI", 15);
            lblLives.Top = 1;
            lblLives.Left = 0;

            this.Controls.Add(lblScore);
            this.Controls.Add(lblBrickCount);
            this.Controls.Add(lblLives);
        }
        public void SetLevel(string level)
        {
            this.selectedLevel = level;
        }
        public void SetBackgroundColor(string colorName)
        {
            if (colorName == "White")
                this.BackColor = Color.White;
            else if (colorName == "Blue")
                this.BackColor = Color.LightBlue;
            else if (colorName == "Pink")
                this.BackColor = Color.LightPink;
            else if (colorName == "Green")
                this.BackColor = Color.LightGreen;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            SetBackgroundColor(shapeTypeColor);
            setting = new Setting(5, 50, 5); // numRows=5, buttonSize=50, spacing=5

            brickSize = setting.GetButtonSize();
            spacing = setting.GetSpacing();
            int numRows = setting.GetNumRows();
            int numCols = (this.Width + spacing) / (brickSize + spacing);//לא חלק ממחלקת ההגדרות כי הוא משתמש במסך הפורם 

            int startingLives = 3; 
            game = new Game(numCols, startingLives);
            if (selectedLevel == "Advance")
            {
                game.RandomPyramid();
            }
            else
            {
                game.BuildBoardRectangle();
            }
            CreatePaddle();
            CreateBall();
            // עכשיו שהכול נבנה - מעדכנים את הלייבלים
            this.UpdateScore();
            AddBrickControls();
            // התחלת טיימרים
            tmrBall.Interval = 10;//1000 שווה שניה אחת
            tmrPaddle.Interval = 15;
            tmrBall.Start();
            tmrPaddle.Start();
        }
        private void AddBrickControls()
        {
            for (int y = 0; y < game.GetNumRows(); y++)
            {
                for (int x = 0; x < game.GetNumCols(); x++)
                {
                    PictureBox b = GetBrick(x, y);
                    if (b != null)
                    {
                        this.Controls.Add(b);
                    }
                }
            }
        }
        private int GetLevelFromColor(Color color)
        {
            int brightness = color.R + color.G + color.B;
            if (brightness < 200)
                return 3;    // צבע כהה מאוד → רמה 3
            if (brightness < 400)
                return 2;    // בינוני → רמה 2
            return 1;                          // בהיר → רמה 1
        }
        private void ResetBallAndPaddle()
        {
            // קודם הפאדל
            paddle.Top = this.Height - 60;
            paddle.Left = (this.Width - paddle.Width) / 2;
            // אחר כך הכדור
            ball.Top = paddle.Top - ball.Height;
            ball.Left = (this.Width - ball.Width) / 2;
        }
        private void CreatePaddle()
        {
            paddle = new PictureBox();
            paddle.Size = new Size(100, 20);
            paddle.BackColor = Color.Black;
            paddle.Top = this.Height - 60;
            paddle.Left = (this.Width - paddle.Width) / 2;
            this.Controls.Add(paddle);
        }
        private void CreateBall()
        {
            ball = new PictureBox();
            ball.Size = new Size(30, 30);
            ball.Top = paddle.Top - ball.Height;
            ball.Left = (this.Width - ball.Width) / 2;
            ball.Image = Properties.Resources.ballPng;
            ball.SizeMode = PictureBoxSizeMode.Zoom;
            ball.BackColor = Color.Transparent;
            this.Controls.Add(ball);
        }
        private void tmrBall_Tick(object sender, EventArgs e)
        {
            int origBallLeft = ball.Left;//שמירת המיקום המקורי של הכדור
            int origBallTop = ball.Top;
            ball.Left += ballVx;
            ball.Top += ballVy;
            if (ball.Left <= 0 || ball.Right >= this.Width - 10)//פגיעה בקיר ימין או שמאל
            {
                ball.Left = origBallLeft;//מחזיר את הכדור למיקום המקורי בכדי לא ליצור מצב של מראה שהוא נכנס קצת אל תוך הקיר
                ballVx = -ballVx;
            }
            if (ball.Top <= 10)//קיר עליון
            {
                ball.Top = origBallTop;
                ballVy = -ballVy;
                ball.Top = 10;
            }
            Remove(origBallLeft, origBallTop);
            if (Clash(ball, paddle))
            {
                if (XEdgeClash(ball, paddle))//פגיעה בצדדים של הפאדל
                {
                    ballVx = -ballVx;
                    ball.Left = origBallLeft;
                }
                if (YEdgeClash(ball, paddle))
                {
                    if (ballVy > 0)
                    {
                        ballVy = -Math.Abs(ballVy);//מוודאת שהתנועה תמיד כלפי מעלה כאשר יש מצב התנגשות בכדי למנוע מצבים שהכדור לא עולה מן הפאדל                   
                        ball.Top = paddle.Top - ball.Height - 10;//ממקם את הכדור מעל הפאדל
                    }
                    game.HitPaddle();
                }
            }
            if (ball.Bottom >= this.Height)
            {
                game.ReduceLife();
                if (!game.isLivesOver())
                {
                    tmrBall.Stop();
                    tmrPaddle.Stop();
                    MessageBox.Show("you lost a life! Keep play, you still have a life");
                    ResetBallAndPaddle();
                    tmrBall.Start();
                    tmrPaddle.Start();
                    this.UpdateScore();
                }
                else
                {
                    this.UpdateScore();
                    game.IsGameOver();
                    tmrBall.Stop();
                    tmrPaddle.Stop();
                    this.Hide();
                    GameOverForm gameOverForm = new GameOverForm(game);
                    gameOverForm.ShowDialog();
                    gameOverForm.Close();
                    Close();
                }
            }
        }
        private void tmrPaddle_Tick(object sender, EventArgs e)
        {
            if (paddleLeft && paddle.Left >= 0)
                paddle.Left -= 10; // מזיז את הפאדל שמאלה/ימינה אם נלחץ מקש
            if (paddleRight && paddle.Right < this.Width - 20)
                paddle.Left += 10; 
        }
        private void GameBoardForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                paddleLeft = false;
            }
            else if (e.KeyCode == Keys.Right)
            {
                paddleRight = false;
            }
        }
        private void GameBoardForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                paddleLeft = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                paddleRight = true;
            }
        }
        static bool XEdgeClash(PictureBox ball, PictureBox rect)
        {
            return (ball.Left <= rect.Left && rect.Left <= ball.Right) || (ball.Left <= rect.Right && rect.Right <= ball.Right);
        }
        static bool YEdgeClash(PictureBox ball, PictureBox rect)
        {
            return (ball.Top <= rect.Bottom && rect.Bottom <= ball.Bottom) || (ball.Top <= rect.Top && rect.Top <= ball.Bottom);
        }
        static bool Clash(PictureBox ball, PictureBox rect)
        {
            int commonLeft = Math.Max(ball.Left, rect.Left);
            int commonRight = Math.Min(ball.Right, rect.Right);
            int commonTop = Math.Max(ball.Top, rect.Top);
            int commonBottom = Math.Min(ball.Bottom, rect.Bottom);
            return (commonLeft < commonRight && commonTop < commonBottom);
        }
        private Color GetRandomColor()
        {
            Color color = Color.Black;
            while (color == Color.Black || color == Color.LightBlue || color == Color.LightCyan || color == Color.LightGreen || color == Color.LightPink)
            {
                int r = rnd.Next(256);
                int g = rnd.Next(256);
                int b = rnd.Next(256);
                color = Color.FromArgb(r, g, b);
            }
            return color;
        }
        public void UpdateScore()
        {
            lblScore.Text = "Score: " + game.GetScore();
            lblBrickCount.Text = "#Bricks: " + game.GetRemainingBrickCount();
            lblLives.Text = "Lives: " + game.GetRemainingLivesCount();
        }
        private PictureBox GetBrick(int x, int y)
        {
            if (!game.HasBrick(x, y))
            {
                return null; 
            }
            bool isLifeBrick = game.IsLifeBrick(x, y); // בדיקה אם מדובר בלבנת חיים
            if (isLifeBrick && lifeBrick != null)
            {
                return lifeBrick; 
            }
            PictureBox pictureBox = new PictureBox(); 
            pictureBox.Size = new Size(brickSize, brickSize / 2);
            pictureBox.Name = "brick";
            int px = x * (brickSize + spacing);
            int py = topOffset + y * (brickSize / 2 + spacing);
            pictureBox.Location = new Point(px, py);
            pictureBox.Tag = new[] { x, y }; // שמירת המיקום כתג
            if (isLifeBrick)
            {
                pictureBox.Image = Properties.Resources.heart2; // הגדרת תמונת לב ללבנת חיים
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else if (game.IsBrickAlive(x, y))
            {
                pictureBox.BackColor = GetRandomColor(); // צבע אקראי ללבנה רגילה
            }
            else if (game.IsBrickUnbreakable(x, y))
            {
                pictureBox.BackColor = Color.Black; // צבע שחור ללבנה בלתי ניתנת לשבירה
            }
            if (isLifeBrick)
            {
                lifeBrick = pictureBox; 
            }
            return pictureBox;
        }
        private void RemoveBrickControl(int x, int y)
        {
            foreach (Control c in Controls)
            {
                if (c is PictureBox)
                {
                    PictureBox pc = (PictureBox)c; // ממיר את הרכיב ל־PictureBox כדי שיהיה אפשר לגשת לתכונות שלו
                    if (pc.Name == "brick")
                    {
                        int[] pcTag = (int[])pc.Tag;

                        if (pcTag[0] ==x && pcTag[1] == y)
                        {
                            Controls.Remove(pc);
                        }
                    }
                }
            }
        }
        public void Remove(int origBallLeft, int origBallTop)
        {
            bool flipVx = false;
            bool flipVy = false;

            for (int y = 0; y < game.GetNumRows(); y++) // שורות
            {
                for (int x = 0; x < game.GetNumCols(); x++) // עמודות
                {
                    PictureBox brick = GetBrick(x, y);

                    if (brick != null && Clash(brick, ball))
                    {
                        if (XEdgeClash(brick, ball))
                            flipVx = true;
                        if (YEdgeClash(ball, brick))
                            flipVy = true;
                        // אם זו לבנת חיים – נטפל בזה לפני הכל
                        if (game.IsLifeBrick(x, y))
                        {
                            game.AddLife();              // מוסיף חיים
                            game.RemoveBrick(x, y);      // מסיר מהמערך
                            RemoveBrickControl(x, y);    // מסיר מהמסך
                        }
                        else
                        {
                            Color brickColor = brick.BackColor;
                            int level = GetLevelFromColor(brickColor);
                            game.HitBrick(x, y, level);
                            if (game.IsBrickAlive(x, y) && !game.IsBrickUnbreakable(x, y))
                            {
                                foreach (Control c in Controls)
                                {
                                    if (c is PictureBox brickPic && brickPic.Name == "brick")
                                    {
                                        int[] tag = (int[])brickPic.Tag;
                                        if (tag[0] == x && tag[1] == y)
                                        {
                                            brickPic.BackColor = GetRandomColor();
                                        }
                                    }
                                }
                            }
                            if (!game.HasBrick(x, y))
                            {
                                RemoveBrickControl(x, y);
                            }
                        }
                        this.UpdateScore();
                        if (game.IsGameOver())
                        {
                            tmrBall.Stop();
                            tmrPaddle.Stop();
                            GameOverForm gameOverForm = new GameOverForm(game);
                            this.Hide();
                            gameOverForm.ShowDialog();
                            this.Close();
                        }
                    }
                }
            }
            if (flipVy)//כדי להבטיח שהכדור לא יתקע בתוך הלבנה
            {
                ballVy = -ballVy;
                ball.Top = origBallTop;
            }
            if (flipVx)
            {
                ballVx = -ballVx;
                ball.Left = origBallLeft;
            }
        }
    }
}

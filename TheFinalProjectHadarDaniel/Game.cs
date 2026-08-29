using System;

namespace TheFinalProjectHadarDaniel
{
    public class Game
    {
        private int[,] bricks;
        private int[,] unbreakableHits; // מערך מונים - בכל תא נשמר מספר הפעמים שלבנה שחורה (בלתי שבירה) נפגעה
        private int score;
        private int remainingBrickCount;
        private bool isMoreThanOneInaRow;
        private int remainingLivesCount;
        private Random rnd = new Random();
        public Game(int numCols, int remainingLivesCount)
        {
            bricks = new int[5, numCols];
            unbreakableHits = new int[5, numCols];
            this.remainingLivesCount = remainingLivesCount;
            this.score = 0;
            this.remainingBrickCount = 0;
            this.isMoreThanOneInaRow=false;
        }
        public int GetNumRows()
        {
            return bricks.GetLength(0);
        }
        public int GetNumCols()
        {
            return bricks.GetLength(1);
        }
        public void BuildBoardRectangle()
        {
            int numRows = GetNumRows();
            int numCols = GetNumCols();

            for (int y = 0; y < numRows; y++)
            {
                for (int x = 0; x < numCols; x++)
                {
                    SetBrick(x, y, false, false);
                }
            }
            int randY = rnd.Next(numRows);
            int randX = rnd.Next(numCols);

            //בריק שמוסיף חיים
            SetBrick(randX, randY, true, false);
        }

        public void RandomPyramid()
        {
            int randomIndex = rnd.Next(0, 2); // מחולל מספר אקראי מ-0 עד 1

            if (randomIndex == 0)
            {
                PiramidV1();
            }
            else if (randomIndex == 1)
            {
                PiramidV2();
            }
            SetUnbreakableBricks();
            AddRandomLifeBrick();
        }
        private void PiramidV1()
        {
            for (int y = 0; y < GetNumRows(); y++)
            {
                for (int x = 0; x <= y; x++)
                {
                    SetBrick(x, y, false, false);
                }
            }
            for (int y = 0; y < GetNumRows(); y++)
            {
                for (int x = 0; x <= y; x++)
                {
                    int col = GetNumCols() - 1 - x;
                    SetBrick(col, y, false, false);
                }
            }
        }
        private void PiramidV2()
        {
            int numRows = GetNumRows();
            int numCols = GetNumCols();
            for (int y = numRows - 1; y >= 0; y--) 
            {
                for (int x = 0; x <= y; x++)
                {
                    SetBrick(x, numRows - 1 - y, false, false);
                }
            }
            for (int y = 0; y < numRows; y++)
            {
                for (int x = 0; x <= y; x++)
                {
                    int col = numCols - 1 - x;
                    SetBrick(col, y, false, false);
                }
            }
        }
        public void SetBrickUnbreakable(int x, int y)
        {
            bricks[y, x] = 2; // לבנה בלתי שבירה
            unbreakableHits[y, x] = 0;//איפוס מערך מונים
        }
        public void SetUnbreakableBricks() // קביעת הלבנים השחורות-בלתי שבירות
        {
            int numRows = GetNumRows();                         // מקבל את מספר השורות
            int numCols = GetNumCols();                         // מקבל את מספר העמודות
            int totalBricks = numRows * numCols;                // מחשב את מספר הלבנים הכולל
            int unbreakableCount = totalBricks / 10;            // מגדיר ש-10% מהלבנים יהיו בלתי שבירות
            int added = 0, y, x;                                // מונה לבנים שנוספו, ומיקומים אקראיים
            while (added < unbreakableCount)                    // כל עוד לא הוסיף את כל הלבנים הבלתי שבירות
            {
                y = rnd.Next(numRows);                          // בוחר שורה אקראית
                x = rnd.Next(numCols);                          // בוחר עמודה אקראית
                if (HasBrick(x, y) && !IsBrickUnbreakable(x, y)) // אם יש לבנה רגילה ולא לבנה שכבר בלתי שבירה
                {
                    SetBrickUnbreakable(x, y);                  // הופך את הלבנה לבלתי שבירה
                    added++;                                    // מעלה את מונה הלבנים הבלתי שבירות שהוספו
                }
            }
        }
        public int GetScore()
        {
            return this.score;
        }
        public int GetRemainingBrickCount()
        {
            return this.remainingBrickCount;
        }

        public int GetRemainingLivesCount()
        {
            return this.remainingLivesCount;
        }
        public bool IsBrickAlive(int x, int y)//בריק רגיל=1 , בריק לב=3
        {
            return this.bricks[y, x] == 1 || this.bricks[y, x] == 3;
        }
        public bool IsBrickUnbreakable(int x, int y)//בריק שחור=2
        {
            return this.bricks[y, x] == 2;
        }
        public void RemoveBrick(int x, int y)
        {
            if (IsBrickAlive(x, y))
            {
                bricks[y, x] = 0;//0 היא בריק שלא בחיים
                remainingBrickCount--;
            }
        }
        public void HitBrick(int x, int y, int brickLevel)
        {
            int points;
            bool turnedBreakable = TryTurnBrickBreakable(x, y);// נסיון להפוך את הלבנה לשבירה אם היא בלתי-שבירה
            if (!turnedBreakable)
            {
                if (IsBrickAlive(x, y))
                {
                    RemoveBrick(x, y);
                    points = GetScoreByLevel(brickLevel) * GetScoreMultiplier();
                    AddScore(points);
                    isMoreThanOneInaRow = true;
                }
            }
        }
        public bool TryTurnBrickBreakable(int x, int y)//  אם לבנה בלתי שבירה נפגעה 3 פעמים – היא הופכת לשבירה רגילה
        {
            if (IsBrickUnbreakable(x, y))
            {
                unbreakableHits[y, x]++;
                if (unbreakableHits[y, x] == 3)
                {
                    bricks[y, x] = 1; // הופך ללבנה רגילה
                    unbreakableHits[y, x] = 0;
                    return true;
                }
            }
            return false;
        }
        public int GetScoreByLevel(int level)
        {
            return level * 10;
        }
        public void HitPaddle()//כל פגיעה אחרי הראשונה ברצף (עד שלא נשברת הפגיעה) מקבלת ניקוד כפול
        {
            isMoreThanOneInaRow = false;
        }
        public void ReduceLife()
        {
            remainingLivesCount--;
        }
        public void AddLife()
        {
            remainingLivesCount++;
        }
        public void AddScore(int points)
        {
            score += points;
        }
        public bool isLivesOver()
        {
            return remainingLivesCount < 1;
        }
        public int GetScoreMultiplier()
        {
            if (isMoreThanOneInaRow)
            {
                return 2;
            }
            return 1;
        }
        public bool IsGameOver()
        {
            return remainingBrickCount == 0;
        }
        public bool WasUnbreakableTurnedBreakable(int x, int y)//בודקת אם בריק שחור הפך לרגיל
        {
            return bricks[y, x] == 1 && unbreakableHits[y, x] == 2;
        }
        public void SetBrick(int x, int y, bool IsLife, bool IsBrickUnbreakable) // קובע לבנה בלוח
        {
            if (IsLife)                                    // אם זו לבנת חיים
            {
                bricks[y, x] = 3;                          // 3 מציין לבנת חיים
            }

            // אם אין לבנה אז...
            if (!HasBrick(x, y))                           // בודק אם אין לבנה קיימת במיקום
            {
                if (IsBrickUnbreakable)                    // אם זו לבנה בלתי שבירה
                {
                    bricks[y, x] = 2;                      // 2 מציין לבנה בלתי שבירה
                }
                else
                {
                    bricks[y, x] = 1;                      // 1 מציין לבנה רגילה
                }
                unbreakableHits[y, x] = 0;                 // מאפס את מונה הפגיעות של לבנה זו
                remainingBrickCount++;                     // מעלה את מספר הלבנים בלוח
            }
        }

        public void AddRandomLifeBrick()// ממיר לבנה קיימת ללבנת חיים במיקום שנבחר אקראית
        {
            int rows = GetNumRows();                   // מספר השורות בלוח
            int cols = GetNumCols();                   // מספר העמודות בלוח
            bool found = false;                        // דגל שמציין אם נמצא מיקום מתאים
            int y = 0, x = 0;
            // חיפוש אקראי עד שנמצא מיקום שיש בו לבנה רגילה
            while (!found)
            {
                y = rnd.Next(rows);                    
                x = rnd.Next(cols);                    
                if (HasBrick(x, y))                    // אם יש לבנה במיקום זה
                {
                    found = true;                      //יוצא מהלולאה-מצא מיקום מתאים
                }
            }
            // מוסיף לבנת חיים במקום שמצאתי
            SetBrick(x, y, true, false);               // true = לבנת חיים, false = לא בלתי שבירה
        }
        public bool HasBrick(int x, int y)
        {
            return bricks[y, x] != 0;
        }
        public bool IsLifeBrick(int x, int y)
        {
            return bricks[y, x] == 3;
        }
    }
}

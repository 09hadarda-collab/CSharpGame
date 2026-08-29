namespace TheFinalProjectHadarDaniel
{
    internal class Setting  
    {
        private int numRows;         // מספר השורות בלוח
        private int brickSize;      // גודל כל לבנה 
        private int spacing;         // ריווח בין הלבנים
        public Setting(int numRows, int buttonSize, int spacing)
        {
            this.numRows = numRows;
            this.brickSize = buttonSize;
            this.spacing = spacing;
        }

        // מחזירה את מספר השורות
        public int GetNumRows()
        {
            return this.numRows;
        }

        // מחזירה את גודל הלבנה
        public int GetButtonSize()
        {
            return this.brickSize;
        }

        // מחזירה את הריווח בין לבנים
        public int GetSpacing()
        {
            return this.spacing;
        }

        // מגדירה את מספר השורות
        public void SetNumRows(int rows)
        {
            this.numRows = rows;
        }

        // מגדירה את גודל הלבנה
        public void SetButtonSize(int size)
        {
            this.brickSize = size;
        }

        // מגדירה את הריווח בין הלבנים
        public void SetSpacing(int spacing)
        {
            this.spacing = spacing;
        }

    }
}

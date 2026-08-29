using System;
using System.Windows.Forms;

namespace TheFinalProjectHadarDaniel
{
    public partial class SettingForm : Form
    {
        public SettingForm()
        {
            InitializeComponent();
        }
        private void SettingForm_Load(object sender, EventArgs e)
        {
        }
        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (cbLevel.SelectedIndex == -1 || cbColor.SelectedIndex == -1)
            {
                MessageBox.Show("You must choose a value in both dropdowns!");
            }
            else
            {
                // קבלת הערכים ישירות מהקומבו בוקס
                string selectedLevel = cbLevel.SelectedItem.ToString();
                string selectedColor = cbColor.SelectedItem.ToString();


                this.Hide();
                GameBoardForm gameBoardForm = new GameBoardForm(selectedLevel, selectedColor);
                gameBoardForm.ShowDialog();
                this.Show();
            }
        }
        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
                cbLevel.SelectedIndex = -1;//אין פריט נבחר ,כיוון שאין אינדקס כזה ברשימה אז זה לא מראה כלום
                cbColor.SelectedIndex = -1;
        }

        private void rulsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RulesForm rulesForm = new RulesForm();
            this.Hide();                  // מסתירים את הטופס הנוכחי
            rulesForm.ShowDialog();       // מראים את טופס הכללים, ממתינים שייסגר
            this.Show();                  // מחזירים את הטופס הנוכחי אחרי שסגרו את RulesForm
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

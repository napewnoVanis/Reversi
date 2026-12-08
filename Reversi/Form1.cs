namespace Reversi
{
    public partial class Reversi : Form
    {
        private Button[,] buttons = new Button[8, 8];
        private GameBoard board = new GameBoard();
        public Reversi()
        {
            InitializeComponent();
            InitButtons();
        }
        void InitButtons()
        {
            foreach (Button btn in tableLayoutPanel1.Controls)
            {
                int row = tableLayoutPanel1.GetRow(btn);
                int column = tableLayoutPanel1.GetColumn(btn);
                buttons[row, column] = btn;
            }
        }
    }
}

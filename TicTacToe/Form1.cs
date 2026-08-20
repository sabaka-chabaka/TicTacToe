namespace TicTacToe;

public partial class Form1 : Form
{
    private FieldType[,] _board = new FieldType[3, 3];
    
    public Form1()
    {
        InitializeComponent();
    }
}

enum FieldType
{
    None,
    Zero,
    Cross
}
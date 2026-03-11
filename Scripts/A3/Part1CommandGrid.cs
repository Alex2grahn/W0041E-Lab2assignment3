using Godot;
using System.Collections.Generic;

public partial class Part1CommandGrid : Control
{
    // Antal kolumner
    [Export]
    public int Width = 6;

    // Antal rader
    [Export]
    public int Height = 6;

    // Referens till rutnätet i scenen
    private GridContainer grid;

    // Referens till undo-knappen
    private Button undoButton;

    // Data för varje ruta
    private TileModel[] tiles;

    // Knapparna som visas i UI
    private Button[] buttons;

    // Stack med kommandon som kan ångras
    private Stack<ICommand> undoStack = new Stack<ICommand>();

    public override void _Ready()
    {
        // Hämta noder från scenen
        grid = GetNode<GridContainer>("Layout/Grid");
        undoButton = GetNode<Button>("Layout/UndoButton");

        // Sätt antal kolumner i grid
        grid.Columns = Width;

        // Skapa arrayer för tiles och knappar
        tiles = new TileModel[Width * Height];
        buttons = new Button[Width * Height];

        // Skapa alla rutor
        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = new TileModel();

            Button button = new Button();
            button.CustomMinimumSize = new Vector2(60, 60);
            button.Text = "";

            int buttonIndex = i;

            // Koppla input för den här knappen
            button.GuiInput += delegate (InputEvent inputEvent)
            {
                OnTileInput(buttonIndex, inputEvent);
            };

            // Lägg till knappen i grid och spara referensen
            grid.AddChild(button);
            buttons[i] = button;
        }

        // Koppla undo-knappen
        undoButton.Pressed += UndoLast;

        // Uppdatera alla rutor
        RefreshAll();
    }

    private void OnTileInput(int index, InputEvent inputEvent)
    {
        // Försök göra om input till musknapp-input
        InputEventMouseButton mouseEvent = inputEvent as InputEventMouseButton;

        if (mouseEvent == null)
        {
            return;
        }

        // Vi reagerar bara när knappen trycks ned
        if (mouseEvent.Pressed == false)
        {
            return;
        }

        // Vänsterklick fyller rutan
        if (mouseEvent.ButtonIndex == MouseButton.Left)
        {
            ICommand command = new SetTileCommand(tiles[index], true);
            ExecuteCommand(command);
        }
        // Högerklick tömmer rutan
        else if (mouseEvent.ButtonIndex == MouseButton.Right)
        {
            ICommand command = new SetTileCommand(tiles[index], false);
            ExecuteCommand(command);
        }

        // Uppdatera bara den ruta som ändrades
        RefreshTile(index);
    }

    private void ExecuteCommand(ICommand command)
    {
        // Kör kommandot
        command.Execute();

        // Lägg det på stacken så att det kan ångras
        undoStack.Push(command);
    }

    private void UndoLast()
    {
        // Om det inte finns något att ångra gör vi inget
        if (undoStack.Count == 0)
        {
            return;
        }

        // Ta senaste kommandot och ångra det
        ICommand command = undoStack.Pop();
        command.Undo();

        // Uppdatera hela rutnätet
        RefreshAll();
    }

    private void RefreshAll()
    {
        // Uppdatera alla rutor
        for (int i = 0; i < tiles.Length; i++)
        {
            RefreshTile(i);
        }
    }

    private void RefreshTile(int index)
    {
        // Visa X om rutan är fylld
        if (tiles[index].IsFilled)
        {
            buttons[index].Text = "X";
        }
        else
        {
            buttons[index].Text = "";
        }
    }
}
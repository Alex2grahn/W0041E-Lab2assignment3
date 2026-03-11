// Den här klassen är ett kommando som ändrar en tile.
// Den kan också ångra ändringen.

public class SetTileCommand : ICommand
{
    // Referens till den tile som ska ändras
    private TileModel tile;

    // Det nya värdet som ska sättas
    private bool newValue;

    // Det gamla värdet som sparas så att vi kan ångra
    private bool oldValue;

    public SetTileCommand(TileModel newTile, bool valueToSet)
    {
        // Spara vilken tile som ska ändras
        tile = newTile;

        // Spara det gamla värdet innan något ändras
        oldValue = tile.IsFilled;

        // Spara det nya värdet som ska användas
        newValue = valueToSet;
    }

    public void Execute()
    {
        // Sätt det nya värdet
        tile.IsFilled = newValue;
    }

    public void Undo()
    {
        // Återställ det gamla värdet
        tile.IsFilled = oldValue;
    }
}
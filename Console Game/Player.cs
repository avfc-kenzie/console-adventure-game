class Player
{
    private string playerName;
    private char playerGender;

    private Map? currentMap;
    private Room? currentRoom;
    private int[] currentCoords = new int[2];
    private Item?[] playerInventory = new Item?[50];
    private int playerInventoryIndex = 0;

    public Player(string PlayerName, char PlayerGender, Map currentMap)
    {
        this.playerName = PlayerName;
        this.playerGender = PlayerGender;
    }

    public string PlayerName
    {
        get { return playerName; }
        set { playerName = value; }
    }

    public char PlayerGender
    {
        get { return playerGender; }
        set { playerGender = value; }
    }

    public Map? CurrentMap
    {
        get { return currentMap; }
        set { currentMap = value; }
    }
    public Room? CurrentRoom
    {
        get { return currentRoom; }
        set
        {
            currentRoom = value;
        }
    }

    public int[] CurrentCoords
    {
        get { return currentCoords; }
        set
        {
            currentCoords[0] = value[0];
            currentCoords[1] = value[1];
        }
    }

    public Item?[] PlayerInventory
    {
        get { return playerInventory; }
    }

    public void ChangeRoom(Room newRoom)
    {
        this.CurrentCoords = newRoom.RoomCoords;
        this.CurrentRoom = newRoom;
    }

    public void PrintInventory()
    {
        Console.WriteLine("----------".PadRight(20) + "INVENTORY" + "----------".PadLeft(20));
        foreach (Item? item in this.playerInventory)
        {
            if (item is not null)
            {
                Console.WriteLine($"{item.ItemName} - {item.ItemDescription}");
            }
        }
        Console.WriteLine(string.Empty);
        Console.WriteLine("Press any key to continue ...");
        Console.ReadKey();
    }

    public void AddItem(Item item)
    {
        this.PlayerInventory[playerInventoryIndex++] = item;
    }

    public void NextMap(Map nextMap)
    {
        this.currentMap = nextMap;
        this.currentCoords = currentMap.StartingCoords;
        this.currentRoom = currentMap.RoomMap[currentCoords[0], currentCoords[1]];
        this.playerInventory = new Item?[50];
    }
}
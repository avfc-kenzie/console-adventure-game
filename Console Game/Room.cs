class Room
{
    private string roomID;
    private string roomName;
    private string roomDescription = "You find yourself in ";
    private int[] roomCoords = new int[2];
    private Item?[] roomItems = new Item?[10];
    private int roomItemsIndex = 0;
    private int[] validDirections = new int[4];
    private Interactable?[] roomInteractables = new Interactable?[10];
    private int roomInteractablesIndex = 0;
    private string?[] validDirectionString = new string?[4];

    public Room(string RoomID, string RoomName, string RoomDescription, int RoomCoords1, int RoomCoords2, int[] ValidDirections)
    {
        this.roomID = RoomID;
        this.roomName = RoomName;
        this.roomDescription += RoomDescription;
        this.roomCoords = [RoomCoords1, RoomCoords2];
        this.validDirections = ValidDirections;
    }

    public string RoomID
    {
        get { return roomID; }
    }

    public string RoomName
    {
        get { return roomName; }
    }

    public string RoomDescription
    {
        get { return roomDescription; }
    }

    public int[] RoomCoords
    {
        get { return roomCoords; }
    }

    public Item?[] RoomItems
    {
        get { return roomItems; }
    }

    public int[] ValidDirections
    {
        get { return validDirections; }
    }

    public Interactable?[] RoomInteractables
    {
        get { return this.roomInteractables; }
    }

    public string?[] ValidDirectionString
    {
        get { return this.validDirectionString; }
    }

    public void AddItem(Item item)
    {
        roomItems[roomItemsIndex++] = item;
    }

    public void RemoveItem()
    {
        roomItems[--roomItemsIndex] = null;
    }

    public void AddInteractable(Interactable interactable)
    {
        this.roomInteractables[roomInteractablesIndex++] = interactable;
    }

    public void RemoveInteractable()
    {
        this.roomInteractables[--roomInteractablesIndex] = null;
    }

    public void PrintRoomInfo()
    {
        Console.WriteLine("----------" + $"{this.RoomName.ToUpper()}".PadLeft(this.RoomName.Length + 10).PadRight(this.RoomName.Length + 20) + "----------");
        Console.WriteLine(this.RoomDescription + "\n");
        this.PrintValidDirections();
        this.PrintItemInfo();
        this.PrintInteractableInfo();
        Console.WriteLine();
    }

    private void PrintValidDirections()
    {
        GetValidDirections();
        Console.WriteLine("----------".PadLeft(20) + "DIRECTIONS" + "----------".PadRight(20));
        foreach (string? direction in validDirectionString)
        {
            if (direction is not null)
            {
                Console.WriteLine($"- {direction}");
            }
        }
        Console.WriteLine();
    }

    private void GetValidDirections()
    { 
        string direction = string.Empty;
        for (int i = 0; i < 4; i++)
        {
            switch (i)
            {
                case 0:
                    direction = "NORTH";
                    break;
                case 1:
                    direction = "EAST";
                    break;
                case 2:
                    direction = "SOUTH";
                    break;
                case 3:
                    direction = "WEST";
                    break;
                default:
                    break;
            }
            if (validDirections[i] == 1)
            {
                validDirectionString[i] = direction;
            } 
        }
    }
    private void PrintItemInfo()
    {
        Console.WriteLine("----------".PadRight(20) + "ITEMS" + "----------".PadLeft(20));
        foreach (Item? item in roomItems)
        {
            if (item is not null)
            {
                Console.WriteLine($"- {item.ItemName}: {item.ItemRoomDescription}");
            }
            else
            {
                break;
            }
        }
        Console.WriteLine();
    }

    private void PrintInteractableInfo()
    {
        Console.WriteLine("----------".PadRight(20) + "INTERACTABLES" + "----------".PadLeft(20));
        foreach (Interactable? interactable in roomInteractables)
        {
            if (interactable is not null)
            {
                Console.WriteLine($"- {interactable.InteractableName}");
            }
            else
            {
                break;
            }
        }
        Console.WriteLine();
    }
}
class Map
{
    private string mapName;
    private int[] startingCoords = new int[2];
    private int mapNumber;
    private Room[,] roomMap;

    public Map(string MapName, int StartingY, int StartingX, int MapNumber, int Length, int Width)
    {
        this.mapName = MapName;
        this.startingCoords[0] = StartingY;
        this.startingCoords[1] = StartingX;
        this.mapNumber = MapNumber;

        // Gives the rooms array enough space to cover the length and width of the map
        roomMap = new Room[Length, Width];
    }

    public int MapNumber
    {
        get { return mapNumber; }
        set { mapNumber = value; }
    }

    public Room[,] RoomMap
    {
        get { return roomMap; }
    }

    public string MapName 
    {
        get { return mapName; }
    }

    public int[] StartingCoords
    {
        get { return startingCoords; }
    }
    
    public void AddRoom(Room room)
    {
        roomMap[room.RoomCoords[0], room.RoomCoords[1]] = room;
    }
}
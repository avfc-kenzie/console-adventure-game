class Item
{
    private string itemID;
    private string itemName;
    private string itemDescription;
    private string itemRoomDescription;
    private string? itemMessage;

    public Item(string ItemID, string ItemName, string ItemDescription, string ItemRoomDescription, string? ItemMessage)
    {
        this.itemID = ItemID;
        this.itemName = ItemName;
        this.itemDescription = ItemDescription;
        this.itemRoomDescription = ItemRoomDescription;
        this.itemMessage = ItemMessage;
    }

    public string ItemID
    {
        get { return itemID; }
    }

    public string ItemName
    {
        get { return itemName; }
    }

    public string ItemDescription
    {
        get { return itemDescription; }
    }

    public string ItemRoomDescription
    {
        get { return itemRoomDescription; }
    }

    public string? ItemMessage
    {
        get { return itemMessage; }
    }
}
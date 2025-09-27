class Interactable
{
    private string interactableID;
    private string interactableName;
    private string? itemUseCase;
    private string interactableFunction;
    private Item? interactableItemSpawn;

    public Interactable(string InteractableID, string InteractableName, string ItemUseCase, string InteractableFunction, Item? InteractableItemSpawn)
    {
        this.interactableID = InteractableID;
        this.interactableName = InteractableName;
        this.itemUseCase = ItemUseCase;
        this.interactableFunction = InteractableFunction;
        this.interactableItemSpawn = InteractableItemSpawn;
    }

    public string InteractableID
    {
        get { return this.interactableID; }
    }
    
    public string InteractableName
    {
        get { return this.interactableName; }
    }

    public string? ItemUseCase
    {
        get { return this.itemUseCase; }
    }

    public string InteractableFunction
    {
        get { return this.interactableFunction; }
    }
    
    public Item? InteractableItemSpawn
    {
        get { return this.interactableItemSpawn; }
    }
}
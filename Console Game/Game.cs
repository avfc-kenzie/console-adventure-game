Map[] mapList = new Map[10];
int mapListIndex = 0;
int currentMapPtr = 0;

Map map1 = CreateRoomMap("The Old Schoolhouse", 2, 2, 1, 5, 5);
Map map2 = CreateRoomMap("The Wide Forest", 0, 1, 2, 8, 8);
mapList[mapListIndex++] = map1;
mapList[mapListIndex++] = map2;

Player player = SetPlayerProfile();

AddItemsToRooms();
AddInteractablesToRooms();
PrintIntroOut();

PlayGame();

void PrintIntroOut()
{
    Console.WriteLine("----------".PadRight(20) + "CONSOLE ADVENTURE" + "----------".PadLeft(20));
    Console.WriteLine("MADE BY KENZIE IN C#");
}

Player SetPlayerProfile()
{
    string playerName = GetPlayerNameInput();
    char playerGender = GetPlayerGenderInput();
    return new Player(playerName, playerGender, map1);
}

Map CreateRoomMap(string mapName, int startingY, int startingX, int mapNumber, int length, int width)
{
    Map map = new Map(mapName, startingY, startingX, mapNumber, length, width);
    switch (mapNumber)
    {
        case 1:
            map.AddRoom(new Room("start_room1", "Central Room", "a central atrium of sorts. 4 different pathways surround you.", 2, 2, [1,1,1,1]));
            map.AddRoom(new Room("great_hall1", "Great Hall", "a large hall with a stage against the wall.", 3, 2, [1,0,0,0]));
            map.AddRoom(new Room("north_hallway1", "North Hallway", "a dim hallway, north of the starting atrium", 1, 2, [1,0,1,0]));
            map.AddRoom(new Room("corner_room_sw1", "Corner Hallway", "the corner of a hallway, with a room westwards, and a hallway south and eastwards", 0, 2, [0,1,1,1]));
            map.AddRoom(new Room("waterfountain_hallway1", "Water Fountain Hallway", "a hallway with a water fountain built into the wall.", 0, 3, [0,1,0,1]));
            map.AddRoom(new Room("corner_ne1", "Corner Hallway", "the corner of a hallway, north-east of the building", 0, 4, [0,0,1,1]));
            map.AddRoom(new Room("penultimate_hallway1", "Stretched Hallway I", "a long stretch of hallway. You can see some sort of doorway further southwards.", 1, 4, [1,0,1,0]));
            map.AddRoom(new Room("exit_doorway1", "Stretched Hallway II", "a dead-end position in the stretched hallway. You are blocked by a door with tight chains keeping it shut.", 2, 4, [1,0,0,0]));
            map.AddRoom(new Room("classroom1", "English Classroom", "a dark classroom. The blackboard is covered in complex English grammar rules. The vent on the wall seems crooked.", 0, 1, [0,1,0,0]));
            map.AddRoom(new Room("left_hallway1", "West Hallway", "a dim hallway, left of the starting atrium", 2, 1, [0,1,1,1]));
            map.AddRoom(new Room("left_sideroom1", "Cleaning Closet", "a small closet room, filled with cleaning supplies.", 3, 1, [1,0,0,0]));
            map.AddRoom(new Room("corner_sw1", "Corner Hallway", "the corner of a hallway, south-west of the building", 2, 0, [1,1,1,0]));
            map.AddRoom(new Room("outer_hallway_left", "Locker Hallway", "a long hallway. Lockers line the walls straight down.", 1, 0, [1,0,1,0]));
            map.AddRoom(new Room("deadend_nw1", "Dead-End Hallway", "a dead-end position in the hallway. The exit to the building is barricaded shut with no way out.", 0, 0, [0,0,1,0]));
            break;
        case 2:
            map.AddRoom(new Room("start_room2", "School Exit", "front of the exit of the school you just came from.", 0, 1, [0, 0, 1, 0]));
            break;
        default:
            break;
    }

    return map;
}

void AddItemsToRooms()
{
    map1.RoomMap[3, 1].AddItem(new Item("crowbar", "Crowbar", "An old crowbar. Perhaps this could be used to pry something open.", "An old crowbar lies on the floor of the closet.", null));
    map1.RoomMap[2, 0].AddItem(new Item("note_sw", "Note", "A note you found on the wall of the hallway.", "You spot a note on the wall of the hallway corner.", "That damn vent in the English classroom is malfunctioning again! Something stuck inside it I assume. Tell the janitor to get off his fat ass and fix it with his crowbar!"));
}

void AddInteractablesToRooms()
{
    map1.RoomMap[0, 1].AddInteractable(new Interactable("classroom_vent", "Vent", "crowbar", "deployItem", new Item("boltcutters", "Boltcutters", "Rusty boltcutters. They probably still have some strength in them.", "The old vent came loose and revealed some boltcutters.", null)));
    map1.RoomMap[2, 4].AddInteractable(new Interactable("exit_door1", "Exit Door", "boltcutters", "winMap", null));
}

void PlayGame()
{
    bool gameRunning = true;
    player.CurrentMap = map1;
    player.CurrentCoords = [2, 2];
    player.CurrentRoom = map1.RoomMap[2, 2];

    while (gameRunning)
    {
        player.CurrentRoom.PrintRoomInfo();
        string commandExecute = HandleCommand();
        if (commandExecute == "EXIT")
        {
            gameRunning = false;
        }
    }
    Console.WriteLine("Thank you for playing!\n");
    Console.WriteLine("Press any key to exit the program ...");
    Console.ReadKey();
}

string HandleCommand()
{
    Console.WriteLine("Enter a command: ");
    Console.Write(">>");
    string command = GetStringInput();
    Console.WriteLine();

    if (CheckCommandLength(command))
    {
        if (ValidateCommand(command, player.CurrentMap, player.CurrentRoom))
        {
            string commandExecute = ExecuteCommand(FilterCommandWhiteSpace(command));
            return commandExecute;
        }
        else
        {
            return string.Empty;
        }
    }
    else
    {
        return string.Empty;
    }
}

string ExecuteCommand(string[] command)
{
    string action = command[0];
    string subject = string.Empty;

    if (action != "exit" && action != "inventory")
    {
        subject = command[1];
    }

    switch (action)
    {
        case "go":
            Room[,] roomMap = map1.RoomMap;
            int playerY = player.CurrentCoords[0];
            int playerX = player.CurrentCoords[1];
            if (subject == "north")
            {
                player.ChangeRoom(roomMap[playerY - 1, playerX]);
            }
            else if (subject == "south")
            {
                player.ChangeRoom(roomMap[playerY + 1, playerX]);
            }
            else if (subject == "east")
            {
                player.ChangeRoom(roomMap[playerY, playerX + 1]);
            }
            else if (subject == "west")
            {
                player.ChangeRoom(roomMap[playerY, playerX - 1]);
            }
            else
            {
                Console.WriteLine("ERROR: Something went wrong.");
            }
            break;
        case "collect":
            foreach (Item? item in player.CurrentRoom.RoomItems)
            {
                if (item is not null)
                { 
                    if (subject.ToLower() == item.ItemName.ToLower())
                    {
                        player.AddItem(item);
                        player.CurrentRoom.RemoveItem();
                        Console.WriteLine($"ITEM ACQUIRED: '{item.ItemName}'");
                        break;
                    }
                }

            }
            break;
        case "exit":
            return "EXIT";
        case "inventory":
            player.PrintInventory();
            return string.Empty;
        case "achievements":
            // COME BACK
        default:
            return "ERROR";
    }
    return string.Empty;
}

string GetPlayerNameInput()
{
    bool validInput = false;
    string? userInput = string.Empty;

    while (!validInput)
    {
        Console.WriteLine("Please enter your name (max 20 chars):");
        userInput = GetStringInput();
        if (userInput != string.Empty)
        {
            if (userInput.Length > 20)
                Console.WriteLine("ERROR: Name too long.");
            else
                validInput = true;
        }
        else
        {
            continue;
        }
    }
    return userInput;
}

char GetPlayerGenderInput()
{
    bool validInput = false;
    char userInput = '0';

    while (!validInput)
    {
        Console.WriteLine("Please enter your gender:");
        Console.WriteLine("\t- m : Male");
        Console.WriteLine("\t- f : Female");
        Console.WriteLine("\t- n : Neutral");
        userInput = GetCharInput();
        switch (char.ToLower(userInput))
        {
            case 'm':
            case 'f':
            case 'n':
                validInput = true;
                break;
            default:
                Console.WriteLine("ERROR: Invalid Gender.");
                break;
        }
    }
    return char.ToUpper(userInput);
}

string GetStringInput()
{
    bool validInput = false;
    string? userInput = string.Empty;

    while (!validInput)
    {
        userInput = Console.ReadLine();
        if (userInput != string.Empty)
        {
            validInput = true;
        }
        else
        {
            Console.WriteLine("ERROR: String empty.");
        }
    }
    if (userInput is null)
        Console.WriteLine("ERROR: String is null");
    else
        return userInput;
    return string.Empty;
}

char GetCharInput()
{
    bool validChar = false;
    char finalInput = '0';
    string? userInput;

    while (!validChar)
    {
        userInput = Console.ReadLine();
        if (char.TryParse(userInput, out finalInput))
            validChar = true;
        else
            Console.WriteLine("ERROR: Input not Char.");
    }
    return finalInput;
}

// int GetIntInput()
// {
//     bool validInput = false;
//     int finalInput = -1;
//     string? userInput = string.Empty;

//     while (!validInput)
//     {
//         userInput = Console.ReadLine();
//         if (int.TryParse(userInput, out finalInput))
//             validInput = true;
//         else
//             Console.WriteLine("ERROR: Input not an integer.");
//     }
//     return finalInput;
// }

bool CheckCommandLength(string command)
{
    string[] splitCommand = FilterCommandWhiteSpace(command);
    if (splitCommand.Length == 2 || splitCommand.Length == 1)
    {
        if (splitCommand.Length == 1 && (splitCommand[0] == "exit" || splitCommand[0] == "inventory"))
        {
            return true;
        }
        else if (splitCommand.Length == 2 && splitCommand[0] != "exit" && splitCommand[0] != "inventory")
        {
            return true;
        }
        else
        {
            Console.WriteLine($"ERROR: Incorrect number of parameters in command for type '{splitCommand[0]}'");
            return false;
        }
    }
    else
    {
        Console.WriteLine("ERROR: Commands must only be 1 or 2 words long.");
        return false;
    }
}

bool ValidateCommand(string command, Map map, Room room)
{
    string[] splitCommand = FilterCommandWhiteSpace(command);
    if (!ValidateAction(splitCommand[0]))
    {
        Console.WriteLine("ERROR: Unrecognised Command.");
        return false;
    }

    if (splitCommand[0] != "exit" && splitCommand[0] != "inventory" && splitCommand[0] != "achievements")
    {
        if (ValidateSubject(splitCommand[0], splitCommand[1], map, room))
            return true;
        else
            return false;
    }
    else
    {
        return true;
    }
}

bool ValidateAction(string action)
{
    switch (action)
    {
        case "go":
        case "use":
        case "collect":
        case "talk":
        case "exit":
        case "inventory":
        case "achievements":
            return true;
        default:
            return false;
    }
}

bool ValidateSubject(string action, string subject, Map map, Room room)
{
    switch (action)
    {
        case "go":
            if (VerifyDirections(map, player.CurrentCoords, subject))
                return true;
            else
                return false;
        case "collect":
            bool validItem = false;
            foreach (Item? item in room.RoomItems)
            {

                if (item is not null)
                {
                    if (subject.ToLower() == item.ItemName.ToLower())
                    {
                        validItem = true;
                        break;
                    }
                }
                else
                {
                    break;
                }
            }
            if (validItem)
            {
                return true;
            }
            else
            {
                Console.WriteLine($"ERROR: Item '{subject}' not found in room.");
                return false;
            }
        case "use":
            foreach (Item? item in player.PlayerInventory)
            {
                if (item is not null)
                {
                    if (item.ItemName.ToLower() == subject)
                    {
                        if (item.ItemMessage is not null)
                        {
                            ExecuteUseAction(item, null, null);
                            return true;
                        }
                    }
                }
                else
                {
                    break;
                }
            }
            bool foundInteractable = false;
            string associateItemID = string.Empty;
            foreach (Interactable? interactable in room.RoomInteractables)
            {
                if (interactable is not null)
                {
                    foreach (Item? item in player.PlayerInventory)
                    {
                        if (item is not null)
                        {
                            if (subject == item.ItemName.ToLower())
                            {
                                associateItemID = item.ItemID;
                                break;
                            }
                        }
                    }
                    if (associateItemID != string.Empty)
                    {
                        if (associateItemID == interactable.ItemUseCase)
                        {
                            ExecuteUseAction(null, interactable, player.CurrentRoom);
                            foundInteractable = true;
                            break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("ERROR: Item not found in Inventory.");
                        return false;
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: Associate Interactable is null.");
                    return false;
                }
            }
            if (!foundInteractable)
            {
                Console.WriteLine($"ERROR: No relevant interactable found for item '{subject}'");
                return false;
            }
            else
            {
                return true;
            }
        default:
            return false;
    }
}

bool VerifyDirections(Map map, int[] currentCoords, string direction)
{
    Room[,] roomMap = map.RoomMap;
    int xCoord = currentCoords[1];
    int yCoord = currentCoords[0];

    switch (direction)
    {
        case "north":
            if (roomMap[yCoord - 1, xCoord] is not null)
            {
                return true;
            }
            else
            {
                Console.WriteLine("ERROR: Unable to go North.");
                return false;
            }
        case "south":
            if (roomMap[yCoord + 1, xCoord] is not null)
            {
                return true;
            }
            else
            {
                Console.WriteLine("ERROR: Unable to go South.");
                return false;
            }
        case "east":
            if (roomMap[yCoord, xCoord + 1] is not null)
            {
                return true;
            }
            else
            {
                Console.WriteLine("ERROR: Unable to go East.");
                return false;
            }
        case "west":
            try
            {
                if (roomMap[yCoord, xCoord - 1] is not null)
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("ERROR: Unable to go West.");
                    return false;
                }
            }
            catch (Exception)
            {
                Console.WriteLine("ERROR: Direction outside of map bounds.");
                return false;         
            }
            
        default:
            Console.WriteLine($"ERROR: Unrecognised direction '{direction}'");
            return false;
    }
}

string[] FilterCommandWhiteSpace(string command)
{
    string[] splitCommand = command.ToLower().Trim().Split();
    string[] cleanCommand;

    if (splitCommand[0] == splitCommand[splitCommand.Length - 1])
    {
        cleanCommand = new string[1];
    }
    else
    {
        cleanCommand = new string[2];
        cleanCommand[1] = splitCommand[splitCommand.Length - 1];
    }
    cleanCommand[0] = splitCommand[0];
    return cleanCommand;
}

void ExecuteUseAction(Item? item, Interactable? interactable, Room? room)
{
    if (item is not null)
    {
        if (item.ItemMessage is not null)
        {
            Console.WriteLine($"The {item.ItemName} reads...");
            Console.WriteLine($"\"{item.ItemMessage}\"");
            return;
        }
    }
    if (interactable is not null && room is not null)
    {
        switch (interactable.InteractableFunction)
        {
            case "deployItem":
                Item? interactableItem = interactable.InteractableItemSpawn;
                if (interactableItem is not null)
                    room.AddItem(interactableItem);
                break;
            case "winMap":
                WinMap();
                break;
        }
    }
}

void WinMap()
{
    Console.WriteLine($"Map {player.CurrentMap.MapNumber} - {player.CurrentMap.MapName} complete!");
    player.NextMap(mapList[++currentMapPtr]);
}
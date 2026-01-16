using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using static UnityEditor.Progress;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class LearningCurve : MonoBehaviour
{
    /**


2) Start method In Start(), you must call at least one of your methods so the Console prints something when you press Play. (For example, call HealthStatus() first. You can comment/uncomment other method calls while testing.)

3) Method: ComputeAge Create a method named ComputeAge() that: Adds the private age field + the public added-age field Prints the result using Debug.Log(...)

4) Method: GenerateCharacter Create a method named GenerateCharacter(string name, int level) that: Returns an int Adds 5 to level Returns the updated value (Optional: also print the name and level using Debug.LogFormat.)

5) Method: Thievery(if / else if / else) Create a method named Thievery() that checks CurrentGold: If gold is greater than 50, print a “rich” message Else if gold is less than 15, print a “poor” message Else print a “sweet spot” message

6) Method: OpenTreasureChamber(nested if +logical operators) Create a method named OpenTreasureChamber() that follows this logic: If the player is PureOfHeart AND RareItem equals "Relic Stone": Then check whether the player does NOT have the secret incantation: If missing the incantation, print a “spirit but not knowledge” message Else print a “treasure is yours” message Otherwise print a “come back later” message
7) Method: PrintCharacterAction(switch) Create a method named PrintCharacterAction() using a switch on CharacterAction:  "Heal" → prints a healing message  "Attack" → prints an attack message  default → prints a defensive message

8) Method: RollDice(switch with stacked cases) Create a method named RollDice() using a switch on Dice:  case 7 and case 15 should share the same output(mediocre damage)  case 20 prints a critical hit message  default prints a miss message

9) Method: FindPartyMember(List + mutations + foreach) Create a method named FindPartyMember() that: Creates a List<string> with three starting party members. Modifies the list using ALL of these operations at least once:

    Add(...)

Insert(index, ...)

RemoveAt(index)(or Remove("name"), but RemoveAt is required if you want it to match the reference style)

Stores the list length(Count) into an int, then prints it.

Uses a foreach loop to print each party member with a “Here!”-style message.

(Optional extension: also include a commented -out for loop version.)

        10) Method: PrintItems(Dictionary + foreach KeyValuePair)
        Create a method named PrintItems() that:

    Creates a Dictionary<string, int> representing an inventory(3 items minimum).

Uses a foreach (KeyValuePair<string, int> kvp in ...) loop

Prints each item name and value using Debug.LogFormat("Item: {0} - {1}g", ...)

11) Method: HealthStatus(while loop)
        Create a method named HealthStatus() that:

    While PlayerLives > 0:

prints "Still alive!"

decrements PlayerLives

After the loop ends, prints "Player Killed"
    **/


    //A private int representing the character’s current age(start at 30).
    private int CharAge = 30;
    //A public int for how much age gets added(start at 1).
    public int ageIncrease = 1;
    //A public float for Pi(use 3.14f).
    public float Pie = 3.14f;
    //A public string for a first name(start with any name).
    public string FirstName = "Tommy";
    //A public bool indicating whether the character is an author(start true).
    public bool author = true;
    //Also declare these “RPG state” fields:

    //public int CurrentGold(start at 32)
    public int CurrentGold = 32;
    //public bool PureOfHeart(start true)
    public bool PureOfHeart = true;
    //public bool HasSecretIncantation(start false)
    public bool HasSecretIncantationn = false;
    //public string RareItem(start "Relic Stone")
    public string RateItem = "Relic Stone";
    //And these “combat state” fields:

    //public string CharacterAction(start "Attack")
    public string CharacterAction = "Attack";
    //public int Dice(start 7)
    public int Dice = 7;
    //public int PlayerLives(start 3)
    public int PlayerLives = 3;

    //3) Method: ComputeAge Create a method named ComputeAge() that: Adds the private age field + the public added-age field Prints the result using Debug.Log(...)
    private void ComputeAge()
    {
        CharAge =+ ageIncrease;
        Debug.Log($"{CharAge}");
    }
    
    // 4) Method: GenerateCharacter Create a method named GenerateCharacter(string name, int level) that: Returns an int Adds 5 to level Returns the updated value(Optional: also print the name and level using Debug.LogFormat.)

    private GenerateCharacter(string name,int level)
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

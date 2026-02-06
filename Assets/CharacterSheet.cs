using UnityEngine;

public class CharacterSheet : MonoBehaviour
{
    [Header("Character Info")]
    public string characterName;
    public int proficiencyBonus;
    public bool usingFinesseWeapon;

    [Header("Ability Modifiers (-5 to +5)")]
    [Range(-5, 5)]
    public int strengthModifier;

    [Range(-5, 5)]
    public int dexterityModifier;

    void Start()
    {
        int hitModifier = CalculateHitModifier();
        Debug.Log(characterName + "'s Hit Modifier: " + hitModifier);

        int enemyAC = Random.Range(10, 21);   // 10 to 20
        int d20Roll = Random.Range(1, 21);    // 1 to 20

        int attackTotal = d20Roll + hitModifier;

        Debug.Log("Enemy AC: " + enemyAC);
        Debug.Log("D20 Roll: " + d20Roll);
        Debug.Log("Total Attack Roll: " + attackTotal);

        if (attackTotal >= enemyAC)
        {
            Debug.Log("Hit! The attack connects!");
        }
        else
        {
            Debug.Log("Miss! The enemy dodges the attack.");
        }
    }

    int CalculateHitModifier()
    {
        int abilityModifier;

        if (usingFinesseWeapon)
        {
            // Use the higher of STR or DEX
            abilityModifier = Mathf.Max(strengthModifier, dexterityModifier);
        }
        else
        {
            // Must use STR
            abilityModifier = strengthModifier;
        }

        return abilityModifier + proficiencyBonus;
    }
}

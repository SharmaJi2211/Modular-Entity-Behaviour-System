using UnityEngine;

// Character Health class to Initialize and calculate the remainig health of the character
public class CharacterHealth : CharacterComponent
{
    [SerializeField] float characterMaxHealth = 100f; // Health of the character

    float characterCurrentHealth;

    public override void Initialize(Character character)
    {
        base.Initialize(character);
        // Sets the HP of the character setting it here as a safety measure 
        // ensuring this will run only after initializing everything else
        characterCurrentHealth = characterMaxHealth; 
    }

    // Takes damage and reduce the number from the current health
    public void TakeDamage(float damage)
    {
        characterCurrentHealth -= damage;
        Debug.Log("Character Current Health" + characterCurrentHealth);
    }
}

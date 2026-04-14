using UnityEngine;

public class Character : MonoBehaviour
{
    
    // Contains all the components that are expanded using the Character Component Abstract class
   [SerializeField] private CharacterComponent[] characterComponent;

   void Awake()
    {
        for(int i = 0; i <= characterComponent.Length; i++)
        {
            // Used to initialize each component one my one
            // Also stores the reference of which character theyre currently on
            characterComponent[i].Initialize(this);
        }
    }
}

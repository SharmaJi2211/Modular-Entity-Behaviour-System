using UnityEngine;

// Abstract class to initialize and let the components know which character they belong to
public abstract class CharacterComponent : MonoBehaviour
{
    protected Character character;
    public virtual void Initialize(Character character)
    {
        this.character = character;
    }
}

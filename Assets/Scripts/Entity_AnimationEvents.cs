using UnityEngine;

public class Entity_AnimationEvents : MonoBehaviour
{
    private Entity entity;
        
    private void Awake()
    {
        // call method from 'Plaer' cript
        // that method should stop movement of the player game object

        entity = GetComponentInParent<Entity>();
    }

    public void DamageTargets() => entity.DamageTargets();

    private void DisableJumpAndMovement() => entity.EnableMovement(false);
    

    private void EnableJumpAndMovement() => entity.EnableMovement(true);
 
}

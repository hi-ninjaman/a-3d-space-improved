using UnityEngine;

public class Collection : MonoBehaviour
{
    public Transform Consumable;
    public float consumableRadius;
    public float pointAddition;
    public LayerMask playerLayer;

    public bool isActivated;
    void Update()
    {
        Collider[] sensed = Physics.OverlapSphere(Consumable.transform.position, consumableRadius, playerLayer); // check [consumable radius] units around Consumable (the place where we should be detecting for players) and look for objects in the player layer

        if (sensed.Length > 0 && !isActivated)
        {
            isActivated = true;
            PlayerMovement.points += pointAddition * PlayerMovement.pointMultiplier;
            Destroy(gameObject); // destroy the collectible object so it can't be recollected
        }
    }
}

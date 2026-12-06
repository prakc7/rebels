using UnityEngine;

public enum RebelsHitRegion
{
    Head, Chest, Abdomen, LeftArm, RightArm, LeftLeg, RightLeg
}

/// <summary>
/// Attach this component to a bone-following trigger collider.
/// Use a separate movement capsule on the root; do not use one whole-body box.
/// </summary>
[RequireComponent(typeof(Collider))]
public class RebelsDamageHitbox : MonoBehaviour
{
    public RebelsHitRegion region;
    public RebelsHealth owner;

    void Reset()
    {
        Collider c = GetComponent<Collider>();
        c.isTrigger = true;
    }

    public void ReceiveHit(float baseDamage, GameObject instigator)
    {
        if (owner == null) return;
        owner.ApplyRegionDamage(baseDamage, region, instigator);
    }
}

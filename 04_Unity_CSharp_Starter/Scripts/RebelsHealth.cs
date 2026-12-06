using UnityEngine;
using System;

public class RebelsHealth : MonoBehaviour
{
    [Header("Core")]
    public float maxCoreHealth = 100f;
    public float coreHealth = 100f;

    [Header("Segment armour integrity")]
    public float helmetIntegrity = 45f;
    public float chestIntegrity = 70f;
    public float abdomenIntegrity = 40f;
    public float armIntegrity = 25f;
    public float legIntegrity = 30f;

    [Header("Absorption fraction")]
    [Range(0f, 1f)] public float helmetAbsorption = 0.50f;
    [Range(0f, 1f)] public float chestAbsorption = 0.55f;
    [Range(0f, 1f)] public float abdomenAbsorption = 0.35f;
    [Range(0f, 1f)] public float armAbsorption = 0.25f;
    [Range(0f, 1f)] public float legAbsorption = 0.25f;

    public event Action<float, RebelsHitRegion> Damaged;
    public event Action Eliminated;

    bool eliminated;

    public void ApplyRegionDamage(float rawDamage, RebelsHitRegion region, GameObject instigator)
    {
        if (eliminated || rawDamage <= 0f) return;

        float multiplier = GetMultiplier(region);
        float damage = rawDamage * multiplier;
        float absorption = GetAbsorption(region);
        float integrity = GetIntegrity(region);

        float absorbed = Mathf.Min(integrity, damage * absorption);
        SetIntegrity(region, Mathf.Max(0f, integrity - absorbed));
        float coreDamage = Mathf.Max(0f, damage - absorbed);
        coreHealth = Mathf.Max(0f, coreHealth - coreDamage);

        Damaged?.Invoke(coreDamage, region);
        if (coreHealth <= 0f)
        {
            eliminated = true;
            Eliminated?.Invoke();
        }
    }

    float GetMultiplier(RebelsHitRegion r)
    {
        switch (r)
        {
            case RebelsHitRegion.Head: return 1.75f;
            case RebelsHitRegion.Chest: return 1.0f;
            case RebelsHitRegion.Abdomen: return 0.9f;
            case RebelsHitRegion.LeftArm:
            case RebelsHitRegion.RightArm: return 0.7f;
            case RebelsHitRegion.LeftLeg:
            case RebelsHitRegion.RightLeg: return 0.75f;
            default: return 1f;
        }
    }

    float GetAbsorption(RebelsHitRegion r)
    {
        switch (r)
        {
            case RebelsHitRegion.Head: return helmetAbsorption;
            case RebelsHitRegion.Chest: return chestAbsorption;
            case RebelsHitRegion.Abdomen: return abdomenAbsorption;
            case RebelsHitRegion.LeftArm:
            case RebelsHitRegion.RightArm: return armAbsorption;
            case RebelsHitRegion.LeftLeg:
            case RebelsHitRegion.RightLeg: return legAbsorption;
            default: return 0f;
        }
    }

    float GetIntegrity(RebelsHitRegion r)
    {
        switch (r)
        {
            case RebelsHitRegion.Head: return helmetIntegrity;
            case RebelsHitRegion.Chest: return chestIntegrity;
            case RebelsHitRegion.Abdomen: return abdomenIntegrity;
            case RebelsHitRegion.LeftArm:
            case RebelsHitRegion.RightArm: return armIntegrity;
            case RebelsHitRegion.LeftLeg:
            case RebelsHitRegion.RightLeg: return legIntegrity;
            default: return 0f;
        }
    }

    void SetIntegrity(RebelsHitRegion r, float v)
    {
        switch (r)
        {
            case RebelsHitRegion.Head: helmetIntegrity = v; break;
            case RebelsHitRegion.Chest: chestIntegrity = v; break;
            case RebelsHitRegion.Abdomen: abdomenIntegrity = v; break;
            case RebelsHitRegion.LeftArm:
            case RebelsHitRegion.RightArm: armIntegrity = v; break;
            case RebelsHitRegion.LeftLeg:
            case RebelsHitRegion.RightLeg: legIntegrity = v; break;
        }
    }
}

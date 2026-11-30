using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostCombatProgress : MonoBehaviour
{
    [SerializeField] private int itemsNeeded = 3;
    [SerializeField] private float minimumDamage = 5f;
    [SerializeField] private float maximumDamage = 25f;

    private int itemsCollected = 0;

    public System.Action OnProgressChanged;

    public int ItemsCollected => itemsCollected;
    public int ItemsNeeded => itemsNeeded;

    public void CollectItem()
    {
        if (itemsCollected >= itemsNeeded)
            return;

        itemsCollected++;
        OnProgressChanged?.Invoke();

        Debug.Log("Current photo damage: " + GetPhotoDamage());
    }

    public float GetPhotoDamage()
    {
        float progress = (float)itemsCollected / itemsNeeded;
        return Mathf.Lerp(minimumDamage, maximumDamage, progress);
    }
}

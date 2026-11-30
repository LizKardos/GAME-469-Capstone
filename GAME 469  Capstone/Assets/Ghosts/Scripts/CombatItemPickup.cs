using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatItemPickup : MonoBehaviour
{
    [SerializeField] private float pickupDistance = 2f;

    private bool collected = false;
    private Transform player;
    private GhostCombatProgress progress;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (player != null)
            progress = player.GetComponent<GhostCombatProgress>();
    }

    private void Update()
    {
        if (collected || player == null || progress == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance <= pickupDistance && Input.GetKeyDown(KeyCode.E))
        {
            collected = true;
            progress.CollectItem();
            Destroy(gameObject);
        }
    }
}
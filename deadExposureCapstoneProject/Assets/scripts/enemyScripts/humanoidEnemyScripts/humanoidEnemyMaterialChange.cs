using UnityEngine;


public class humanoidEnemyMaterialChange : MonoBehaviour
{
    public Material baseMaterial;
    public Material aggroMaterial;
    public SkinnedMeshRenderer skinMeshRenderer;

    //Other scripts
    //public humanoidAIMovement humnanAIMovement;
    public humanoidAIMovementRaycastVersion2 humanoidAIMovementRaycastVersion2;

    void Start()
    {
        skinMeshRenderer = GetComponent<SkinnedMeshRenderer>();

    }

    void Update()
    {
        switchMaterials();
    }

    public void switchMaterials()
    {
        if (humanoidAIMovementRaycastVersion2.isAggro == true)
        {
            skinMeshRenderer.sharedMaterial = aggroMaterial;

        }
        else if (humanoidAIMovementRaycastVersion2.isAggro == false)
        {
            skinMeshRenderer.sharedMaterial = baseMaterial;
        } 
        
    }
}

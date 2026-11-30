using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InGameCamera : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private RawImage liveDisplayImage;
    [SerializeField] private RawImage lastTakenImage;

    [Header("Camera")]
    [SerializeField] private Camera linkedCamera;
    [SerializeField] private CameraPickup cameraPickup;
    [SerializeField] private RenderTexture cameraRT;

    [Header("Photo")]
    [SerializeField] private float showLastImageFor = 2f;
    [SerializeField] private int NumShotsAvailable = 10;
    [SerializeField] private TextMeshProUGUI ShotsRemainingDisplay;

    [Header("Ghost Detection")]
    private GameObject DetectedGhost;

    [Header("Gallery")]
    [SerializeField] private PhotoGallery photoGallery;

    [Header("Combat")]
    [SerializeField] private float photoDamage = 25f;

    [SerializeField] private GhostCombatProgress combatProgress;


    public Texture2D LastImage { get; private set; }

    private bool takingPicture = false;
    private int NumShotsRemaining;

    private void Start()
    {
        if (linkedCamera == null)
        {
            return;
        }

        if (cameraRT == null)
        {
            return;
        }

        linkedCamera.targetTexture = cameraRT;
        liveDisplayImage.texture = cameraRT;

        liveDisplayImage.gameObject.SetActive(true);
        lastTakenImage.gameObject.SetActive(false);

        NumShotsRemaining = NumShotsAvailable;

        combatProgress = FindFirstObjectByType<GhostCombatProgress>();

        if (combatProgress != null)
        {
            combatProgress.OnProgressChanged += UpdateShotDisplay;
        }

        UpdateShotDisplay();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (cameraPickup == null)
            {
                return;
            }

            if (!cameraPickup.IsHeld)
            {
                return;
            }

            TakePicture();
        }
    }
    private void OnDestroy()
    {
        if (combatProgress != null)
        {
            combatProgress.OnProgressChanged -= UpdateShotDisplay;
        }
    }

    public void TakePicture()
    {
        if (cameraPickup == null || !cameraPickup.IsHeld)
            return;

        if (takingPicture)
            return;

        if (NumShotsRemaining <= 0)
        {
            UpdateShotDisplay();
            return;
        }

        NumShotsRemaining--;

        UpdateShotDisplay();
        StartCoroutine(CapturePhoto());
    }


    private void DetectGhosts()
    {
        DetectedGhost = null;

        if (linkedCamera == null)
        {
            return;
        }

        GameObject[] ghosts =
            GameObject.FindGameObjectsWithTag("Ghost");

        foreach (GameObject ghost in ghosts)
        {
            Vector3 viewportPosition =
                linkedCamera.WorldToViewportPoint(ghost.transform.position);

            bool inFrontOfCamera = viewportPosition.z > 0f;

            bool insideCamera =
                viewportPosition.x >= 0f &&
                viewportPosition.x <= 1f &&
                viewportPosition.y >= 0f &&
                viewportPosition.y <= 1f;

            if (inFrontOfCamera && insideCamera)
            {
                DetectedGhost = ghost;
                Debug.Log("Ghost photographed!");
                return;
            }
        }

        Debug.Log("No ghost photographed!");
    }

    private void DamagePhotographedGhost()
    {
        if (DetectedGhost == null)
            return;

        GhostFollowPlayer ghostAI = DetectedGhost.GetComponent<GhostFollowPlayer>();

        if (ghostAI != null)
        {
            ghostAI.StunGhost();
        }

        if (combatProgress == null)
            return;

        GhostHealth ghostHealth =
            DetectedGhost.GetComponent<GhostHealth>();

        if (ghostHealth == null)
            return;

        float currentDamage = combatProgress.GetPhotoDamage();

        bool wouldDefeatGhost =
            currentDamage >= ghostHealth.CurrentHealth;

        if (wouldDefeatGhost &&
            combatProgress.ItemsCollected < combatProgress.ItemsNeeded)
        {
            ghostHealth.SetHealth(1f);
            return;
        }

        ghostHealth.TakeDamage(currentDamage);

        Debug.Log("Ghost damaged for " + currentDamage + "!");
    }


    private IEnumerator CapturePhoto()
    {
        takingPicture = true;

        yield return new WaitForEndOfFrame();

        DetectGhosts();

        bool ghostPhotographed = DetectedGhost != null;

        DamagePhotographedGhost();

        RenderTexture previousRT = RenderTexture.active;
        RenderTexture.active = cameraRT;

        LastImage = new Texture2D(cameraRT.width,cameraRT.height,TextureFormat.RGB24,false);

        LastImage.ReadPixels(new Rect(0, 0, cameraRT.width, cameraRT.height),0,0);

        LastImage.Apply();

        RenderTexture.active = previousRT;

        if (photoGallery != null)
        {
            photoGallery.AddPhoto(LastImage, ghostPhotographed);
        }

        lastTakenImage.texture = LastImage;

        liveDisplayImage.gameObject.SetActive(false);
        lastTakenImage.gameObject.SetActive(true);

        yield return new WaitForSeconds(showLastImageFor);

        lastTakenImage.gameObject.SetActive(false);
        liveDisplayImage.gameObject.SetActive(true);

        takingPicture = false;
    }
    public void RefillShots()
    {
        NumShotsRemaining = NumShotsAvailable;

        UpdateShotDisplay();

        Debug.Log("Film collected! Camera shots refilled!");
    }

    private void UpdateShotDisplay()
    {
        if (ShotsRemainingDisplay != null)
        {
            int shotsUsed = NumShotsAvailable - NumShotsRemaining;

            int itemsCollected = combatProgress != null ? combatProgress.ItemsCollected : 0;

            int itemsNeeded = combatProgress != null ? combatProgress.ItemsNeeded : 3;

            ShotsRemainingDisplay.text =
                $"Shots: {shotsUsed}/{NumShotsAvailable}  |  Key Items: {itemsCollected}/{itemsNeeded}";
        }
    }
}
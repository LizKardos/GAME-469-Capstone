using UnityEngine;

public class GalleryToggle : MonoBehaviour
{
    [SerializeField] private GameObject gallery;

    private void Start()
    {
        if (gallery != null)
        {
            gallery.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (gallery != null)
            {
                gallery.SetActive(!gallery.activeSelf);
            }
        }
    }
}
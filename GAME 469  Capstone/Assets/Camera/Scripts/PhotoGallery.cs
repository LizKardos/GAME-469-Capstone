using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PhotoGallery : MonoBehaviour
{
    [Header("Gallery")]
    [SerializeField] private Transform photoContainer;
    [SerializeField] private RawImage photoPrefab;

    private List<Texture2D> photos = new List<Texture2D>();

    public void AddPhoto(Texture2D photo, bool ghostPhotographed)
    {
        if (photo == null)
            return;

        photos.Add(photo);

        RawImage thumbnail = Instantiate(
            photoPrefab,
            photoContainer
        );

        thumbnail.texture = photo;
        thumbnail.gameObject.SetActive(true);

        TMP_Text statusText =
            thumbnail.GetComponentInChildren<TMP_Text>(true);

        if (statusText != null)
        {
            if (ghostPhotographed)
            {
                statusText.text = "GHOST DETECTED";
                statusText.color = Color.green;
            }
            else
            {
                statusText.text = "NO GHOST";
                statusText.color = Color.red;
            }
        }
    }
}
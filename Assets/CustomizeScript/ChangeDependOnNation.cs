using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeDependOnNation : MonoBehaviour
{
    [SerializeField] Image targetImage;
    [SerializeField] List<Sprite> nationSprites;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable() 
    {
        if(nationSprites[Settings.playerNationId] != null)
        targetImage.sprite = nationSprites[Settings.playerNationId];
    }
}

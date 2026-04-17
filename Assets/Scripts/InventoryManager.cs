using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public RectTransform rect;
    public GameObject menu;

    float minWidth = 200f;
    float maxWidth = 600f;

    float minHeight = 120f;
    float maxHeight = 630f;

    float actualWidth;
    float actualHeight;

    public Slider widthSlid;
    public Slider heightSlid;
    private void Start()
    {
        actualWidth = rect.sizeDelta.x; 
        actualHeight = rect.sizeDelta.y;
        widthSlid.value = actualWidth;
        heightSlid.value = actualHeight;

    }
    private void Update()
    {
        if (Input.GetButtonDown("Inventory"))
        {
            menu.SetActive(true);
        }
    }


    public void CloseInventory()
    {
        menu.SetActive(false);
    }

    public void OnSliderHorizontal(float value)
    {
        actualWidth = value;
        ApplyRect();
    }

    public void OnSliderVertical(float value)
    {
        actualHeight = value;
        ApplyRect();
    }

    void ApplyRect()
    {
        actualWidth = Mathf.Clamp(actualWidth, minWidth, maxWidth);
        actualHeight = Mathf.Clamp(actualHeight, minHeight, maxHeight);
        widthSlid.value = actualWidth;
        heightSlid.value = actualHeight;
        rect.sizeDelta = new Vector2(actualWidth, actualHeight);
    }
}

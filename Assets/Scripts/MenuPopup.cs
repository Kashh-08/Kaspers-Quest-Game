using UnityEngine;

public class MenuPopup : MonoBehaviour
{
     public GameObject popupPanel;

    public void TogglePopup()
    {
        popupPanel.SetActive(!popupPanel.activeSelf);
    }

    public void ClosePopup()
    {
        popupPanel.SetActive(false);
    }
}

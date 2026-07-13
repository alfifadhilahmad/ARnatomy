using UnityEngine;

public class PanelSwitchBrain : MonoBehaviour
{
    public GameObject panelDeskripsi;
    public GameObject panelFungsi;

    void Start()
    {
        panelDeskripsi.SetActive(true);
        panelFungsi.SetActive(false);
    }

    public void KeFungsi()
    {
        panelDeskripsi.SetActive(false);
        panelFungsi.SetActive(true);
    }

    public void KeDeskripsi()
    {
        panelDeskripsi.SetActive(true);
        panelFungsi.SetActive(false);
    }
}
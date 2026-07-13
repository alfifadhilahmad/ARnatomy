using UnityEngine;
using Vuforia;

public class PanelSWITCH1 : MonoBehaviour
{
    public GameObject panelDeskripsi;
    public GameObject panelFungsi;
    public GameObject objekTidakTerdeteksi;
    public ObserverBehaviour imageTarget;

    private float waktuKedip = 0.6f;
    private float timer = 0f;
    private bool tampil = true;

    void Start()
    {
        panelDeskripsi.SetActive(false);
        panelFungsi.SetActive(false);
        objekTidakTerdeteksi.SetActive(true);
    }

    void Update()
    {
        if (imageTarget != null && imageTarget.TargetStatus.Status == Status.TRACKED)
        {
            objekTidakTerdeteksi.SetActive(false);
            if (!panelFungsi.activeSelf)
            {
                panelDeskripsi.SetActive(true);
            }
        }
        else
        {
            panelDeskripsi.SetActive(false);
            panelFungsi.SetActive(false);

            // Animasi kedip
            timer += Time.deltaTime;
            if (timer >= waktuKedip)
            {
                tampil = !tampil;
                objekTidakTerdeteksi.SetActive(tampil);
                timer = 0f;
            }
        }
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
using UnityEngine;
using UnityEngine.UI;
using Vuforia;

public class ScanEffect : MonoBehaviour
{
    public RectTransform garisScan;
    public GameObject panelScan;
    public GameObject objekTidakTerdeteksi;
    public ObserverBehaviour imagetargetJantung;
    public ObserverBehaviour imagetargetParu;
    public ObserverBehaviour imagetargetOtak;
    public float kecepatan = 200f;

    private float batasAtas = 180f;
    private float batasBawah = -180f;
    private bool gerakTurun = true;

    private float waktuKedip = 0.6f;
    private float timer = 0f;
    private bool tampil = true;

    void Start()
    {
        panelScan.SetActive(true);
        objekTidakTerdeteksi.SetActive(true);
    }

    bool AdaYangTerdeteksi()
    {
        if (imagetargetJantung != null && imagetargetJantung.TargetStatus.Status == Status.TRACKED) return true;
        if (imagetargetParu != null && imagetargetParu.TargetStatus.Status == Status.TRACKED) return true;
        if (imagetargetOtak != null && imagetargetOtak.TargetStatus.Status == Status.TRACKED) return true;
        return false;
    }

    void Update()
    {
        if (AdaYangTerdeteksi())
        {
            panelScan.SetActive(false);
            objekTidakTerdeteksi.SetActive(false);
            return;
        }
        else
        {
            panelScan.SetActive(true);

            timer += Time.deltaTime;
            if (timer >= waktuKedip)
            {
                tampil = !tampil;
                objekTidakTerdeteksi.SetActive(tampil);
                timer = 0f;
            }
        }

        if (gerakTurun)
        {
            garisScan.anchoredPosition += new Vector2(0, -kecepatan * Time.deltaTime);
            if (garisScan.anchoredPosition.y <= batasBawah)
                gerakTurun = false;
        }
        else
        {
            garisScan.anchoredPosition += new Vector2(0, kecepatan * Time.deltaTime);
            if (garisScan.anchoredPosition.y >= batasAtas)
                gerakTurun = true;
        }
    }
}
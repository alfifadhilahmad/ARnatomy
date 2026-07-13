using UnityEngine;

public class AutoRotateOtak : MonoBehaviour
{
    public float autoRotasiPerDetik = 30f;
    public float sensitifitasJari = 0.3f;

    private bool sedangDisentuh = false;
    private Vector2 posisiJariSebelumnya;

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch jari = Input.GetTouch(0);

            if (jari.phase == TouchPhase.Began)
            {
                sedangDisentuh = true;
                posisiJariSebelumnya = jari.position;
            }
            else if (jari.phase == TouchPhase.Moved && sedangDisentuh)
            {
                float deltaX = jari.position.x - posisiJariSebelumnya.x;
                transform.Rotate(0, -deltaX * sensitifitasJari, 0);
                posisiJariSebelumnya = jari.position;
            }
            else if (jari.phase == TouchPhase.Ended)
            {
                sedangDisentuh = false;
            }
        }
        else
        {
            // Auto rotate kalau tidak disentuh
            transform.Rotate(0, 0, autoRotasiPerDetik * Time.deltaTime);
        }
    }
}
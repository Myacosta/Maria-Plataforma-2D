using UnityEngine;

public class BombaMata : MonoBehaviour
{
    public GameObject painelGameOver;
    public AudioClip somBomba;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            if (somBomba != null)
            {
                AudioSource.PlayClipAtPoint(
                    somBomba,
                    Camera.main.transform.position,
                    0.8f
                );
            }

            outro.gameObject.SetActive(false);
            painelGameOver.SetActive(true);
        }
    }
}
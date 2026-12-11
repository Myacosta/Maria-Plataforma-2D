using UnityEngine;

public class Moeda : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() != null)
        {
            FindObjectOfType<GerenciadorMoedas>().AdicionarMoeda();
            Destroy(gameObject);
        }
    }
}
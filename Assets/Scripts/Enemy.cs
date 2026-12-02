using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private GameObject gameOverText;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player hit by enemy! Game over!");
            gameOverText.SetActive(true);

            collision.gameObject.SetActive(false);

        }


    }

}

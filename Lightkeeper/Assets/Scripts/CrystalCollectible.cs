using UnityEngine;

public class CrystalCollectible : MonoBehaviour
{
    public GameObject pickupEffectPrefab;
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            if (pickupEffectPrefab != null)
            {
                GameObject fx = Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
                Destroy(fx, 1f);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPickup();
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectCrystal();
            }

            Destroy(gameObject);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalFeedReceiver : MonoBehaviour
{
    public AudioSource animalSound;
    public GameObject eatEffect; // opsional (partikel / animasi)

    private bool hasEaten = false;

    void OnTriggerEnter(Collider other)
    {
        if (hasEaten) return;

        if (other.CompareTag("Food"))
        {
            hasEaten = true;

            // Mainkan suara hewan
            animalSound.Play();

            // Efek makan (opsional)
            if (eatEffect != null)
                eatEffect.SetActive(true);

            // Hancurkan makanan
            Destroy(other.gameObject);

            // Reset biar bisa makan lagi (opsional)
            Invoke(nameof(ResetEat), 5f);
        }
    }

    void ResetEat()
    {
        hasEaten = false;
        if (eatEffect != null)
            eatEffect.SetActive(false);
    }
}
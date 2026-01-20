using System.Collections;
using UnityEngine;
using TMPro;

public class NPCDialogHoverAuto : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI dialogText;

    [Header("Dialog")]
    [TextArea]
    public string[] dialogs = new string[]
    {
        "Halo! Selamat datang di dunia Satwaku.",
        "Di sini kamu bisa mengenal berbagai satwa endemik Indonesia secara interaktif.",
        "Arahkan controller ke objek di sekitarmu untuk mulai belajar. Selamat menjelajah!"
    };

    public float typingSpeed = 0.05f;
    public float delayNextDialog = 1.5f;

    private int dialogIndex = 0;
    private bool isRunning = false;

    // DIPANGGIL SAAT HOVER MASUK
    public void OnHoverEnter()
    {
        if (isRunning) return;

        isRunning = true;
        dialogIndex = 0;
        StopAllCoroutines();
        StartCoroutine(DialogSequence());
    }

    // OPSIONAL: SAAT HOVER KELUAR
    public void OnHoverExit()
    {
        StopAllCoroutines();
        dialogText.text = "";
        isRunning = false;
    }

    IEnumerator DialogSequence()
    {
        while (dialogIndex < dialogs.Length)
        {
            dialogText.text = "";

            // Animasi ngetik (typewriter)
            foreach (char huruf in dialogs[dialogIndex])
            {
                dialogText.text += huruf;
                yield return new WaitForSeconds(typingSpeed);
            }

            // Jeda sebelum dialog berikutnya
            yield return new WaitForSeconds(delayNextDialog);
            dialogIndex++;
        }

        // Dialog selesai
        dialogText.text = "";
        isRunning = false;
    }
}

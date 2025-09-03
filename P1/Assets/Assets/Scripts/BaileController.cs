using UnityEngine;

public class BaileController : MonoBehaviour
{
    // Array de animaciones y audios
    [SerializeField] private Animator[] animators;
    [SerializeField] private AudioClip[] audios;
    // Controlador de audio
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GameObject[] characters;
    public int indexCharacter = 0;

    [SerializeField] private bool Baile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.Stop();

            for (int i = 0; i < characters.Length; i++)
            {
                characters[i].SetActive(false);
            }

            if (indexCharacter < characters.Length - 1)
            {
                indexCharacter++;
            }
            else
            {
                indexCharacter = 0;
            }

            characters[indexCharacter].SetActive(true);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            Baile = true;
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            Baile = false;
        }
        
        if (Baile == true)
        {
            animators[indexCharacter].SetBool("Baile", true);
            audioSource.clip = audios[indexCharacter];
            if (!audioSource.isPlaying)
                audioSource.Play();
        }else
        {
            animators[indexCharacter].SetBool("Baile", false);
            audioSource.Stop();
        }
    }
}

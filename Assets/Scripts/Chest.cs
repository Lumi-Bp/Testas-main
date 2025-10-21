using System.Collections;
using UnityEngine;
using TMPro;

public class Chest : MonoBehaviour
{
    public float disappearTime = 1f;
    public float respawnTime = 3f;
    public TextMeshProUGUI scoreText;


    private Vector3 originalPosition;
    private bool isRespawning = false;
    private SpriteRenderer sr;
    private Collider2D col;
    private AudioSource audioSource;
    private int score;
    private void Start()
    {
        score = 0;
        originalPosition = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isRespawning)
        {
            audioSource.Play();
            StartCoroutine(HideAndRespawn());
            score+= score+1+ int.Parse(scoreText.text);
            scoreText.text = (score).ToString();
        }
    }

    private IEnumerator HideAndRespawn()
    {
        isRespawning = true;
        yield return new WaitForSeconds(disappearTime);
        sr.enabled = false;
        col.enabled = false;
        yield return new WaitForSeconds(respawnTime);
        sr.enabled = true;
        col.enabled = true;
        transform.position = originalPosition;
        isRespawning = false;
    }
}

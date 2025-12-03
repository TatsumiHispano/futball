using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
   private Rigidbody playerRb;
    public float speed = 30f;

    private GameObject focalPoint;

    public bool hasPowerup;
    public GameObject powerupIndicator;
    public int powerUpDuration = 5;

    public float normalStrength = 10f;
    public float powerupStrength = 25f;


    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");

        if (focalPoint == null)
            Debug.LogError("⚠ No se encontró el objeto 'Focal Point'. Asegúrate de que existe en la escena.");
    }


    void FixedUpdate()
    {
        // Movimiento usando física (siempre en FixedUpdate)
        float verticalInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * verticalInput * speed);
    }


    void Update()
    {
        // Indicador del powerup siempre debajo del jugador
        if (powerupIndicator != null)
            powerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.SetActive(true);

            StartCoroutine(PowerupCooldown());
        }
    }


    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }


    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRb = other.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = (other.transform.position - transform.position).normalized;

            if (hasPowerup)
                enemyRb.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
            else
                enemyRb.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
        }
    }


}

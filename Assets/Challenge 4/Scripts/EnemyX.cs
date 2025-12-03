using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody enemyRb;
    private GameObject playerGoal;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();

        
        playerGoal = GameObject.Find("Player Goal");

        if (playerGoal == null)
            Debug.LogError("⚠ No se encuentra el objeto 'Player Goal'. Revisa el nombre en la escena.");
    }

    void FixedUpdate()
    {
        if (playerGoal == null) return;

        // Dirección hacia Player Goal
        Vector3 direction = (playerGoal.transform.position - transform.position).normalized;

        // Movimiento continuo
        enemyRb.AddForce(direction * speed);
    }

    private void OnCollisionEnter(Collision other)
    {
        // Si choca con Enemy Goal → destruir
        if (other.gameObject.name == "Enemy Goal")
        {
            Destroy(gameObject);
        }
        // Si choca con Player Goal → destruir
        else if (other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
        }
    }
}

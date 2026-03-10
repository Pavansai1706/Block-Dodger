using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    [SerializeField] private GameObject block;
    [SerializeField] private float maxX;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnRate;
    
     bool gameStarted = false;

    [SerializeField] private GameObject tapText;
    [SerializeField] private TextMeshProUGUI scoreText;

    int score = 0;



    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0) && !gameStarted)
        {
            StartSpawning();

            gameStarted = true;
            tapText.SetActive(false); 

        }


    }

    void StartSpawning()
    {
        InvokeRepeating("SpawnBlock", 0.5f, spawnRate); 
    }

    private void SpawnBlock()
    {
        
        Vector3 spawnPos = spawnPoint.position;

        spawnPos.x = Random.Range(-maxX, maxX);

        Instantiate(block , spawnPos, Quaternion.identity);

        score++;

        scoreText.text = score.ToString();


    }




}

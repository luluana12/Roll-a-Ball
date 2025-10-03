using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    public GameObject[] obstaclePrefabs; //reference to the obstacle prefabs
    public GameObject[] coinPrefabs; //reference to the coin prefabs
    public Transform player; //to track the player's position

    public Vector3 spawnPosition;

    public float coinChance = 0.3f; //30% chance to spawn a coin
    public float distanceBetweenObstacles = 15f; 
    public float horizonDistance = 200f; //distance ahead of the player to spawn obstacles

    // Update is called once per frame
    void Update()
    {
        //Calculate the distance between the player and the next spawn position
        float distance = Vector3.Distance(player.position, spawnPosition);

        //Check if player is within the horizon distance
        if( distance < horizonDistance)
        {
            int x = Random.Range(-3,4);
            spawnPosition = new Vector3(x,1.5f,spawnPosition.z + distanceBetweenObstacles);

            if(Random.value < coinChance)
            {
                spawnPosition.y = 0.6f; //Set the y position for coins
                GameObject coinPrefab = coinPrefabs[Random.Range(0, coinPrefabs.Length)];
                Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
            }
            else {
        
                //Randomly select an obstacle prefab
                GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
                Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
            }
            }


    }
}

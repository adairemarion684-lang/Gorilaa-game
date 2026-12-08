using UnityEngine;

public class LocalGameMode : MonoBehaviour
{
    public GameObject monsterPrefab;
    public Transform monsterSpawnPoint;

    void Start()
    {
        if (monsterPrefab && monsterSpawnPoint)
            Instantiate(monsterPrefab, monsterSpawnPoint.position, monsterSpawnPoint.rotation);
    }
}

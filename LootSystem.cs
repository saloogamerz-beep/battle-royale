
using UnityEngine;

public class LootSystem : MonoBehaviour
{
    public GameObject[] lootItems;
    public float spawnRadius = 20f;
    public int lootCount = 10;

    void Start()
    {
        SpawnLoot();
    }

    void SpawnLoot()
    {
        if (lootItems == null || lootItems.Length == 0)
            return;

        for (int i = 0; i < lootCount; i++)
        {
            int randomIndex = Random.Range(0, lootItems.Length);

            Vector3 randomPosition = transform.position +
                new Vector3(
                    Random.Range(-spawnRadius, spawnRadius),
                    0,
                    Random.Range(-spawnRadius, spawnRadius)
                );

            Instantiate(
                lootItems[randomIndex],
                randomPosition,
                Quaternion.identity
            );
        }
    }
}

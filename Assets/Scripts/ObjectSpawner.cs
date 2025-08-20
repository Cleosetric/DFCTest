using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilman
{
    public class ObjectSpawner : MonoBehaviour
    {
        [Header("Objects")]
        public List<GameObject> objectsToSpawn;
        public int poolSizePerObject = 5;

        [Header("Spawn Settings")]
        public float initialInterval = 1f;
        public float decreasePer10s = 0.15f;
        public float minInterval = 0.25f;
        public float spawnY = 5f;

        private List<GameObject> pool = new List<GameObject>();
        private float timer;
        private float currentInterval;

        void Start()
        {
            currentInterval = initialInterval;

            // Initialize pool objects e
            foreach (GameObject prefab in objectsToSpawn)
            {
                for (int i = 0; i < poolSizePerObject; i++)
                {
                    GameObject obj = Instantiate(prefab);
                    obj.SetActive(false);
                    pool.Add(obj);
                }
            }
        }

        void Update()
        {
            if (GameManager.Instance.isGameOver)
                return;

            // Reduce interval each 10 second
            int elapsed10s = Mathf.FloorToInt(TimeManager.Instance.timer / 10f);
            currentInterval = Mathf.Max(minInterval, initialInterval - elapsed10s * decreasePer10s);

            // Spawn timer
            timer += Time.deltaTime;
            if (timer >= currentInterval)
            {
                SpawnObject();
                timer = 0f;
            }
        }

        void SpawnObject()
        {
            // Pick random prefab
            int randomIndex = Random.Range(0, objectsToSpawn.Count);
            string prefabName = objectsToSpawn[randomIndex].name;

            // Find inactive object in pool
            GameObject obj = pool.Find(o => !o.activeInHierarchy && o.name.Contains(prefabName));

            if (obj != null)
            {
                float randomX = Random.Range(
                    GameManager.Instance.minBoundX,
                    GameManager.Instance.maxBoundX
                );
                obj.transform.position = new Vector3(randomX, spawnY, 0f);
                obj.SetActive(true);
            }
        }
    }
}

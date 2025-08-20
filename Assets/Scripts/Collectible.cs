using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilman
{
    public class Collectible : MonoBehaviour
    {
        public CollectibleData data;
        public float fallSpeed = 3f;
        public float despawnY = -6f;

        public void ProcessCollectible(CollectibleData data)
        {
            switch (data.type)
            {
                case CollectibleType.Score:
                    GameManager.Instance.AddScore(data.value);
                    break;

                case CollectibleType.AddLife:
                    GameManager.Instance.AddLive(data.value);
                    break;

                case CollectibleType.ReduceLife:
                    GameManager.Instance.TakeDamage(data.value);
                    break;
            }
        }

        private void Update()
        {
            // Move down every frame
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;

            // Check if below threshold
            if (transform.position.y <= despawnY)
            {
                gameObject.SetActive(false); // return to pool
            }
        }

        private void OnTriggerEnter(Collider collision)
        {
            if (collision.CompareTag("Player"))
            {
                ProcessCollectible(data);
                gameObject.SetActive(false); // return to pool
            }
        }
    }
}

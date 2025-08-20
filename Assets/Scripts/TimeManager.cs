using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilman
{
    public class TimeManager : MonoBehaviour
    {
        public static TimeManager Instance { get; private set; }

        public float timer = 0f;
        public float maxTime = 60f;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
        }

        void Update()
        {
            if (GameManager.Instance.isGameOver)
                return;

            timer += Time.deltaTime;
            Game_UI.Instance.UpdateTime(timer);

            if (timer >= maxTime)
            {
                GameManager.Instance.Victory();
            }
        }
    }
}

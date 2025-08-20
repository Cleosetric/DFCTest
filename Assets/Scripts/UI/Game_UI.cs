using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Ilman
{
    public class Game_UI : MonoBehaviour
    {
        public static Game_UI Instance { get; private set; }

        [Header("UI References")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI lifeText;
        public TextMeshProUGUI timeText;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
        }

        private void Start()
        {
            UpdateScore(GameManager.Instance.score);
            UpdateLife(GameManager.Instance.playerLife);
            UpdateTime(0);
        }

        public void UpdateScore(int newScore)
        {
            if (scoreText != null)
                scoreText.text = "Score: " + newScore;
        }

        public void UpdateLife(int newLife)
        {
            if (lifeText != null)
                lifeText.text = "Life: " + newLife;
        }

        public void UpdateTime(float currentTime)
        {
            if (timeText != null)
                timeText.text = "Time: " + Mathf.FloorToInt(currentTime).ToString();
        }
    }
}

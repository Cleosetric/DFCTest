using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ilman
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Player Stats")]
        public int playerLife = 3;
        public int score = 0;

        [Header("Game Settings")]
        public float minBoundX = -5f;
        public float maxBoundX = 5f;

        [Header("UI References")]
        public GameObject victoryPanel;
        public GameObject gameOverPanel;
        public TextMeshProUGUI victoryScore;
        public TextMeshProUGUI gameoverScore;

        [HideInInspector]
        public bool isGameOver = false;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
        }

        void Start()
        {
            victoryPanel.SetActive(false);
            gameOverPanel.SetActive(false);
        }

        public void AddScore(int amount)
        {
            if (isGameOver)
                return;

            score += amount;
            Game_UI.Instance.UpdateScore(score);
            Debug.Log("Score: " + score);
        }

        public void AddLive(int amount)
        {
            if (isGameOver)
                return;

            playerLife += amount;
            Game_UI.Instance.UpdateLife(playerLife);
            Debug.Log("Life: " + playerLife);
        }

        public void TakeDamage(int amount)
        {
            if (isGameOver)
                return;

            playerLife -= amount;
            Game_UI.Instance.UpdateLife(playerLife);
            Debug.Log("Life: " + playerLife);

            if (playerLife <= 0)
            {
                GameOver();
            }
        }

        private void GameOver()
        {
            isGameOver = true;
            gameoverScore.SetText("Final Score : " + score);
            gameOverPanel.SetActive(true);
            Debug.Log("GameOver!");
        }

        public void Victory()
        {
            isGameOver = true;
            victoryScore.SetText("Final Score : " + score);
            victoryPanel.SetActive(true);
            Debug.Log("Victory!");
        }

        public void MainMenu()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }
    }
}

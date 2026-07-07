using System;
using UnityEngine;

public class CoinBank : MonoBehaviour
{
    public static CoinBank Instance { get; private set; }

    public int Coins { get; private set; }

    public static event Action<int> OnCoinsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        EnemyHealth.OnEnemyDied += AddCoinsFromEnemy;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= AddCoinsFromEnemy;
    }

    private void AddCoinsFromEnemy(int reward, Vector3 deathPosition)
    {
        AddCoins(reward);
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;

        Coins += amount;
        OnCoinsChanged?.Invoke(Coins);

        Debug.Log("Coins added: " + amount + " | Total: " + Coins);
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0) return false;

        if (Coins < amount)
        {
            Debug.Log("Not enough coins.");
            return false;
        }

        Coins -= amount;
        OnCoinsChanged?.Invoke(Coins);

        Debug.Log("Coins spent: " + amount + " | Total: " + Coins);
        return true;
    }
}
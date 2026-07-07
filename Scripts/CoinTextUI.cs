using System.Collections;
using TMPro;
using UnityEngine;

public class CoinTextUI : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private float popScale = 1.2f;
    [SerializeField] private float popDuration = 0.1f;

    private Vector3 originalScale;
    private Coroutine popRoutine;

    private void Awake()
    {
        originalScale = coinText.transform.localScale;
    }

    private void OnEnable()
    {
        CoinBank.OnCoinsChanged += UpdateCoinText;

        if (CoinBank.Instance != null)
        {
            UpdateCoinText(CoinBank.Instance.Coins);
        }
    }

    private void OnDisable()
    {
        CoinBank.OnCoinsChanged -= UpdateCoinText;
    }

    private void UpdateCoinText(int coins)
    {
        coinText.text = coins.ToString();

        if (popRoutine != null)
        {
            StopCoroutine(popRoutine);
        }

        popRoutine = StartCoroutine(PopAnimation());
    }

    private IEnumerator PopAnimation()
    {
        coinText.transform.localScale = originalScale * popScale;

        yield return new WaitForSeconds(popDuration);

        coinText.transform.localScale = originalScale;
        popRoutine = null;
    }
}
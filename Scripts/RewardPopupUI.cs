using System.Collections;
using TMPro;
using UnityEngine;

public class RewardPopupUI : MonoBehaviour
{
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private float showTimer = 0.7f;

    private Coroutine hideRoutine;

    private void Awake()
    {
        popupText.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        EnemyHealth.OnEnemyDied += ShowRewardPopup;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= ShowRewardPopup;
    }

    private void ShowRewardPopup(int reward, Vector3 deathPosition)
    {
        popupText.text = "+" + reward;
        popupText.gameObject.SetActive(true);

        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
        }

        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showTimer);

        popupText.gameObject.SetActive(false);
        hideRoutine = null;
    }
}
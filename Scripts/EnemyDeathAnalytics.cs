using UnityEngine;

public class EnemyDeathAnalytics : MonoBehaviour
{
    private void OnEnable()
    {
        EnemyHealth.OnEnemyDied += TrackEnemyDeath;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= TrackEnemyDeath;
    }

    private void TrackEnemyDeath(int reward, Vector3 deathPosition)
    {
        Debug.Log("Enemy death tracked. Reward: " + reward + " | Position: " + deathPosition);
    }
}
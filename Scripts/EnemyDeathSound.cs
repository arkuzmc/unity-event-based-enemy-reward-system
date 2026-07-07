using UnityEngine;

public class EnemyDeathSound : MonoBehaviour
{
    private void OnEnable()
    {
        EnemyHealth.OnEnemyDied += PlayDeathSound;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= PlayDeathSound;
    }

    private void PlayDeathSound(int reward, Vector3 deathPosition)
    {
        Debug.Log("Enemy death sound played.");
    }
}
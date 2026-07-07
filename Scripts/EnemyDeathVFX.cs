using UnityEngine;

public class EnemyDeathVFX : MonoBehaviour
{
    private void OnEnable()
    {
        EnemyHealth.OnEnemyDied += PlayDeathVFX;
    }

    private void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= PlayDeathVFX;
    }

    private void PlayDeathVFX(int reward, Vector3 deathPosition)
    {
        Debug.Log("Enemy death VFX played at position: " + deathPosition);
    }
}
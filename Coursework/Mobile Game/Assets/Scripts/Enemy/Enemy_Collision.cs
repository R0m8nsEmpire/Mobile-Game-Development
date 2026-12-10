using UnityEngine;

public class Enemy_Collision : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (Missile_Spawner.instance.targetedEnemies.Contains(gameObject))
        {
            Missile_Spawner.instance.targetedEnemies.Remove(gameObject);
        }

        ProgressStore.Instance.Tracker.OnEnemyDefeated();

        //If the player hits something then disable it
        if (collision.gameObject.CompareTag("Defence"))
        {
            Wave_Manager.instance.CashToGive += 100;
        }
        if (collision.gameObject.CompareTag("Shield"))
        {
            collision.gameObject.SetActive(false);
            Wave_Manager.instance.CashToGive += 100;
            UpgradeMenu.instance.shieldDefencesActive--;
        }
        gameObject.SetActive(false);
    }
}
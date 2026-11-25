
using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    private QuestManager questManager;

    void Start()
    {
        questManager = FindFirstObjectByType<QuestManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (questManager != null)
            {
                questManager.CollectItem();
                Destroy(gameObject);
            }
        }
    }
}

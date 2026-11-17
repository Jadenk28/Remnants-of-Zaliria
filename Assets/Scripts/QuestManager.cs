
using UnityEngine;
using TMPro;

public class QuestManager : MonoBehaviour
{
    public TMP_Text questText;
    public int requiredItems = 5;

    private int collectedItems = 0;

    void Start()
    {
        UpdateQuestText();
    }

    public void CollectItem()
    {
        if (collectedItems >= requiredItems)
            return;

        collectedItems++;
        UpdateQuestText();
    }

    void UpdateQuestText()
    {
        if (questText == null)
            return;

        if (collectedItems >= requiredItems)
        {
            questText.text = "Quest Complete!";
        }
        else
        {
            questText.text = "Quest: Collect 5 Items (" +
                collectedItems + "/" + requiredItems + ")";
        }
    }
}

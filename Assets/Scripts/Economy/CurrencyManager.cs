using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public int startingGold = 50;
    public int currentGold;

    private void Start()
    {
        currentGold = startingGold;
        Debug.Log("Gold: " + currentGold);
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        Debug.Log("Gold: " + currentGold);
    }

    public bool SpendGold(int amount)
    {
        if (currentGold < amount)
        {
            return false;
        }

        currentGold -= amount;
        Debug.Log("Gold: " + currentGold);
        return true;
    }
}

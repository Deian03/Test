using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public int currentCoins = 0;

    public void AddCoins(int amount)
    {
        currentCoins += amount;
        Debug.Log($"Bănuți colectați! Total: {currentCoins}");
    }

    public bool SpendCoins(int amount)
    {
        if (currentCoins >= amount)
        {
            currentCoins -= amount;
            return true;
        }
        return false;
    }
}
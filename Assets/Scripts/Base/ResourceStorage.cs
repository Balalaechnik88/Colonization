using UnityEngine;

public class ResourceStorage : MonoBehaviour
{
    public int Count { get; private set; }

    public void RegisterDelivery()
    {
        Count++;
    }

    public bool TrySpend(int amount)
    {
        if (Count >= amount)
        {
            Count -= amount;
            return true;
        }

        return false;
    }
}
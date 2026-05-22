using UnityEngine;

public class ResourceStorage : MonoBehaviour
{
    private int _count;

    public int Count => _count;

    public void RegisterDelivery()
    {
        _count++;
    }

    public bool TrySpend(int amount)
    {
        if (_count >= amount)
        {
            _count -= amount;
            return true;
        }

        return false;
    }
}
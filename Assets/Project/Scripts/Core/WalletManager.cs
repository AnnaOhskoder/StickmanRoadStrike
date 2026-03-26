using System;
using UnityEngine;

public class WalletManager
{
    public event Action<int> OnMoneyChanged;
    public int CurrentMoney { get; private set; }

    public void AddMoney(int amount)
    {
        this.CurrentMoney += amount;
        this.OnMoneyChanged?.Invoke(this.CurrentMoney);
        Debug.Log($"Money added! Total: {this.CurrentMoney}");
    }
}
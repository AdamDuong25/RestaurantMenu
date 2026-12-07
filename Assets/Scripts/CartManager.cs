using System;
using System.Collections.Generic;
using UnityEngine;

public class CartManager : MonoBehaviour
{
  public class CartEntry
	{
		public MenuItem Item { get; }
		public int Quantity { get; }

		public CartEntry(MenuItem item, int quantity)
		{
			Item = item;
			Quantity = quantity;
		}
	}

	private readonly Dictionary<int, CartEntry> entries = new Dictionary<int, CartEntry>();

	public IEnumerable<CartEntry> Entries => entries.Values;

	public event Action CartChanged;

	public int GetQuantity(MenuItem item)
	{
		if (item == null) return 0;

		return entries.TryGetValue(item.ID, out CartEntry entry) ? entry.Quantity : 0;
	}

	public void ChangeQuantity(MenuItem item, int change)
	{
		if (item == null) return;

		int currentQuantity = GetQuantity(item);
		int newQuantity = Mathf.Clamp(currentQuantity + change, 0, 100);

		if (newQuantity == currentQuantity) return;

		if (newQuantity == 0) entries.Remove(item.ID);
		else entries[item.ID] = new CartEntry(item, newQuantity);

		CartChanged?.Invoke();
	}
}

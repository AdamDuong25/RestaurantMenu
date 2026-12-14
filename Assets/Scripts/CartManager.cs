using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // For the Checkout Button

public class CartManager : MonoBehaviour
{
	[SerializeField] private Button checkoutButton;
	[SerializeField] private GameObject thanksPanel;
	[SerializeField] private TextMeshProUGUI cartItemsText;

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

	public void ClearCart()
	{
		if (entries.Count == 0) return; // Guards the button.
		entries.Clear();
		CartChanged?.Invoke();

		// This is a temporary "Thanks Panel" display after clearing the cart.
		StartCoroutine(EnableThanksPanel());
	}

	// These methods will update the cartItemsText UI element to reflect the current state of the cart.
	// These methods were suggested by ChatGPT.
	private void OnEnable()
	{
		CartChanged += RefreshCartText;
		RefreshCartText();
	}

	private void OnDisable() { CartChanged -= RefreshCartText; }

	private void RefreshCartText()
	{
		RefreshCheckoutButton();

		if (cartItemsText == null) return;

		if (entries.Count == 0)
		{
			cartItemsText.text = "Ostoskori on tyhjä.";
			return;
		}

		StringBuilder text = new StringBuilder();
		
		int totalCents = 0;
		foreach (CartEntry entry in entries.Values.OrderBy(entry => entry.Item.productName, StringComparer.CurrentCultureIgnoreCase)) // Sort entries by product name, case-insensitive.
		{
			int unitPriceCents = Mathf.RoundToInt(entry.Item.price * 100f);
			int subtotalCents = unitPriceCents * entry.Quantity;
			totalCents += subtotalCents;

			text.Append(entry.Item.productName)
				.Append(" x ")
				.Append(entry.Quantity)
				.Append(" = ")
				.Append(FormatPrice(subtotalCents))
				.AppendLine(" €");
		}

		text.AppendLine("--------------------------------------------------");
		text.AppendLine();
		text.Append("Yhteensä: ")
			.Append(FormatPrice(totalCents))
			.Append(" €");

		// Because a StringBuilder instance is a reference type,
		// "text" stores a reference to the text buffer rather than the text itself.
		// Call text.ToString() to produce the final string.
		cartItemsText.text = text.ToString();
	}

	private void RefreshCheckoutButton()
	{
		if (checkoutButton != null)
			checkoutButton.interactable = entries.Count > 0;
	}

	private static string FormatPrice(int cents)
	{
		return ((decimal)cents / 100m).ToString("0.00");
	}
	// End of cart text update methods.

	private System.Collections.IEnumerator EnableThanksPanel()
	{
		if (thanksPanel != null)
		{
			thanksPanel.SetActive(true);
			yield return new WaitForSeconds(2f); // Show the panel for 2 seconds.
			thanksPanel.SetActive(false);
		}
	}
}

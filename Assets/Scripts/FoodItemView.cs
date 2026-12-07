using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FoodItemView : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI foodName;
  [SerializeField] private TextMeshProUGUI foodDescText;
  [SerializeField] private TextMeshProUGUI foodPrice;
  [SerializeField] private Image foodImage;

  [SerializeField] private TextMeshProUGUI itemAmount;
  private MenuItem currentItem;
  private CartManager cartManager;

  public void Bind(MenuItem item, CartManager cart)
  {
    if (item == null || cart == null) return;

    if (cartManager != null) cartManager.CartChanged -= RefreshAmount;

    currentItem = item;
    cartManager = cart;

    foodName.text = item.productName;
    foodDescText.text = item.description;
    foodPrice.text = item.price.ToString("0.00") + " €";
    foodImage.sprite = item.image;

    cartManager.CartChanged += RefreshAmount;
    RefreshAmount();
  }

  public void IncreaseAmount()
  {
    if (cartManager != null) cartManager.ChangeQuantity(currentItem, 1);
  }

  public void DecreaseAmount()
  {
    if (cartManager != null) cartManager.ChangeQuantity(currentItem, -1);
  }

  private void RefreshAmount()
  {
    if (itemAmount != null && cartManager != null) itemAmount.text = cartManager.GetQuantity(currentItem).ToString();
  }

  private void OnDestroy()
  {
    if (cartManager != null) cartManager.CartChanged -= RefreshAmount;
  }
}

using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FoodItemView : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI foodName;
  [SerializeField] private TextMeshProUGUI foodDescText;
  [SerializeField] private TextMeshProUGUI foodPrice;
  [SerializeField] private Image foodImage;

  public void Bind(MenuItem item)
  {
    if (item == null) return;

    foodName.text = item.productName;
    foodDescText.text = item.description;
    foodPrice.text = item.price.ToString("0.00") + " €";
    foodImage.sprite = item.image;
  }
}

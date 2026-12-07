using System.Collections.Generic;
using UnityEngine;

public class MenuList : MonoBehaviour
{
  public GameObject prefabFoodItem;
  public Transform transformFoodGroup;
  public List<MenuItem> menuItems;
  private readonly Dictionary<MenuItem, GameObject> foodItems = new Dictionary<MenuItem, GameObject>();

  void Start()
  {
    ShowCategory(null);
  }

  public void ShowCategory(string category)
  {
    if (prefabFoodItem == null || transformFoodGroup == null || menuItems == null) return;

    CartManager cartManager = GetComponent<CartManager>();
    if (cartManager == null)
    {
      Debug.LogError("CartManager missing on Script Manager.", this);
      return;
    }

    foreach (GameObject foodItem in foodItems.Values)
    {
      if (foodItem != null) foodItem.SetActive(false);
    }

    foreach (MenuItem item in menuItems)
    {
      // Check if the item should be displayed based on the category filter.
      if (item == null || (category != null && !string.Equals(item.category?.Trim(), category, System.StringComparison.OrdinalIgnoreCase))) continue;
      
      // Skip items that don't match the category filter.
      if (foodItems.TryGetValue(item, out GameObject existing) && existing != null)
      {
        existing.SetActive(true);
        continue;
      }

      // Instantiate a new food item if it doesn't already exist.
      GameObject go = Instantiate(prefabFoodItem, transformFoodGroup);
      FoodItemView view = go.GetComponent<FoodItemView>();
      if (view != null) view.Bind(item, cartManager);
      else Debug.LogWarning("FoodItemView missing on prefabFoodItem.", go);
      foodItems[item] = go;
    }
  }
}

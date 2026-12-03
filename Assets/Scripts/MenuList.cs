using System.Collections.Generic;
using UnityEngine;

public class MenuList : MonoBehaviour
{
  public GameObject prefabFoodItem;
  public Transform transformFoodGroup;
  public List<MenuItem> menuItems;

  void Start()
  {
		if (prefabFoodItem == null || transformFoodGroup == null || menuItems == null) return;

    foreach (MenuItem item in menuItems)
    {
      GameObject go = Instantiate(prefabFoodItem, transformFoodGroup);

      FoodItemView view = go.GetComponent<FoodItemView>();
      if (view != null) view.Bind(item);
      else Debug.LogWarning("FoodItemView missing on prefabFoodItem.", go);
    }
  }
}

using System.Collections.Generic;
using UnityEngine;

public class MenuList : MonoBehaviour
{
    public GameObject prefabFoodItem;
    public Transform transformFoodGroup;
    public List<MenuItem> menuItems;

    void Start()
    {
        foreach (MenuItem item in menuItems)
        {
            GameObject foodItem = Instantiate(prefabFoodItem, transformFoodGroup);
        }
    }
}

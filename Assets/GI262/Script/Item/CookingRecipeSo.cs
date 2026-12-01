using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CookingRecipeSo", menuName = "Scriptable Objects/Cooking Recipe")]
public class CookingRecipeSo : ScriptableObject
{
    [SerializeField] SerializedDictionary<ItemSo, int> Ingredient;
    [SerializeField] ItemSo Product;

    public IReadOnlyDictionary<ItemSo, int> GetIngredients() => Ingredient;
    public ItemSo GetProduct() => Product;
    
}

using System.Collections.Generic;
using UnityEngine;

public class TrashBin : MonoBehaviour,IInteractable
{
    [SerializeField] private SpriteRenderer ItemSpriteRenderer;
    
    private readonly List<ItemSo> _containingItem = new();
    
    #region Engine Lifecycle
    void Awake()
    {
        RefreshLastItemSprite();
    }
    #endregion
    
    public void Interact(Player interactor)
    {
        if(!interactor) return;
        if (interactor.GetHeldItem())
        {
            _containingItem.Add(interactor.GetHeldItem());
            interactor.RemoveCurrentItem();
        }
        else
        {
            if (_containingItem.Count <= 0) return;
            int lastIndex = _containingItem.Count - 1;
            interactor.TryPickUpItem(_containingItem[lastIndex]);
            _containingItem.RemoveAt(lastIndex);

        }
        RefreshLastItemSprite();
    }

    private void RefreshLastItemSprite()
    {
        if (_containingItem.Count <= 0)
        {
            ItemSpriteRenderer.sprite = null;
        }
        else
        {
            int lastIndex = _containingItem.Count - 1;
            ItemSpriteRenderer.sprite = _containingItem[lastIndex].GetItemSprite();
        }
        
    }
}

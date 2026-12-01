using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemSo ItemData;

    [Header("Component")]
    [SerializeField] private SpriteRenderer ItemSpriteRenderer;

    private bool _hasInitialized;

    public event UnityAction<ItemSo> OnItemPickedUp;
    
    #region Engine Lifecycle
    private void Awake()
    {
        InitializeItem(ItemData);
    }
    #endregion
    
    public ItemSo GetItemData() => ItemData;

    public void InitializeItem(ItemSo itemData)
    {
        if (itemData == null || _hasInitialized) return;

        ItemData = itemData;
        RefreshHeldItemSprite();
    }


    private void RefreshHeldItemSprite()
    {
        ItemSpriteRenderer.gameObject.SetActive(ItemData != null);
        ItemSpriteRenderer.sprite = ItemData?.GetItemSprite();
    }

    public void Interact(Player interactor)
    {
        if (!interactor || !ItemData) return;

        ItemSo pickedUpItem = ItemData;
        ItemSo previouslyHeldItem = interactor.GetHeldItem();
        interactor.RemoveCurrentItem();
        interactor.TryPickUpItem(pickedUpItem);

        if (previouslyHeldItem)
        {
            ItemData = previouslyHeldItem;
            RefreshHeldItemSprite();
        }
        else
        {
            Destroy(gameObject);
        }

        OnItemPickedUp?.Invoke(pickedUpItem);
    }
}

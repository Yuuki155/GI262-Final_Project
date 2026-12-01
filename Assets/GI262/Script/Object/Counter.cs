using UnityEngine;

public class Counter : MonoBehaviour, IInteractable
{
    [SerializeField] private Item ItemPrefab;
    
    private Item _containingItem;

    public bool HasItem => _containingItem != null;
    
    public void Interact(Player interactor)
    {
        if(!interactor) return;
        if (_containingItem != null)
        {
            bool isSwapping = interactor.GetHeldItem() != null;
            _containingItem.Interact(interactor);
            if (!isSwapping) _containingItem = null;
        }
        else if (interactor.GetHeldItem())
        {
            PlaceItem(interactor.GetHeldItem());
            interactor.RemoveCurrentItem();
        }
    }

    public void PlaceItem(ItemSo itemSo)
    {
        if (_containingItem != null) return;
        _containingItem = Instantiate(ItemPrefab, transform.position, transform.rotation);
        _containingItem.InitializeItem(itemSo);
    }
}

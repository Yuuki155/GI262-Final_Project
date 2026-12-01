using UnityEngine;

public class Counter : MonoBehaviour, IInteractable
{
    [SerializeField] private Item ItemPrefab;
    
    private Item _containingItem;

    public bool HasItem => _containingItem != null;
    
    public void Interact(Player interactor)
    {
        if(!interactor) return;
        if (interactor.GetHeldItem())
        {
            if (_containingItem != null) return;
            PlaceItem(interactor.GetHeldItem());
            interactor.RemoveCurrentItem();
            
        }
        else
        {
            if (_containingItem == null) return;
            _containingItem.Interact(interactor);
            _containingItem = null;
        }
    }

    public void PlaceItem(ItemSo itemSo)
    {
        if (_containingItem != null) return;
        _containingItem = Instantiate(ItemPrefab, transform.position, transform.rotation);
        _containingItem.InitializeItem(itemSo);
    }
}

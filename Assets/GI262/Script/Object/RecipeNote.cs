using UnityEngine;
using UnityEngine.InputSystem;

public class RecipeNote : MonoBehaviour
{
    [SerializeField] private GameObject recipeBookRoot;

    private bool _isOpen = false;

    private void Start()
    {
        if (recipeBookRoot != null)
            recipeBookRoot.SetActive(false);
        Time.timeScale = 1f;
    }
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleBook();
        }
    }

    public void ToggleBook()
    {
        if (_isOpen)
            CloseBook();
        else
            OpenBook();
    }

    public void OpenBook()
    {
        if (recipeBookRoot == null) return;

        _isOpen = true;
        recipeBookRoot.SetActive(true);
        Time.timeScale = 0f;
    }
    public void CloseBook()
    {
        if (recipeBookRoot == null) return;
        
        _isOpen = false;
        recipeBookRoot.SetActive(false);
        Time.timeScale = 1f;
    }
}

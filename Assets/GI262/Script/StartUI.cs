using UnityEngine;

public class StartUI : MonoBehaviour
{
    [SerializeField] private AudioSource startSource;
    [SerializeField] private GameObject startUI;
    void Awake()
    {
        Time.timeScale = 0f;
        startUI.SetActive(true);
    }
    void Start()
    {
        Time.timeScale = 0f;
    }
    public void CloseStartUI()
    {
        Time.timeScale = 1f;
        startUI.SetActive(false);
        startSource.Play();
    }
}

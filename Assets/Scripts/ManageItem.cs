using UnityEngine;

public class ManageItem : MonoBehaviour
{
    [SerializeField] private GameObject[] itemPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        itemPrefab = GameObject.FindGameObjectsWithTag("Coin");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            foreach (var item in itemPrefab)
            {
                item.SetActive(false);
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            foreach (var item in itemPrefab)
            {
                item.SetActive(true);
            }
        }
        else if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log(itemPrefab.Length);

        }
    }
}

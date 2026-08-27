using UnityEngine;
using Sirenix.OdinInspector;

public class ChestSpawner : MonoBehaviour
{
    [FoldoutGroup("ChestSpawner Settings")]
    [SerializeField]
    private GameObject chestPrefab;

    private void Start()
    {
        Instantiate(chestPrefab, transform.position, Quaternion.identity);
    }
}
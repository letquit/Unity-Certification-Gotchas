using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;

public class Chest : MonoBehaviour
{
    [FoldoutGroup("Chest Settings")]
    [SerializeField]
    private GameObject loot;

    private void Start()
    {
        StartCoroutine(ActivateAfterDelay());
    }

    private IEnumerator ActivateAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        if (loot != null)
        {
            loot.SetActive(true);
        }
    }
}
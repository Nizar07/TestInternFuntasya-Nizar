using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class WinWriting : MonoBehaviour
{
    public List<GameObject> writings;

    void Start()
    {
        GameEvents.ShowWinWriting += ShowWinWriting;
    }

    private void OnDisable()
    {
        GameEvents.ShowWinWriting -= ShowWinWriting;
    }

    private void ShowWinWriting()
    {
        var index = UnityEngine.Random.Range(0, writings.Count);
        writings[index].SetActive(true);
    }
}
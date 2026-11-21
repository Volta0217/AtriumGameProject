using System;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public List<Pool> pools;
    public Dictionary<string, Queue<GameObject>> poolDictionary;
    public static PoolManager instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
        foreach (Pool pool in pools)
        {
            GameObject parentObj = Instantiate(new GameObject(pool.name));   
            Queue<GameObject> goQueue = new Queue<GameObject>();
            for (int i = 0; i < pool.size; i++)
            {
                GameObject poolItem = Instantiate(pool.prefab,parentObj.transform);
                poolItem.SetActive(false);
                goQueue.Enqueue(poolItem);
            }
            poolDictionary.Add(pool.name, goQueue);
        }
    }

    public GameObject getItemFromPool(string Name,Vector3 Position,Quaternion Rotation)
    {
        
        if (!poolDictionary.ContainsKey(Name))
        {
            Debug.LogWarning($"No pool named '{Name}'");
            return null;
        }
        GameObject item = poolDictionary[Name].Dequeue();
        item.SetActive(true);
        item.transform.position = Position;
        item.transform.rotation = Rotation;
        poolDictionary[Name].Enqueue(item);
        return item;
        
    }

}

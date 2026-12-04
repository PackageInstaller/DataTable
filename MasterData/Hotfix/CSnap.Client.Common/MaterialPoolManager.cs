using System.Collections.Generic;
using CSnap.Client;
using UnityEngine;

public class MaterialPoolManager : MonoBehaviour
{
	private static MaterialPoolManager instance;

	private Dictionary<string, Stack<Material>> materialPools = new Dictionary<string, Stack<Material>>();

	public static MaterialPoolManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<MaterialPoolManager>();
				if (instance == null)
				{
					instance = new GameObject("MaterialPoolManager").AddComponent<MaterialPoolManager>();
				}
			}
			return instance;
		}
	}

	public Material GetMaterial(string resourcePath)
	{
		if (!materialPools.TryGetValue(resourcePath, out var value))
		{
			value = new Stack<Material>();
			materialPools.set_Item(resourcePath, value);
		}
		if (value.Count > 0)
		{
			return value.Pop();
		}
		Material material = AssetFacade4Battle.LoadAsset<Material>(resourcePath);
		if (material != null)
		{
			return Object.Instantiate(material);
		}
		Debug.LogError("material is null" + resourcePath);
		return null;
	}

	public void ReturnMaterial(string resourcePath, Material material)
	{
		if (!string.IsNullOrEmpty(resourcePath))
		{
			if (!materialPools.TryGetValue(resourcePath, out var value))
			{
				value = new Stack<Material>();
				materialPools.set_Item(resourcePath, value);
			}
			value.Push(material);
		}
	}
}

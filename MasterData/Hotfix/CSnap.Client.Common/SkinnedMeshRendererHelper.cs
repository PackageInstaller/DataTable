using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class SkinnedMeshRendererHelper : MonoBehaviour
{
	[SerializeField]
	private List<SkinnedMeshRenderer> bodyMeshRenderers = new List<SkinnedMeshRenderer>();

	[SerializeField]
	private List<MaterialPathMap> bodyMaterials = new List<MaterialPathMap>();

	[NonSerialized]
	private Dictionary<string, string> dirtyMaterialMap = new Dictionary<string, string>();

	public bool TryGetBodyPartMaterial(int materialIndex, out List<Material> materials)
	{
		materials = null;
		Material[] sharedMaterials = bodyMeshRenderers.get_Item(0).sharedMaterials;
		if (materialIndex < 0 || materialIndex >= sharedMaterials.Length)
		{
			Debug.LogError($"Invalid material index: {materialIndex}");
			return false;
		}
		if (dirtyMaterialMap.ContainsKey(sharedMaterials[materialIndex].name))
		{
			return false;
		}
		materials = new List<Material>();
		materials.Add(sharedMaterials[materialIndex]);
		for (int i = 1; i < bodyMeshRenderers.Count; i++)
		{
			materials.Add(bodyMeshRenderers.get_Item(i).sharedMaterials[materialIndex]);
		}
		return true;
	}

	public void ReplaceBodyMaterial(int materialIndex, string newMaterialPath)
	{
		foreach (SkinnedMeshRenderer bodyMeshRenderer in bodyMeshRenderers)
		{
			ReplaceMaterial(bodyMeshRenderer, materialIndex, newMaterialPath, bodyMaterials);
		}
	}

	private void ReplaceMaterial(SkinnedMeshRenderer renderer, int materialIndex, string newMaterialPath, List<MaterialPathMap> originalMaterialPathMaps)
	{
		Material[] sharedMaterials = renderer.sharedMaterials;
		if (materialIndex < 0 || materialIndex >= sharedMaterials.Length)
		{
			return;
		}
		Material material = MaterialPoolManager.Instance.GetMaterial(newMaterialPath);
		string value = string.Empty;
		if (!sharedMaterials[materialIndex].name.Contains(originalMaterialPathMaps.get_Item(materialIndex).Name))
		{
			if (dirtyMaterialMap.TryGetValue(sharedMaterials[materialIndex].name, out value))
			{
			}
		}
		else
		{
			value = originalMaterialPathMaps.get_Item(materialIndex).Path;
		}
		if (!string.IsNullOrEmpty(value))
		{
			MaterialPoolManager.Instance.ReturnMaterial(value, sharedMaterials[materialIndex]);
			sharedMaterials[materialIndex] = material;
			renderer.sharedMaterials = sharedMaterials;
			if (!dirtyMaterialMap.ContainsKey(sharedMaterials[materialIndex].name))
			{
				dirtyMaterialMap.Add(sharedMaterials[materialIndex].name, newMaterialPath);
			}
		}
	}

	public void ResetToOriginalMaterials(SkinnedMeshRenderer renderer, List<MaterialPathMap> paths)
	{
		bool flag = false;
		bool flag2 = false;
		string text = string.Empty;
		Material[] sharedMaterials = renderer.sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			flag2 = false;
			foreach (string key in dirtyMaterialMap.Keys)
			{
				if (sharedMaterials[i].name.Contains(key))
				{
					flag2 = true;
					text = dirtyMaterialMap.get_Item(key);
					break;
				}
			}
			if (flag2 && !string.IsNullOrEmpty(text))
			{
				flag = true;
				MaterialPoolManager.Instance.ReturnMaterial(text, sharedMaterials[i]);
				sharedMaterials[i] = MaterialPoolManager.Instance.GetMaterial(paths.get_Item(i).Path);
			}
		}
		if (flag)
		{
			renderer.sharedMaterials = sharedMaterials;
		}
	}

	public void OnReset()
	{
		for (int i = 0; i < bodyMeshRenderers.Count; i++)
		{
			if (!(bodyMeshRenderers.get_Item(i) == null))
			{
				ResetToOriginalMaterials(bodyMeshRenderers.get_Item(i), bodyMaterials);
			}
		}
		dirtyMaterialMap.Clear();
	}

	public void OnInit()
	{
		dirtyMaterialMap.Clear();
	}
}

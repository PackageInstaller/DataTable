using System;
using System.Text.RegularExpressions;
using CSnap.Client;
using UnityEngine;

public class WeaponSkinManager
{
	public static void SetWeaponSkin(WeaponVariantPlanData data)
	{
		if (data.weaponGObj == null || data.arySubArea.Length != data.aryMaterial.Length)
		{
			Debug.LogError("Weapon Skin Manager Get Wrong Data!!");
			return;
		}
		Renderer[] componentsInChildren = data.weaponGObj.GetComponentsInChildren<Renderer>();
		string value = null;
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer is MeshRenderer)
			{
				value = Regex.Replace(renderer.GetComponent<MeshFilter>().sharedMesh.name, "_lod.*", string.Empty);
			}
			else if (renderer is SkinnedMeshRenderer)
			{
				value = Regex.Replace((renderer as SkinnedMeshRenderer).sharedMesh.name, "_lod.*", string.Empty);
			}
			else
			{
				Debug.LogError("Error Renderer Type!!");
			}
			int num = Array.IndexOf(data.arySubArea, value);
			if (num != -1)
			{
				renderer.sharedMaterial = data.aryMaterial[num];
			}
		}
	}
}

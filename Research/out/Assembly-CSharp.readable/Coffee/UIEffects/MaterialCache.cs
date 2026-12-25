using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

public class MaterialCache
{
	private class MaterialEntry
	{
		public Material material;

		public int referenceCount;

		public void Release()
		{
			if ((bool)material)
			{
				UnityEngine.Object.DestroyImmediate(material, allowDestroyingAssets: false);
			}
			material = null;
		}
	}

	private static Dictionary<Hash128, MaterialEntry> materialMap = new Dictionary<Hash128, MaterialEntry>();

	public static Material Register(Material p1, Hash128 p2, Action<Material, Graphic> p3, Graphic p4)
	{
		if (!p2.isValid)
		{
			return null;
		}
		if (!materialMap.TryGetValue(p2, out var value))
		{
			value = new MaterialEntry
			{
				material = new Material(p1)
				{
					hideFlags = HideFlags.HideAndDontSave
				}
			};
			p3(value.material, p4);
			materialMap.Add(p2, value);
		}
		value.referenceCount++;
		return value.material;
	}

	public static void Unregister(Hash128 p1)
	{
		if (p1.isValid && materialMap.TryGetValue(p1, out var value) && --value.referenceCount <= 0)
		{
			value.Release();
			materialMap.Remove(p1);
		}
	}
}

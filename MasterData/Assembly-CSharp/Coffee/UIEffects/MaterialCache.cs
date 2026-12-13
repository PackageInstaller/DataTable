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

	public static Material Register(Material _1, Hash128 _1, Action<Material, Graphic> _1, Graphic _1)
	{
		if (!_1.isValid)
		{
			return null;
		}
		if (!materialMap.TryGetValue(_1, out var value))
		{
			value = new MaterialEntry
			{
				material = new Material(_1)
				{
					hideFlags = HideFlags.HideAndDontSave
				}
			};
			_1(value.material, _1);
			materialMap.Add(_1, value);
		}
		value.referenceCount++;
		return value.material;
	}

	public static void Unregister(Hash128 _1)
	{
		if (_1.isValid && materialMap.TryGetValue(_1, out var value) && --value.referenceCount <= 0)
		{
			value.Release();
			materialMap.Remove(_1);
		}
	}
}

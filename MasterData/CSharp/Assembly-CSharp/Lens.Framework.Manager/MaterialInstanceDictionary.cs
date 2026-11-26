using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Framework.Manager;

public class MaterialInstanceDictionary<T> where T : IInstanceProperties, IClone<T>, IEquatable<T>
{
	private readonly Dictionary<T, MaterialInstanceOverride> m_overrides = new Dictionary<T, MaterialInstanceOverride>();

	public Material shared { get; private set; }

	public MaterialInstanceDictionary(Material shared)
	{
		this.shared = shared;
	}

	public Material Get(in T properties)
	{
		if (m_overrides.TryGetValue(properties, out var value))
		{
			return value.Get();
		}
		Material instance = AssetManager.Instance.NewMaterial(shared.name + " (Instance)", shared);
		Material material = properties.ApplyProperties(instance);
		if ((bool)material)
		{
			material.hideFlags |= HideFlags.HideAndDontSave;
		}
		T key = properties.Clone();
		m_overrides.set_Item(key, new MaterialInstanceOverride(material));
		return material;
	}

	public bool Release(Material instance)
	{
		foreach (KeyValuePair<T, MaterialInstanceOverride> @override in m_overrides)
		{
			MaterialInstanceOverride value = @override.Value;
			if ((object)value.instance == instance && value.Release())
			{
				AssetManager.Instance.DestroyNewAsset(instance);
				m_overrides.Remove(@override.Key);
				return true;
			}
		}
		return false;
	}

	public bool IsEmpty()
	{
		return m_overrides.Count == 0;
	}

	public void DestroyAll()
	{
		foreach (KeyValuePair<T, MaterialInstanceOverride> @override in m_overrides)
		{
			AssetManager.Instance.DestroyNewAsset(@override.Value.instance);
		}
		m_overrides.Clear();
	}
}

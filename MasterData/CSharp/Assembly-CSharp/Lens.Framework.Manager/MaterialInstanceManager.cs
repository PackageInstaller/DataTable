using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Manager;

public class MaterialInstanceManager<T> where T : IInstanceProperties, IClone<T>, IEquatable<T>
{
	private readonly Dictionary<Material, MaterialInstanceDictionary<T>> m_dicts;

	private readonly Dictionary<Material, Material> m_instanceMap;

	public MaterialInstanceManager()
	{
		m_dicts = new Dictionary<Material, MaterialInstanceDictionary<T>>();
		m_instanceMap = new Dictionary<Material, Material>();
	}

	public Material Get(Material shared, in T properties)
	{
		if (!m_dicts.TryGetValue(shared, out var value))
		{
			value = new MaterialInstanceDictionary<T>(shared);
			m_dicts.Add(shared, value);
		}
		Material material = value.Get(in properties);
		m_instanceMap.set_Item(material, shared);
		return material;
	}

	public void Release(Material instance)
	{
		if (!m_instanceMap.TryGetValue(instance, out var value))
		{
			return;
		}
		m_dicts.TryGetValue(value, out var value2);
		if (value2 != null)
		{
			if (value2.Release(instance))
			{
				m_instanceMap.Remove(instance);
			}
			if (value2.IsEmpty())
			{
				m_dicts.Remove(value);
			}
		}
	}

	public void DestroyAll()
	{
		foreach (MaterialInstanceDictionary<T> value in m_dicts.Values)
		{
			value.DestroyAll();
		}
		m_instanceMap.Clear();
		m_dicts.Clear();
	}
}

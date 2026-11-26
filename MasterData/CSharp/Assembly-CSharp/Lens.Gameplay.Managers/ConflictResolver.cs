using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine.Pool;

namespace Lens.Gameplay.Managers;

public class ConflictResolver<T, TLayer> : IConflictResolver<T, TLayer>, IClass
{
	private Dictionary<TLayer, SetterData<T, TLayer>> m_layerDict;

	public int count => m_layerDict?.Count ?? 0;

	public ConflictEnumerable<T, TLayer> conflicts => new ConflictEnumerable<T, TLayer>(m_layerDict);

	public Func<SetterData<T, TLayer>, SetterData<T, TLayer>, bool> compareFunc { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Push(SetterData<T, TLayer> data)
	{
		if (m_layerDict == null)
		{
			m_layerDict = CollectionPool<Dictionary<TLayer, SetterData<T, TLayer>>, KeyValuePair<TLayer, SetterData<T, TLayer>>>.Get();
		}
		m_layerDict.set_Item(data.layer, data);
	}

	public SetterData<T, TLayer> Pop()
	{
		if (m_layerDict == null || m_layerDict.Count == 0)
		{
			return default;
		}
		SetterData<T, TLayer> setterData = default;
		TLayer key = default;
		foreach (KeyValuePair<TLayer, SetterData<T, TLayer>> item in m_layerDict)
		{
			SetterData<T, TLayer> value = item.Value;
			if (!setterData.isValid || ComparePriority(value, setterData))
			{
				key = item.Key;
				setterData = value;
			}
		}
		m_layerDict.Remove(key);
		return setterData;
	}

	public virtual bool ComparePriority(SetterData<T, TLayer> left, SetterData<T, TLayer> right)
	{
		return compareFunc(left, right);
	}

	public bool TryGet(TLayer layer, out SetterData<T, TLayer> data)
	{
		data = default;
		if (m_layerDict != null)
		{
			return m_layerDict.TryGetValue(layer, out data);
		}
		return false;
	}

	public bool Remove(TLayer layer)
	{
		if (m_layerDict == null)
		{
			return false;
		}
		return m_layerDict.Remove(layer);
	}

	public bool Remove(TLayer layer, out SetterData<T, TLayer> s)
	{
		s = default;
		if (m_layerDict == null)
		{
			return false;
		}
		return m_layerDict.Remove(layer, out s);
	}

	public void OnReset()
	{
		if (m_layerDict != null)
		{
			CollectionPool<Dictionary<TLayer, SetterData<T, TLayer>>, KeyValuePair<TLayer, SetterData<T, TLayer>>>.Release(m_layerDict);
		}
		m_layerDict = null;
	}
}

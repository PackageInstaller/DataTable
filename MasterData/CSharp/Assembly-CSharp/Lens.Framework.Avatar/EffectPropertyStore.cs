using System;
using System.Collections.Generic;

namespace Lens.Framework.Avatar;

public class EffectPropertyStore<TKey, TSign, TPriority, TTarget, TProperty, TConfig> where TSign : Enum where TProperty : class, IEffectPropertyNode<TKey, TSign, TPriority, TTarget> where TConfig : struct, IEffectPropertyStoreConfig<TKey>
{
	public struct Enumerator
	{
		private readonly TProperty[] m_properties;

		private int m_index;

		public TProperty Current { get; private set; }

		internal Enumerator(TProperty[] properties)
		{
			m_properties = properties;
			m_index = -1;
			Current = null;
		}

		public bool MoveNext()
		{
			while (++m_index < m_properties.Length)
			{
				Current = m_properties[m_index];
				if (Current != null)
				{
					return true;
				}
			}
			Current = null;
			return false;
		}
	}

	private readonly TProperty[] m_properties;

	private TConfig m_config;

	public int length => m_properties.Length;

	public EffectPropertyStore(TConfig config)
	{
		m_config = config;
		m_properties = new TProperty[config.count];
	}

	public T GetFinal<T>(TKey key)
	{
		if (!TryGet(key, out var property))
		{
			return m_config.GetDefaultValue<T>(key);
		}
		return property.GetFinal<T>();
	}

	public T Get<T>(TKey key, TSign sign, TPriority priority)
	{
		if (!TryGet(key, out var property))
		{
			return m_config.GetDefaultValue<T>(key);
		}
		return property.Get<T>(sign, priority);
	}

	public bool Set<T>(TKey key, T value, TSign sign, TPriority priority, out TProperty changedProperty)
	{
		changedProperty = null;
		if (m_config.IsDefaultValue(key, value))
		{
			return Reset<T>(key, sign, priority, out changedProperty);
		}
		if (!GetOrCreate(key, out var property))
		{
			return false;
		}
		T final = property.GetFinal<T>();
		property.Set(value, sign, priority);
		if (!EqualityComparer<T>.Default.Equals(final, property.GetFinal<T>()))
		{
			changedProperty = property;
			return true;
		}
		return false;
	}

	public bool Reset<T>(TKey key, TSign sign, TPriority priority, out TProperty changedProperty)
	{
		changedProperty = null;
		if (!TryGet(key, out var property))
		{
			return false;
		}
		T final = property.GetFinal<T>();
		property.Reset(sign, priority);
		if (!EqualityComparer<T>.Default.Equals(final, property.GetFinal<T>()))
		{
			changedProperty = property;
			return true;
		}
		return false;
	}

	public bool GetOrCreate(TKey key, out TProperty property)
	{
		if (TryGet(key, out property))
		{
			return true;
		}
		int num = m_config.ToIndex(key);
		if ((uint)num >= (uint)m_properties.Length || !m_config.TryGetPropertyType(key, out var propertyType))
		{
			property = null;
			return false;
		}
		property = ClassManager.Get(propertyType) as TProperty;
		if (property == null)
		{
			return false;
		}
		m_properties[num] = property;
		return true;
	}

	public bool TryGet(TKey key, out TProperty property)
	{
		int index = m_config.ToIndex(key);
		return TryGetAt(index, out property);
	}

	public bool TryGetAt(int index, out TProperty property)
	{
		if ((uint)index < (uint)m_properties.Length)
		{
			property = m_properties[index];
			return property != null;
		}
		property = null;
		return false;
	}

	public void ReleaseAt(int index)
	{
		if (TryGetAt(index, out var property))
		{
			m_properties[index] = null;
			ReleaseProperty(property);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_properties);
	}

	private static void ReleaseProperty(TProperty property)
	{
		if (property is IClass obj)
		{
			ClassManager.Free(obj);
		}
	}
}

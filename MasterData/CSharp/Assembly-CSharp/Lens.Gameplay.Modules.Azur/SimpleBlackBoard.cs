using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public class SimpleBlackBoard
{
	private Dictionary<Type, SubBlackBoard> m_subBlackBoards = new Dictionary<Type, SubBlackBoard>();

	public void SetValue<T>(string name, T value)
	{
		if (!m_subBlackBoards.TryGetValue(typeof(T), out var value2))
		{
			value2 = new SubBlackBoard<T>();
			m_subBlackBoards.set_Item(typeof(T), value2);
		}
		(value2 as SubBlackBoard<T>).SetValue(name, value);
	}

	public T GetValue<T>(string name, bool susClass = true)
	{
		if (m_subBlackBoards.TryGetValue(typeof(T), out var value))
		{
			return (value as SubBlackBoard<T>).GetValue(name);
		}
		if (susClass)
		{
			foreach (KeyValuePair<Type, SubBlackBoard> subBlackBoard in m_subBlackBoards)
			{
				Type key = subBlackBoard.Key;
				if (subBlackBoard.Value.TryGetValue(name, out var value2) && typeof(T).IsAssignableFrom(key))
				{
					return (T)value2;
				}
			}
		}
		return default;
	}

	public T GetValueOrDefault<T>(string name, T defaultVal, bool susClass = true)
	{
		if (TryGetValue<T>(name, out var value))
		{
			return value;
		}
		if (susClass)
		{
			foreach (KeyValuePair<Type, SubBlackBoard> subBlackBoard in m_subBlackBoards)
			{
				Type key = subBlackBoard.Key;
				if (subBlackBoard.Value.TryGetValue(name, out var value2) && typeof(T).IsAssignableFrom(key))
				{
					return (T)value2;
				}
			}
		}
		return defaultVal;
	}

	public bool TryGetValue<T>(string name, out T value, bool susClass = true)
	{
		value = default;
		if (m_subBlackBoards.TryGetValue(typeof(T), out var value2))
		{
			return (value2 as SubBlackBoard<T>).TryGetValue(name, out value);
		}
		if (susClass)
		{
			foreach (KeyValuePair<Type, SubBlackBoard> subBlackBoard in m_subBlackBoards)
			{
				Type key = subBlackBoard.Key;
				if (subBlackBoard.Value.TryGetValue(name, out var value3) && typeof(T).IsAssignableFrom(key))
				{
					value = (T)value3;
					return true;
				}
			}
		}
		return false;
	}

	public void Clear<T>()
	{
		if (m_subBlackBoards.TryGetValue(typeof(T), out var value))
		{
			value.Clear();
		}
	}

	public void ClearAll()
	{
		foreach (SubBlackBoard value in m_subBlackBoards.Values)
		{
			value.Clear();
		}
	}

	public void CopyTo(SimpleBlackBoard other)
	{
		other.ClearAll();
		foreach (SubBlackBoard value in m_subBlackBoards.Values)
		{
			value.CopyTo(other);
		}
	}
}

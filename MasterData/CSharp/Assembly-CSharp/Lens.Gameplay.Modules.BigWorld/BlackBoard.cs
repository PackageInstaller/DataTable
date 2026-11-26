using System.Collections;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class BlackBoard
{
	private Dictionary<string, IList> m_params = new Dictionary<string, IList>(16);

	public T Get<T>(string key)
	{
		if (m_params.TryGetValue(key, out var value) && value is List<T> { Count: >0 } list)
		{
			return list.get_Item(0);
		}
		return default;
	}

	public void Set<T>(string key, T value)
	{
		if (m_params.TryGetValue(key, out var value2))
		{
			if (value2 is List<T> list)
			{
				list.Clear();
				list.Add(value);
			}
		}
		else
		{
			List<T> list2 = new List<T>(1);
			list2.Add(value);
			m_params.Add(key, list2);
		}
	}

	public void Clear()
	{
		foreach (IList value in m_params.Values)
		{
			value.Clear();
		}
	}
}

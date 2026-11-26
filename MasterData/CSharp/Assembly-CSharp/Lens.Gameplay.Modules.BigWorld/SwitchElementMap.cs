using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

internal class SwitchElementMap
{
	private readonly MyDictionary<int, IElement> m_ElementMap = new MyDictionary<int, IElement>();

	private readonly List<int> m_ToRemoveList = new List<int>();

	public int Count => m_ElementMap.keys.Count;

	public void Add(int effectIndex, IElement element)
	{
		m_ElementMap[effectIndex] = element;
	}

	public IElement Get(int effectIndex)
	{
		if (m_ElementMap.ContainsKey(effectIndex))
		{
			return m_ElementMap[effectIndex];
		}
		return null;
	}

	public void Remove(int effectIndex)
	{
		if (m_ElementMap.ContainsKey(effectIndex))
		{
			m_ElementMap.Remove(effectIndex);
		}
	}

	public void FreeAll()
	{
		foreach (IElement value in m_ElementMap.values)
		{
			if (value != null)
			{
				value.free = true;
			}
		}
		m_ElementMap.Clear();
	}

	public void Cleanup()
	{
		m_ToRemoveList.Clear();
		for (int num = m_ElementMap.keys.Count - 1; num >= 0; num--)
		{
			int num2 = m_ElementMap.keys.get_Item(num);
			IElement element = m_ElementMap[num2];
			if (element == null || element.free || element.elementId == 0)
			{
				m_ToRemoveList.Add(num2);
			}
		}
		for (int i = 0; i < m_ToRemoveList.Count; i++)
		{
			m_ElementMap.Remove(m_ToRemoveList.get_Item(i));
		}
	}

	public bool ContainsKey(int effectIndex)
	{
		return m_ElementMap.ContainsKey(effectIndex);
	}

	public void Clear()
	{
		m_ElementMap.Clear();
		m_ToRemoveList.Clear();
	}
}

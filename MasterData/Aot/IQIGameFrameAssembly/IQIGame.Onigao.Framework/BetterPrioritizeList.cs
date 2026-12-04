using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class BetterPrioritizeList<T> : List<T> where T : IBetterPrioritizElement
{
	public virtual bool euqalAddToLast { get; }

	public BetterPrioritizeList()
	{
	}

	public BetterPrioritizeList(int cap)
		: base(cap)
	{
	}

	public BetterPrioritizeList(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public virtual int AddByPriority(T element)
	{
		int num = -1;
		for (int i = 0; i < Count; i++)
		{
			T val = base[i];
			if (element.priority <= val.priority)
			{
				Insert(i, element);
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			num = Count;
			Add(element);
		}
		return num;
	}

	public int RemoveGetIndex(T element)
	{
		int num = IndexOf(element);
		if (num >= 0)
		{
			RemoveAt(num);
			return num;
		}
		return num;
	}

	public bool TryGetPrioritizeItem(out T item)
	{
		if (Count > 0)
		{
			item = base[Count - 1];
			return true;
		}
		item = default;
		return false;
	}
}

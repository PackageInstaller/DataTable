using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class BetterPrioritizeEqualLastList<T> : BetterPrioritizeList<T> where T : IBetterPrioritizElement
{
	public override bool euqalAddToLast { get; } = true;

	public BetterPrioritizeEqualLastList()
	{
	}

	public BetterPrioritizeEqualLastList(int cap)
		: base(cap)
	{
	}

	public BetterPrioritizeEqualLastList(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public override int AddByPriority(T element)
	{
		int num = -1;
		for (int i = 0; i < Count; i++)
		{
			T val = base[i];
			if (element.priority < val.priority)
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
}

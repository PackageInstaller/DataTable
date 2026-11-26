using System.Collections.Generic;

namespace Azur.Gameplay.SortFilter;

internal class MultiFieldComparer<T> : IComparer<SortFilterContext<T>>
{
	private readonly List<(int sortKeyId, bool isAscending)> m_Fields = new List<(int, bool)>();

	public void AddField(int sortKeyId, bool isAscending)
	{
		m_Fields.Add((sortKeyId, isAscending));
	}

	public int Compare(SortFilterContext<T> x, SortFilterContext<T> y)
	{
		foreach (var field in m_Fields)
		{
			int item = field.sortKeyId;
			bool item2 = field.isAscending;
			bool flag = x.SortValues.TryGetValue(item, out var value);
			bool flag2 = y.SortValues.TryGetValue(item, out var value2);
			int num;
			if (flag & flag2)
			{
				num = value.CompareTo(value2);
			}
			else if (flag)
			{
				num = 1;
			}
			else
			{
				if (!flag2)
				{
					continue;
				}
				num = -1;
			}
			if (num != 0)
			{
				return item2 ? num : (-num);
			}
		}
		return 0;
	}

	public void Clear()
	{
		m_Fields.Clear();
	}
}

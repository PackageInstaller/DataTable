using System;
using System.Collections.Generic;

namespace CSnap.Client;

public class PriorityQueue<T> where T : IComparable<T>
{
	private List<T> data;

	public int Count => data.Count;

	public PriorityQueue()
	{
		data = new List<T>();
	}

	public void Enqueue(T item)
	{
		data.Add(item);
		int num = data.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (data.get_Item(num).CompareTo(data.get_Item(num2)) < 0)
			{
				T value = data.get_Item(num);
				data.set_Item(num, data.get_Item(num2));
				data.set_Item(num2, value);
				num = num2;
				continue;
			}
			break;
		}
	}

	public T Dequeue()
	{
		int num = data.Count - 1;
		T result = data.get_Item(0);
		data.set_Item(0, data.get_Item(num));
		data.RemoveAt(num);
		num--;
		int num2 = 0;
		while (true)
		{
			int num3 = num2 * 2 + 1;
			if (num3 > num)
			{
				break;
			}
			int num4 = num3 + 1;
			if (num4 <= num && data.get_Item(num4).CompareTo(data.get_Item(num3)) < 0)
			{
				num3 = num4;
			}
			if (data.get_Item(num2).CompareTo(data.get_Item(num3)) <= 0)
			{
				break;
			}
			T value = data.get_Item(num2);
			data.set_Item(num2, data.get_Item(num3));
			data.set_Item(num3, value);
			num2 = num3;
		}
		return result;
	}

	public void Clear()
	{
		data.Clear();
	}
}

using System;
using System.Collections.Generic;

namespace CSnap.UIFramework;

public class CustomWindowStack<T>
{
	private List<T> list = new List<T>();

	public int Count => list.Count;

	public void Push(T item)
	{
		list.Add(item);
	}

	public T Pop()
	{
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Stack is empty");
		}
		T result = list.get_Item(list.Count - 1);
		list.RemoveAt(list.Count - 1);
		return result;
	}

	public T Peek()
	{
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Stack is empty");
		}
		return list.get_Item(list.Count - 1);
	}

	public int RemoveAll(Predicate<T> match)
	{
		return list.RemoveAll(match);
	}

	public IEnumerator<T> GetEnumerator()
	{
		for (int i = list.Count - 1; i >= 0; i--)
		{
			yield return list.get_Item(i);
		}
	}

	public void Clear()
	{
		list.Clear();
	}
}

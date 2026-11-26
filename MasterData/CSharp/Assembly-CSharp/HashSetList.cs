using System;
using System.Collections;
using System.Collections.Generic;

public class HashSetList<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	private readonly List<T> _list = new List<T>();

	private readonly HashSet<T> _hashSet = new HashSet<T>();

	public int Count => _list.Count;

	public bool IsReadOnly => false;

	public T this[int index] => _list.get_Item(index);

	public void Add(T item)
	{
		_list.Add(item);
		_hashSet.Add(item);
	}

	public void Add(T item, bool needCheck)
	{
		if (needCheck)
		{
			if (_hashSet.Add(item))
			{
				_list.Add(item);
			}
		}
		else
		{
			_hashSet.Add(item);
			_list.Add(item);
		}
	}

	public void AddRange(IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			Add(item);
		}
	}

	public bool Contains(T item)
	{
		return _hashSet.Contains(item);
	}

	public bool Remove(T item)
	{
		if (_hashSet.Remove(item))
		{
			_list.Remove(item);
			return true;
		}
		return false;
	}

	public void RemoveAt(int index)
	{
		if (index < 0 || index >= _list.Count)
		{
			throw new ArgumentOutOfRangeException("index", "索引超出范围");
		}
		T item = _list.get_Item(index);
		_hashSet.Remove(item);
		_list.RemoveAt(index);
	}

	public void Clear()
	{
		_list.Clear();
		_hashSet.Clear();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public List<T> ToList()
	{
		return new List<T>(_list);
	}

	public HashSet<T> ToHashSet()
	{
		return new HashSet<T>(_hashSet);
	}

	public int IndexOf(T item)
	{
		return _list.IndexOf(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_list.CopyTo(array, arrayIndex);
	}
}

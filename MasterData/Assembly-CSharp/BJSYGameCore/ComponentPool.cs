using System;
using System.Collections.Generic;
using UnityEngine;

namespace BJSYGameCore;

[Serializable]
public class ComponentPool<T> where T : Component
{
	[SerializeField]
	private Transform _root;

	[SerializeField]
	private T _origin;

	[SerializeField]
	private List<T> _itemList = new List<T>();

	[SerializeField]
	private List<T> _poolList = new List<T>();

	public T this[int p1]
	{
		get
		{
			cleanNull();
			return _itemList.get_Item(p1);
		}
	}

	public int count
	{
		get
		{
			cleanNull();
			return _itemList.Count;
		}
	}

	public event Action<T> onCreate;

	public event Action<T> onRemove;

	public ComponentPool(Transform p1, T p2)
	{
		_root = p1;
		_origin = p2;
	}

	public void add(T p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("component");
		}
		cleanNullAndRepeat(p1);
		_itemList.Add(p1);
		p1.transform.parent = _root;
	}

	public void insert(T p1, int p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("component");
		}
		cleanNullAndRepeat(p1);
		_itemList.Insert(p2, p1);
		p1.transform.parent = _root;
	}

	public virtual T create()
	{
		T val;
		while (_poolList.Count > 0)
		{
			val = _poolList.get_Item(0);
			_poolList.RemoveAt(0);
			if (!(val == null))
			{
				_itemList.Add(val);
				if (onCreate != null)
				{
					onCreate(val);
				}
				val.gameObject.SetActive(value: true);
				return val;
			}
		}
		val = GameObjectInstanteUtil.Instantiate(_origin, _root);
		if (onCreate != null)
		{
			onCreate(val);
		}
		val.gameObject.SetActive(value: true);
		_itemList.Add(val);
		return val;
	}

	public virtual bool remove(T p1)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList.get_Item(i) == null)
			{
				_itemList.RemoveAt(i);
				i--;
			}
			else if (_itemList.get_Item(i) == p1)
			{
				removeAt(i);
				return true;
			}
		}
		return false;
	}

	public virtual void removeAt(int p1)
	{
		T val = _itemList.get_Item(p1);
		_itemList.RemoveAt(p1);
		if (!(val == null))
		{
			if (onRemove != null)
			{
				onRemove(val);
			}
			_poolList.Add(val);
			val.gameObject.SetActive(value: false);
		}
	}

	public int indexOf(T p1)
	{
		return _itemList.IndexOf(p1);
	}

	public void setCount(int p1)
	{
		while (_itemList.Count < p1)
		{
			create();
		}
		while (_itemList.Count > p1)
		{
			removeAt(_itemList.Count - 1);
		}
	}

	private void cleanNull()
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList.get_Item(i) == null)
			{
				_itemList.RemoveAt(i);
				i--;
			}
		}
	}

	private void cleanNullAndRepeat(T p1)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList.get_Item(i) == null)
			{
				_itemList.RemoveAt(i);
				i--;
			}
			else if (_itemList.get_Item(i) == p1)
			{
				throw new InvalidOperationException(this?.ToString() + "中已经存在" + p1);
			}
		}
	}
}

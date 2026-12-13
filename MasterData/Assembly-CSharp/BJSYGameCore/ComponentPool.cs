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

	public T this[int _1]
	{
		get
		{
			cleanNull();
			return _itemList.get_Item(_1);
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

	public ComponentPool(Transform _1, T _1)
	{
		_root = _1;
		_origin = _1;
	}

	public void add(T _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("component");
		}
		cleanNullAndRepeat(_1);
		_itemList.Add(_1);
		_1.transform.parent = _root;
	}

	public void insert(T _1, int _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("component");
		}
		cleanNullAndRepeat(_1);
		_itemList.Insert(_1, _1);
		_1.transform.parent = _root;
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

	public virtual bool remove(T _1)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList.get_Item(i) == null)
			{
				_itemList.RemoveAt(i);
				i--;
			}
			else if (_itemList.get_Item(i) == _1)
			{
				removeAt(i);
				return true;
			}
		}
		return false;
	}

	public virtual void removeAt(int _1)
	{
		T val = _itemList.get_Item(_1);
		_itemList.RemoveAt(_1);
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

	public int indexOf(T _1)
	{
		return _itemList.IndexOf(_1);
	}

	public void setCount(int _1)
	{
		while (_itemList.Count < _1)
		{
			create();
		}
		while (_itemList.Count > _1)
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

	private void cleanNullAndRepeat(T _1)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList.get_Item(i) == null)
			{
				_itemList.RemoveAt(i);
				i--;
			}
			else if (_itemList.get_Item(i) == _1)
			{
				throw new InvalidOperationException(this?.ToString() + "中已经存在" + _1);
			}
		}
	}
}

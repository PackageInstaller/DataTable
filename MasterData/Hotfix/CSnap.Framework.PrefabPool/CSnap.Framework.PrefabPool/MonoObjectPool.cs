using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Framework.PrefabPool;

public class MonoObjectPool : IDisposable
{
	private readonly List<GameObject> _list;

	private readonly Func<Transform, GameObject> _onCreate;

	private readonly Action<GameObject> _onGet;

	private readonly Action<GameObject> _onRelease;

	private readonly Action<GameObject> _onDestroy;

	private readonly int _maxSize;

	public int CountAll { get; private set; }

	public int CountActive => CountAll - CountInactive;

	public int CountInactive => _list.Count;

	public MonoObjectPool(Func<Transform, GameObject> createFunc, Action<GameObject> actionOnGet = null, Action<GameObject> actionOnRelease = null, Action<GameObject> actionOnDestroy = null, int defaultCapacity = 10, int maxSize = 5000)
	{
		if (maxSize <= 0)
		{
			throw new ArgumentException("Max Size must be greater than 0", "maxSize");
		}
		_list = new List<GameObject>(defaultCapacity);
		_onCreate = createFunc ?? throw new ArgumentNullException("createFunc");
		_maxSize = maxSize;
		_onGet = actionOnGet;
		_onRelease = actionOnRelease;
		_onDestroy = actionOnDestroy;
	}

	public GameObject Get(Transform parent = null)
	{
		GameObject gameObject;
		if (_list.Count == 0)
		{
			gameObject = _onCreate(parent);
			int countAll = CountAll + 1;
			CountAll = countAll;
		}
		else
		{
			int index = _list.Count - 1;
			gameObject = _list.get_Item(index);
			_list.RemoveAt(index);
		}
		_onGet?.Invoke(gameObject);
		return gameObject;
	}

	public void Release(GameObject element, bool collectionCheck = true)
	{
		if (collectionCheck && _list.Count > 0 && _list.Contains(element))
		{
			throw new InvalidOperationException("Trying to release an object that has already been released to the pool.");
		}
		_onRelease?.Invoke(element);
		if (CountInactive < _maxSize)
		{
			_list.Add(element);
		}
		else
		{
			_onDestroy?.Invoke(element);
		}
	}

	public void Preload(int count, Transform parent = null)
	{
		if (count <= CountInactive)
		{
			return;
		}
		count -= CountInactive;
		for (int i = 0; i < count; i++)
		{
			if (CountInactive >= _maxSize)
			{
				break;
			}
			GameObject gameObject = _onCreate(parent);
			if (gameObject == null)
			{
				throw new Exception("Preload asset is null, please check. Maybe it's an async load, or the asset doesn't exist");
			}
			Release(gameObject);
			int countAll = CountAll + 1;
			CountAll = countAll;
		}
	}

	public void Clear()
	{
		if (_onDestroy != null)
		{
			foreach (GameObject item in _list)
			{
				_onDestroy(item);
			}
		}
		_list.Clear();
		CountAll = 0;
	}

	public void Clear(int targetCount)
	{
		if (targetCount < CountAll)
		{
			int num = _list.Count - 1;
			while (num >= 0 && num + 1 > targetCount)
			{
				GameObject obj = _list.get_Item(num);
				_list.RemoveAt(num);
				_onDestroy?.Invoke(obj);
				num--;
			}
		}
	}

	public void Dispose()
	{
		Clear();
	}
}

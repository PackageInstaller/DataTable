using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class UIItemPool<T> : IUIList, IDisposable where T : UIBaseNode, new()
{
	private UIBaseWindow _belongWindow;

	public GameObject prefab { get; private set; }

	public List<T> listItems { get; private set; }

	protected Stack<T> poolItems { get; set; }

	public int activeCount => listItems.Count;

	public UIItemPool(GameObject prefab, UIBaseWindow baseWindow = null, bool hidePrefab = true)
	{
		this.prefab = prefab;
		_belongWindow = baseWindow;
		if (hidePrefab)
		{
			this.prefab.SetActive(value: false);
		}
		listItems = new List<T>();
		poolItems = new Stack<T>();
	}

	public void HideAll()
	{
		List<T> list = ListPool<T>.Get();
		list.AddRange(listItems);
		listItems.Clear();
		foreach (T item in list)
		{
			item.Hide();
			poolItems.Push(item);
		}
		ListPool<T>.Put(list);
	}

	public void HideOne(T item)
	{
		if (listItems.Remove(item))
		{
			item.Hide();
			poolItems.Push(item);
		}
	}

	public T GetOne(bool isShow = true)
	{
		if (poolItems.Count > 0)
		{
			T val = poolItems.Pop();
			if (isShow)
			{
				val.Show();
			}
			val.transform.SetAsLastSibling();
			listItems.Add(val);
			return val;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, prefab.transform.parent);
		T val2 = new T();
		val2.Init(gameObject, _belongWindow);
		if (isShow)
		{
			val2.Show();
		}
		listItems.Add(val2);
		return val2;
	}

	public void Dispose()
	{
		_belongWindow = null;
		DestroyAll();
	}

	public void DestroyAll()
	{
		HideAll();
		while (poolItems.Count > 0)
		{
			poolItems.Pop().Dispose();
		}
	}
}

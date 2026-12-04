using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class PrearrangedListAdapter<T> : BaseUILinearIncreasingList<T> where T : UIBaseNode, new()
{
	private UIBaseWindow belongWindow;

	private Queue<T> pools = new Queue<T>();

	public PrearrangedListAdapter(GameObject rootGo, UIBaseWindow baseWindow, UIListRefreshCallack<T> onNodeRefresh)
		: base(rootGo, onNodeRefresh)
	{
		belongWindow = baseWindow;
		GameObject gameObject = null;
		foreach (Transform item in _root.transform)
		{
			T val = new T();
			val.Init(item.gameObject, belongWindow);
			pools.Enqueue(val);
			if (gameObject == null)
			{
				gameObject = item.gameObject;
			}
		}
		RegisterItem(gameObject);
	}

	protected override T CreateNode()
	{
		if (pools.Count == 0)
		{
			LogGame.LogError("PrearrangedList 池已耗尽，请确保 totalCount <= 预编排子元素数量");
			return null;
		}
		return pools.Dequeue();
	}

	protected override void OnHideAll()
	{
		foreach (T activeNode in _activeNodes)
		{
			activeNode.Hide();
			pools.Enqueue(activeNode);
		}
		_activeNodes.Clear();
	}

	public override void Dispose()
	{
		while (pools.Count > 0)
		{
			pools.Dequeue().Dispose();
		}
		base.Dispose();
		belongWindow = null;
	}
}

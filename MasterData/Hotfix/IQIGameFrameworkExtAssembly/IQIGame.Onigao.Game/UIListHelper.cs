using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class UIListHelper
{
	private readonly UIBaseWindow belongWindow;

	private List<IUIList> _uiLists;

	public UIListHelper(UIBaseWindow belongWindow)
	{
		this.belongWindow = belongWindow;
	}

	public UIItemPool<T> InitPool<T>(GameObject gobj) where T : UIBaseNode, new()
	{
		UIItemPool<T> uIItemPool = new UIItemPool<T>(gobj, belongWindow);
		AddUIList(uIItemPool);
		return uIItemPool;
	}

	private void AddUIList(IUIList obj)
	{
		if (_uiLists == null)
		{
			_uiLists = new List<IUIList>(8);
		}
		_uiLists.Add(obj);
	}

	public ListScrollAdapter<T> InitListScroll<T>(GameObject gobj, UIListRefreshCallack<T> onItemNodeUpdate = null) where T : UIBaseNode, new()
	{
		ListScrollAdapter<T> listScrollAdapter = new ListScrollAdapter<T>(gobj, belongWindow, onItemNodeUpdate);
		AddUIList(listScrollAdapter);
		return listScrollAdapter;
	}

	public LoopScrollAdapter<T> InitLoopScroll<T>(IExLoopScrollRect scrollRect, UIListRefreshCallack<T> onItemNodeUpdate = null) where T : UIBaseNode, new()
	{
		LoopScrollAdapter<T> loopScrollAdapter = new LoopScrollAdapter<T>(scrollRect, belongWindow, onItemNodeUpdate);
		AddUIList(loopScrollAdapter);
		return loopScrollAdapter;
	}

	public PrearrangedListAdapter<T> InitPrearrangedList<T>(GameObject gobjRoot, UIListRefreshCallack<T> onItemNodeUpdate = null) where T : UIBaseNode, new()
	{
		PrearrangedListAdapter<T> prearrangedListAdapter = new PrearrangedListAdapter<T>(gobjRoot, belongWindow, onItemNodeUpdate);
		AddUIList(prearrangedListAdapter);
		return prearrangedListAdapter;
	}

	public void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_uiLists == null)
		{
			return;
		}
		for (int num = _uiLists.Count - 1; num >= 0; num--)
		{
			if (_uiLists.get_Item(num) is IUpdatableUIList updatableUIList)
			{
				updatableUIList.OnUpdate(deltaTime, unscaledDeltaTime);
			}
		}
	}

	public void Dispose()
	{
		if (_uiLists != null && _uiLists.Count != 0)
		{
			for (int num = _uiLists.Count - 1; num >= 0; num--)
			{
				_uiLists.get_Item(num).Dispose();
			}
			_uiLists.Clear();
			_uiLists = null;
		}
	}
}

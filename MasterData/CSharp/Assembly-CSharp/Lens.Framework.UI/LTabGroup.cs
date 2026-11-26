using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Framework.UI.Events;
using UnityEngine;

namespace Lens.Framework.UI;

public class LTabGroup : MonoBehaviour
{
	[Serializable]
	public class TabGroupEvent : UnityEvent2<int>
	{
	}

	private HashSet<LTabItem> m_items;

	private LTabItem m_selectedItem;

	private int m_selectedId = -1;

	private Func<LTabItem, bool> m_willSelectTab;

	public TabGroupEvent onSelectTabId = new TabGroupEvent();

	public HashSet<LTabItem> Items => m_items;

	public LTabItem SelectedItem => m_selectedItem;

	public int SelectedId => m_selectedId;

	public event Action<LTabItem> onSelectTab;

	private void Awake()
	{
		EnsureItemsSet();
	}

	private void EnsureItemsSet()
	{
		if (m_items == null)
		{
			m_items = new HashSet<LTabItem>();
		}
	}

	public void RegisterItem(LTabItem item)
	{
		EnsureItemsSet();
		if (m_items.Add(item) && m_selectedId != -1 && m_selectedId == item.id)
		{
			SelectItem(item, notify: false);
		}
	}

	public void UnregisterItem(LTabItem item)
	{
		EnsureItemsSet();
		if (m_items.Contains(item))
		{
			m_items.Remove(item);
		}
	}

	public void SetWillSelectTab(Func<LTabItem, bool> handler)
	{
		m_willSelectTab = handler;
	}

	public void SetWillSelectTabById(Predicate<int> handler)
	{
		if (handler == null)
		{
			m_willSelectTab = null;
			return;
		}
		m_willSelectTab = (LTabItem item) => handler(item.id);
	}

	internal bool WillSelectTab(LTabItem item)
	{
		if (m_willSelectTab != null)
		{
			return m_willSelectTab(item);
		}
		return true;
	}

	public bool SelectItem(LTabItem item, bool notify = true)
	{
		if (item == null)
		{
			DeselectAll();
			return true;
		}
		if (item.Group != this)
		{
			Debug.LogError("The group of target tabItem is not match.");
			return false;
		}
		return item.SetIsOn(value: true, notify);
	}

	public bool SelectItemHandle(LTabItem item, bool notify = true)
	{
		if (item == null)
		{
			DeselectAll();
			return true;
		}
		if (item.Group != this)
		{
			Debug.LogError("The group of target tabItem is not match.");
			return false;
		}
		item.OnSubmit(null);
		return true;
	}

	public void DeselectAll()
	{
		m_selectedId = -1;
		if ((bool)m_selectedItem)
		{
			m_selectedItem.InternalSetIsOn(value: false);
			m_selectedItem = null;
		}
	}

	public bool SelectItemById(int id, bool notify = true)
	{
		EnsureItemsSet();
		LTabItem lTabItem = m_items.FirstOrDefault((LTabItem item) => item.id == id);
		if ((bool)lTabItem)
		{
			return SelectItem(lTabItem, notify);
		}
		m_selectedId = id;
		if (m_selectedId < 0)
		{
			DeselectAll();
		}
		return true;
	}

	internal void OnItemSelected(LTabItem selectedItem, bool notify = true)
	{
		EnsureItemsSet();
		foreach (LTabItem item in m_items)
		{
			if (!(item == selectedItem))
			{
				item.InternalSetIsOn(value: false);
			}
		}
		m_selectedItem = selectedItem;
		m_selectedId = selectedItem.id;
		if (notify)
		{
			onSelectTab?.Invoke(selectedItem);
			onSelectTabId?.Invoke(selectedItem.id);
		}
	}

	private void OnDestroy()
	{
		onSelectTabId?.RemoveAllListeners();
	}
}

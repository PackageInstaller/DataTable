using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Framework.UI;

[Obsolete]
public class LLoopListViewLua : LoopListView2
{
	public class LoopListEventFloat : UnityEvent<float>
	{
	}

	public class LoopListEventInt : UnityEvent<int>
	{
	}

	[SerializeField]
	private bool m_IsLoop;

	private LoopListView2 m_LoopListView;

	private LuaTable m_DataSourceLua;

	private LuaFunction m_DSItemCount;

	private LuaFunction m_DSItemIdentityAtIndex;

	private LuaFunction m_DSItemAtIndex;

	private Dictionary<LoopListViewItem2, LuaTable> m_ItemLuaInstDict = new Dictionary<LoopListViewItem2, LuaTable>();

	[SerializeField]
	private LoopListEventFloat m_OnScroll = new LoopListEventFloat();

	[SerializeField]
	private LoopListEventInt m_OnSnapItemFinished = new LoopListEventInt();

	[SerializeField]
	private LoopListEventInt m_OnSnapNearestChanged = new LoopListEventInt();

	private const string DelaySnapKey = "DelaySnap";

	public LoopListEventFloat OnScroll => m_OnScroll;

	public LoopListEventInt OnSnapItemFinished => m_OnSnapItemFinished;

	public LoopListEventInt OnSnapNearestChanged => m_OnSnapNearestChanged;

	public override int ItemCount => GetItemCount();

	private void Awake()
	{
		TryInit();
	}

	private void OnDestroy()
	{
		Dispose();
	}

	protected override LoopListViewItem2 OnGetItemByIndex(int index)
	{
		int dataSourceItemCount = GetDataSourceItemCount();
		int num;
		if (m_IsLoop && dataSourceItemCount > 0)
		{
			num = ((index < 0) ? (dataSourceItemCount + (index + 1) % dataSourceItemCount - 1) : (index % dataSourceItemCount));
		}
		else
		{
			if (index < 0 || index >= dataSourceItemCount)
			{
				return null;
			}
			num = index;
		}
		if (m_DSItemAtIndex == null)
		{
			return null;
		}
		string itemPrefabName = null;
		if (m_DSItemIdentityAtIndex != null)
		{
			itemPrefabName = m_DSItemIdentityAtIndex.Func<LuaTable, int, string>(m_DataSourceLua, num + 1);
		}
		LuaTable luaTable = m_DSItemAtIndex.Func<LuaTable, int, LuaTable>(m_DataSourceLua, num + 1);
		if (luaTable == null)
		{
			return null;
		}
		LoopListViewItem2 loopListViewItem = NewListViewItem(itemPrefabName);
		if (!loopListViewItem)
		{
			return null;
		}
		luaTable.Get<LuaFunction>("unBind")?.Action(luaTable);
		LuaFunction luaFunction = luaTable.Get<LuaFunction>("toBind");
		if (luaFunction != null)
		{
			luaFunction.Action(luaTable, loopListViewItem.GetComponent<UIBinding>());
			m_ItemLuaInstDict.set_Item(loopListViewItem, luaTable);
		}
		return loopListViewItem;
	}

	protected override void OnRecycleItem(LoopListViewItem2 item)
	{
		if (m_ItemLuaInstDict.TryGetValue(item, out var value))
		{
			LuaFunction luaFunction = value.Get<LuaFunction>("unBind");
			if (luaFunction != null)
			{
				luaFunction.Action(value, item.GetComponent<UIBinding>());
				m_ItemLuaInstDict.Remove(item);
			}
		}
	}

	public void TryInit()
	{
		if (!ListViewInitialized)
		{
			InitListView();
			ScrollRect.onValueChanged.AddListener(_OnScroll);
			mOnSnapItemFinished = (Action<LoopListView2, LoopListViewItem2>)Delegate.Combine(mOnSnapItemFinished, new Action<LoopListView2, LoopListViewItem2>(_OnSnapItemFinished));
			mOnSnapNearestChanged = (Action<LoopListView2, LoopListViewItem2>)Delegate.Combine(mOnSnapNearestChanged, new Action<LoopListView2, LoopListViewItem2>(_OnSnapNearestChanged));
		}
	}

	public void Dispose()
	{
		if (ListViewInitialized)
		{
			ScrollRect.onValueChanged.RemoveListener(_OnScroll);
			mOnSnapItemFinished = (Action<LoopListView2, LoopListViewItem2>)Delegate.Remove(mOnSnapItemFinished, new Action<LoopListView2, LoopListViewItem2>(_OnSnapItemFinished));
			mOnSnapNearestChanged = (Action<LoopListView2, LoopListViewItem2>)Delegate.Remove(mOnSnapNearestChanged, new Action<LoopListView2, LoopListViewItem2>(_OnSnapNearestChanged));
		}
		CancelInvoke("DelaySnap");
	}

	public void SetDataSourceLua(LuaTable dataSource, bool refresh = false)
	{
		TryInit();
		if (!object.Equals(m_DataSourceLua, dataSource))
		{
			m_DataSourceLua = dataSource;
			if (m_DataSourceLua != null)
			{
				m_DSItemCount = m_DataSourceLua.Get<LuaFunction>("getMapLength");
				m_DSItemIdentityAtIndex = m_DataSourceLua.Get<LuaFunction>("getIdentifyByMapId");
				m_DSItemAtIndex = m_DataSourceLua.Get<LuaFunction>("getItemClsByMapId");
			}
			else
			{
				m_DSItemCount = null;
				m_DSItemIdentityAtIndex = null;
				m_DSItemAtIndex = null;
			}
		}
		if (refresh)
		{
			int itemCount = GetItemCount();
			if (itemCount == ItemTotalCount)
			{
				RefreshAllShownItem();
			}
			else
			{
				SetListItemCount(itemCount);
			}
		}
	}

	private int GetItemCount()
	{
		if (m_DataSourceLua == null)
		{
			return 0;
		}
		if (m_IsLoop)
		{
			return -1;
		}
		return GetDataSourceItemCount();
	}

	private int GetDataSourceItemCount()
	{
		if (m_DataSourceLua != null && m_DSItemCount != null)
		{
			return m_DSItemCount.Func<LuaTable, int>(m_DataSourceLua);
		}
		return 0;
	}

	private void _OnScroll(Vector2 pos)
	{
		float arg;
		switch (ArrangeType)
		{
		case ListItemArrangeType.LeftToRight:
		case ListItemArrangeType.RightToLeft:
			arg = pos.x;
			break;
		case ListItemArrangeType.TopToBottom:
		case ListItemArrangeType.BottomToTop:
			arg = pos.y;
			break;
		default:
			arg = 0f;
			break;
		}
		m_OnScroll?.Invoke(arg);
		CancelInvoke("DelaySnap");
		Invoke("DelaySnap", 0.4f);
	}

	private void DelaySnap()
	{
		if (ItemSnapEnable && ScrollRect.scrollSensitivity > 0f)
		{
			ClearSnapData();
		}
	}

	private void _OnSnapItemFinished(LoopListView2 listView, LoopListViewItem2 item)
	{
		m_OnSnapItemFinished?.Invoke(item.ItemIndex);
	}

	private void _OnSnapNearestChanged(LoopListView2 listView, LoopListViewItem2 item)
	{
		m_OnSnapNearestChanged?.Invoke(item.ItemIndex);
	}
}

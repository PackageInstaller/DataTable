using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendDot : UIModule, IModuleEventSystem<EModuleShopRecommendEvent>, IUISystem
{
	private const string LIST_DOT = "list_dot";

	private LListBinderModuleWrap<CellShopRecommendDot> m_listDot;

	private int m_recommendId;

	private List<int> m_recommendIds;

	private Action<int> m_dotChangeCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listDot = new LListBinderModuleWrap<CellShopRecommendDot>("list_dot", bind, this);
	}

	public override void UnBindComponent()
	{
		ClearDotListBeforeUnbind();
		m_listDot.Dispose();
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_listDot.SetOnAddAction(OnRefreshCell);
		m_recommendIds = new List<int>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshDotList();
	}

	public override void OnClose()
	{
		ClearDotListBeforeUnbind();
		base.OnClose();
		m_dotChangeCallback = null;
	}

	private void ClearDotListBeforeUnbind()
	{
		if (bind != null)
		{
			m_listDot.Count = 0;
		}
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellShopRecommendDot cell)
	{
		if (index >= 0 && index < m_recommendIds.Count)
		{
			int num = m_recommendIds.get_Item(index);
			cell.SetCellData(num, m_recommendId == num);
		}
	}

	public void SetSelected(int recommendId)
	{
		m_recommendId = recommendId;
		RefreshListSelectState();
	}

	private void RefreshListSelectState()
	{
		foreach (CellShopRecommendDot item in m_listDot.ModuleTable)
		{
			item.RefreshIsSelectDot(m_recommendId == item.GetRecommendId());
		}
	}

	private void RefreshDotList()
	{
		if (bind != null)
		{
			int count = ((m_recommendIds != null) ? m_recommendIds.Count : 0);
			m_listDot.Count = count;
		}
	}

	public void SetModuleData(List<int> recommendIds, int recommendId)
	{
		m_recommendId = recommendId;
		m_recommendIds = recommendIds;
		RefreshDotList();
	}

	public void InitModuleData(List<int> recommendIds, int recommendId, Action<int> callback)
	{
		m_dotChangeCallback = callback;
		SetModuleData(recommendIds, recommendId);
	}

	public void OnModuleEvent(UIEntity sender, EModuleShopRecommendEvent eventId, BaseModuleEventArgs args)
	{
		if (eventId == EModuleShopRecommendEvent.TabChanged)
		{
			OnEventSwitchTab(args as ShopRecommendTabEventArgs);
		}
	}

	private void OnEventSwitchTab(ShopRecommendTabEventArgs args)
	{
		int recommendId = args.recommendId;
		if (recommendId > 0 && m_dotChangeCallback != null)
		{
			m_dotChangeCallback(recommendId);
		}
	}
}

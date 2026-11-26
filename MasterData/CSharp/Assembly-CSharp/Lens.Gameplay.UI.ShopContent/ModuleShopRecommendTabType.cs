using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendTabType : UIModule, IModuleEventSystem<EModuleShopRecommendEvent>, IUISystem
{
	private const string LIST_TAB_TYPE = "list_tab_type";

	private LListBinderModuleWrap<CellShopRecommendTab> m_listTabType;

	private const string L_SCROLL_VIEW = "lScrollView";

	private LScrollView m_scrollView;

	private List<int> m_recommendIdList;

	public int m_recommendId;

	private Action<int> m_tabChangeCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTabType = new LListBinderModuleWrap<CellShopRecommendTab>("list_tab_type", bind, this);
		m_scrollView = bind.GetComponent<LScrollView>("lScrollView");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTabType.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_recommendIdList = new List<int>();
	}

	public override void Created()
	{
		m_listTabType.SetOnAddAction(OnRefreshCell);
	}

	private void OnRefreshCell(GameObject obj, int index, bool flag, CellShopRecommendTab cell)
	{
		if (index >= 0 && index < m_recommendIdList.Count)
		{
			int num = m_recommendIdList.get_Item(index);
			cell.SetCellData(num, m_recommendId == num);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_tabChangeCallback = null;
	}

	private void RefreshTabList()
	{
		if (bind == null)
		{
			return;
		}
		m_listTabType.Count = ((m_recommendIdList != null) ? m_recommendIdList.Count : 0);
		if (m_recommendIdList.Count > 0)
		{
			TimerMgr.instance.Once((float _) =>
			{
				m_scrollView.horizontalNormalizedPosition = 0f;
			}, 0.02f);
		}
	}

	public void SetSelected(int recommendId)
	{
		m_recommendId = recommendId;
		RefreshListSelectState();
	}

	private void RefreshListSelectState()
	{
		foreach (CellShopRecommendTab item in m_listTabType.ModuleTable)
		{
			if (m_recommendId == item.GetRecommendId())
			{
				item.SetSelected(isSelected: true);
				RectTransform rectTransform = ((item.gameObject != null) ? (item.gameObject.transform as RectTransform) : null);
				if (rectTransform != null)
				{
					m_scrollView?.ScrollTo(rectTransform);
				}
			}
			else
			{
				item.SetSelected(isSelected: false);
			}
		}
	}

	public void SetModuleData(List<int> recommendIds, int recommendId)
	{
		m_recommendIdList = recommendIds;
		m_recommendId = recommendId;
		RefreshTabList();
	}

	public void InitModuleData(List<int> recommendIds, int recommendId, Action<int> callback)
	{
		m_tabChangeCallback = callback;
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
		if (recommendId > 0 && m_tabChangeCallback != null)
		{
			m_tabChangeCallback(recommendId);
		}
	}
}

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntryYiWenUIController : UIControllerBase
{
	private GameObjectPool<GamePlotSubEntryYiWenItemUIController> m_itemPool = new GameObjectPool<GamePlotSubEntryYiWenItemUIController>();

	private readonly List<GamePlotSubEntryYiWenDisplayItem> m_displayItems = new List<GamePlotSubEntryYiWenDisplayItem>();

	private int m_catalogInfoId;

	private int m_tabId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./StageListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./StageListScrollView/Viewport/Content/QianNvYouHunButton", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemProto;

	public Action ActionOnCloseBtnClick { get; set; }

	public Action<int, int> ActionOnItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_itemProto, m_itemRoot);
		m_itemProto.SetActiveSafely(p2: false);
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
	}

	public void ShowUI(int p1, int p2)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_catalogInfoId = p1;
		m_tabId = p2;
		RefreshView(p1: true);
	}

	public void CloseUI(Action p1)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	private void RefreshView(bool p1)
	{
		BuildDisplayItems();
		m_itemPool.Deactive();
		foreach (GamePlotSubEntryYiWenDisplayItem displayItem in m_displayItems)
		{
			GamePlotSubEntryYiWenItemUIController gamePlotSubEntryYiWenItemUIController = m_itemPool.Allocate();
			if (!(gamePlotSubEntryYiWenItemUIController == null))
			{
				gamePlotSubEntryYiWenItemUIController.ActionOnItemClick = OnItemClick;
				gamePlotSubEntryYiWenItemUIController.UpdateView(displayItem);
				gamePlotSubEntryYiWenItemUIController.transform.SetAsLastSibling();
			}
		}
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(m_catalogInfoId);
		m_titleState.SetToUIStateExtra(configDataStorySumCatalogInfo?.TitleState);
	}

	private void BuildDisplayItems()
	{
		m_displayItems.Clear();
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(m_catalogInfoId);
		if (configDataStorySumCatalogInfo == null)
		{
			return;
		}
		if (configDataStorySumCatalogInfo.ChildIds != null && configDataStorySumCatalogInfo.ChildIds.Count > 0)
		{
			foreach (int childId in configDataStorySumCatalogInfo.ChildIds)
			{
				AppendCatalogItems(childId);
			}
			return;
		}
		AppendCatalogItems(m_catalogInfoId);
	}

	private void AppendCatalogItems(int p1)
	{
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(p1);
		if (configDataStorySumCatalogInfo == null || configDataStorySumCatalogInfo.ItemIds == null || configDataStorySumCatalogInfo.ItemIds.Count == 0)
		{
			return;
		}
		foreach (int itemId in configDataStorySumCatalogInfo.ItemIds)
		{
			ConfigDataStorySumItemInfo configDataStorySumItemInfo = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo(itemId);
			if (configDataStorySumItemInfo != null)
			{
				m_displayItems.Add(new GamePlotSubEntryYiWenDisplayItem
				{
					CatalogInfoId = p1,
					TabId = m_tabId,
					ItemInfo = configDataStorySumItemInfo
				});
			}
		}
	}

	private void OnItemClick(int p1, int p2)
	{
		ActionOnItemClick?.Invoke(p1, p2);
	}
}

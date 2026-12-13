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
		m_itemProto.SetActiveSafely(_1: false);
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
	}

	public void ShowUI(int _1, int _1)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_catalogInfoId = _1;
		m_tabId = _1;
		RefreshView(_1: true);
	}

	public void CloseUI(Action _1)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	private void RefreshView(bool _1)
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

	private void AppendCatalogItems(int _1)
	{
		ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(_1);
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
					CatalogInfoId = _1,
					TabId = m_tabId,
					ItemInfo = configDataStorySumItemInfo
				});
			}
		}
	}

	private void OnItemClick(int _1, int _1)
	{
		ActionOnItemClick?.Invoke(_1, _1);
	}
}

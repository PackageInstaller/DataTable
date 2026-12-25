using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntryShenMoUIController : UIControllerBase
{
	private int m_catalogInfoId;

	private int m_tabId;

	private readonly List<GamePlotSubEntryShenMoDisplayItem> m_displayItems = new List<GamePlotSubEntryShenMoDisplayItem>();

	private readonly List<GamePlotSubEntryShenMoItemUIController> m_itemCtrls = new List<GamePlotSubEntryShenMoItemUIController>();

	private GameObject m_itemPrefab;

	private GameObject m_itemUpPrefab;

	private GameObject m_itemDownPrefab;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./RaidScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_raidScrollView;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_panelTitle;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefabRoot;

	public Action ActionOnCloseBtnClick { get; set; }

	public Action<int, int> ActionOnItemClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		CachePrefabs();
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
		EnsureItemControllers();
		for (int i = 0; i < m_displayItems.Count; i++)
		{
			GamePlotSubEntryShenMoItemUIController gamePlotSubEntryShenMoItemUIController = m_itemCtrls.get_Item(i);
			gamePlotSubEntryShenMoItemUIController.SetActiveSafely(p2: true);
			gamePlotSubEntryShenMoItemUIController.UpdateView(m_displayItems.get_Item(i));
		}
		for (int j = m_displayItems.Count; j < m_itemCtrls.Count; j++)
		{
			m_itemCtrls.get_Item(j).SetActiveSafely(p2: false);
		}
		if (p1)
		{
			ResetScrollPosition();
		}
	}

	private void BuildDisplayItems()
	{
		m_displayItems.Clear();
		int[] array = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(m_catalogInfoId)?.ChildIds?.ToArray();
		if (array == null || array.Length == 0)
		{
			return;
		}
		int[] array2 = array;
		foreach (int num in array2)
		{
			ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(num);
			ConfigDataStorySumItemInfo configDataStorySumItemInfo = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo(configDataStorySumCatalogInfo?.ItemIds.get_Item(0) ?? 0);
			if (configDataStorySumItemInfo == null)
			{
				continue;
			}
			bool flag = IsUpItem(configDataStorySumItemInfo);
			if (m_displayItems.Count > 0)
			{
				GamePlotSubEntryShenMoDisplayItem gamePlotSubEntryShenMoDisplayItem = m_displayItems.get_Item(m_displayItems.Count - 1);
				if (gamePlotSubEntryShenMoDisplayItem != null && gamePlotSubEntryShenMoDisplayItem.ItemInfo != null && gamePlotSubEntryShenMoDisplayItem.IsUp == flag)
				{
					m_displayItems.Add(new GamePlotSubEntryShenMoDisplayItem());
				}
			}
			m_displayItems.Add(new GamePlotSubEntryShenMoDisplayItem
			{
				CatalogInfoId = num,
				TabId = m_tabId,
				ItemInfo = configDataStorySumItemInfo,
				IsUp = flag
			});
		}
	}

	private bool IsUpItem(ConfigDataStorySumItemInfo p1)
	{
		if (p1 == null)
		{
			return true;
		}
		if (p1.GameFunType == GameFunctionType.GameFunctionType_GDTribulation)
		{
			return true;
		}
		return false;
	}

	private void EnsureItemControllers()
	{
		if (m_itemPrefab == null || m_raidScrollView == null)
		{
			return;
		}
		RectTransform content = m_raidScrollView.content;
		if (!(content == null))
		{
			for (int i = m_itemCtrls.Count; i < m_displayItems.Count; i++)
			{
				Transform transform = GameObjectInstanteUtil.Instantiate(m_itemPrefab.transform);
				transform.SetParent(content, worldPositionStays: false);
				transform.gameObject.SetActiveSafely(p2: true);
				GamePlotSubEntryShenMoItemUIController gamePlotSubEntryShenMoItemUIController = GameObjectUtility.AddControllerToGameObject<GamePlotSubEntryShenMoItemUIController>(transform.gameObject);
				gamePlotSubEntryShenMoItemUIController.Init(m_itemUpPrefab, m_itemDownPrefab);
				gamePlotSubEntryShenMoItemUIController.ActionOnItemClick = OnItemClick;
				m_itemCtrls.Add(gamePlotSubEntryShenMoItemUIController);
			}
		}
	}

	private void OnItemClick(int p1, int p2)
	{
		ActionOnItemClick?.Invoke(p1, p2);
	}

	private void ResetScrollPosition()
	{
		if (m_raidScrollView != null)
		{
			m_raidScrollView.verticalNormalizedPosition = 1f;
			m_raidScrollView.horizontalNormalizedPosition = 0f;
		}
	}

	private void CachePrefabs()
	{
		if (!(m_prefabRoot == null))
		{
			Transform transform = m_prefabRoot.Find("Item");
			Transform transform2 = m_prefabRoot.Find("ItemUp");
			Transform transform3 = m_prefabRoot.Find("ItemDown");
			m_itemPrefab = ((transform != null) ? transform.gameObject : null);
			m_itemUpPrefab = ((transform2 != null) ? transform2.gameObject : null);
			m_itemDownPrefab = ((transform3 != null) ? transform3.gameObject : null);
			if (m_itemPrefab != null)
			{
				m_itemPrefab.SetActiveSafely(p2: false);
			}
			if (m_itemUpPrefab != null)
			{
				m_itemUpPrefab.SetActiveSafely(p2: false);
			}
			if (m_itemDownPrefab != null)
			{
				m_itemDownPrefab.SetActiveSafely(p2: false);
			}
		}
	}
}

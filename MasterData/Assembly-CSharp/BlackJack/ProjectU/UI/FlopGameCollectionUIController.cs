using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionUIController : UIControllerBase
{
	public FlopGameCollectionItemDetailsUIController m_itemDetailsCtrl;

	public Action<int> EventOnGetSeriesReward;

	public Action<int> EventOnGetItemReward;

	public Action<int> EventOnPreviewReward;

	private int m_currTab;

	private int m_initChildIndex;

	private FlopGameCollectionData m_collectionData;

	private GameObject m_dummyPrefab;

	private List<FlopGameCollectionItemUIController> m_itemCtrlList = new List<FlopGameCollectionItemUIController>();

	private List<GameObject> m_dummyList = new List<GameObject>();

	private List<FlopGameCollectionTabUIController> m_tabCtrlList = new List<FlopGameCollectionTabUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/Detail/Title/PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleRoot;

	[AutoBind("./Root/Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	public ButtonEx m_explainBtn;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_contentLayout;

	[AutoBind("./Root/Detail/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	[AutoBind("./Root/Detail/BottomGroup/TabScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_tabScrollView;

	[AutoBind("./Root/Detail/BottomGroup/TabScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_tabScrollViewContentLayout;

	[AutoBind("./Root/Detail/BottomGroup/TabScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public ContentSizeFitter m_tabScrollViewContentFitter;

	[AutoBind("./Root/Detail/BottomGroup/TabScrollView/Viewport/Content/Button1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabPrefab;

	[AutoBind("./Root/Detail/Panel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailPanel;

	public int currTab => m_currTab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tabPrefab.SetActiveSafely(_1: false);
		m_dummyPrefab = new GameObject("dummy", typeof(RectTransform));
		m_dummyPrefab.transform.SetParent(m_scrollRect.transform, worldPositionStays: false);
		m_dummyPrefab.transform.localRotation = Quaternion.identity;
		m_dummyPrefab.transform.localScale = Vector3.one;
		m_dummyPrefab.SetActive(value: false);
		m_itemPrefab.SetActiveSafely(_1: false);
		m_initChildIndex = m_contentLayout.transform.childCount;
		m_itemDetailsCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameCollectionItemDetailsUIController>(m_detailPanel);
		m_itemDetailsCtrl.EventOnGetReward += OnEventCollectionItemReqGetReward;
		m_detailPanel.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		for (int i = 0; i < m_itemCtrlList.Count; i++)
		{
			m_itemCtrlList.get_Item(i).Clear();
		}
		for (int j = 0; j < m_tabCtrlList.Count; j++)
		{
			m_tabCtrlList.get_Item(j).Clear();
		}
		m_collectionData = null;
		m_itemCtrlList.Clear();
		m_dummyList.Clear();
		m_tabCtrlList.Clear();
		m_itemDetailsCtrl.Clear();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(FlopGameCollectionData _1, int _1, bool _1)
	{
		m_collectionData = _1;
		m_currTab = _1;
		RefreshTabs(_1);
		RefreshListView(_1);
		if (m_itemDetailsCtrl.isOpen)
		{
			m_itemDetailsCtrl.Show(m_itemDetailsCtrl.data);
		}
	}

	public void StartAtSeries(int _1)
	{
		List<FlopGameCollectionSeriesData> seriesList = GetSeriesList(m_currTab);
		if (seriesList == null || seriesList.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < seriesList.Count; i++)
		{
			FlopGameCollectionSeriesData flopGameCollectionSeriesData = seriesList.get_Item(i);
			if (flopGameCollectionSeriesData != null)
			{
				if (num == 0 && flopGameCollectionSeriesData.id == _1)
				{
					num = num2;
				}
				num2 += flopGameCollectionSeriesData.GetTotalRow();
			}
		}
		ScrollToSeries(num, num2);
	}

	private void OnEventTabClick(int _1)
	{
		RefreshTabs(_1);
		RefreshListView();
	}

	private void OnEventCollectionItemClick(FlopGameCollectionItemUIController _1)
	{
		if (_1.isTitle)
		{
			if (_1.rewardState == FlopGameRewardState.CanGet)
			{
				if (EventOnGetSeriesReward != null)
				{
					EventOnGetSeriesReward(_1.missionId);
				}
			}
			else if (_1.rewardState == FlopGameRewardState.HasGot)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
			}
			else if (EventOnPreviewReward != null)
			{
				EventOnPreviewReward(_1.rewardDropGroupId);
			}
		}
		else
		{
			m_itemDetailsCtrl.Show(_1.itemData);
		}
	}

	private void OnEventCollectionItemReqGetReward(FlopGameCollectionItemData _1)
	{
		if (_1 == null || _1.rewardState == FlopGameRewardState.CanNotGet)
		{
			return;
		}
		if (_1.rewardState == FlopGameRewardState.CanGet)
		{
			Debug.Log($"[FlopGameCollection]领取单品奖励：{_1.id}");
			if (EventOnGetItemReward != null)
			{
				EventOnGetItemReward(_1.missionId);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
		}
	}

	private void RefreshTabs(int _1)
	{
		int _2 = 0;
		int num = 0;
		FlopGameCollectionTabData flopGameCollectionTabData = null;
		if (m_collectionData != null && m_collectionData.tabs != null)
		{
			bool flag = false;
			for (int i = 0; i < m_collectionData.tabs.Count; i++)
			{
				flopGameCollectionTabData = m_collectionData.tabs.get_Item(i);
				if (flopGameCollectionTabData != null && (_1 == 0 || _1 == flopGameCollectionTabData.tabId))
				{
					m_currTab = flopGameCollectionTabData.tabId;
					num = i;
					flag = true;
					break;
				}
			}
			if (!flag && m_collectionData.tabs.Count > 0)
			{
				m_currTab = m_collectionData.tabs.get_Item(0).tabId;
			}
			for (int j = 0; j < m_collectionData.tabs.Count; j++)
			{
				flopGameCollectionTabData = m_collectionData.tabs.get_Item(j);
				if (flopGameCollectionTabData != null)
				{
					GetOrCreateTab(ref _2).Refresh(flopGameCollectionTabData.tabId, flopGameCollectionTabData.tabName, flopGameCollectionTabData.ShowRedpoint(), flopGameCollectionTabData.tabId == m_currTab);
				}
			}
		}
		for (int k = _2; k < m_tabCtrlList.Count; k++)
		{
			m_tabCtrlList.get_Item(k).SetActiveSafely(_1: false);
		}
		ScrollToTab(num);
	}

	private void RefreshListView(bool _1 = true)
	{
		int initChildIndex = m_initChildIndex;
		int _2 = 0;
		int _3 = 0;
		int num = 0;
		float num2 = m_contentLayout.padding.top;
		float num3 = m_contentLayout.padding.left;
		float y = m_contentLayout.spacing.y;
		float x = m_contentLayout.cellSize.x;
		float y2 = m_contentLayout.cellSize.y;
		float x2 = (m_itemPrefab.transform as RectTransform).pivot.x;
		float y3 = (m_itemPrefab.transform as RectTransform).pivot.y;
		float x3 = num3 + x * x2;
		List<FlopGameCollectionSeriesData> seriesList = GetSeriesList(m_currTab);
		if (seriesList != null)
		{
			for (int i = 0; i < seriesList.Count; i++)
			{
				FlopGameCollectionSeriesData flopGameCollectionSeriesData = seriesList.get_Item(i);
				if (flopGameCollectionSeriesData == null)
				{
					continue;
				}
				FlopGameCollectionItemUIController orCreateItem = GetOrCreateItem(ref _2);
				orCreateItem.transform.SetSiblingIndex(initChildIndex++);
				orCreateItem.m_layout.ignoreLayout = true;
				orCreateItem.RefreshForTitle(flopGameCollectionSeriesData);
				float num4 = num2 + (y2 + y) * (float)num + y2 * (1f - y3);
				(orCreateItem.transform as RectTransform).anchoredPosition = new Vector3(x3, 0f - num4);
				for (int j = 0; j < FlopGameCollectionSeriesData.GetTitleDummyCount(); j++)
				{
					GetOrCreateDummy(ref _3).transform.SetSiblingIndex(initChildIndex++);
				}
				if (flopGameCollectionSeriesData.items != null)
				{
					for (int k = 0; k < flopGameCollectionSeriesData.items.Count; k++)
					{
						FlopGameCollectionItemUIController orCreateItem2 = GetOrCreateItem(ref _2);
						orCreateItem2.transform.SetSiblingIndex(initChildIndex++);
						orCreateItem2.m_layout.ignoreLayout = false;
						orCreateItem2.RefreshForItem(flopGameCollectionSeriesData.items.get_Item(k));
					}
				}
				for (int l = 0; l < flopGameCollectionSeriesData.GetTailDummyCount(); l++)
				{
					GetOrCreateDummy(ref _3).transform.SetSiblingIndex(initChildIndex++);
				}
				num += flopGameCollectionSeriesData.GetTotalRow();
			}
		}
		for (int m = _2; m < m_itemCtrlList.Count; m++)
		{
			m_itemCtrlList.get_Item(m).SetActiveSafely(_1: false);
		}
		for (int n = _3; n < m_dummyList.Count; n++)
		{
			m_dummyList.get_Item(n).SetActiveSafely(_1: false);
		}
		if (_1)
		{
			m_scrollRect.verticalNormalizedPosition = 1f;
		}
	}

	private void ScrollToTab(int _1)
	{
		int num = 0;
		for (int i = 0; i < m_tabScrollViewContentLayout.transform.childCount; i++)
		{
			if (m_tabScrollViewContentLayout.transform.GetChild(i).gameObject.activeSelf)
			{
				num++;
			}
		}
		if (num > 2)
		{
			float num2 = m_tabScrollViewContentLayout.padding.left;
			float num3 = m_tabScrollViewContentLayout.padding.right;
			float x = m_tabScrollViewContentLayout.spacing.x;
			float x2 = m_tabScrollViewContentLayout.cellSize.x;
			float width = m_tabScrollView.viewport.rect.width;
			float num4 = num2 + num3 + (x2 + x) * (float)(num - 1) + x2 - width;
			if (!(num4 <= 0f))
			{
				float max = (num2 + (x2 + x) * (float)_1) / num4;
				float min = (num2 + (x2 + x) * (float)_1 + x2 - width) / num4;
				float value = Mathf.Clamp(m_tabScrollView.horizontalNormalizedPosition, min, max);
				m_tabScrollView.horizontalNormalizedPosition = Mathf.Clamp01(value);
			}
		}
	}

	private void ScrollToSeries(int _1, int _1)
	{
		if (_1 > 3)
		{
			float num = m_contentLayout.padding.top;
			float num2 = m_contentLayout.padding.bottom;
			float y = m_contentLayout.spacing.y;
			float y2 = m_contentLayout.cellSize.y;
			float height = m_scrollRect.viewport.rect.height;
			float num3 = num + num2 + (y2 + y) * (float)(_1 - 1) + y2 - height;
			if (!(num3 <= 0f))
			{
				float value = 1f - (y2 + y) * (float)_1 / num3;
				m_scrollRect.verticalNormalizedPosition = Mathf.Clamp01(value);
			}
		}
	}

	private List<FlopGameCollectionSeriesData> GetSeriesList(int _1)
	{
		if (m_collectionData == null || m_collectionData.tabs == null || m_collectionData.tabs.Count < 1)
		{
			return null;
		}
		for (int i = 0; i < m_collectionData.tabs.Count; i++)
		{
			if (m_collectionData.tabs.get_Item(i).tabId == _1)
			{
				return m_collectionData.tabs.get_Item(i).series;
			}
		}
		return null;
	}

	private FlopGameCollectionTabUIController GetOrCreateTab(ref int _1)
	{
		int num = _1 - m_tabCtrlList.Count + 1;
		for (int i = 0; i < num; i++)
		{
			FlopGameCollectionTabUIController flopGameCollectionTabUIController = GameObjectUtility.AddControllerToGameObject<FlopGameCollectionTabUIController>(GameObjectInstanteUtil.Instantiate(m_tabPrefab, m_tabScrollViewContentLayout.transform, _1: false));
			flopGameCollectionTabUIController.EventOnTabClick += OnEventTabClick;
			m_tabCtrlList.Add(flopGameCollectionTabUIController);
		}
		m_tabCtrlList.get_Item(_1).SetActiveSafely(_1: true);
		return m_tabCtrlList.get_Item(_1++);
	}

	private FlopGameCollectionItemUIController GetOrCreateItem(ref int _1)
	{
		int num = _1 - m_itemCtrlList.Count + 1;
		for (int i = 0; i < num; i++)
		{
			m_itemCtrlList.Add(CreateItem());
		}
		m_itemCtrlList.get_Item(_1).SetActiveSafely(_1: true);
		return m_itemCtrlList.get_Item(_1++);
	}

	private GameObject GetOrCreateDummy(ref int _1)
	{
		int num = _1 - m_dummyList.Count + 1;
		for (int i = 0; i < num; i++)
		{
			m_dummyList.Add(CreateDummy());
		}
		m_dummyList.get_Item(_1).SetActiveSafely(_1: true);
		return m_dummyList.get_Item(_1++);
	}

	private FlopGameCollectionItemUIController CreateItem()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_contentLayout.transform, _1: false);
		FlopGameCollectionItemUIController flopGameCollectionItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameCollectionItemUIController>(gameObject);
		flopGameCollectionItemUIController.EventOnItemClick = (Action<FlopGameCollectionItemUIController>)Delegate.Combine(flopGameCollectionItemUIController.EventOnItemClick, new Action<FlopGameCollectionItemUIController>(OnEventCollectionItemClick));
		gameObject.SetActive(value: true);
		RectTransform obj = gameObject.transform as RectTransform;
		obj.anchorMin = new Vector2(0f, 1f);
		obj.anchorMax = new Vector2(0f, 1f);
		return flopGameCollectionItemUIController;
	}

	private GameObject CreateDummy()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_dummyPrefab, m_contentLayout.transform, _1: false);
		gameObject.SetActive(value: true);
		return gameObject;
	}
}

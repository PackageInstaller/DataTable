using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookUIController : UIControllerBase
{
	public Action<FlopGameTreasureHandbookTabData, int> EventOnProgressBoxClick;

	public Action<FlopGameTreasureHandbookSeriesData> EventOnSeriesBoxClick;

	public Action<FlopGameTreasureHandbookItemData> EventOnReadBtnClick;

	private int m_currTab;

	private FlopGameTreasureHandbookData m_handbookData;

	private FlopGameTreasureHandbookSeriesData m_currSeriesData;

	private FlopGameTreasureHandbookItemData m_currItemData;

	private FlopGameTreasureHandbookBoxProgressUIController m_boxProgressCtrl;

	private CommonItemIconUIController m_itemIconCtrl;

	private List<BagItem> m_rewards;

	private List<FlopGameTreasureHandbookTabUIController> m_tabCtrlList = new List<FlopGameTreasureHandbookTabUIController>(2);

	private List<FlopGameTreasureHandbookSeriesUIController> m_seriesCtrlList = new List<FlopGameTreasureHandbookSeriesUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./DetailGroup/RightBookMark/TabGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabGroup;

	[AutoBind("./DetailGroup/RightBookMark/TabGroup/RechargeButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabPrefab;

	[AutoBind("./DetailGroup/RightGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_seriesScrollRect;

	[AutoBind("./DetailGroup/RightGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_seriesContentLayout;

	[AutoBind("./DetailGroup/RightGroup/ScrollView/Viewport/Content/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_seriesTitlePrefab;

	[AutoBind("./DetailGroup/RightGroup/ScrollView/Viewport/Content/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_seriesLayoutPrefab;

	[AutoBind("./DetailGroup/RightGroup/ProgressGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressGroup;

	[AutoBind("./DetailGroup/GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_readBtn;

	[AutoBind("./DetailGroup/GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_readBtnStateCtrl;

	[AutoBind("./DetailGroup/GotoButton/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_readBtnRewardObj;

	[AutoBind("./DetailGroup/GotoButton/Reward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_readBtnRewardImg;

	[AutoBind("./DetailGroup/LeftGroup/TitleGroup1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameTxt;

	[AutoBind("./DetailGroup/LeftGroup/TreasureDescriptionGroup/DescriptionPanel1/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemDescTxt;

	[AutoBind("./DetailGroup/LeftGroup/BackGroundStoryGroup/DescriptionPanel2/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemStoryTxt;

	[AutoBind("./DetailGroup/LeftGroup/TreasureDescriptionGroup/LeftItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./DetailGroup/LeftGroup/TreasureDescriptionGroup/LeftItemGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemQualityImg;

	[AutoBind("./DetailGroup/LeftGroup/TreasureDescriptionGroup/LeftItemGroup/OccupationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemFunctionGroup;

	[AutoBind("./DetailGroup/LeftGroup/TreasureDescriptionGroup/LeftItemGroup/OccupationGroup/OccupationImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemFunctionImg;

	public int currTab => m_currTab;

	public int currItemId
	{
		get
		{
			if (m_currItemData == null)
			{
				return 0;
			}
			return m_currItemData.id;
		}
	}

	public FlopGameTreasureHandbookData handbookData => m_handbookData;

	public FlopGameTreasureHandbookSeriesData currSeriesData => m_currSeriesData;

	public FlopGameTreasureHandbookItemData currItemData => m_currItemData;

	public FlopGameTreasureHandbookBoxProgressUIController boxProgressCtrl => m_boxProgressCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_readBtn", OnReadBtnClick);
		m_tabPrefab.SetActiveSafely(p2: false);
		m_seriesTitlePrefab.SetActiveSafely(p2: false);
		m_seriesLayoutPrefab.SetActiveSafely(p2: false);
		m_itemIconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null, p3: false);
		m_boxProgressCtrl = GameObjectUtility.AddControllerToGameObject<FlopGameTreasureHandbookBoxProgressUIController>(m_progressGroup);
		FlopGameTreasureHandbookBoxProgressUIController flopGameTreasureHandbookBoxProgressUIController = m_boxProgressCtrl;
		flopGameTreasureHandbookBoxProgressUIController.EventOnSlotClick = (Action<FlopGameTreasureHandbookTabData, int>)Delegate.Combine(flopGameTreasureHandbookBoxProgressUIController.EventOnSlotClick, new Action<FlopGameTreasureHandbookTabData, int>(OnEventProgressBoxClick));
	}

	public override void Clear()
	{
		base.Clear();
		for (int i = 0; i < m_tabCtrlList.Count; i++)
		{
			m_tabCtrlList.get_Item(i).Clear();
		}
		for (int j = 0; j < m_seriesCtrlList.Count; j++)
		{
			m_seriesCtrlList.get_Item(j).Clear();
		}
		m_handbookData = null;
		m_currSeriesData = null;
		m_currItemData = null;
		m_tabCtrlList.Clear();
		m_seriesCtrlList.Clear();
		if ((bool)m_boxProgressCtrl)
		{
			m_boxProgressCtrl.Clear();
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(FlopGameTreasureHandbookData p1, int p2 = 0, int p3 = 0, bool p4 = true)
	{
		m_handbookData = p1;
		SetSelectTab(p2);
		SetSelectItem(p3);
		RefreshTabs();
		RefreshSeriesScrollView(p4);
		RefreshSeriesSelectItem();
		RefreshBoxProgress();
		RefreshItemInfo();
		RefreshBackgroundStory();
		RefreshReadBtn();
	}

	private void RefreshTabs()
	{
		int p = 0;
		if (m_handbookData != null && m_handbookData.tabs != null)
		{
			for (int i = 0; i < m_handbookData.tabs.Count; i++)
			{
				FlopGameTreasureHandbookTabData flopGameTreasureHandbookTabData = m_handbookData.tabs.get_Item(i);
				if (flopGameTreasureHandbookTabData != null)
				{
					GetOrCreateTab(ref p).Refresh(flopGameTreasureHandbookTabData.id, flopGameTreasureHandbookTabData.tabName, flopGameTreasureHandbookTabData.ShowRedpoint(), flopGameTreasureHandbookTabData.id == m_currTab);
				}
			}
		}
		for (int j = p; j < m_tabCtrlList.Count; j++)
		{
			m_tabCtrlList.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	private void RefreshSeriesScrollView(bool p1 = true)
	{
		int p2 = 0;
		List<FlopGameTreasureHandbookSeriesData> seriesList = GetSeriesList(m_currTab);
		if (seriesList != null)
		{
			for (int i = 0; i < seriesList.Count; i++)
			{
				FlopGameTreasureHandbookSeriesData flopGameTreasureHandbookSeriesData = seriesList.get_Item(i);
				if (flopGameTreasureHandbookSeriesData != null)
				{
					FlopGameTreasureHandbookSeriesUIController orCreateSeries = GetOrCreateSeries(ref p2);
					orCreateSeries.SetSiblingIndex(p2 + 1);
					orCreateSeries.Refresh(flopGameTreasureHandbookSeriesData);
				}
			}
		}
		for (int j = p2; j < m_seriesCtrlList.Count; j++)
		{
			m_seriesCtrlList.get_Item(j).SetActive(p1: false);
		}
		if (p1)
		{
			m_seriesScrollRect.verticalNormalizedPosition = 1f;
		}
	}

	private void RefreshSeriesSelectItem()
	{
		for (int i = 0; i < m_seriesCtrlList.Count; i++)
		{
			if (m_seriesCtrlList.get_Item(i).gameObject.activeSelf)
			{
				m_seriesCtrlList.get_Item(i).SetSelectItem(currItemId);
			}
		}
	}

	private void RefreshBoxProgress()
	{
		m_boxProgressCtrl.Refresh(GetTabData(m_currTab));
	}

	private void RefreshItemInfo()
	{
		if (m_currItemData != null)
		{
			ConfigDataItemInfo itemInfoCfg = m_currItemData.itemInfoCfg;
			if (itemInfoCfg != null)
			{
				m_itemIconCtrl.SetItemInfo(itemInfoCfg);
			}
			else
			{
				m_itemIconCtrl.SetNoItemInfo();
			}
			if (m_currItemData.isOwned)
			{
				m_itemNameTxt.text = m_currItemData.name;
				m_itemDescTxt.text = m_currItemData.desc;
				m_itemQualityImg.enabled = true;
				UIUtility.SetRareImg(m_itemQualityImg, m_currItemData.rarity);
				m_itemFunctionGroup.SetActiveSafely(p2: true);
				m_itemFunctionImg.sprite = AssetUtility.GetSprite(m_currItemData.funcIcon);
			}
			else
			{
				m_itemNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateItemNotGet);
				m_itemDescTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SecretTreasureNotGet);
				m_itemIconCtrl.ShowUnknownState();
				m_itemQualityImg.enabled = false;
				m_itemFunctionGroup.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_itemIconCtrl.SetNoItemInfo();
			m_itemNameTxt.text = string.Empty;
			m_itemDescTxt.text = string.Empty;
			m_itemQualityImg.enabled = false;
			m_itemFunctionGroup.SetActiveSafely(p2: false);
		}
	}

	private void RefreshBackgroundStory()
	{
		if (m_currSeriesData != null)
		{
			if (m_currSeriesData.IsAnyItemOwned())
			{
				m_itemStoryTxt.text = m_currSeriesData.seriesStory;
			}
			else
			{
				m_itemStoryTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_SecretTreasureNotGet);
			}
		}
		else
		{
			m_itemStoryTxt.text = string.Empty;
		}
	}

	private void RefreshReadBtn()
	{
		if (m_currItemData != null)
		{
			m_readBtn.SetActiveSafely(p2: true);
			m_readBtnStateCtrl.SetToUIStateExtra((m_currItemData.rewardState == FlopGameRewardState.CanNotGet) ? "Grey" : "Normal", p2: true, p3: false);
			m_readBtnRewardObj.SetActiveSafely(m_currItemData.rewardState == FlopGameRewardState.CanGet);
			if (m_currItemData.rewardState == FlopGameRewardState.CanGet)
			{
				if (m_rewards == null)
				{
					m_rewards = new List<BagItem>(1);
				}
				m_rewards.Clear();
				m_currItemData.GetReward(m_rewards);
				if (m_rewards.Count > 0)
				{
					m_readBtnRewardImg.sprite = AssetUtility.GetSprite(BagItemHelper._0024SmB(m_rewards.get_Item(0).m_type, m_rewards.get_Item(0).m_itemId));
				}
				else
				{
					m_readBtnRewardImg.sprite = null;
				}
			}
		}
		else
		{
			m_readBtn.SetActiveSafely(p2: false);
		}
	}

	private void OnEventTabClick(int p1)
	{
		if (p1 != m_currTab)
		{
			RefreshView(m_handbookData, p1);
		}
	}

	private void OnEventSeriesBoxClick(FlopGameTreasureHandbookSeriesUIController p1)
	{
		if (EventOnSeriesBoxClick != null)
		{
			EventOnSeriesBoxClick(p1.seriesData);
		}
	}

	private void OnEventHandbookItemClick(FlopGameTreasureHandbookItemUIController p1, FlopGameTreasureHandbookSeriesData p2)
	{
		m_currItemData = p1.itemData;
		m_currSeriesData = p2;
		RefreshSeriesSelectItem();
		RefreshItemInfo();
		RefreshBackgroundStory();
		RefreshReadBtn();
	}

	private void OnReadBtnClick(UIControllerBase p1)
	{
		if (EventOnReadBtnClick != null)
		{
			EventOnReadBtnClick(m_currItemData);
		}
	}

	private void OnEventProgressBoxClick(FlopGameTreasureHandbookTabData p1, int p2)
	{
		if (EventOnProgressBoxClick != null)
		{
			EventOnProgressBoxClick(p1, p2);
		}
	}

	private void SetSelectTab(int p1)
	{
		m_currTab = p1;
		if (m_handbookData == null || m_handbookData.tabs == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_handbookData.tabs.Count; i++)
		{
			FlopGameTreasureHandbookTabData flopGameTreasureHandbookTabData = m_handbookData.tabs.get_Item(i);
			if (flopGameTreasureHandbookTabData != null && (p1 == 0 || p1 == flopGameTreasureHandbookTabData.id))
			{
				m_currTab = flopGameTreasureHandbookTabData.id;
				flag = true;
				break;
			}
		}
		if (!flag && m_handbookData.tabs.Count > 0)
		{
			m_currTab = m_handbookData.tabs.get_Item(0).id;
		}
	}

	private void SetSelectItem(int p1)
	{
		m_currItemData = null;
		m_currSeriesData = null;
		List<FlopGameTreasureHandbookSeriesData> seriesList = GetSeriesList(m_currTab);
		if (seriesList == null)
		{
			return;
		}
		for (int i = 0; i < seriesList.Count; i++)
		{
			FlopGameTreasureHandbookSeriesData flopGameTreasureHandbookSeriesData = seriesList.get_Item(i);
			if (flopGameTreasureHandbookSeriesData == null || flopGameTreasureHandbookSeriesData.items == null)
			{
				continue;
			}
			for (int j = 0; j < flopGameTreasureHandbookSeriesData.items.Count; j++)
			{
				if (p1 == 0 || flopGameTreasureHandbookSeriesData.items.get_Item(j).id == p1)
				{
					m_currItemData = flopGameTreasureHandbookSeriesData.items.get_Item(j);
					m_currSeriesData = flopGameTreasureHandbookSeriesData;
					return;
				}
			}
		}
		if (m_currItemData == null && seriesList != null && seriesList.Count > 0 && seriesList.get_Item(0).items != null && seriesList.get_Item(0).items.Count > 0)
		{
			m_currItemData = seriesList.get_Item(0).items.get_Item(0);
			m_currSeriesData = seriesList.get_Item(0);
		}
	}

	private FlopGameTreasureHandbookTabData GetTabData(int p1)
	{
		if (m_handbookData == null || m_handbookData.tabs == null || m_handbookData.tabs.Count < 1)
		{
			return null;
		}
		for (int i = 0; i < m_handbookData.tabs.Count; i++)
		{
			if (m_handbookData.tabs.get_Item(i).id == p1)
			{
				return m_handbookData.tabs.get_Item(i);
			}
		}
		return null;
	}

	private List<FlopGameTreasureHandbookSeriesData> GetSeriesList(int p1)
	{
		return GetTabData(p1)?.series;
	}

	private FlopGameTreasureHandbookTabUIController GetOrCreateTab(ref int p1)
	{
		int num = p1 - m_tabCtrlList.Count + 1;
		for (int i = 0; i < num; i++)
		{
			FlopGameTreasureHandbookTabUIController flopGameTreasureHandbookTabUIController = GameObjectUtility.AddControllerToGameObject<FlopGameTreasureHandbookTabUIController>(GameObjectInstanteUtil.Instantiate(m_tabPrefab, m_tabGroup.transform, p3: false));
			flopGameTreasureHandbookTabUIController.EventOnTabClick += OnEventTabClick;
			m_tabCtrlList.Add(flopGameTreasureHandbookTabUIController);
		}
		m_tabCtrlList.get_Item(p1).SetActiveSafely(p2: true);
		return m_tabCtrlList.get_Item(p1++);
	}

	private FlopGameTreasureHandbookSeriesUIController GetOrCreateSeries(ref int p1)
	{
		int num = p1 - m_seriesCtrlList.Count + 1;
		for (int i = 0; i < num; i++)
		{
			m_seriesCtrlList.Add(CreateSeriesCtrl());
		}
		m_seriesCtrlList.get_Item(p1).SetActive(p1: true);
		return m_seriesCtrlList.get_Item(p1++);
	}

	private FlopGameTreasureHandbookSeriesUIController CreateSeriesCtrl()
	{
		GameObject p = GameObjectInstanteUtil.Instantiate(m_seriesTitlePrefab, m_seriesContentLayout.transform, p3: false);
		GameObject layoutGroup = GameObjectInstanteUtil.Instantiate(m_seriesLayoutPrefab, m_seriesContentLayout.transform, p3: false);
		FlopGameTreasureHandbookSeriesUIController flopGameTreasureHandbookSeriesUIController = GameObjectUtility.AddControllerToGameObject<FlopGameTreasureHandbookSeriesUIController>(p);
		flopGameTreasureHandbookSeriesUIController.m_layoutGroup = layoutGroup;
		flopGameTreasureHandbookSeriesUIController.EventOnBoxRewardBtnClick = OnEventSeriesBoxClick;
		flopGameTreasureHandbookSeriesUIController.EventOnItemClick = OnEventHandbookItemClick;
		flopGameTreasureHandbookSeriesUIController.OnCreate();
		flopGameTreasureHandbookSeriesUIController.SetActive(p1: true);
		return flopGameTreasureHandbookSeriesUIController;
	}
}

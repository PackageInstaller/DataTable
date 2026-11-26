using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleBattlePassReward : UIModule, IUpdateSystem
{
	protected const string ON_CLICK_GET_ALL = "onClickGetAll";

	protected const string ON_CLICK_UPGRADE = "onClickUpgrade";

	protected const string ACTIVE_CONST_REWARD_INFO = "activeConstRewardInfo";

	protected const string TXT_NORMAL_REWARD_TITLE = "txtNormalRewardTitle";

	protected const string TXT_PREMIUM_REWARD_TITLE = "txtPremiumRewardTitle";

	protected const string ON_CLICK_PREMIUM = "onClickPremium";

	protected const string ACTIVE_PREMIUM_LOCK = "activePremiumLock";

	protected const string ACTIVE_GET_ALL_BTN = "activeGetAllBtn";

	protected const string TXT_BUY_PREMIUM_DESC = "txtBuyPremiumDesc";

	protected const string TXT_BUY_PREMIUM = "txtBuyPremium";

	protected const string ACTIVE_BUY_PREMIUM_DESC = "activeBuyPremiumDesc";

	protected const string ACTIVE_BUY_PREMIUM_BTN = "activeBuyPremiumBtn";

	protected const string TXT_GET_ALL = "txtGetAll";

	protected const string ACTIVE_LOGO_ADVANCE = "activeLogoAdvance";

	protected const string ACTIVE_LOGO_LUXURY = "activeLogoLuxury";

	protected LButtonBinderWrap<UnityAction> m_onClickGetAll;

	protected LButtonBinderWrap<UnityAction> m_onClickUpgrade;

	protected GameObjectBinderWrapBool m_activeConstRewardInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalRewardTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPremiumRewardTitle;

	protected LButtonBinderWrap<UnityAction> m_onClickPremium;

	protected GameObjectBinderWrapBool m_activePremiumLock;

	protected GameObjectBinderWrapBool m_activeGetAllBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuyPremiumDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBuyPremium;

	protected GameObjectBinderWrapBool m_activeBuyPremiumDesc;

	protected GameObjectBinderWrapBool m_activeBuyPremiumBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGetAll;

	protected GameObjectBinderWrapBool m_activeLogoAdvance;

	protected GameObjectBinderWrapBool m_activeLogoLuxury;

	protected const string INPUT_ACTION_MGR = "inputActionMgr";

	protected const string NAV_MGR = "navMgr";

	protected const string RECT_CONTENT = "rectContent";

	protected const string RECT_VIEWPORT = "rectViewport";

	protected const string REDDOT = "reddot";

	protected const string CONST_REWARD_RECT = "constRewardRect";

	protected const string REWARD_TABLE_VIEW = "rewardTableView";

	protected UIInputActionBinding m_inputActionMgr;

	protected UINavigationBinding m_navMgr;

	protected RectTransform m_rectContent;

	protected RectTransform m_rectViewport;

	protected RectTransform m_reddot;

	protected RectTransform m_constRewardRect;

	protected LTableView m_rewardTableView;

	private TableComponent<CellBattlePassReward> m_rewardsComp;

	private CellBattlePassReward m_constReward;

	private ReadOnlyCollection<uint> m_cacheRewardIdList;

	private ReadOnlyCollection<uint> m_cacheSpecialDisplayRewardIdList;

	private ReadOnlyCollection<int> m_cacheSpecialDisplayRewardLevel;

	private int m_cacheConstRewardIndex = -1;

	private float m_updateInterval = 0.1f;

	private float m_updateTimer;

	private float m_lastContentPosX = float.NaN;

	private float m_scrollThreshold = 5f;

	private bool bNeedRefreshSpecialRewardsInfo;

	private TimerComponent timerComp;

	private const string NAV_AREA_REWARD_INFOS = "AreaRewardInfos";

	private const string BOTTOM_GROUP_REWARD_LIST = "GroupRewardList";

	private const string BOTTOM_GROUP_REWARD_ITEM = "GroupRewardItem";

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputActionMgr = bind.GetComponent<UIInputActionBinding>("inputActionMgr");
		m_navMgr = bind.GetComponent<UINavigationBinding>("navMgr");
		m_rectContent = bind.GetComponent<RectTransform>("rectContent");
		m_rectViewport = bind.GetComponent<RectTransform>("rectViewport");
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_constRewardRect = bind.GetComponent<RectTransform>("constRewardRect");
		m_rewardTableView = bind.GetComponent<LTableView>("rewardTableView");
		m_onClickGetAll = new LButtonBinderWrap<UnityAction>("onClickGetAll", bind);
		m_onClickUpgrade = new LButtonBinderWrap<UnityAction>("onClickUpgrade", bind);
		m_activeConstRewardInfo = new GameObjectBinderWrapBool("activeConstRewardInfo", bind);
		m_txtNormalRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txtNormalRewardTitle", bind);
		m_txtPremiumRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txtPremiumRewardTitle", bind);
		m_onClickPremium = new LButtonBinderWrap<UnityAction>("onClickPremium", bind);
		m_activePremiumLock = new GameObjectBinderWrapBool("activePremiumLock", bind);
		m_activeGetAllBtn = new GameObjectBinderWrapBool("activeGetAllBtn", bind);
		m_txtBuyPremiumDesc = new LTextMeshProUGUIBinderWrap<string>("txtBuyPremiumDesc", bind);
		m_txtBuyPremium = new LTextMeshProUGUIBinderWrap<string>("txtBuyPremium", bind);
		m_activeBuyPremiumDesc = new GameObjectBinderWrapBool("activeBuyPremiumDesc", bind);
		m_activeBuyPremiumBtn = new GameObjectBinderWrapBool("activeBuyPremiumBtn", bind);
		m_txtGetAll = new LTextMeshProUGUIBinderWrap<string>("txtGetAll", bind);
		m_activeLogoAdvance = new GameObjectBinderWrapBool("activeLogoAdvance", bind);
		m_activeLogoLuxury = new GameObjectBinderWrapBool("activeLogoLuxury", bind);
	}

	public override void Created()
	{
		m_constReward = AddModule<CellBattlePassReward, GameObject>(this, m_constRewardRect.gameObject);
		m_rewardsComp = AddComponent<TableComponent<CellBattlePassReward>>();
		timerComp = AddComponent<TimerComponent>();
		LTableView rewardTableView = m_rewardTableView;
		rewardTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardTableView.cellOnUseDelegate, new CellOnUseDelegate(OnListView_Generate));
		LTableView rewardTableView2 = m_rewardTableView;
		rewardTableView2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(rewardTableView2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_Release));
		LTableView rewardTableView3 = m_rewardTableView;
		rewardTableView3.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(rewardTableView3.refreshCellsFinish, new RefreshCellsFinish(OnListView_RefreshFinish));
		m_onClickGetAll.Add = OnClickGetAll;
		m_onClickUpgrade.Add = OnClickBuyPremium;
		m_onClickPremium.Add = OnClickBuyPremium;
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
		m_txtNormalRewardTitle.Value = data.commonName.value;
		RefreshLuxuryLogoAndText();
		m_txtBuyPremiumDesc.Value = TDWordsTable.GetValue("ui_battlepass_unlock_desc");
		m_txtGetAll.Value = TDWordsTable.GetValue("ui_battlepass_allclaim");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		RegisterShortcut();
		SetBottomShortcut(isItem: false);
		string rewardRootSubRedDotName = store.GetRewardRootSubRedDotName();
		AzurWorld.RedDotMgr.BindRedDotRenderer(rewardRootSubRedDotName, m_reddot.gameObject);
		timerComp.AddTimer("BuyPremiumTimer", OnTimerCallback, 1f);
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		UnregisterShortcut();
		timerComp.ClearTimer();
		string rewardRootSubRedDotName = store.GetRewardRootSubRedDotName();
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(rewardRootSubRedDotName);
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.RewardsGainStateUpdate, OnRewardStateUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.PremiumStateUpdate, OnBuyPremiumStateUpdate);
		m_rewardTableView.onValueChanged.AddListener(OnRewardScrollValueChanged);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.RewardsGainStateUpdate, OnRewardStateUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.PremiumStateUpdate, OnBuyPremiumStateUpdate);
		m_rewardTableView.onValueChanged.RemoveListener(OnRewardScrollValueChanged);
	}

	private void OnRewardScrollValueChanged(Vector2 pos)
	{
		CheckUpdateSpecialReward();
	}

	public void RefreshView()
	{
		m_cacheConstRewardIndex = -1;
		bool value = !store.HasBuyPremium();
		m_activePremiumLock.Value = value;
		m_cacheRewardIdList = store.GetRewardIds().AsReadOnly();
		m_cacheSpecialDisplayRewardIdList = store.GetSpecialDisplayRewardIds().AsReadOnly();
		m_cacheSpecialDisplayRewardLevel = store.GetSpecialDisplayRewardLevels().AsReadOnly();
		bNeedRefreshSpecialRewardsInfo = true;
		m_rewardTableView.totalCount = m_cacheRewardIdList.Count;
		int num = CalcDefaultScrollIndex();
		m_rewardTableView.ReloadData(num, fillViewRect: true, refreshImmediately: true);
		SimpleUpdateCurSpecialReward(num + 1);
		CheckShowGetAll();
		UpdateBuyPremiumBtn();
		UpdateBuyStateText();
	}

	private void RefreshLuxuryLogoAndText()
	{
		bool flag = store.HasBuyPremiumPro();
		m_activeLogoAdvance.Value = !flag;
		m_activeLogoLuxury.Value = flag;
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
		m_txtPremiumRewardTitle.Value = (flag ? data.luxuryName.value : data.advancedName.value);
	}

	public void RefreshDefaultPos()
	{
		GetDefaultScrollToIndex();
	}

	private void CheckShowGetAll()
	{
		bool value = store.HasAnyRewardGainable();
		m_activeGetAllBtn.Value = value;
	}

	public void OnUpdate(float time)
	{
		m_updateTimer += time;
		if (!(m_updateTimer < m_updateInterval))
		{
			m_updateTimer = 0f;
			CheckUpdateSpecialReward();
		}
	}

	private void CheckUpdateSpecialReward()
	{
		if (m_cacheSpecialDisplayRewardIdList != null && m_cacheSpecialDisplayRewardIdList.Count > 0)
		{
			float x = m_rectContent.anchoredPosition.x;
			if (float.IsNaN(m_lastContentPosX) || !(Mathf.Abs(x - m_lastContentPosX) < m_scrollThreshold))
			{
				m_lastContentPosX = x;
				UpdateCurSpecialReward();
			}
		}
	}

	private void UpdateCurSpecialReward()
	{
		if (m_cacheSpecialDisplayRewardIdList != null && m_cacheSpecialDisplayRewardIdList.Count > 0)
		{
			int showSpecialRewardIndex = GetShowSpecialRewardIndex();
			if (showSpecialRewardIndex != m_cacheConstRewardIndex)
			{
				m_cacheConstRewardIndex = showSpecialRewardIndex;
				bool flag = showSpecialRewardIndex < m_cacheSpecialDisplayRewardIdList.Count;
				m_activeConstRewardInfo.Value = flag;
				if (flag)
				{
					SetConstSpecialRewardInfo(showSpecialRewardIndex);
				}
			}
		}
		else
		{
			m_activeConstRewardInfo.Value = false;
		}
	}

	private int GetShowSpecialRewardIndex()
	{
		int result = 0;
		if (m_cacheSpecialDisplayRewardIdList != null && m_cacheSpecialDisplayRewardLevel.Count > 0)
		{
			int num = store.GetMaxLevel();
			float width = m_rectViewport.rect.width;
			float x = m_rectContent.anchoredPosition.x;
			foreach (KeyValuePair<GameObject, CellBattlePassReward> cell in m_rewardsComp.GetCells())
			{
				CellBattlePassReward value = cell.Value;
				if (value == null || !(value.gameObject != null))
				{
					continue;
				}
				LayoutElement cachedLayoutElement = value.CachedLayoutElement;
				RectTransform cachedRectTransform = value.CachedRectTransform;
				if (!(cachedLayoutElement == null) && !(cachedRectTransform == null))
				{
					float preferredWidth = cachedLayoutElement.preferredWidth;
					float num2 = x + cachedRectTransform.anchoredPosition.x;
					if (num2 - preferredWidth / 2f <= width && num2 + preferredWidth / 2f >= width)
					{
						num = ((!(num2 < width + 12f)) ? (value.GetCacheLevel() - 1) : value.GetCacheLevel());
						break;
					}
				}
			}
			num--;
			num = math.max(num, 1);
			for (int i = 0; i < m_cacheSpecialDisplayRewardLevel.Count; i++)
			{
				int num3 = m_cacheSpecialDisplayRewardLevel.get_Item(i);
				if (num < num3)
				{
					break;
				}
				result = i + 1;
			}
		}
		return result;
	}

	private void SetConstSpecialRewardInfo(int index)
	{
		if (m_cacheSpecialDisplayRewardIdList != null && index < m_cacheSpecialDisplayRewardIdList.Count)
		{
			uint rewardCfgId = m_cacheSpecialDisplayRewardIdList.get_Item(index);
			m_constReward.SetData(rewardCfgId, isConstSpecialReward: true);
		}
	}

	private void OnListView_Generate(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassReward cellBattlePassReward = m_rewardsComp.Spawn(cell.gameObject);
		uint rewardCfgId = m_cacheRewardIdList.get_Item(cell.id);
		cellBattlePassReward.SetData(rewardCfgId);
		m_rewardTableView.SetTableComponent(bAdd: true, cell.id, cellBattlePassReward);
	}

	private void OnListView_Release(LTableViewCell cell)
	{
		m_rewardsComp.GetCellByObject(cell.gameObject)?.OnRecycle();
	}

	private void OnListView_RefreshFinish()
	{
		if (bNeedRefreshSpecialRewardsInfo)
		{
			bNeedRefreshSpecialRewardsInfo = false;
			UpdateCurSpecialReward();
		}
	}

	private void OnRewardStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		CheckShowGetAll();
	}

	private void OnBuyPremiumStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		bool value = !store.HasBuyPremium();
		m_activePremiumLock.Value = value;
		UpdateBuyStateText();
		RefreshLuxuryLogoAndText();
	}

	private void UpdateCurScrollPos()
	{
	}

	private int CalcDefaultScrollIndex()
	{
		int minRewardableIndex = GetMinRewardableIndex();
		if (minRewardableIndex >= 0)
		{
			return minRewardableIndex;
		}
		int nextLevelIndex = GetNextLevelIndex();
		if (nextLevelIndex < 0)
		{
			return 0;
		}
		return nextLevelIndex;
	}

	private void GetDefaultScrollToIndex()
	{
		int num = CalcDefaultScrollIndex();
		m_rewardTableView.FocusItemIndex(num, force: true, immediately: true);
		SimpleUpdateCurSpecialReward(num + 1);
	}

	private void SimpleUpdateCurSpecialReward(int firstItemLevel)
	{
		int num = 5;
		int num2 = firstItemLevel + num;
		int maxLevel = store.GetMaxLevel();
		num2 = ((num2 > maxLevel) ? maxLevel : num2);
		int num3;
		if (m_cacheSpecialDisplayRewardLevel == null || m_cacheSpecialDisplayRewardLevel.Count <= 0)
		{
			num3 = 0;
		}
		else
		{
			ReadOnlyCollection<int> cacheSpecialDisplayRewardLevel = m_cacheSpecialDisplayRewardLevel;
			num3 = cacheSpecialDisplayRewardLevel.get_Item(cacheSpecialDisplayRewardLevel.Count - 1);
		}
		int num4 = num3;
		bool flag = num2 <= num4;
		m_activeConstRewardInfo.Value = flag;
		if (flag && m_cacheSpecialDisplayRewardLevel != null)
		{
			int constSpecialRewardInfo = 0;
			for (int i = 0; i < m_cacheSpecialDisplayRewardLevel.Count && num2 >= m_cacheSpecialDisplayRewardLevel.get_Item(i); i++)
			{
				constSpecialRewardInfo = i + 1;
			}
			SetConstSpecialRewardInfo(constSpecialRewardInfo);
		}
	}

	private int GetMinRewardableIndex()
	{
		int result = -1;
		for (int i = 0; i < m_cacheRewardIdList.Count; i++)
		{
			uint rewardId = m_cacheRewardIdList.get_Item(i);
			bool flag = store.CheckIsAbleToGain(rewardId, isPremium: false);
			bool flag2 = store.CheckIsAbleToGain(rewardId, isPremium: true);
			if (flag | flag2)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private int GetNextLevelIndex()
	{
		uint curLevel = store.GetCurLevel();
		return Math.Min(m_cacheRewardIdList.Count - 1, (int)curLevel);
	}

	private void OnClickGetAll()
	{
		store.ReqGetAllLevelReward();
	}

	private void OnClickBuyPremium()
	{
		if (store.IsBuyPremiumTimeBeforeLimit())
		{
			UIManager.Open("pageBattlePassBuyPremium");
		}
	}

	private void UpdateBuyStateText()
	{
		if (store.HasBuyPremium())
		{
			m_activeBuyPremiumDesc.Value = false;
			if (store.HasBuyPremiumPro())
			{
				m_txtBuyPremium.Value = TDWordsTable.GetValue("ui_battlepass_already_unlock_luxury");
			}
			else
			{
				m_txtBuyPremium.Value = TDWordsTable.GetValue("ui_battlepass_unlock_luxury");
			}
		}
		else
		{
			m_activeBuyPremiumDesc.Value = true;
			m_txtBuyPremium.Value = TDWordsTable.GetValue("ui_battlepass_unlock_advanced");
		}
	}

	private void UpdateBuyPremiumBtn()
	{
		bool value = store.IsBuyPremiumTimeBeforeLimit();
		m_activeBuyPremiumBtn.Value = value;
	}

	private void OnTimerCallback(float delta)
	{
		UpdateBuyPremiumBtn();
	}

	public bool OnPageEscGamepad()
	{
		if ((bool)m_navMgr && m_navMgr.navigationEnabled)
		{
			m_navMgr.navigationEnabled = false;
			SetBottomShortcut(isItem: false);
			return true;
		}
		return false;
	}

	private void OnGamepadFocusOnRewardList(bool isPress)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == parent as Page && (bool)m_navMgr && !m_navMgr.navigationEnabled)
		{
			m_navMgr.navigationEnabled = true;
			m_navMgr.DisableAllArea(shouldCleanCachedSelected: true);
			m_navMgr.SelectArea("AreaRewardInfos");
			SetBottomShortcut(isItem: true);
		}
	}

	private void RegisterShortcut()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R3, OnGamepadFocusOnRewardList);
	}

	private void UnregisterShortcut()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R3, OnGamepadFocusOnRewardList);
	}

	public void SetBottomShortcut(bool isItem)
	{
		string changeGroupName = (isItem ? "GroupRewardItem" : "GroupRewardList");
		BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
		{
			moduleOrPageName = "moduleBattlePassReward",
			changeGroupName = changeGroupName
		};
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
	}
}

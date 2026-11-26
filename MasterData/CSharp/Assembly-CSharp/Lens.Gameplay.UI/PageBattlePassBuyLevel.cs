using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassBuyLevel")]
public class PageBattlePassBuyLevel : Page, ICheckable
{
	protected const string TXT_LEVEL_TIP = "txtLevelTip";

	protected const string TXT_COST_TITLE = "txtCostTitle";

	protected const string IMG_RES = "imgRes";

	protected const string TXT_TITLE = "txtTitle";

	protected const string TXT_SHOW_LEVEL = "txtShowLevel";

	protected const string TXT_TO_LEVEL = "txtToLevel";

	protected const string TXT_REMAIN_TIME = "txtRemainTime";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string ON_CLICK_BUY = "onClickBuy";

	protected const string ON_CLICK_BG_CLOSE = "onClickBgClose";

	protected const string ACTIVE_ICON_BG = "activeIconBg";

	protected const string ACTIVE_UNLOCKED_BG = "activeUnlockedBg";

	protected const string ACTIVE_LOCKED_BG = "activeLockedBg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevelTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCostTitle;

	protected LImageBinderWrap<string> m_imgRes;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtShowLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtToLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickBuy;

	protected LButtonBinderWrap<UnityAction> m_onClickBgClose;

	protected GameObjectBinderWrapBool m_activeIconBg;

	protected GameObjectBinderWrapBool m_activeUnlockedBg;

	protected GameObjectBinderWrapBool m_activeLockedBg;

	protected const string CANVAS_GROUP_ROOT = "canvasGroupRoot";

	protected const string ANIM_CONTENT = "anim_Content";

	protected const string TXT_NAME_E = "txtNameE";

	protected const string TXT_BUY = "txtBuy";

	protected const string TXT_COST_NUM = "txtCostNum";

	protected const string RECT_CONTENT = "rectContent";

	protected const string RECT_MODULE_SELECT_NUM = "rectModuleSelectNum";

	protected const string GRID_VIEW_REWARD = "gridViewReward";

	protected CanvasGroup m_canvasGroupRoot;

	protected Animation m_animContent;

	protected LTextMeshProUGUI m_txtNameE;

	protected LTextMeshProUGUI m_txtBuy;

	protected LTextMeshProUGUI m_txtCostNum;

	protected RectTransform m_rectContent;

	protected RectTransform m_rectModuleSelectNum;

	protected LGridView m_gridViewReward;

	private ModuleSelectNum moduleSelectNum;

	private TableComponent<CellBattlePassIconBag> m_rewardsComp;

	private int buyLevelNum = 1;

	private int costNum;

	private TimerComponent timerComp;

	private bool bFirstEnterNoAnim;

	private List<List<int>> m_cacheRewards = new List<List<int>>();

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_canvasGroupRoot = bind.GetComponent<CanvasGroup>("canvasGroupRoot");
		m_animContent = bind.GetComponent<Animation>("anim_Content");
		m_txtNameE = bind.GetComponent<LTextMeshProUGUI>("txtNameE");
		m_txtBuy = bind.GetComponent<LTextMeshProUGUI>("txtBuy");
		m_txtCostNum = bind.GetComponent<LTextMeshProUGUI>("txtCostNum");
		m_rectContent = bind.GetComponent<RectTransform>("rectContent");
		m_rectModuleSelectNum = bind.GetComponent<RectTransform>("rectModuleSelectNum");
		m_gridViewReward = bind.GetComponent<LGridView>("gridViewReward");
		m_txtLevelTip = new LTextMeshProUGUIBinderWrap<string>("txtLevelTip", bind);
		m_txtCostTitle = new LTextMeshProUGUIBinderWrap<string>("txtCostTitle", bind);
		m_imgRes = new LImageBinderWrap<string>("imgRes", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_txtShowLevel = new LTextMeshProUGUIBinderWrap<string>("txtShowLevel", bind);
		m_txtToLevel = new LTextMeshProUGUIBinderWrap<string>("txtToLevel", bind);
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainTime", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_onClickBuy = new LButtonBinderWrap<UnityAction>("onClickBuy", bind);
		m_onClickBgClose = new LButtonBinderWrap<UnityAction>("onClickBgClose", bind);
		m_activeIconBg = new GameObjectBinderWrapBool("activeIconBg", bind);
		m_activeUnlockedBg = new GameObjectBinderWrapBool("activeUnlockedBg", bind);
		m_activeLockedBg = new GameObjectBinderWrapBool("activeLockedBg", bind);
	}

	public override void Created()
	{
		moduleSelectNum = AddModule<ModuleSelectNum, GameObject>(this, m_rectModuleSelectNum.gameObject);
		m_rewardsComp = AddComponent<TableComponent<CellBattlePassIconBag>>();
		LGridView gridViewReward = m_gridViewReward;
		gridViewReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewReward.cellOnUseDelegate, new CellOnUseDelegate(OnListView_Generate));
		LGridView gridViewReward2 = m_gridViewReward;
		gridViewReward2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridViewReward2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_Release));
		timerComp = AddComponent<TimerComponent>();
		m_onClickClose.Add = OnClickClose;
		m_onClickBgClose.Add = OnClickClose;
		m_onClickBuy.Add = OnClickConfirm;
		m_txtShowLevel.Value = "";
		m_txtToLevel.Value = TDWordsTable.GetValue("ui_battlepass_purchase_level_desc");
		m_txtTitle.Value = TDWordsTable.GetValue("ui_battlepass_purchase_level_title");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_canvasGroupRoot.blocksRaycasts = false;
		m_canvasGroupRoot.interactable = false;
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(store.GetBuyLevelCostCurrencyId());
		m_imgRes.Value = data.icon[0] ?? string.Empty;
		moduleSelectNum.OnRefresh = OnSelectRefresh;
		bFirstEnterNoAnim = true;
		int defaultBuyLevelNum = GetDefaultBuyLevelNum();
		UpdateNumSelectModule(defaultBuyLevelNum);
		UpdateBuyLevel(defaultBuyLevelNum);
		UpdateRemainTime(0f);
		LayoutRebuilder.ForceRebuildLayoutImmediate((m_txtRemainTime.bindData.obj as LTextMeshProUGUI)?.transform as RectTransform);
	}

	public bool Check(UIOptions options)
	{
		if (store.IsMaxLevel())
		{
			return false;
		}
		return BattlePassStore.CheckShowBattlePass();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		timerComp.AddTimer("BuyLevelRemainTime", UpdateRemainTime, 1f);
		m_canvasGroupRoot.blocksRaycasts = true;
		m_canvasGroupRoot.interactable = true;
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		timerComp.ClearTimer();
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	private void UpdateNumSelectModule(int defaultNum)
	{
		int maxBuyLevel = store.GetMaxBuyLevel();
		if (maxBuyLevel < 1)
		{
			MJLog.LogError("已达最大等级，无法继续购买等级", ELogModule.BattlePass);
			UIManager.Close(name);
		}
		else
		{
			moduleSelectNum.initModule(null, null, maxBuyLevel, 1, defaultNum);
		}
	}

	private int GetDefaultBuyLevelNum()
	{
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(store.GetBuyLevelCostCurrencyId());
		int buyLevelCostNum = store.GetBuyLevelCostNum();
		int value = (int)Mathf.Floor((float)currencyNum / (float)buyLevelCostNum);
		int num = store.GetMaxBuyLevel();
		if (num < 1)
		{
			num = 1;
		}
		return Mathf.Clamp(value, 1, num);
	}

	private void UpdateBuyLevel(int targetLevel)
	{
		int value = targetLevel;
		int num = store.GetMaxBuyLevel();
		if (num < 1)
		{
			num = 1;
		}
		value = Mathf.Clamp(value, 1, num);
		bool flag = value != buyLevelNum;
		buyLevelNum = value;
		uint curLevel = store.GetCurLevel();
		m_txtLevelTip.Value = TDWordsTable.Get("ui_battlepass_purchase_level_reward", curLevel + buyLevelNum);
		m_txtShowLevel.Value = $"{curLevel + buyLevelNum}";
		UpdateBuyLevelCost();
		UpdateBuyLevelRewardPreview();
		if (bFirstEnterNoAnim)
		{
			bFirstEnterNoAnim = false;
		}
		else if (flag)
		{
			m_animContent.Stop();
			m_animContent.Play("anim_battlepass_buylevel_content_change");
			AudioManager.Play("Play_SFX_System_UI_SeasonPass_AddLevel");
		}
	}

	private void UpdateBuyLevelCost()
	{
		costNum = store.GetBuyLevelCostNum() * buyLevelNum;
		m_txtCostNum.text = $"{costNum}";
		RefreshCostColor();
	}

	private void RefreshCostColor()
	{
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(store.GetBuyLevelCostCurrencyId());
		int buyLevelCostCurrencyId = store.GetBuyLevelCostCurrencyId();
		if (currencyNum >= costNum)
		{
			m_txtNameE.color = Color.white;
			m_txtCostNum.color = Color.white;
			m_txtBuy.color = Color.white;
			m_activeIconBg.Value = false;
			m_activeUnlockedBg.Value = true;
			m_activeLockedBg.Value = false;
		}
		else
		{
			m_txtNameE.color = new Color(0.35f, 0.4f, 0.47f);
			m_txtCostNum.color = new Color(0.95f, 0.34f, 0.34f);
			m_txtBuy.color = new Color(0.37f, 0.42f, 0.52f);
			m_activeIconBg.Value = buyLevelCostCurrencyId == 1;
			m_activeUnlockedBg.Value = false;
			m_activeLockedBg.Value = true;
		}
	}

	private void UpdateBuyLevelRewardPreview()
	{
		Dictionary<int, Dictionary<int, int>> dictionary = new Dictionary<int, Dictionary<int, int>>();
		bool flag = store.HasBuyPremium();
		int curLevel = (int)store.GetCurLevel();
		for (int i = curLevel + 1; i <= curLevel + buyLevelNum; i++)
		{
			TDBattlePassReward data = TDBaseTable<TDBattlePassRewardTable, TDBattlePassReward, int>.GetData((int)store.GetRewardIdByLevel(i));
			RecordRewardInfos(data.commonReward, dictionary);
			if (flag)
			{
				RecordRewardInfos(data.advancedReward, dictionary);
			}
		}
		m_cacheRewards.Clear();
		foreach (KeyValuePair<int, Dictionary<int, int>> item in dictionary)
		{
			int key = item.Key;
			foreach (KeyValuePair<int, int> item2 in item.Value)
			{
				List<int> list = new List<int>();
				list.Add(key);
				list.Add(item2.Key);
				list.Add(item2.Value);
				m_cacheRewards.Add(list);
			}
		}
		m_cacheRewards.Sort(store.SortReward);
		m_gridViewReward.totalCount = m_cacheRewards.Count;
		m_gridViewReward.ReloadData();
		m_rectContent.SetAnchoredPosition(m_rectContent.anchoredPosition.x, 0f);
	}

	private void RecordRewardInfos(string rewardStr, Dictionary<int, Dictionary<int, int>> tempInfos)
	{
		List<List<int>> retList = new List<List<int>>();
		rewardStr.ToListList(ref retList);
		foreach (List<int> item in retList)
		{
			int key = item.get_Item(0);
			int key2 = item.get_Item(1);
			int num = item.get_Item(2);
			if (!tempInfos.TryGetValue(key, out var value))
			{
				value = new Dictionary<int, int>();
				tempInfos.set_Item(key, value);
			}
			if (!value.TryGetValue(key2, out var _))
			{
				value.set_Item(key2, 0);
			}
			value.get_Item(key2) += num;
		}
	}

	private void OnSelectRefresh()
	{
		int num = moduleSelectNum.Num;
		UpdateBuyLevel(num);
	}

	private void OnClickConfirm()
	{
		ChargeUtil.CommonDiamondExchangeCheck(costNum, OnBuyLevel);
	}

	private void OnBuyLevel(bool freeDiamondOnly)
	{
		store.ReqBuyLevel(buyLevelNum);
		UIManager.Close(name);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnListView_Generate(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassIconBag cellBattlePassIconBag = m_rewardsComp.Spawn(cell.gameObject);
		List<int> list = m_cacheRewards.get_Item(cell.id);
		cellBattlePassIconBag.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2));
		m_gridViewReward.SetTableComponent(bAdd: true, cell.id, cellBattlePassIconBag);
	}

	private void OnListView_Release(LTableViewCell cell)
	{
	}

	private void UpdateRemainTime(float delta)
	{
		double nowServer = TimeUtility.NowServer;
		int num = (int)math.floor(store.GetCurBattlePassTaskEndTimeStamp() - nowServer);
		if (num <= 0)
		{
			UIManager.Close(name);
			return;
		}
		string value = store.FormatTimeStr(num);
		m_txtRemainTime.Value = value;
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		RefreshCostColor();
	}
}

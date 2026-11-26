using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageNestCoopRewardPreview")]
public class PageNestCoopRewardPreview : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem
{
	private const string TXT_CATCH_TITLE = "TXT_CATCH_TITLE";

	private const string TXT_CATCH_DAY_LIMIT = "TXT_CATCH_DAY_LIMIT";

	private const string TXT_DIFF_NAME = "TXT_DIFF_NAME";

	private const string TXT_DIFF_DESC = "TXT_DIFF_DESC";

	private const string TXT_REWARD_TITLE = "TXT_REWARD_TITLE";

	private const string TXT_DAY_LIMIT_TITLE = "TXT_DAY_LIMIT_TITLE";

	private const string TXT_DAY_LIMIT_NUM = "TXT_DAY_LIMIT_NUM";

	private const string IMG_CURRENCY_ICON = "IMG_CURRENCY_ICON";

	private const string IMG_DIFF_BG_ICON = "IMG_DIFF_BG_ICON";

	private LTextMeshProUGUIBinderWrap<string> m_txtCatchTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtCatchDayLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtDiffName;

	private LTextMeshProUGUIBinderWrap<string> m_txtDiffDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtDayLimitTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtDayLimitNum;

	private LImageBinderWrap<string> m_imgCurrencyIcon;

	private LImageBinderWrap<string> m_imgDiffBgIcon;

	private const string MODULE_NEST_COOP_UP_GENES = "moduleNestCoopUpGenes";

	private const string LIST_REWARD = "list_reward";

	private const string MODULE_COMMON_TIP_MEDIUM = "moduleCommonTipMedium";

	private UIBinding m_moduleNestCoopUpGenes;

	private LList m_listReward;

	private UIBinding m_moduleCommonTipMedium;

	private ModuleCommonTip moduleCommonTip;

	private ModuleNestCoopUpGenes moduleNestCoopUpGenes;

	private LList list_Reward;

	private TableComponent<CellNestCoopRewardIconBag> m_TableReward;

	private int curNestCoopLevelId;

	private TDNestcoopLevel curNestCoopLevelData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleNestCoopUpGenes = bind.GetComponent<UIBinding>("moduleNestCoopUpGenes");
		m_listReward = bind.GetComponent<LList>("list_reward");
		m_moduleCommonTipMedium = bind.GetComponent<UIBinding>("moduleCommonTipMedium");
		m_txtCatchTitle = new LTextMeshProUGUIBinderWrap<string>("TXT_CATCH_TITLE", bind);
		m_txtCatchDayLimit = new LTextMeshProUGUIBinderWrap<string>("TXT_CATCH_DAY_LIMIT", bind);
		m_txtDiffName = new LTextMeshProUGUIBinderWrap<string>("TXT_DIFF_NAME", bind);
		m_txtDiffDesc = new LTextMeshProUGUIBinderWrap<string>("TXT_DIFF_DESC", bind);
		m_txtRewardTitle = new LTextMeshProUGUIBinderWrap<string>("TXT_REWARD_TITLE", bind);
		m_txtDayLimitTitle = new LTextMeshProUGUIBinderWrap<string>("TXT_DAY_LIMIT_TITLE", bind);
		m_txtDayLimitNum = new LTextMeshProUGUIBinderWrap<string>("TXT_DAY_LIMIT_NUM", bind);
		m_imgCurrencyIcon = new LImageBinderWrap<string>("IMG_CURRENCY_ICON", bind);
		m_imgDiffBgIcon = new LImageBinderWrap<string>("IMG_DIFF_BG_ICON", bind);
	}

	public override void Created()
	{
		moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, bind.GetComponent<UIBinding>("moduleCommonTipMedium").gameObject);
		moduleNestCoopUpGenes = AddModule<ModuleNestCoopUpGenes, GameObject>(this, bind.GetComponent<UIBinding>("moduleNestCoopUpGenes").gameObject);
		list_Reward = m_listReward;
		m_TableReward = AddComponent<TableComponent<CellNestCoopRewardIconBag>>();
		LList lList = list_Reward;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddReward));
	}

	public override void OnClose()
	{
		LList lList = list_Reward;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnList_AddReward));
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageNestCoopRewardPreviewUIOptions pageNestCoopRewardPreviewUIOptions)
		{
			curNestCoopLevelId = pageNestCoopRewardPreviewUIOptions.nestCoopLevelId;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			curNestCoopLevelId = luaUIOptions.Get<int>("nestCoopLevelId");
		}
		else
		{
			curNestCoopLevelId = 0;
		}
		if (curNestCoopLevelId == 0)
		{
			curNestCoopLevelData = default;
			MJLog.LogError("打开巢穴奖励预览界面未传入对应配置levelID");
			return;
		}
		curNestCoopLevelData = TDBaseTable<TDNestcoopLevelTable, TDNestcoopLevel, int>.GetData(curNestCoopLevelId);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("nestcoop_ui_reward_text_1");
		pageCommonTipParams.hideCancel = true;
		pageCommonTipParams.hideConfirm = true;
		moduleCommonTip.InitModule(pageCommonTipParams);
		m_txtCatchTitle.Value = TDWordsTable.GetValue("nestcoop_ui_reward_text_2");
		m_txtDiffDesc.Value = TDWordsTable.GetValue("nestcoop_ui_reward_text_4");
		m_txtRewardTitle.Value = TDWordsTable.GetValue("nestcoop_ui_reward_text_5");
		m_txtDayLimitTitle.Value = TDWordsTable.GetValue("nestcoop_ui_reward_text_6");
	}

	public override void OnShow()
	{
		base.OnShow();
		RegisterEvents();
		RefreshDynamicData();
		RefreshRewardList();
		RefreshGeneListInfo();
	}

	public override void OnHide()
	{
		UnRegisterEvents();
		base.OnHide();
	}

	public override void Destroy()
	{
		m_moduleCommonTipMedium = null;
		base.Destroy();
	}

	private void RegisterEvents()
	{
		EventAdapter<ENestStoreEvent>.instance.Listen(ENestStoreEvent.refreshDailyCatchPetTimes, RefreshDailyCatchPetTimes);
		EventAdapter<ENestStoreEvent>.instance.Listen(ENestStoreEvent.refreshDailyGainCurrencyNum, RefreshDailyGainCurrencyNum);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<ENestStoreEvent>.instance.Cancel(ENestStoreEvent.refreshDailyCatchPetTimes, RefreshDailyCatchPetTimes);
		EventAdapter<ENestStoreEvent>.instance.Cancel(ENestStoreEvent.refreshDailyGainCurrencyNum, RefreshDailyGainCurrencyNum);
	}

	private void RefreshDynamicData()
	{
		if (curNestCoopLevelData == null)
		{
			return;
		}
		TDNestcoopDifficultShow data = TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>.GetData(curNestCoopLevelData.difficulty);
		if (data != null)
		{
			string color = data.color;
			m_txtDiffName.Value = "<color=" + color + ">" + data.name.value + "</color>";
			if (data.bgIcon != null && data.bgIcon.Length != 0)
			{
				string value = data.bgIcon[0];
				m_imgDiffBgIcon.Value = value;
			}
		}
		RefreshDailyCatchPetTimes(ENestStoreEvent.refreshDailyCatchPetTimes, null);
		RefreshDailyGainCurrencyNum(ENestStoreEvent.refreshDailyCatchPetTimes, null);
	}

	private void RefreshDailyCatchPetTimes(ENestStoreEvent id, VarList args)
	{
		string value = TDWordsTable.GetValue("nestcoop_ui_reward_text_3");
		int intVal = TDGameTable.GetData("NESTCOOP_CATCH_DAILY_LIMIT").intVal;
		uint dailyCatchPetTimes = StoreManager.GetStore<NestCoopStore>().GetDailyCatchPetTimes();
		m_txtCatchDayLimit.Value = $"{value} {dailyCatchPetTimes}/{intVal}";
	}

	private void RefreshDailyGainCurrencyNum(ENestStoreEvent id, VarList args)
	{
		IReadOnlyList<int> listVal = TDGameTable.GetData("NESTCOOP_CURRENY").listVal;
		if (listVal.Count >= 2)
		{
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(listVal.get_Item(0));
			if (data != null)
			{
				m_imgCurrencyIcon.Value = data.iconSmall[0];
			}
			int num = listVal.get_Item(1);
			uint dailyGainCurrencyNum = StoreManager.GetStore<NestCoopStore>().GetDailyGainCurrencyNum();
			m_txtDayLimitNum.Value = $"{dailyGainCurrencyNum}/{num}";
		}
	}

	public void RefreshRewardList()
	{
		if (!(curNestCoopLevelData == null))
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(curNestCoopLevelData.rewardShow);
			list_Reward.totalCount = list.Count;
			list_Reward.ReloadData();
		}
	}

	private void OnList_AddReward(GameObject go, int index, bool isReload)
	{
		if (!(curNestCoopLevelData == null))
		{
			CellIconBag cellIconBag = m_TableReward.Spawn(go, index).cellIconBag;
			List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(curNestCoopLevelData.rewardShow);
			int itemType = list.get_Item(index).itemType;
			int itemId = list.get_Item(index).itemId;
			string itemNumTxt = list.get_Item(index).itemNumTxt;
			list_Reward.SetTableComponent(bAdd: true, index, cellIconBag);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNumTxt", itemNumTxt);
			luaTable.Set("notShowAccess", value: true);
			cellIconBag.scriptObject.DoAction("setGeneralContent", itemType, itemId, luaTable);
			luaTable.Dispose();
		}
	}

	private void RefreshGeneListInfo()
	{
		moduleNestCoopUpGenes.RefreshGeneInfos((curNestCoopLevelData == null) ? null : curNestCoopLevelData.show_pet_dna);
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickClose:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClick_Close();
			break;
		case EModuleCommonTipEvent.ClickConfirm:
		case EModuleCommonTipEvent.ClickCancel:
			break;
		}
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}
}

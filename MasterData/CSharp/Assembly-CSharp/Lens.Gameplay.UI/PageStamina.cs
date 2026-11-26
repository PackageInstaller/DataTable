using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageStamina")]
public class PageStamina : Page, ICheckable, IEscSystem, IUISystem
{
	private const string TXT_TIP_MAIN = "txtTipMain";

	private const string TXT_TIP_SUB = "txtTipSub";

	private const string TXT_TIME = "txt_time";

	private const string GO_TIP_MAIN = "go_tipMain";

	private const string GO_TIP_SUB = "go_tipSub";

	private const string LIST_ITEM = "list_item";

	private LTextMeshProUGUIBinderWrap<string> m_txtTipMain;

	private LTextMeshProUGUIBinderWrap<string> m_txtTipSub;

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private GameObjectBinderWrapBool m_goTipMain;

	private GameObjectBinderWrapBool m_goTipSub;

	private LListBinderModuleWrap<CellStaminaItem> m_listItem;

	private const string MODULE_COMMON_TIP_MEDIUM_TRAN = "moduleCommonTipMediumTran";

	private RectTransform m_moduleCommonTipMediumTran;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private List<CellBasicItemParams> m_itemList = new List<CellBasicItemParams>();

	private TimerComponent m_timer;

	private int m_staminaValue;

	private int m_maxBuyTimes;

	private int m_staminaLimit;

	private int m_AutoRecoverTime;

	private int m_autoRecoverLimit;

	private bool m_allowExchange;

	private int m_selectItemId;

	private ulong m_selectGuid;

	private int m_buyTimes;

	private int m_curStamina;

	private string m_staminaName;

	private bool m_isAutoRecoverLimit;

	private LuaTable m_playerStore => LuaShitManager.L_PlayerStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipMediumTran = bind.GetComponent<RectTransform>("moduleCommonTipMediumTran");
		m_txtTipMain = new LTextMeshProUGUIBinderWrap<string>("txtTipMain", bind);
		m_txtTipSub = new LTextMeshProUGUIBinderWrap<string>("txtTipSub", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_goTipMain = new GameObjectBinderWrapBool("go_tipMain", bind);
		m_goTipSub = new GameObjectBinderWrapBool("go_tipSub", bind);
		m_listItem = new LListBinderModuleWrap<CellStaminaItem>("list_item", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listItem.Dispose();
	}

	public override void Created()
	{
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipMediumTran.gameObject);
		m_listItem.SetOnAddAction(OnCellTransformAddStaminaItem);
		OnAddListener();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_timer = AddComponent<TimerComponent>();
		m_timer.AddTimer("OnTimerUpdate", OnTimerUpdate, 1f);
		InitPageData();
		InitModuleCommonTip();
		RefreshPage();
		RefreshTxtConfirm();
	}

	private void InitPageData()
	{
		TDPlayerLevel data = TDBaseTable<TDPlayerLevelTable, TDPlayerLevel, int>.GetData(m_playerStore.DoFunc<int>("getLv"));
		m_maxBuyTimes = Mathf.Max(1, TDBaseTable<TDStaminaTable, TDStamina, int>.GetInstance().count);
		m_staminaLimit = TDGameExtend.intVal(TDGameTable.GetData("STAMINA_LIMIT"));
		m_AutoRecoverTime = TDGameExtend.intVal(TDGameTable.GetData("STAMINA_TIME"));
		m_autoRecoverLimit = data.stamina;
		m_playerStore.DoAction("req_SyncStamina");
		m_allowExchange = TDGameExtend.intVal(TDGameTable.GetData("STAMINA_SWITCH")) == 1;
		m_staminaName = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(3).name.value;
		UpdateStaminaData();
	}

	private void UpdateStaminaData()
	{
		m_curStamina = (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(3);
		m_buyTimes = (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(200031);
	}

	private void OnAddListener()
	{
		m_playerStore.DoStoreListenCallFunc("syncAttrInfoComplete", OnEnvetSyncAttrInfo);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnEventDayChange);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEventRefreshBag);
	}

	private void OnRemoveListener()
	{
		m_playerStore?.DoStoreUnListenCallFunc("syncAttrInfoComplete", OnEnvetSyncAttrInfo);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnEventDayChange);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEventRefreshBag);
	}

	private void OnEventDayChange(EPlayerEvent id, VarList args)
	{
		ClosePage();
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_stamina_limitrefresh"));
	}

	public void onEventRefreshBag(EBagEvent events, VarList varList)
	{
		RefreshPage();
		RefreshTxtConfirm();
	}

	private void OnEnvetSyncAttrInfo()
	{
		UpdateStaminaData();
		RefreshPage();
		RefreshTxtConfirm();
	}

	private void RefreshPage()
	{
		RefreshStaminaTimeUI();
		RefreshItemList();
		RefreshTips();
	}

	private void RefreshTips()
	{
		if (IsBuyOperation())
		{
			RefreshBuyStaminaTips();
		}
		else
		{
			RefreshStaminaItemTips();
		}
	}

	private void RefreshBuyStaminaTips()
	{
		m_goTipSub.Value = false;
		if (m_buyTimes < m_maxBuyTimes)
		{
			TDStamina data = TDBaseTable<TDStaminaTable, TDStamina, int>.GetData(m_buyTimes + 1);
			List<int> price = data.price;
			m_staminaValue = data.stamina;
			int itemType = price.get_Item(0);
			int itemID = price.get_Item(1);
			int num = price.get_Item(2);
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemType, itemID);
			m_txtTipMain.Value = TDWordsTable.Get("ui_stamina_buy", GameUtil.FillColor(num.ToString(), "#3266b4") ?? "", itemConfig.name ?? "", GameUtil.FillColor(m_staminaValue.ToString(), "#3266b4") ?? "", m_staminaName ?? "", GameUtil.FillColor((m_maxBuyTimes - m_buyTimes).ToString(), "#3266b4") ?? "");
		}
		else
		{
			m_txtTipMain.Value = GameUtil.FillColor(TDWordsTable.GetValue("notice_stamina_buylimit"), "#b07373");
		}
	}

	private void RefreshStaminaItemTips()
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_selectItemId);
		List<int> useFunction = data.useFunction;
		int num = ((useFunction != null && useFunction.Count > 0) ? useFunction.get_Item(0) : 0);
		string text = GameUtil.FillColor(data.name.ToString(), "#3266b4");
		string text2 = GameUtil.FillColor(num.ToString(), "#3266b4");
		m_txtTipMain.Value = TDWordsTable.Get("notice_stamina_recoveritem", "【" + text + "】", " " + text2 + " ");
		m_goTipSub.Value = false;
	}

	private void RefreshItemList()
	{
		m_itemList.Clear();
		List<TDCommonItem> allDataByType = TDCommonItemTable.GetAllDataByType(100);
		if (allDataByType != null && allDataByType.Count > 0)
		{
			Dictionary<ulong, (int useValue, int deadTime)> sortDict = new Dictionary<ulong, (int, int)>();
			for (int i = 0; i < allDataByType.Count; i++)
			{
				TDCommonItem tDCommonItem = allDataByType.get_Item(i);
				List<ulong> guidListByItemId = AzurWorld.BagMgr.getGuidListByItemId(tDCommonItem.id);
				if (guidListByItemId == null || guidListByItemId.Count == 0)
				{
					continue;
				}
				int item = ((tDCommonItem.useFunction != null && tDCommonItem.useFunction.Count > 0) ? tDCommonItem.useFunction.get_Item(0) : 0);
				foreach (ulong item3 in guidListByItemId)
				{
					BagManager.BagItemData itemByGuid = AzurWorld.BagMgr.getItemByGuid(item3);
					if (itemByGuid != null && itemByGuid.itemNum > 0)
					{
						int item2 = ((itemByGuid.deadTime > 0) ? ((int)((double)itemByGuid.deadTime - TimeUtility.Now)) : int.MaxValue);
						sortDict.set_Item(item3, (item, item2));
						m_itemList.Add(new CellBasicItemParams
						{
							guid = itemByGuid.guid,
							itemId = tDCommonItem.id,
							itemType = 3,
							itemNum = itemByGuid.itemNum,
							deadTime = itemByGuid.deadTime,
							limitType = 2,
							noReddot = true,
							qualityLineActive = true
						});
					}
				}
			}
			m_itemList.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
			{
				var (value, num) = sortDict.get_Item(a.guid);
				var (num2, num3) = sortDict.get_Item(b.guid);
				return (num != num3) ? num.CompareTo(num3) : num2.CompareTo(value);
			});
		}
		if (m_allowExchange)
		{
			List<int> costList = TDStaminaTable.GetCostList();
			if (costList != null && costList.Count > 0)
			{
				foreach (int item4 in costList)
				{
					m_itemList.Add(new CellBasicItemParams
					{
						itemId = item4,
						itemType = 10,
						itemNum = (int)AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(item4),
						noReddot = true,
						qualityLineActive = true
					});
				}
			}
		}
		if (AzurWorld.BagMgr.getItemNum(m_selectItemId) <= 0)
		{
			m_selectItemId = 0;
		}
		if (m_selectItemId == 0)
		{
			SetDefaultSelectedItem();
		}
		m_listItem.Count = m_itemList.Count;
	}

	private void OnTimerUpdate(float dt = 0f)
	{
		RefreshStaminaTimeUI();
	}

	private void RefreshStaminaTimeUI()
	{
		if (m_isAutoRecoverLimit)
		{
			return;
		}
		if (m_curStamina >= m_autoRecoverLimit)
		{
			SetTxtTime(TDWordsTable.Get("ui_stamina_full", m_staminaName ?? ""));
			m_isAutoRecoverLimit = true;
			return;
		}
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(200030);
		float num = Mathf.Max(0f, (float)((double)(m_AutoRecoverTime + currencyNum) - TimeUtility.NowServer));
		float num2 = (float)((m_autoRecoverLimit - m_curStamina - 1) * m_AutoRecoverTime) + num;
		string txtTime = TDWordsTable.Get("ui_pageStamina_02", TimeUtility.SecondToString(num, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD) ?? "", TimeUtility.SecondToString(num2, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD) ?? "");
		if (num <= 1f)
		{
			m_playerStore.DoAction("req_SyncStamina");
		}
		SetTxtTime(txtTime);
		m_isAutoRecoverLimit = false;
	}

	private void SetTxtTime(string txt)
	{
		if (bind != null)
		{
			m_txtTime.Value = txt;
		}
	}

	public bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		OnRemoveListener();
	}

	public void OnEsc()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void OnCellTransformAddStaminaItem(GameObject go, int index, bool isNew, CellStaminaItem cell)
	{
		if (index >= 0 && index < m_itemList.Count)
		{
			CellBasicItemParams data = m_itemList.get_Item(index);
			cell.SetDataContent(data, OnClickStaminaItem);
			cell.SetSelect(IsSelectedItem(data));
		}
	}

	private bool IsSelectedItem(CellBasicItemParams data)
	{
		if (data.itemType == 10)
		{
			return m_selectItemId == data.itemId;
		}
		if (m_selectItemId == data.itemId)
		{
			return m_selectGuid == data.guid;
		}
		return false;
	}

	private void RefreshListItemSelectState()
	{
		foreach (CellStaminaItem item in m_listItem.ModuleTable)
		{
			item.SetSelect(IsSelectedItem(item.GetData()));
		}
	}

	private void OnClickStaminaItem(CellBasicItemParams data)
	{
		if (data != null)
		{
			m_selectItemId = data.itemId;
			m_selectGuid = data.guid;
			RefreshListItemSelectState();
			RefreshTips();
			RefreshTxtConfirm();
		}
	}

	private void InitModuleCommonTip()
	{
		m_moduleCommonTipBase.SetGeneralCallBack(OnClickClosePage, OnClickConfirm, OnClickClosePage, OnClickClosePage);
	}

	private void RefreshTxtConfirm()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = ClassManager.Get<ModuleCommonTipBase.ModuleCommonTipBaseParams>();
		moduleCommonTipBaseParams.txtConfirm = (IsBuyOperation() ? TDWordsTable.GetValue("npc_shop_buy") : TDWordsTable.GetValue("ui_agentia_use"));
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetValue("residual_code_pagestamina_04");
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = false;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		ClassManager.Free(moduleCommonTipBaseParams);
	}

	private bool IsBuyOperation()
	{
		return m_selectItemId == 1;
	}

	private bool CheckStaminaOverLimit(int addStamina)
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("STAMINA_LIMIT"));
		int maxNum = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(3).maxNum;
		num = ((num <= 0 || maxNum <= 0) ? Mathf.Max(num, maxNum) : Mathf.Min(num, maxNum));
		if (m_curStamina >= num || m_curStamina + addStamina > num)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_stamina_limit"));
			return false;
		}
		return true;
	}

	private void OnClickConfirm()
	{
		if (!IsBuyOperation())
		{
			if (AzurWorld.BagMgr.getItemNumByItemId(m_selectItemId) <= 0)
			{
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_selectItemId);
				AzurWorld.FlymsgManager.ShowNormalMsg(string.Format("{0}{1}", data.name.ToString(), TDWordsTable.GetValue("ui_task_submit_none")));
				LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", 3, m_selectItemId);
				return;
			}
			List<int> useFunction = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_selectItemId).useFunction;
			int addStamina = ((useFunction != null && useFunction.Count > 0) ? useFunction.get_Item(0) : 0);
			if (CheckStaminaOverLimit(addStamina))
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("itemId", m_selectItemId);
				luaOptions.table.Set("guid", m_selectGuid);
				UIManager.Open("pageBagUseStamina", luaOptions);
			}
			return;
		}
		if (m_buyTimes >= m_maxBuyTimes)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_stamina_buylimit"));
			return;
		}
		TDStamina data2 = TDBaseTable<TDStaminaTable, TDStamina, int>.GetData(m_buyTimes + 1);
		if (CheckStaminaOverLimit(data2.stamina) && ChargeUtil.CheckPaidDiamondNoDebt())
		{
			List<int> price = data2.price;
			int currencyId = price.get_Item(1);
			int num = price.get_Item(2);
			if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(currencyId) < num)
			{
				ChargeUtil.CommonDiamondExchangeCheck(num, OnBuyDiamond);
			}
			else
			{
				BuyStamina();
			}
		}
	}

	private void BuyStamina()
	{
		AzurWorld.playerMgr.ReqBuyStamina((int errorCode, object rspData) =>
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemtype", 10);
			luaTable.Set("itemid", 3);
			luaTable.Set("itemnum", m_staminaValue);
			luaTable2.Set(1, luaTable);
			LuaShitManager.GetTable("L_RewardManager").DoAction("showPage", luaTable2);
		});
		ClosePage();
	}

	private void OnBuyDiamond(bool freeDiamondOnly)
	{
		BuyStamina();
	}

	private void OnClickClosePage()
	{
		ClosePage();
	}

	private void SetDefaultSelectedItem()
	{
		m_selectItemId = 0;
		m_selectGuid = 0uL;
		if (m_itemList.Count == 0)
		{
			m_selectItemId = -1;
			return;
		}
		for (int i = 0; i < m_itemList.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_itemList.get_Item(i);
			if (cellBasicItemParams.itemType != 10 && cellBasicItemParams.itemNum > 0)
			{
				m_selectItemId = cellBasicItemParams.itemId;
				m_selectGuid = cellBasicItemParams.guid;
				return;
			}
		}
		CellBasicItemParams cellBasicItemParams2 = m_itemList.get_Item(m_itemList.Count - 1);
		if (cellBasicItemParams2.itemType == 10)
		{
			m_selectItemId = cellBasicItemParams2.itemId;
			m_selectGuid = 0uL;
		}
		else
		{
			m_selectItemId = -1;
		}
	}
}

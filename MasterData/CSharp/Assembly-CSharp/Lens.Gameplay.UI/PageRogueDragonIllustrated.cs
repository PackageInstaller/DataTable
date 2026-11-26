using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.PetDuel;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueDragonIllustrated")]
public class PageRogueDragonIllustrated : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string SCROLLVIEW = "scrollview";

	private const string MODULE_BUTTON_REWARD = "moduleButtonReward";

	private const string LIST_PERSET_TIP_IMGS = "list_persetTipImgs";

	private const string BTN_SHOW_ALL_CARP = "btn_showAllCarp";

	private LTableViewBinderWrapTable m_scrollview;

	private UIBindingBinderWrap<ModuleButtonReward> m_moduleButtonReward;

	private LListBinderModuleWrap<CellTeamPresetTip> m_listPersetTipImgs;

	private LButtonBinderWrap<UnityAction> m_btnShowAllCarp;

	private UnityAction<GameObject, int, bool, CellRogueDragonIllustrated> m_scrollview_CellRogueDragonIllustrated_action;

	private TableComponent<CellRogueDragonIllustrated> m_scrollviewCellRogueDragonIllustratedTable;

	private int m_pageIndex;

	private int m_curMoveIndex;

	private string m_moveTimerKey = "RogueMoveTimer";

	private RogueIllustratedData m_data => AzurWorld.rogueMgr.rogueGlobalData.rogueIllustratedData;

	private RogueRewardsData m_rewardData => AzurWorld.rogueMgr.rogueGlobalData.rogueRewardData;

	private void AddscrollviewAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellRogueDragonIllustrated")
		{
			CellRogueDragonIllustrated arg = m_scrollviewCellRogueDragonIllustratedTable.Spawn(go);
			m_scrollview_CellRogueDragonIllustrated_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollview = new LTableViewBinderWrapTable("scrollview", bind);
		m_moduleButtonReward = new UIBindingBinderWrap<ModuleButtonReward>("moduleButtonReward", bind, this);
		m_listPersetTipImgs = new LListBinderModuleWrap<CellTeamPresetTip>("list_persetTipImgs", bind, this);
		m_btnShowAllCarp = new LButtonBinderWrap<UnityAction>("btn_showAllCarp", bind);
		m_scrollviewCellRogueDragonIllustratedTable = AddComponent<TableComponent<CellRogueDragonIllustrated>>();
		m_scrollview.SetOnAddAction(AddscrollviewAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleButtonReward.Dispose();
		m_listPersetTipImgs.Dispose();
		m_scrollview.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshUI();
		RegisterEvents();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		CloseTimer();
		UnRegisterEvents();
	}

	public override void Created()
	{
		InitFields();
		InitUIEvents();
	}

	private void InitFields()
	{
	}

	private void RegisterEvents()
	{
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueRewardRefresh, OnRewardRefreshed);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueRewardRefresh, OnRewardRefreshed);
	}

	private void InitUIEvents()
	{
		m_scrollview_CellRogueDragonIllustrated_action = (UnityAction<GameObject, int, bool, CellRogueDragonIllustrated>)Delegate.Combine(m_scrollview_CellRogueDragonIllustrated_action, new UnityAction<GameObject, int, bool, CellRogueDragonIllustrated>(OnSpawnDragonCell));
		m_listPersetTipImgs.SetOnAddAction(OnSpawnDotCell);
		m_btnShowAllCarp.Add = ShowAllCarp;
	}

	private void RefreshUI()
	{
		SetScrollable(canScroll: true);
		RefreshDragonList();
		RefreshRewardBtnShow();
		RefreshDotListShow();
		RefreshBottomDotShow();
		BeginTimer();
	}

	private void RefreshDragonList()
	{
		List<RogueDragonIllustratedData> dragonList = m_data.GetDragonList();
		if (dragonList != null && dragonList.Count != 0)
		{
			m_scrollview.Count = dragonList.Count;
		}
	}

	private void RefreshDotListShow()
	{
		List<RogueDragonIllustratedData> dragonList = m_data.GetDragonList();
		if (dragonList != null && dragonList.Count != 0)
		{
			m_listPersetTipImgs.Count = dragonList.Count;
		}
	}

	private void RefreshRewardBtnShow()
	{
		ModuleButtonRewardParams moduleButtonRewardParams = new ModuleButtonRewardParams();
		List<RogueRewardData> rewardDataByType = m_rewardData.GetRewardDataByType(ERogueHandBook.DragonHandBook);
		moduleButtonRewardParams.reddotKey = "RogueEntry_RogueIllustrated_RogueIllustratedReward";
		moduleButtonRewardParams.clickCallback = OnClickRewardBtn;
		moduleButtonRewardParams.canReward = m_rewardData.GetCanReceived(ERogueHandBook.DragonHandBook, m_data.GetUnlockedDragonNum());
		moduleButtonRewardParams.allNum = rewardDataByType.Count;
		moduleButtonRewardParams.receivedNum = m_rewardData.GetReceivedRewardNum(ERogueHandBook.DragonHandBook);
		m_moduleButtonReward.Value.RefreshByData(moduleButtonRewardParams);
	}

	private void OnSpawnDragonCell(GameObject go, int index, bool isAn, CellRogueDragonIllustrated cell)
	{
		List<RogueDragonIllustratedData> dragonList = m_data.GetDragonList();
		if (dragonList != null && dragonList.Count != 0)
		{
			CellRogueDragonIllustratedOptions cellRogueDragonIllustratedOptions = new CellRogueDragonIllustratedOptions();
			cellRogueDragonIllustratedOptions.data = dragonList.get_Item(index);
			cellRogueDragonIllustratedOptions.stopListMove = StopListMove;
			cellRogueDragonIllustratedOptions.setScrollable = SetScrollable;
			cell.RefreshByData(cellRogueDragonIllustratedOptions);
		}
	}

	private void OnSpawnDotCell(GameObject go, int index, bool isAn, CellTeamPresetTip cell)
	{
		cell.index = index;
	}

	private void OnRewardRefreshed(ERogueEvent type, VarList args)
	{
		RefreshRewardBtnShow();
	}

	private void StopListMove()
	{
		m_scrollview.Value.velocity = Vector2.zero;
	}

	private void SetScrollable(bool canScroll)
	{
		m_scrollview.Value.disableScroll = !canScroll;
	}

	private void RefreshBottomDotActive(float deltaTime)
	{
		int snapIndex = m_scrollview.Value.GetSnapIndex();
		if (snapIndex != m_curMoveIndex)
		{
			m_curMoveIndex = snapIndex;
			RefreshBottomDotShow();
		}
	}

	private void RefreshBottomDotShow()
	{
		if (m_listPersetTipImgs.ModuleTable == null)
		{
			return;
		}
		Dictionary<GameObject, CellTeamPresetTip>.ValueCollection values = m_listPersetTipImgs.ModuleTable.GetCells().Values;
		if (values.Count == 0)
		{
			return;
		}
		foreach (CellTeamPresetTip item in values)
		{
			bool active = item.index == m_curMoveIndex;
			item.SetActive(active);
		}
	}

	private void BeginTimer()
	{
		NewOrResetTimer(m_moveTimerKey, RefreshBottomDotActive, 0.5f, -1);
	}

	private void CloseTimer()
	{
		StopTimer(m_moveTimerKey);
	}

	public bool CheckRewardRed(RedDotNode dotNode)
	{
		return m_rewardData.GetCanReceived(ERogueHandBook.DragonHandBook, m_data.GetUnlockedDragonNum());
	}

	public void OnClickRewardBtn()
	{
		if (m_rewardData.GetCanReceived(ERogueHandBook.DragonHandBook, m_data.GetUnlockedDragonNum()))
		{
			AzurWorld.rogueMgr.netReq.OneClickToClaimRogueRewards(1u);
			return;
		}
		LuaTable table = LuaShitManager.GetTable("L_UI");
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		string value = TDWordsTable.GetData("ui_common_rewardlist_title_entrust").words.value;
		luaTable.Set("title", value);
		List<RogueRewardData> rewardDataByType = m_rewardData.GetRewardDataByType(ERogueHandBook.DragonHandBook);
		if (rewardDataByType == null || rewardDataByType.Count == 0)
		{
			return;
		}
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		int num = 1;
		RogueRewardData nextCanReceiveReward = m_rewardData.GetNextCanReceiveReward(ERogueHandBook.DragonHandBook);
		foreach (RogueRewardData item in rewardDataByType)
		{
			LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
			luaTable3.Set("isStar", value: true);
			luaTable3.Set("number", item.needNum);
			LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
			int num2 = 1;
			bool hasRewarded = item.hasRewarded;
			foreach (RewardData reward in item.rewards)
			{
				LuaTable luaTable5 = LuaManager.GetLuaEnv().NewTable();
				luaTable5.Set("itemType", reward.itemType);
				luaTable5.Set("itemId", reward.itemId);
				luaTable5.Set("num", reward.itemNum);
				luaTable5.Set("received", hasRewarded);
				luaTable4.Set(num2, luaTable5);
				num2++;
			}
			luaTable3.Set("rewardList", luaTable4);
			bool value2 = nextCanReceiveReward != null && nextCanReceiveReward.id == item.id;
			luaTable3.Set("isSelect", value2);
			luaTable2.Set(num, luaTable3);
			num++;
		}
		luaTable.Set("module_list", luaTable2);
		table.DoAction("open", "pageCommonRewardsTip", luaTable);
	}

	private void ShowAllCarp()
	{
		PageRogueCarpIllustratedOptions pageRogueCarpIllustratedOptions = ClassManager.Get<PageRogueCarpIllustratedOptions>();
		pageRogueCarpIllustratedOptions.showMode = ERogueCarpIllustratedMode.All;
		UIManager.Open<PageRogueCarpIllustrated>(pageRogueCarpIllustratedOptions);
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}
}

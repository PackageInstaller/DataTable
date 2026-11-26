using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageRogueStoryIllustrated")]
public class PageRogueStoryIllustrated : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string LIST_TABS = "list_tabs";

	private const string MODULE_BUTTON_REWARD = "moduleButtonReward";

	private const string TXT_UNLOCK_NUM = "txt_unlockNum";

	private const string IMG_CONTENT = "img_content";

	private const string TXT_DES = "txt_des";

	private const string POS_DES = "pos_des";

	private const string GO_COMMON_SHOW = "go_commonShow";

	private const string GO_LOCKED_SHOW = "go_lockedShow";

	private const string TXT_LOCKED_TITLE = "txt_lockedTitle";

	private const string TXT_TITLE = "txt_title";

	private LTableViewBinderWrapTable m_listTabs;

	private UIBindingBinderWrap<ModuleButtonReward> m_moduleButtonReward;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnlockNum;

	private LImageBinderWrap<string> m_imgContent;

	private LTextMeshProUGUIBinderWrap<string> m_txtDes;

	private RectTransformBinderWrapVector2 m_posDes;

	private GameObjectBinderWrapBool m_goCommonShow;

	private GameObjectBinderWrapBool m_goLockedShow;

	private LTextMeshProUGUIBinderWrap<string> m_txtLockedTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private UnityAction<GameObject, int, bool, CellRogueStoryIllustratedTab> m_list_tabs_CellRogueStoryIllustratedTab_action;

	private TableComponent<CellRogueStoryIllustratedTab> m_list_tabsCellRogueStoryIllustratedTabTable;

	private int m_selectedTabId;

	private RogueStoryData m_data => AzurWorld.rogueMgr.rogueGlobalData.rogueStoryData;

	private RogueRewardsData m_rewardData => AzurWorld.rogueMgr.rogueGlobalData.rogueRewardData;

	private void AddlistTabsAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellRogueStoryIllustratedTab")
		{
			CellRogueStoryIllustratedTab arg = m_list_tabsCellRogueStoryIllustratedTabTable.Spawn(go);
			m_list_tabs_CellRogueStoryIllustratedTab_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTabs = new LTableViewBinderWrapTable("list_tabs", bind);
		m_moduleButtonReward = new UIBindingBinderWrap<ModuleButtonReward>("moduleButtonReward", bind, this);
		m_txtUnlockNum = new LTextMeshProUGUIBinderWrap<string>("txt_unlockNum", bind);
		m_imgContent = new LImageBinderWrap<string>("img_content", bind);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txt_des", bind);
		m_posDes = new RectTransformBinderWrapVector2("pos_des", bind);
		m_goCommonShow = new GameObjectBinderWrapBool("go_commonShow", bind);
		m_goLockedShow = new GameObjectBinderWrapBool("go_lockedShow", bind);
		m_txtLockedTitle = new LTextMeshProUGUIBinderWrap<string>("txt_lockedTitle", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_list_tabsCellRogueStoryIllustratedTabTable = AddComponent<TableComponent<CellRogueStoryIllustratedTab>>();
		m_listTabs.SetOnAddAction(AddlistTabsAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleButtonReward.Dispose();
		m_listTabs.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshUI();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvents();
		ClearDirty();
	}

	public override void Created()
	{
		InitUIEvents();
	}

	private void ClearDirty()
	{
		m_selectedTabId = 0;
	}

	private void InitUIEvents()
	{
		m_list_tabs_CellRogueStoryIllustratedTab_action = (UnityAction<GameObject, int, bool, CellRogueStoryIllustratedTab>)Delegate.Combine(m_list_tabs_CellRogueStoryIllustratedTab_action, new UnityAction<GameObject, int, bool, CellRogueStoryIllustratedTab>(OnTabCellSpawn));
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	private void RegisterEvents()
	{
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueRewardRefresh, OnRewardRefreshed);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueRewardRefresh, OnRewardRefreshed);
	}

	private void OnRewardRefreshed(ERogueEvent type, VarList args)
	{
		RefreshRewardBtnShow();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void RefreshUI()
	{
		RefreshTabs();
		RefreshContent();
		RefreshTabSelected();
		RefreshRewardBtnShow();
	}

	private void RefreshTabs()
	{
		if (m_data.StoryIllustratedList.Count != 0)
		{
			m_selectedTabId = m_data.StoryIllustratedList.get_Item(0).cfg.id;
			m_listTabs.Count = m_data.StoryIllustratedList.Count;
			m_listTabs.Value.ReloadData();
		}
	}

	private void OnTabCellSpawn(GameObject go, int index, bool isAnim, CellRogueStoryIllustratedTab tab)
	{
		RogueStoryIllustrated data = m_data.StoryIllustratedList.get_Item(index);
		CellRogueStoryIllustratedTabOptions cellRogueStoryIllustratedTabOptions = new CellRogueStoryIllustratedTabOptions();
		cellRogueStoryIllustratedTabOptions.data = data;
		cellRogueStoryIllustratedTabOptions.onClick = OnClickTab;
		tab.RefreshByData(cellRogueStoryIllustratedTabOptions);
		tab.RefreshSelected(m_selectedTabId);
		m_listTabs.Value.SetTableComponent(bAdd: true, index, tab);
	}

	private void OnClickTab(RogueStoryIllustrated data)
	{
		if (m_selectedTabId != data.cfg.id)
		{
			m_selectedTabId = data.cfg.id;
			RefreshTabSelected();
			RefreshContent();
		}
	}

	private void RefreshTabSelected()
	{
		Dictionary<int, UIModule> tableComponent = m_listTabs.Value.tableComponent;
		if (tableComponent == null || tableComponent.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, UIModule> item in tableComponent)
		{
			if (item.Value is CellRogueStoryIllustratedTab)
			{
				(item.Value as CellRogueStoryIllustratedTab).RefreshSelected(m_selectedTabId);
			}
		}
	}

	private void RefreshContent()
	{
		if (m_selectedTabId == 0)
		{
			return;
		}
		RogueStoryIllustrated storyIllustratedById = m_data.GetStoryIllustratedById(m_selectedTabId);
		if (storyIllustratedById != null)
		{
			m_goCommonShow.Value = storyIllustratedById.hasUnlocked;
			m_goLockedShow.Value = !storyIllustratedById.hasUnlocked;
			TDRogueEmergenciesOrigin cfg = storyIllustratedById.cfg;
			if (storyIllustratedById.hasUnlocked)
			{
				m_imgContent.Value = cfg.handBookImg[0];
				m_txtTitle.Value = cfg.gathertitle.value;
				m_txtDes.Value = cfg.description.value;
				m_posDes.Value = Vector2.zero;
			}
			else
			{
				m_txtLockedTitle.Value = cfg.gathertitle.value;
			}
		}
	}

	private void RefreshRewardBtnShow()
	{
		ModuleButtonRewardParams moduleButtonRewardParams = new ModuleButtonRewardParams();
		List<RogueRewardData> rewardDataByType = m_rewardData.GetRewardDataByType(ERogueHandBook.EventHandBook);
		moduleButtonRewardParams.reddotKey = "RogueEntry_RogueStoryIllustrated_RogueStoryIllustratedReward";
		moduleButtonRewardParams.clickCallback = OnClickRewardBtn;
		moduleButtonRewardParams.canReward = m_rewardData.GetCanReceived(ERogueHandBook.EventHandBook, m_data.GetUnlockedStoryNum());
		moduleButtonRewardParams.allNum = rewardDataByType.Count;
		moduleButtonRewardParams.receivedNum = m_rewardData.GetReceivedRewardNum(ERogueHandBook.EventHandBook);
		m_moduleButtonReward.Value.RefreshByData(moduleButtonRewardParams);
		int unlockedStoryNum = m_data.GetUnlockedStoryNum();
		int count = m_data.StoryIllustratedList.Count;
		m_txtUnlockNum.Value = string.Format(TDWordsTable.GetData("ui_rogue_handbook_progress").words.value, unlockedStoryNum, count);
	}

	public void OnClickRewardBtn()
	{
		if (m_rewardData.GetCanReceived(ERogueHandBook.EventHandBook, m_data.GetUnlockedStoryNum()))
		{
			AzurWorld.rogueMgr.netReq.OneClickToClaimRogueRewards(2u);
			return;
		}
		LuaTable table = LuaShitManager.GetTable("L_UI");
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		string value = TDWordsTable.GetData("ui_common_rewardlist_title_entrust").words.value;
		luaTable.Set("title", value);
		List<RogueRewardData> rewardDataByType = m_rewardData.GetRewardDataByType(ERogueHandBook.EventHandBook);
		if (rewardDataByType == null || rewardDataByType.Count == 0)
		{
			return;
		}
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		int num = 1;
		RogueRewardData nextCanReceiveReward = m_rewardData.GetNextCanReceiveReward(ERogueHandBook.EventHandBook);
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
}

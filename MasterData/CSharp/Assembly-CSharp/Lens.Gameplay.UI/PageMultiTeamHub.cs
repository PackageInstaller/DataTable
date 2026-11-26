using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageMultiTeamHub")]
public class PageMultiTeamHub : Page, ITopBarRefreshable, ICheckable
{
	private const string ACTIVE_NESTCOOP_MODULE = "ACTIVE_NESTCOOP_MODULE";

	private const string ACTIVE_NESTCOOP_BOTTOM = "ACTIVE_NESTCOOP_BOTTOM";

	private const string ON_CLICK_NESTCOOP_SHOP = "ON_CLICK_NESTCOOP_SHOP";

	private const string ON_SELECT_TEAM_TYPE_TAB = "ON_SELECT_TEAM_TYPE_TAB";

	private const string CUR_SELECTED_TEAM_TYPE_TAB = "CUR_SELECTED_TEAM_TYPE_TAB";

	private GameObjectBinderWrapBool m_activeNestcoopModule;

	private GameObjectBinderWrapBool m_activeNestcoopBottom;

	private LButtonBinderWrap<UnityAction> m_onClickNestcoopShop;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTeamTypeTab;

	private LTabGroupBinderWrapInt m_curSelectedTeamTypeTab;

	private const string BLEND_DEFINITION = "blendDefinition";

	private const string MODULE_MULTI_TEAM_HUB_NEST_COOP = "moduleMultiTeamHubNestCoop";

	private const string LIST_BOTTOM_TAB = "list_bottomTab";

	private LBlendDefinition m_blendDefinition;

	private RectTransform m_moduleMultiTeamHubNestCoop;

	private LList m_listBottomTab;

	private LList listTeamTypeTab;

	private TableComponent<CellMultiTeamHubTab> m_TableTeamTypeTab;

	private ModuleMultiTeamHubNestCoop nestCoopModule;

	private List<int> teamHubIdList = new List<int>();

	private int m_curTabId = -1;

	private float m_cacheHideTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_blendDefinition = bind.GetComponent<LBlendDefinition>("blendDefinition");
		m_moduleMultiTeamHubNestCoop = bind.GetComponent<RectTransform>("moduleMultiTeamHubNestCoop");
		m_listBottomTab = bind.GetComponent<LList>("list_bottomTab");
		m_activeNestcoopModule = new GameObjectBinderWrapBool("ACTIVE_NESTCOOP_MODULE", bind);
		m_activeNestcoopBottom = new GameObjectBinderWrapBool("ACTIVE_NESTCOOP_BOTTOM", bind);
		m_onClickNestcoopShop = new LButtonBinderWrap<UnityAction>("ON_CLICK_NESTCOOP_SHOP", bind);
		m_onSelectTeamTypeTab = new LTabGroupBinderWrap<UnityAction<int>>("ON_SELECT_TEAM_TYPE_TAB", bind);
		m_curSelectedTeamTypeTab = new LTabGroupBinderWrapInt("CUR_SELECTED_TEAM_TYPE_TAB", bind);
	}

	public override void Created()
	{
		m_TableTeamTypeTab = AddComponent<TableComponent<CellMultiTeamHubTab>>();
		m_onSelectTeamTypeTab.Add = OnSelectTeamType;
		listTeamTypeTab = m_listBottomTab;
		listTeamTypeTab.onAddHandler = OnAddTeamTypeTab;
		nestCoopModule = AddModule<ModuleMultiTeamHubNestCoop, GameObject>(this, m_moduleMultiTeamHubNestCoop.gameObject);
		m_onClickNestcoopShop.Add = OnClickNestCoopShop;
	}

	public override void OnClose()
	{
		AzurWorld.IntegrateMgr.FriendModule.ClosePlayerDetailPageIfOpen();
		m_onSelectTeamTypeTab.Remove = OnSelectTeamType;
		base.OnClose();
	}

	public bool Check(UIOptions options)
	{
		return MultiTeamHubStore.CheckAbleToOpenHubPage();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		teamHubIdList.Clear();
		foreach (KeyValuePair<int, TDMultiteamhubPage> item in TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetInstance())
		{
			TDMultiteamhubPage value = item.Value;
			if (value.open != 0)
			{
				teamHubIdList.Add(value.id);
			}
		}
		teamHubIdList.Add(-1);
		listTeamTypeTab.totalCount = teamHubIdList.Count;
		listTeamTypeTab.ReloadData();
		InitHideTime();
	}

	public override void OnShow()
	{
		base.OnShow();
		ResetHideTime();
		int num = -1;
		if (teamHubIdList.Count > 0)
		{
			foreach (int teamHubId in teamHubIdList)
			{
				int systemUnlockID = TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetData(teamHubId).systemUnlockID;
				if (AzurWorld.IntegrateMgr.SystemUnlockModule.Check(systemUnlockID))
				{
					num = teamHubId;
					break;
				}
			}
		}
		if (num != -1)
		{
			m_curSelectedTeamTypeTab.Value = num;
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_Nest_TeamUp");
	}

	public void SetCurShowModule(int tabId)
	{
		m_curTabId = tabId;
		m_activeNestcoopModule.Value = tabId == 1;
		m_activeNestcoopBottom.Value = tabId == 1;
		if (tabId == 1)
		{
			nestCoopModule.SetOnShow();
		}
		UpdateResourceBar();
	}

	private void UpdateResourceBar()
	{
		if (m_curTabId == -1)
		{
			return;
		}
		TDMultiteamhubPage data = TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetData(m_curTabId);
		if (!(data != null))
		{
			return;
		}
		List<List<int>> resourceBar = data.resourceBar;
		if (resourceBar.Count > 0)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourceVisible(isShow: true);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			for (int i = 0; i < resourceBar.Count; i++)
			{
				LuaManager.GetLuaEnv().NewTable();
				int num = 0;
				if (num < resourceBar.get_Item(i).Count)
				{
					luaTable[i + 1] = resourceBar.get_Item(i).get_Item(num);
				}
			}
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(resourceBar.get_Item(0));
		}
		else
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourceVisible(isShow: false);
		}
	}

	private void OnAddTeamTypeTab(GameObject go, int index, bool isAnim)
	{
		CellMultiTeamHubTab cellMultiTeamHubTab = m_TableTeamTypeTab.Spawn(go, index);
		int tabId = teamHubIdList.get_Item(index);
		cellMultiTeamHubTab.InitData(tabId);
		cellMultiTeamHubTab.SetLineActive(listTeamTypeTab.totalCount == index + 1);
	}

	private void OnSelectTeamType(int tabID)
	{
		if (m_TableTeamTypeTab != null)
		{
			foreach (CellMultiTeamHubTab value in m_TableTeamTypeTab.GetCells().Values)
			{
				if (value.GetCacheTabId() == tabID)
				{
					if (value.IsLocked())
					{
						return;
					}
					break;
				}
			}
		}
		SetCurShowModule(tabID);
	}

	private void OnClickNestCoopShop()
	{
		SetHideTimeToZero();
		UIManager.Open("pageNestcoopShop");
	}

	private void InitHideTime()
	{
		LBlendDefinition.BlendStyle blendStyle = m_blendDefinition?.m_curHideStyle;
		if (blendStyle != null && blendStyle.blendStyle == LBlendDefinition.BlendStyle.EBlendStyle.Alpha)
		{
			m_cacheHideTime = blendStyle.duration;
		}
	}

	private void ResetHideTime()
	{
		LBlendDefinition.BlendStyle blendStyle = m_blendDefinition?.m_curHideStyle;
		if (blendStyle != null && blendStyle.blendStyle == LBlendDefinition.BlendStyle.EBlendStyle.Alpha)
		{
			blendStyle.duration = m_cacheHideTime;
		}
	}

	private void SetHideTimeToZero()
	{
		LBlendDefinition.BlendStyle blendStyle = m_blendDefinition?.m_curHideStyle;
		if (blendStyle != null && blendStyle.blendStyle == LBlendDefinition.BlendStyle.EBlendStyle.Alpha)
		{
			blendStyle.duration = 0f;
		}
	}

	public void OnRefreshTopBar()
	{
		UpdateResourceBar();
	}
}

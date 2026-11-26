using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActRedungeonRank")]
public class PageGameActRedungeonRank : Page
{
	protected const string ON_SELECT_LEVEL_TAB = "on_select_level_tab";

	protected const string SELECTED_LEVEL_TAB = "selected_level_tab";

	protected const string ACTIVE_LIST_PLAYER = "active_list_player";

	protected const string ACTIVE_NONE = "active_none";

	protected const string OFFSET_MAIN = "offset_main";

	protected const string ACTIVE_LIST_LEVEL = "active_list_level";

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectLevelTab;

	protected LTabGroupBinderWrapInt m_selectedLevelTab;

	protected GameObjectBinderWrapBool m_activeListPlayer;

	protected GameObjectBinderWrapBool m_activeNone;

	protected RectTransformBinderWrapVector2 m_offsetMain;

	protected GameObjectBinderWrapBool m_activeListLevel;

	protected const string LIST_LEVEL_TAB = "list_level_tab";

	protected const string LIST_RANK_PLAYER = "list_rank_player";

	protected const string RECT_SELF_PLAYER = "rect_self_player";

	protected const string RECT_PAGE = "rect_page";

	protected LTableView m_listLevelTab;

	protected LTableView m_listRankPlayer;

	protected RectTransform m_rectSelfPlayer;

	protected RectTransform m_rectPage;

	private readonly Vector2 noTabPosition = new Vector2(-227.4f, 0f);

	private float m_updateInterval = 0.02f;

	private TableComponent<CellGameActReDungeonRankTab> m_cellLelvelTab;

	private TableComponent<CellGameActReDungeonRankPlayer> m_cellRankPlayer;

	private Dictionary<int, CellGameActReDungeonRankPlayer> m_cellRankPlayerDict;

	private ModuleGameActReDungeonRankSelf m_moduleSelfPlayer;

	private int m_curLevelTabIndex;

	private List<int> m_levelIdList;

	private List<GameActRankData> rankDataList;

	private int m_curTabIndex;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listLevelTab = bind.GetComponent<LTableView>("list_level_tab");
		m_listRankPlayer = bind.GetComponent<LTableView>("list_rank_player");
		m_rectSelfPlayer = bind.GetComponent<RectTransform>("rect_self_player");
		m_rectPage = bind.GetComponent<RectTransform>("rect_page");
		m_onSelectLevelTab = new LTabGroupBinderWrap<UnityAction<int>>("on_select_level_tab", bind);
		m_selectedLevelTab = new LTabGroupBinderWrapInt("selected_level_tab", bind);
		m_activeListPlayer = new GameObjectBinderWrapBool("active_list_player", bind);
		m_activeNone = new GameObjectBinderWrapBool("active_none", bind);
		m_offsetMain = new RectTransformBinderWrapVector2("offset_main", bind);
		m_activeListLevel = new GameObjectBinderWrapBool("active_list_level", bind);
	}

	public override void Created()
	{
		m_cellLelvelTab = AddComponent<TableComponent<CellGameActReDungeonRankTab>>();
		LTableView listLevelTab = m_listLevelTab;
		listLevelTab.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listLevelTab.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellLevelTab));
		m_onSelectLevelTab.Add = OnSelectedLevelTabGroup;
		m_cellRankPlayerDict = new Dictionary<int, CellGameActReDungeonRankPlayer>();
		m_cellRankPlayer = AddComponent<TableComponent<CellGameActReDungeonRankPlayer>>();
		LTableView listRankPlayer = m_listRankPlayer;
		listRankPlayer.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listRankPlayer.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellPlayer));
		m_moduleSelfPlayer = AddModule<ModuleGameActReDungeonRankSelf, GameObject>(this, m_rectSelfPlayer.gameObject);
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().RegisterEvent(EGameActReDungeonStoreEvent.refreshRankList, OnRefreshRankList);
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().RegisterEvent(EGameActReDungeonStoreEvent.refreshRankSelfData, OnRefreshRankSelfData);
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.SyncReqPlayerBaseInfos, OnReqPlayerBaseInfos);
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		m_cellRankPlayerDict.Clear();
		LTableView listLevelTab = m_listLevelTab;
		listLevelTab.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listLevelTab.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellLevelTab));
		LTableView listRankPlayer = m_listRankPlayer;
		listRankPlayer.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listRankPlayer.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellPlayer));
		m_onSelectLevelTab.Remove = OnSelectedLevelTabGroup;
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().UnregisterEvent(EGameActReDungeonStoreEvent.refreshRankList, OnRefreshRankList);
		EventAdapter<EGameActReDungeonStoreEvent>.GetInstance().UnregisterEvent(EGameActReDungeonStoreEvent.refreshRankSelfData, OnRefreshRankSelfData);
		StoreManager.GetStore<GameActReDungeonStore>().ClearRandDatas();
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		InitData();
		InitView();
		m_timer.AddTimer("OnUpdate", OnUpdate, m_updateInterval);
	}

	public void OnUpdate(float dt)
	{
		StoreManager.GetStore<GameActReDungeonStore>().CheckReqRankPlayerInfoDatas();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void InitData()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		store.UpdateRankPlayerDatas();
		List<GameActReDungeonChapterData> chapterDataList = store.GetChapterDataList();
		m_levelIdList = new List<int>(14);
		foreach (GameActReDungeonChapterData item in chapterDataList)
		{
			if (item.levelIds == null)
			{
				continue;
			}
			foreach (int levelId2 in item.levelIds)
			{
				if (TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(levelId2).isRankOpen == 1)
				{
					m_levelIdList.Add(levelId2);
				}
			}
		}
		int curLevelTabIndex = 0;
		if (options is PageGameActRedungeonRankParam)
		{
			int levelId = (options as PageGameActRedungeonRankParam).levelId;
			for (int i = 0; i < m_levelIdList.Count; i++)
			{
				if (levelId == m_levelIdList.get_Item(i))
				{
					curLevelTabIndex = i;
					break;
				}
			}
		}
		m_curLevelTabIndex = curLevelTabIndex;
	}

	private void InitView()
	{
		RefreshLevelTabList();
		m_selectedLevelTab.Value = m_curLevelTabIndex;
		if (m_levelIdList.Count > 0)
		{
			OnSelectedLevelTabGroup(m_curLevelTabIndex);
		}
		else
		{
			m_activeNone.Value = true;
		}
		int levelId = m_levelIdList.get_Item(m_curTabIndex);
		m_moduleSelfPlayer.OnRefresh(levelId);
		RefreshListVisible();
	}

	private void RefreshLevelTabList()
	{
		m_listLevelTab.totalCount = m_levelIdList.Count;
		m_listLevelTab.ReloadData(m_curLevelTabIndex, fillViewRect: true, refreshImmediately: true);
	}

	private void RefreshRankPlayerList(int levelId)
	{
		if (!(m_listRankPlayer == null))
		{
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			rankDataList = store.GetRandDataList(levelId);
			if (rankDataList != null && rankDataList.Count > 0)
			{
				m_activeListPlayer.Value = true;
				m_activeNone.Value = false;
				m_listRankPlayer.totalCount = rankDataList.Count;
				m_listRankPlayer.ReloadData();
			}
			else
			{
				m_activeListPlayer.Value = false;
				m_activeNone.Value = true;
			}
		}
	}

	private void UpdateRankPlayerData()
	{
		if (m_cellRankPlayerDict == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CellGameActReDungeonRankPlayer> item in m_cellRankPlayerDict)
		{
			item.Value.OnRefreshPlayerData();
		}
	}

	private void OnTableViewAddCellLevelTab(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellGameActReDungeonRankTab cellGameActReDungeonRankTab = m_cellLelvelTab.Spawn(go, id);
		if (id >= 0 && id < m_levelIdList.Count)
		{
			cellGameActReDungeonRankTab.OnRefresh(id, m_levelIdList.get_Item(id), m_curTabIndex);
		}
	}

	private void OnTableViewAddCellPlayer(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellGameActReDungeonRankPlayer cellGameActReDungeonRankPlayer = m_cellRankPlayer.Spawn(go, id);
		if (rankDataList != null && id >= 0 && id < rankDataList.Count)
		{
			cellGameActReDungeonRankPlayer.OnRefresh(id, rankDataList.get_Item(id));
			cellGameActReDungeonRankPlayer.MaxCavansHeight = m_rectPage.rect.height;
			m_cellRankPlayerDict.set_Item(id, cellGameActReDungeonRankPlayer);
		}
	}

	private void OnSelectedLevelTabGroup(int tabIndex)
	{
		m_curTabIndex = tabIndex;
		m_curLevelTabIndex = tabIndex;
		int num = m_levelIdList.get_Item(m_curTabIndex);
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		double reqDataTime = store.GetReqDataTime(num);
		double now = TimeUtility.Now;
		if (reqDataTime == 0.0 || now - reqDataTime > 10.0)
		{
			store.SetReqDataTime(num, now);
			store.ReqGetRankList((uint)store.GetEventId(), (uint)num, 1L, 100L);
			store.ReqGetRankDetail((uint)store.GetEventId(), (uint)num);
		}
		else
		{
			RefreshRankPlayerList(num);
		}
		m_moduleSelfPlayer.OnRefresh(num);
		if (m_cellLelvelTab == null)
		{
			return;
		}
		foreach (CellGameActReDungeonRankTab item in m_cellLelvelTab)
		{
			item.OnTabSelected(tabIndex);
		}
	}

	private void RefreshListVisible()
	{
		bool flag = m_levelIdList.Count > 1;
		m_activeListLevel.Value = flag;
		m_offsetMain.Value = (flag ? Vector2.zero : noTabPosition);
	}

	public void OnRefreshRankList(EGameActReDungeonStoreEvent id, VarList varList)
	{
		int num = varList.GetInt(0);
		if (num == m_levelIdList.get_Item(m_curTabIndex))
		{
			RefreshRankPlayerList(num);
		}
	}

	public void OnRefreshRankSelfData(EGameActReDungeonStoreEvent id, VarList varList)
	{
		int num = varList.GetInt(0);
		if (num == m_levelIdList.get_Item(m_curTabIndex))
		{
			m_moduleSelfPlayer.OnRefresh(num);
		}
	}

	private void OnReqPlayerBaseInfos(EFriendStoreEvent id, VarList var)
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		store.OnReqRankPlayerInfoDataResponse(var);
		store.UpdateRankPlayerDatas();
		UpdateRankPlayerData();
		m_timer.AddTimerOnce("refreshRankPlayerHeadPic", (float _) =>
		{
			RefreshRankPlayerHeadPics();
		}, 0.1f);
	}

	private void RefreshRankPlayerHeadPics()
	{
		foreach (KeyValuePair<int, CellGameActReDungeonRankPlayer> item in m_cellRankPlayerDict)
		{
			item.Value.RefreshHeadPic();
		}
	}
}

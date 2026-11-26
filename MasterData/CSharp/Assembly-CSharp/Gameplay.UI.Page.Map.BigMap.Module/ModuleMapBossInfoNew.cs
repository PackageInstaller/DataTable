using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Cell;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapBossInfoNew : ModuleMapInfoBase
{
	private struct MapBossReward
	{
		public string name;

		public List<CellRewardGroupItemData> rewardDisplay;
	}

	protected const string ICON = "icon";

	protected const string GO_ICON = "go_icon";

	protected const string GO_DOWN = "go_down";

	protected const string NAME = "name";

	protected const string DESC = "desc";

	protected const string SHOW_DESC = "show_desc";

	protected const string MAP_AREA_NAME = "mapAreaName";

	protected const string ICON_BG_PATH = "iconBgPath";

	protected const string ICON_BG = "iconBg";

	protected const string FRESH_TIME = "freshTime";

	protected const string CD_ROOT = "cdRoot";

	protected const string REWARD_LIST = "rewardList";

	protected const string NODE_ENTRY_TITLE = "node_entryTitle";

	protected const string ENTRIES_LIST = "entriesList";

	protected const string GO_REWARDS = "goRewards";

	protected const string GO_REWARD_TITLE = "goRewardTitle";

	protected const string BOSS_FRESH = "bossfresh";

	protected const string BOTTOM = "bottom";

	private const string TXT_TITLE_REWARD_GROUP_LAYOUT = "txt_title_rewardGroupInfo";

	protected LImageBinderWrap<string> m_icon;

	protected GameObjectBinderWrapBool m_goIcon;

	protected GameObjectBinderWrapBool m_goDown;

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected GameObjectBinderWrapBool m_showDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_mapAreaName;

	protected LImageBinderWrap<string> m_iconBgPath;

	protected LImageBinderWrapBool m_iconBg;

	protected LTextMeshProUGUIBinderWrap<string> m_freshTime;

	protected GameObjectBinderWrapBool m_cdRoot;

	protected LListBinderModuleWrap<CellBasicItem> m_rewardList;

	protected GameObjectBinderWrapBool m_nodeEntryTitle;

	protected LListBinderModuleWrap<CellEntriesInfo> m_entriesList;

	protected GameObjectBinderWrapBool m_goRewards;

	protected GameObjectBinderWrapBool m_goRewardTitle;

	protected UIBindingBinderWrap<CellMapLimitInfo> m_bossFresh;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitleRewardGroupInfo;

	protected const string RECT_ENTRIES_CONTENT = "rect_entriesContent";

	protected const string RECT_DESC = "rect_desc";

	protected const string RECT_BG = "rect_bg";

	protected const string RECT_CONTENT = "rect_content";

	protected const string RECT_INSIDE_DESC = "rect_insideDesc";

	protected RectTransform m_rectEntriesContent;

	protected RectTransform m_rectDesc;

	protected RectTransform m_rectBg;

	protected RectTransform m_rectContent;

	protected RectTransform m_rectInsideDesc;

	private const int LockedBossFilterMarkId = 9701;

	private const int LockedEliteBossFilterMarkId = 9703;

	private const string m_boss_icon_bg = "UI/Atlas/MapNode/tex_icon_mapnode_boss_sj.png";

	private const string SpawnCountdownTimer = "BossSpawnCountdownTimer";

	private int[] m_entryIds;

	private MapBossNode m_node;

	private TimerComponent m_timer;

	private TDBossFirstChestDrop m_chestTpl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectEntriesContent = bind.GetComponent<RectTransform>("rect_entriesContent");
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_rectInsideDesc = bind.GetComponent<RectTransform>("rect_insideDesc");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_goIcon = new GameObjectBinderWrapBool("go_icon", bind);
		m_goDown = new GameObjectBinderWrapBool("go_down", bind);
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_mapAreaName = new LTextMeshProUGUIBinderWrap<string>("mapAreaName", bind);
		m_iconBgPath = new LImageBinderWrap<string>("iconBgPath", bind);
		m_iconBg = new LImageBinderWrapBool("iconBg", bind);
		m_freshTime = new LTextMeshProUGUIBinderWrap<string>("freshTime", bind);
		m_cdRoot = new GameObjectBinderWrapBool("cdRoot", bind);
		m_rewardList = new LListBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_nodeEntryTitle = new GameObjectBinderWrapBool("node_entryTitle", bind);
		m_entriesList = new LListBinderModuleWrap<CellEntriesInfo>("entriesList", bind, this);
		m_goRewards = new GameObjectBinderWrapBool("goRewards", bind);
		m_goRewardTitle = new GameObjectBinderWrapBool("goRewardTitle", bind);
		m_bossFresh = new UIBindingBinderWrap<CellMapLimitInfo>("bossfresh", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
		m_txtTitleRewardGroupInfo = new LTextMeshProUGUIBinderWrap<string>("txt_title_rewardGroupInfo", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
		m_entriesList.Dispose();
		m_bossFresh.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_timer = AddComponent<TimerComponent>();
		SetTxtContent();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossFirstChestNode, OnBossFirstChestChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshBossFirstChestNode, OnBossFirstChestChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossRefreshInfo, OnBossRefreshInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshBossRefreshInfo, OnBossRefreshInfoChanged);
		m_rewardList.SetOnAddAction(OnAddRewardItem);
		m_entriesList.SetOnAddAction(OnAddEntriesInfo);
		m_bossFresh.Value.HideHelpInfo();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossFirstChestNode, OnBossFirstChestChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossRefreshInfo, OnBossRefreshInfoChanged);
		m_bossFresh.Value.HideHelpInfo();
		m_rewardList.SetOnAddAction(null);
		StopSpawnCountdownTimer();
		m_entriesList.SetOnAddAction(null);
		base.OnClose();
	}

	public override void InitModule()
	{
		m_node = Node as MapBossNode;
		RequestRemoteBossRefreshInfos();
		RefreshView();
	}

	private void Trace()
	{
		if (m_node == null)
		{
			MJLog.LogError("ModuleMapBossInfoNew m_node is null", ELogModule.Map);
			return;
		}
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (curNodeTargetTracing == null)
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else if (curNodeTargetTracing.nodeType == m_node.type && curNodeTargetTracing.id == m_node.id)
		{
			StoreManager.GetStore<MapStore>().DisposeNodeTarget();
		}
		else
		{
			pageBigMap?.ExecuteNodeFunction();
		}
	}

	protected override bool OnDetailModuleGamepadEscCallback()
	{
		return false;
	}

	private void OnAddRewardInfoItem(GameObject go, int index, bool isAnim, CellRewardGroupInfo cell)
	{
		if (TryGetBossFirstChestDropId(index, out var bossFirstChestDropId))
		{
			RefreshRewardCell(cell, index, GetBossFirstChestRewardData(bossFirstChestDropId));
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent e, VarList v)
	{
		if (m_node == null)
		{
			MJLog.LogError("OnTraceInfoChanged node is null");
		}
		else
		{
			RefreshButtonState(m_node);
		}
	}

	private void OnBossFirstChestChanged(EMapStoreEvent e, VarList v)
	{
		if (m_node != null)
		{
			m_rewardList.Count = 0;
			RefreshReward(m_node, isUnlock: true);
			RefreshFreshTime();
			StartOrStopSpawnCountdownTimer();
		}
	}

	private void OnBossRefreshInfoChanged(EMapStoreEvent e, VarList v)
	{
		if (m_node != null)
		{
			RefreshFreshCount(AzurWorld.MapMgr.IsUnLockBossNodeByID(m_node.id));
			RefreshFreshTime();
			StartOrStopSpawnCountdownTimer();
		}
	}

	private void RefreshView()
	{
		if (m_node == null)
		{
			MJLog.LogError("ModuleMapBossInfo, node is null", ELogModule.Map);
			return;
		}
		bool flag = AzurWorld.MapMgr.IsUnLockBossNodeByID(m_node.id);
		SetGoDown(flag);
		RefreshBossDetail(m_node, flag);
		SetMapAreaName(m_node.mapAreaName);
		RefreshButtonState(m_node);
		RefreshReward(m_node, flag);
		RefreshEntriesInfo(flag);
		RefreshFreshCount(flag);
		RefreshFreshTime();
		StartOrStopSpawnCountdownTimer();
		RefreshLayout();
	}

	private void RequestRemoteBossRefreshInfos()
	{
		if (m_node != null && m_node.sceneId != AzurWorld.Instance.CurWorldId)
		{
			AzurWorld.service.map.RequestRemoteBossRefreshInfos(m_node.sceneId);
		}
	}

	private void RefreshLayout()
	{
		if (m_rectEntriesContent != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectEntriesContent);
		}
		if (m_rectContent != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectContent);
		}
		if (m_rectDesc != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		}
	}

	private void OnAddEntriesInfo(GameObject go, int index, bool isAn, CellEntriesInfo cell)
	{
		cell.SetPropertyId(m_entryIds[index]);
	}

	private void RefreshFreshCount(bool isUnlock)
	{
		int enemyPackId = m_node?.param ?? 0;
		bool flag = MapBossRefreshInfo.ShouldApplyRefreshLimit(enemyPackId);
		if (!isUnlock || !flag)
		{
			m_bossFresh.Value.SetVisible(visible: false);
			return;
		}
		int enemyIdByEnemyPackId = MapBossRefreshInfo.GetEnemyIdByEnemyPackId(enemyPackId);
		uint bossRefreshCount = AzurWorld.service.map.GetBossRefreshCount(m_node.sceneId, (uint)enemyIdByEnemyPackId);
		m_bossFresh.Value.SetVisible(visible: true);
		m_bossFresh.Value.SetTipsText(TDWordsTable.GetValue("ui_big_map_boss_notice_01"));
		m_bossFresh.Value.SetLimitText(MapBossRefreshInfo.FormatLimitText(bossRefreshCount));
	}

	private TDWorldFilterMark GetLockedBossFilterMarkData(MapBossNode node)
	{
		return TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData((node.bossType == 1) ? 9701 : 9703);
	}

	private void RefreshEntriesInfo(bool isUnlock)
	{
		_ = m_node.worldMapId;
		int worldMapId = m_node.worldMapId;
		if (!isUnlock)
		{
			TDWorldFilterMark lockedBossFilterMarkData = GetLockedBossFilterMarkData(m_node);
			if (lockedBossFilterMarkData.id != 0)
			{
				worldMapId = lockedBossFilterMarkData.worldmapId;
			}
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(m_node.filterMarkId);
		m_entryIds = AzurWorld.MapMgr.GetEntriesByMapId(worldMapId, data.worldId);
		if (m_entryIds == null || m_entryIds.Length == 0)
		{
			m_entriesList.Count = 0;
			m_nodeEntryTitle.Value = false;
		}
		else
		{
			m_entriesList.Count = m_entryIds.Length;
			m_nodeEntryTitle.Value = true;
		}
	}

	private void RefreshBossDetail(MapBossNode node, bool isUnlock)
	{
		TDWorldFilterMark tDWorldFilterMark = default;
		if (!isUnlock)
		{
			tDWorldFilterMark = GetLockedBossFilterMarkData(node);
		}
		if (!isUnlock && tDWorldFilterMark.id == 0)
		{
			MJLog.LogError("ModuleMapBossInfo FilterMark 获取数据失败", ELogModule.Map);
			return;
		}
		if (isUnlock)
		{
			SetName(m_node.name);
		}
		else
		{
			SetName(tDWorldFilterMark.name.value);
		}
		string text = (isUnlock ? m_node.desc : tDWorldFilterMark.des.value);
		SetShowDesc(!string.IsNullOrEmpty(text));
		SetDesc(text);
		SetIconBg(isUnlock);
		SetIcon(node.iconPath);
		SetGoIcon(string.IsNullOrEmpty(node.iconPath));
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		string iconBgPath = (string.IsNullOrEmpty(node.iconBg) ? "UI/Atlas/MapNode/tex_icon_mapnode_boss_sj.png" : node.iconBg);
		SetIconBgPath(iconBgPath);
	}

	private void RefreshReward(MapBossNode node, bool isUnlock)
	{
		if (!isUnlock)
		{
			m_rewardList.Count = 0;
			m_goRewardTitle.Value = false;
			m_goRewards.Value = false;
			return;
		}
		if (node.rewardShow == null || node.rewardShow.Count <= 0)
		{
			m_rewardList.Count = 0;
		}
		else
		{
			m_chestTpl = TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetData(node.rewardShow.get_Item(0).get_Item(0));
			if (m_chestTpl.id == 0)
			{
				MJLog.LogError("ModuleMapBossInfoNew BossFirstChestDrop 获取数据失败 id={0}", node.rewardShow.get_Item(0).get_Item(0), ELogModule.Map);
				return;
			}
			m_rewardList.Count = m_chestTpl.rewardDisplay.Count;
		}
		m_goRewards.Value = m_rewardList.Count > 0;
		RefreshReceiveTip();
	}

	private void RefreshButtonState(MapBossNode node)
	{
		JudgeCurNodeTraced(node);
	}

	private void JudgeCurNodeTraced(MapBossNode node)
	{
		string empty = string.Empty;
		int id = ((node.worldMapId > 0) ? node.worldMapId : node.id);
		bool flag = AzurWorld.MapMgr.IsBossDiscoveredForDetailButton(id);
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(node.filterMarkId);
		bool flag2 = data != null && data.bossPosId > 0;
		if (flag & flag2)
		{
			empty = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02");
		}
		else
		{
			NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
			if (curNodeTargetTracing == null)
			{
				empty = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04");
			}
			else
			{
				empty = ((curNodeTargetTracing.nodeType != node.type || node.id != curNodeTargetTracing.id) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05"));
			}
		}
		SetTxtTrace(empty);
	}

	private void OnAddRewardItem(GameObject go, int index, bool isAn, CellBasicItem cell)
	{
		if (m_node.rewardShow != null && m_node.rewardShow.Count > 0)
		{
			int num = m_node.rewardShow.get_Item(0).get_Item(0);
			if (m_chestTpl == null || m_chestTpl.id == 0)
			{
				MJLog.LogError("ModuleMapBossInfoNew BossFirstChestDrop 获取数据失败 id={0}", num, ELogModule.Map);
				return;
			}
			List<List<int>> rewardDisplay = m_chestTpl.rewardDisplay;
			bool isGetReward = IsBossFirstChestReceived(num);
			cell.SetDataContent(GetItemParams(index, rewardDisplay, isGetReward), index);
		}
	}

	private CellBasicItemParams GetItemParams(int index, List<List<int>> rewardDisplay, bool isGetReward)
	{
		if (index >= rewardDisplay.Count)
		{
			return null;
		}
		List<int> list = rewardDisplay.get_Item(index);
		return new CellBasicItemParams
		{
			itemType = list.get_Item(0),
			itemId = list.get_Item(1),
			itemNum = list.get_Item(2),
			hasGet = isGetReward
		};
	}

	private MapBossReward GetBossFirstChestRewardData(int id)
	{
		TDBossFirstChestDrop data = TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetData(id);
		MapBossReward result = default;
		if (data.id == 0)
		{
			MJLog.LogError("ModuleMapBossInfoNew BossFirstChestDrop 获取数据失败 id={0}", id, ELogModule.Map);
			return result;
		}
		result.name = string.Empty;
		result.rewardDisplay = BuildRewardItemList(data.rewardDisplay, IsBossFirstChestReceived(id));
		return result;
	}

	private bool TryGetBossFirstChestDropId(int index, out int bossFirstChestDropId)
	{
		bossFirstChestDropId = 0;
		if (m_node?.rewardShow == null || index < 0 || index >= m_node.rewardShow.Count)
		{
			return false;
		}
		List<int> list = m_node.rewardShow.get_Item(index);
		if (list == null || list.Count != 1)
		{
			MJLog.LogError("ModuleMapBossInfoNew 野外首领 rewardShow 配置格式错误，应只配置 boss_first_chest_drop.id。filterMarkId={0}", m_node.filterMarkId, ELogModule.Map);
			return false;
		}
		bossFirstChestDropId = list.get_Item(0);
		return bossFirstChestDropId > 0;
	}

	private void RefreshRewardCell(CellRewardGroupInfo cell, int index, MapBossReward info)
	{
		SetCost(string.Empty);
		cell.SetDataContent(new CellRewardGroupInfoData
		{
			desc = info.name,
			rewards = info.rewardDisplay
		}, index);
	}

	private bool IsBossFirstChestReceived(int chestId)
	{
		if (AzurWorld.BossFirstChestMgr != null)
		{
			return AzurWorld.BossFirstChestMgr.IsChestReceived((uint)chestId);
		}
		return false;
	}

	private void RefreshReceiveTip()
	{
		bool goTipRevice = TryGetBossFirstChestDropId(0, out var bossFirstChestDropId) && IsBossFirstChestReceived(bossFirstChestDropId);
		SetGoTipRevice(goTipRevice);
	}

	private void RefreshFreshTime(float deltaTime = 0f)
	{
		if (!ShouldShowCd())
		{
			m_cdRoot.Value = false;
			m_freshTime.Value = string.Empty;
			StopSpawnCountdownTimer();
			return;
		}
		double num = GetRefreshTargetTime() - TimeUtility.NowServer;
		if (num <= 0.0)
		{
			m_cdRoot.Value = false;
			m_freshTime.Value = string.Empty;
			StopSpawnCountdownTimer();
		}
		else
		{
			m_cdRoot.Value = true;
			m_freshTime.Value = TimeUtility.SecondToString(Mathf.CeilToInt((float)num));
		}
	}

	private void StartOrStopSpawnCountdownTimer()
	{
		if (m_timer == null || !ShouldShowCd() || GetRefreshTargetTime() <= TimeUtility.NowServer)
		{
			StopSpawnCountdownTimer();
			return;
		}
		if (m_timer.FindTimer("BossSpawnCountdownTimer"))
		{
			m_timer.RemoveTimer("BossSpawnCountdownTimer");
		}
		m_timer.AddTimer("BossSpawnCountdownTimer", RefreshFreshTime, 1f);
	}

	private void StopSpawnCountdownTimer()
	{
		if (m_timer != null && m_timer.FindTimer("BossSpawnCountdownTimer"))
		{
			m_timer.RemoveTimer("BossSpawnCountdownTimer");
		}
	}

	private double GetRefreshTargetTime()
	{
		return TDWorldFilterMarkTable.GetBossDisplayRefreshTargetTime(GetServerData(), m_node.sceneId, m_node.param);
	}

	private bool ShouldShowCd()
	{
		if (m_node == null || !AzurWorld.MapMgr.IsUnLockBossNodeByID(m_node.id))
		{
			return false;
		}
		ObjectServerData serverData = GetServerData();
		if (serverData != null && !serverData.active)
		{
			return !CheckFirstChestBoxStatus();
		}
		return false;
	}

	private bool CheckFirstChestBoxStatus()
	{
		if (m_node != null && AzurWorld.BossFirstChestMgr != null)
		{
			return AzurWorld.BossFirstChestMgr.ShouldShowBossChestIcon(m_node.id);
		}
		return false;
	}

	private ObjectServerData GetServerData()
	{
		int worldMapObjectId = GetWorldMapObjectId();
		if (worldMapObjectId > 0)
		{
			return AzurWorld.service?.map?.GetServerData(worldMapObjectId);
		}
		return null;
	}

	private int GetWorldMapObjectId()
	{
		if (m_node != null)
		{
			if (m_node.worldMapId <= 0)
			{
				return m_node.id;
			}
			return m_node.worldMapId;
		}
		return 0;
	}

	private List<CellRewardGroupItemData> BuildRewardItemList(List<List<int>> rewardDisplay, bool hasGet)
	{
		List<CellRewardGroupItemData> list = new List<CellRewardGroupItemData>();
		if (rewardDisplay == null)
		{
			return list;
		}
		foreach (List<int> item in rewardDisplay)
		{
			if (item != null && item.Count >= 3)
			{
				list.Add(new CellRewardGroupItemData
				{
					itemType = item.get_Item(0),
					itemId = item.get_Item(1),
					itemNum = item.get_Item(2),
					hasGet = hasGet
				});
			}
		}
		return list;
	}

	private void SetTxtContent()
	{
		m_txtTitleRewardGroupInfo.Value = TDWordsTable.Get("ui_kiboDuel_102");
	}

	private void SetName(string name)
	{
		m_name.Value = name;
	}

	private void SetDesc(string desc)
	{
		m_desc.Value = desc;
	}

	private void SetTxtTrace(string txtTrace)
	{
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = txtTrace,
			SecondaryText = string.Empty,
			OnClickPrimary = Trace,
			OnClickSecondary = null
		});
	}

	private void SetIcon(string icon)
	{
		m_icon.Value = icon;
	}

	private void SetIconBg(bool isShow)
	{
		m_iconBg.Value = isShow;
	}

	private void SetShowDesc(bool showDesc)
	{
		m_showDesc.Value = showDesc;
	}

	private void SetMapAreaName(string mapAreaName)
	{
		m_mapAreaName.Value = mapAreaName;
	}

	private void SetIconBgPath(string iconBgPath)
	{
		m_iconBgPath.Value = iconBgPath;
	}

	private void SetCost(string cost)
	{
	}

	private void SetGoIcon(bool goIcon)
	{
		m_goIcon.Value = !goIcon;
	}

	private void SetGoDown(bool goDown)
	{
		m_goDown.Value = goDown;
		m_goRewards.Value = goDown;
		m_nodeEntryTitle.Value = goDown;
		m_goRewardTitle.Value = goDown;
	}

	private void SetGoTipRevice(bool goTipRevice)
	{
	}
}

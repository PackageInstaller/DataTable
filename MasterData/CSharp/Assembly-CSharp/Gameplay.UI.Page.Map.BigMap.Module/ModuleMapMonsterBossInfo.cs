using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Cell;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapMonsterBossInfo : ModuleMapInfoBase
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

	protected const string REWARD_LIST = "rewardList";

	protected const string ICON_BG_PATH = "iconBgPath";

	protected const string ICON_BG = "iconBg";

	protected const string TIPS_REVICE = "tips_revice";

	protected const string FRESH_TIME = "freshTime";

	protected const string CD_ROOT = "cdRoot";

	protected const string RELATION_LIMIT = "relationLimit";

	protected const string FRESH_COUNT = "freshCount";

	protected const string ENTRIES_LIST = "entriesList";

	protected const string GO_ROOT_LINE = "goRootLine";

	protected const string GO_REWARDS = "goRewards";

	protected const string BOTTOM = "bottom";

	protected LImageBinderWrap<string> m_icon;

	protected GameObjectBinderWrapBool m_goIcon;

	protected GameObjectBinderWrapBool m_goDown;

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected LTextMeshProUGUIBinderWrap<string> m_desc;

	protected GameObjectBinderWrapBool m_showDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_mapAreaName;

	protected LListBinderModuleWrap<CellBasicItem> m_rewardList;

	protected LImageBinderWrap<string> m_iconBgPath;

	protected LImageBinderWrapBool m_iconBg;

	protected GameObjectBinderWrapBool m_tipsRevice;

	protected LTextMeshProUGUIBinderWrap<string> m_freshTime;

	protected GameObjectBinderWrapBool m_cdRoot;

	protected UIBindingBinderWrap<CellMapLimitInfo> m_relationLimit;

	protected UIBindingBinderWrap<CellMapLimitInfo> m_freshCount;

	protected LListBinderModuleWrap<CellEntriesInfo> m_entriesList;

	protected GameObjectBinderWrapBool m_goRootLine;

	protected GameObjectBinderWrapBool m_goRewards;

	protected UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	protected const string RECT_REWARDS = "rect_rewards";

	protected const string RECT_DESC = "rect_desc";

	protected const string RECT_BG = "rect_bg";

	protected const string RECT_ENTRIES_CONTENT = "rect_entriesContent";

	protected const string RECT_INSIDE_DESC = "rect_insideDesc";

	protected RectTransform m_rectRewards;

	protected RectTransform m_rectDesc;

	protected RectTransform m_rectBg;

	protected RectTransform m_rectEntriesContent;

	protected RectTransform m_rectInsideDesc;

	private const int m_filterMarkId = 9702;

	private const string m_boss_icon_bg = "UI/Atlas/MapNode/tex_icon_mapnode_boss_sj.png";

	private const string SpawnCountdownTimer = "MonsterBossSpawnCountdownTimer";

	private MapMonsterBossNode m_node;

	private TimerComponent m_timer;

	private int m_relationId = 2001;

	private LuaTable itemTplManager = LuaShitManager.GetTable("L_ItemTplManager");

	private TDBossFirstChestDrop m_chestTpl;

	private int[] m_entryIds;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectRewards = bind.GetComponent<RectTransform>("rect_rewards");
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectEntriesContent = bind.GetComponent<RectTransform>("rect_entriesContent");
		m_rectInsideDesc = bind.GetComponent<RectTransform>("rect_insideDesc");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_goIcon = new GameObjectBinderWrapBool("go_icon", bind);
		m_goDown = new GameObjectBinderWrapBool("go_down", bind);
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_mapAreaName = new LTextMeshProUGUIBinderWrap<string>("mapAreaName", bind);
		m_rewardList = new LListBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_iconBgPath = new LImageBinderWrap<string>("iconBgPath", bind);
		m_iconBg = new LImageBinderWrapBool("iconBg", bind);
		m_tipsRevice = new GameObjectBinderWrapBool("tips_revice", bind);
		m_freshTime = new LTextMeshProUGUIBinderWrap<string>("freshTime", bind);
		m_cdRoot = new GameObjectBinderWrapBool("cdRoot", bind);
		m_relationLimit = new UIBindingBinderWrap<CellMapLimitInfo>("relationLimit", bind, this);
		m_freshCount = new UIBindingBinderWrap<CellMapLimitInfo>("freshCount", bind, this);
		m_entriesList = new LListBinderModuleWrap<CellEntriesInfo>("entriesList", bind, this);
		m_goRootLine = new GameObjectBinderWrapBool("goRootLine", bind);
		m_goRewards = new GameObjectBinderWrapBool("goRewards", bind);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
		m_entriesList.Dispose();
		m_relationLimit.Dispose();
		m_freshCount.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_timer = AddComponent<TimerComponent>();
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
		BindLimitInfoHelpExclusive();
		m_relationLimit.Value.HideHelpInfo();
		m_freshCount.Value.HideHelpInfo();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossFirstChestNode, OnBossFirstChestChanged);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshBossRefreshInfo, OnBossRefreshInfoChanged);
		UnbindLimitInfoHelpExclusive();
		m_relationLimit.Value.HideHelpInfo();
		m_freshCount.Value.HideHelpInfo();
		m_rewardList.SetOnAddAction(null);
		m_entriesList.SetOnAddAction(null);
		StopSpawnCountdownTimer();
		base.OnClose();
	}

	public override void InitModule()
	{
		m_node = Node as MapMonsterBossNode;
		RequestRemoteBossRefreshInfos();
		RefreshView();
	}

	private void Trace()
	{
		if (m_node == null)
		{
			MJLog.LogError("ModuleMapMonsterBossInfo m_node is null", ELogModule.Map);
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
			MJLog.LogError("ModuleMapMonsterBossInfo, node is null", ELogModule.Map);
			return;
		}
		bool flag = AzurWorld.MapMgr.IsUnLockBossNodeByID(m_node.id);
		SetGoDown(flag);
		RefreshBossDetail(m_node, flag);
		SetMapAreaName(m_node.mapAreaName);
		RefreshButtonState(m_node);
		RefreshReward(m_node, flag);
		RefreshEntriesInfo(flag);
		ShowRelationInfo(flag);
		RefreshFreshCount(flag);
		RefreshFreshTime();
		StartOrStopSpawnCountdownTimer();
		OnShowMonsterRelationNum();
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
		if (m_rectRewards != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectRewards);
		}
		if (m_rectDesc != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		}
		if (m_rectBg != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectBg);
		}
		if (m_rectInsideDesc != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectInsideDesc);
		}
	}

	private void OnShowMonsterRelationNum()
	{
		int num = itemTplManager.DoFunc<int, int, int>("getItemNum", 10, m_relationId);
		m_relationLimit.Value.SetLimitText($"{num}/1");
	}

	private void OnAddEntriesInfo(GameObject go, int index, bool isAn, CellEntriesInfo cell)
	{
		cell.SetPropertyId(m_entryIds[index]);
	}

	private void RefreshEntriesInfo(bool isUnlock)
	{
		_ = m_node.worldMapId;
		int worldMapId = m_node.worldMapId;
		if (!isUnlock)
		{
			TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(9702);
			if (data != null)
			{
				worldMapId = data.worldmapId;
			}
		}
		TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(m_node.filterMarkId);
		m_entryIds = AzurWorld.MapMgr.GetEntriesByMapId(worldMapId, data2.worldId);
		if (m_entryIds == null || m_entryIds.Length == 0)
		{
			m_entriesList.Count = 0;
		}
		else
		{
			m_entriesList.Count = m_entryIds.Length;
		}
	}

	private void ShowRelationInfo(bool isUnlock)
	{
		m_relationLimit.Value.SetVisible(isUnlock);
		m_relationLimit.Value.SetTipsText(TDWordsTable.GetValue("ui_godkibo_mapmark_tips"));
	}

	private void BindLimitInfoHelpExclusive()
	{
		m_relationLimit.Value.OnHelpWillShow = OnLimitInfoHelpWillShow;
		m_freshCount.Value.OnHelpWillShow = OnLimitInfoHelpWillShow;
	}

	private void UnbindLimitInfoHelpExclusive()
	{
		m_relationLimit.Value.OnHelpWillShow = null;
		m_freshCount.Value.OnHelpWillShow = null;
	}

	private void OnLimitInfoHelpWillShow(CellMapLimitInfo source)
	{
		if (source != m_relationLimit.Value)
		{
			m_relationLimit.Value.HideHelpInfo();
		}
		if (source != m_freshCount.Value)
		{
			m_freshCount.Value.HideHelpInfo();
		}
	}

	private void RefreshFreshCount(bool isUnlock)
	{
		int enemyPackId = m_node?.param ?? 0;
		bool flag = MapBossRefreshInfo.ShouldApplyRefreshLimit(enemyPackId);
		if (!isUnlock || !flag)
		{
			m_freshCount.Value.SetVisible(visible: false);
			return;
		}
		int enemyIdByEnemyPackId = MapBossRefreshInfo.GetEnemyIdByEnemyPackId(enemyPackId);
		uint bossRefreshCount = AzurWorld.service.map.GetBossRefreshCount(m_node.sceneId, (uint)enemyIdByEnemyPackId);
		m_freshCount.Value.SetVisible(visible: true);
		m_freshCount.Value.SetTipsText(TDWordsTable.GetValue("ui_big_map_boss_notice_01"));
		m_freshCount.Value.SetLimitText(MapBossRefreshInfo.FormatLimitText(bossRefreshCount));
	}

	private void RefreshBossDetail(MapMonsterBossNode node, bool isUnlock)
	{
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(9702);
		if (data == null)
		{
			MJLog.LogError("ModuleMapMonsterBossInfo FilterMark 获取数据失败", ELogModule.Map);
			return;
		}
		if (isUnlock)
		{
			SetName(m_node.name);
		}
		else
		{
			LangString name = data.name;
			SetName(name.value);
		}
		string empty = string.Empty;
		empty = ((!isUnlock) ? data.des.value : m_node.desc);
		SetShowDesc(!string.IsNullOrEmpty(empty));
		SetDesc(empty);
		SetIconBg(isUnlock);
		SetIcon(node.iconPath);
		SetGoIcon(string.IsNullOrEmpty(node.iconPath));
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
		string iconBgPath = (string.IsNullOrEmpty(node.iconBg) ? "UI/Atlas/MapNode/tex_icon_mapnode_boss_sj.png" : node.iconBg);
		SetIconBgPath(iconBgPath);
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

	private void RefreshReward(MapMonsterBossNode node, bool isUnlock)
	{
		if (!isUnlock)
		{
			m_rewardList.Count = 0;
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

	private void RefreshButtonState(MapMonsterBossNode node)
	{
		JudgeCurNodeTraced(node);
	}

	private void JudgeCurNodeTraced(MapMonsterBossNode node)
	{
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		string empty = string.Empty;
		int id = ((node.worldMapId > 0) ? node.worldMapId : node.id);
		if (AzurWorld.MapMgr.IsBossDiscoveredForDetailButton(id))
		{
			empty = TDWordsTable.GetValue("ui_moduleMapDungeonInfo_02");
		}
		else if (curNodeTargetTracing == null)
		{
			empty = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04");
		}
		else
		{
			empty = ((curNodeTargetTracing.nodeType != node.type || node.id != curNodeTargetTracing.id) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05"));
		}
		SetTxtTrace(empty);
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
			MJLog.LogError("ModuleMapMonsterBossInfo 神兽Boss rewardShow 配置格式错误，应只配置 boss_first_chest_drop.id。filterMarkId={0}", m_node.filterMarkId, ELogModule.Map);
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
		if (m_timer.FindTimer("MonsterBossSpawnCountdownTimer"))
		{
			m_timer.RemoveTimer("MonsterBossSpawnCountdownTimer");
		}
		m_timer.AddTimer("MonsterBossSpawnCountdownTimer", RefreshFreshTime, 1f);
	}

	private void StopSpawnCountdownTimer()
	{
		if (m_timer != null && m_timer.FindTimer("MonsterBossSpawnCountdownTimer"))
		{
			m_timer.RemoveTimer("MonsterBossSpawnCountdownTimer");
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
	}

	private void SetGoTipRevice(bool goTipRevice)
	{
		m_tipsRevice.Value = goTipRevice;
	}
}

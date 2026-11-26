using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.ScreenUI;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.ScreenGuide;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleScreenGuide : UIModule
{
	protected class Const
	{
		public static string guidePoint = "guidePoint";

		public static string guidePointList = "guidePointList";

		public static string guidePointList_journey = "guidePointList_journey";

		public static string guidePointList_mapMarks = "guidePointList_mapMarks";

		public static string guidePointList_nodeTarget = "guidePointList_nodeTarget";

		public static string guidePointList_dungeonTarget = "guidePointList_dungeonTarget";

		public static string dungeonTargetActive = "dungeonTargetActive";

		public static string guidePointList_nodeExploreTarget = "guidePointList_nodeExploreTarget";

		public static float HUD_DEFAULT_DELTA_Y = 1.65f;

		public const string HUD_DEFAULT_BIND_NODE_NAME = "TopHud";
	}

	private struct DungeonChallenge(bool _guidePoint, bool _targetDirection, Vector3 _targetPos, int _worldMapId)
	{
		public bool guidePoint = _guidePoint;

		public bool targetDirection = _targetDirection;

		public Vector3 targetPos = _targetPos;

		public int worldMapId = _worldMapId;
	}

	private struct MarkMapGuidePoint(bool _guidePoint, bool _targetDirection, int _guid)
	{
		public bool guidePoint = _guidePoint;

		public bool targetDirection = _targetDirection;

		public int guid = _guid;
	}

	private struct MapGuideNode(bool _guidePoint, bool _targetDirection, NodeTargetInfo _nodeInfo)
	{
		public bool guidePoint = _guidePoint;

		public bool targetDirection = _targetDirection;

		public NodeTargetInfo nodeInfo = _nodeInfo;
	}

	private struct MapGuideExploreNode(bool _guidePoint, bool _targetDirection, NodeTargetInfo _nodeInfo)
	{
		public bool guidePoint = _guidePoint;

		public bool targetDirection = _targetDirection;

		public NodeTargetInfo nodeInfo = _nodeInfo;
	}

	private enum EWorldChallengeItemType
	{
		ScreenUI,
		SpecialKibo
	}

	private struct WorldChallengeItem
	{
		public EWorldChallengeItemType type;

		public ScreenUIData screenUIData;

		public int worldMapId;

		public Vector3 position;

		public WorldChallengeItem(ScreenUIData data)
		{
			type = EWorldChallengeItemType.ScreenUI;
			screenUIData = data;
			worldMapId = 0;
			position = default;
		}

		public WorldChallengeItem(int id, Vector3 targetPosition)
		{
			type = EWorldChallengeItemType.SpecialKibo;
			screenUIData = null;
			worldMapId = id;
			position = targetPosition;
		}
	}

	private enum EChallengeNodeHideReason
	{
		None,
		CellNotAvailable,
		HeroOverHurtOrDead,
		GuidePosFailed
	}

	private const string SPECIAL_KIBO_TRACK_ICON = "UI/Atlas/MapNode/tex_icon_mapnode_specialqibo.png";

	private const string HOME_BUILD_REFRESH_TIMER = "ModuleScreenGuide.HomeBuildRefresh";

	private TimerComponent m_timerComponent;

	private RectTransform m_guidePointViewPort;

	private Canvas m_limitCanvas;

	private TableComponent<GuidePointItem> m_GuidePointItemlist;

	private TableComponent<CellJourneyPointItem> m_GuideJourneyPointItemlist;

	private TableComponent<MarkMapGuidePointItem> m_MapMarks_GuidePointItemlist;

	private TableComponent<MapGuideNodeItem> m_NodeTarget_MapGuideNodeItemlist;

	private TableComponent<DungeonPointItem> m_DungeonPointItemlist;

	private TableComponent<MapGuideExploreNodeItem> m_NodeExploreTarget_MapGuideNodeItemlist;

	private LList _guidePointItemlist;

	private LList _journey_GuidePointItemlist;

	private LList _mapMarks_GuidePointItemlist;

	private LList _nodeTarget_MapGuideNodeItemlist;

	private LList _dungeonPointItemlist;

	private LList _nodeExploreTarget_MapGuideNodeItemlist;

	private LList _worldChallengeItemlist;

	private LuaTable L_TaskStore = LuaShitManager.GetTable("L_TaskStore");

	private LuaTable L_BattleDataManager = LuaShitManager.GetTable("L_BattleDataManager");

	private LuaTable L_WorldChallengeManager = LuaShitManager.GetTable("L_WorldChallengeManager");

	private List<TraceInfoBase> traceTasks = new List<TraceInfoBase>();

	private List<JourneyTraceInfo> traceJourneyTasks = new List<JourneyTraceInfo>();

	private List<DungeonChallenge> dungeonChallenges = new List<DungeonChallenge>();

	private IReadOnlyList<ScreenGuideBaseItem> m_worldIDItems;

	private readonly Dictionary<int, (bool visible, EChallengeNodeHideReason reason)> _challengeNodeLastStates = new Dictionary<int, (bool, EChallengeNodeHideReason)>();

	private List<MarkMapGuidePoint> mapMarksguidePoints = new List<MarkMapGuidePoint>();

	private List<MapGuideNode> mapGuidePoints = new List<MapGuideNode>();

	private List<MapGuideExploreNode> mapExploreGuidePoints = new List<MapGuideExploreNode>();

	private readonly Dictionary<int, GameObject> resKetDic = new Dictionary<int, GameObject>(5);

	private readonly List<WorldChallengeItem> m_worldChallengeItems = new List<WorldChallengeItem>(5);

	private readonly Dictionary<int, MainCityGuidePoint> m_SpecialKiboGuidePoints = new Dictionary<int, MainCityGuidePoint>(5);

	private readonly List<int> m_SpecialKiboGuidePointIds = new List<int>(5);

	private readonly HashSet<int> m_SpecialKiboMainScreenRangeIds = new HashSet<int>(5);

	private bool m_IsWorldClearing;

	public override void Created()
	{
		MainCityGuidePoint.ratioWidth = TDGameExtend.floatVal(TDGameTable.GetData("HUD_SCREEN_WIDTH_RANGE_RATIO"));
		MainCityGuidePoint.ratioHeight = TDGameExtend.floatVal(TDGameTable.GetData("HUD_SCREEN_HEIGHT_RANGE_RATIO"));
		bind.SetBool(Const.guidePoint, val: false);
		m_timerComponent = AddComponent<TimerComponent>();
		m_GuidePointItemlist = AddComponent<TableComponent<GuidePointItem>>();
		m_GuideJourneyPointItemlist = AddComponent<TableComponent<CellJourneyPointItem>>();
		m_MapMarks_GuidePointItemlist = AddComponent<TableComponent<MarkMapGuidePointItem>>();
		m_NodeTarget_MapGuideNodeItemlist = AddComponent<TableComponent<MapGuideNodeItem>>();
		m_DungeonPointItemlist = AddComponent<TableComponent<DungeonPointItem>>();
		m_NodeExploreTarget_MapGuideNodeItemlist = AddComponent<TableComponent<MapGuideExploreNodeItem>>();
		_guidePointItemlist = bind.Get<LList>(Const.guidePointList);
		_journey_GuidePointItemlist = bind.Get<LList>(Const.guidePointList_journey);
		_mapMarks_GuidePointItemlist = bind.Get<LList>(Const.guidePointList_mapMarks);
		_nodeTarget_MapGuideNodeItemlist = bind.Get<LList>(Const.guidePointList_nodeTarget);
		_dungeonPointItemlist = bind.Get<LList>(Const.guidePointList_dungeonTarget);
		_nodeExploreTarget_MapGuideNodeItemlist = bind.Get<LList>(Const.guidePointList_nodeExploreTarget);
		_worldChallengeItemlist = bind.GetComponent<LList>("worldChallengeActive");
		_guidePointItemlist.onAddHandler = OnGuidePointItemlist_AddCall;
		_guidePointItemlist.onDeleteHandler = OnGuidePointItemlist_DeleteCall;
		_journey_GuidePointItemlist.onAddHandler = OnGuideJourneyPointItemlist_AddCall;
		_journey_GuidePointItemlist.onDeleteHandler = OnGuideJourneyPointItemlist_DeleteCall;
		_mapMarks_GuidePointItemlist.onAddHandler = OnMapMarks_GuidePointItemlist_AddCall;
		_mapMarks_GuidePointItemlist.onDeleteHandler = OnMapMarks_GuidePointItemlist_DeleteCall;
		_nodeTarget_MapGuideNodeItemlist.onAddHandler = OnNodeTarget_MapGuideNodeItemlist_AddCall;
		_nodeTarget_MapGuideNodeItemlist.onDeleteHandler = OnNodeTarget_MapGuideNodeItemlist_DeleteCall;
		_nodeExploreTarget_MapGuideNodeItemlist.onAddHandler = OnExploreNodeTarget_MapGuideNodeItemlist_AddCall;
		_nodeExploreTarget_MapGuideNodeItemlist.onDeleteHandler = OnExploreNodeTarget_MapGuideNodeItemlist_DeleteCall;
		_dungeonPointItemlist.onAddHandler = OnDungeonPointItemlist_AddCall;
		_dungeonPointItemlist.onDeleteHandler = OnDungeonPointItemlist_DeleteCall;
		_worldChallengeItemlist.onAddHandler = OnWorldChallengeItemlist_AddCall;
		bind.SetBool(Const.dungeonTargetActive, val: true);
		m_guidePointViewPort = bind.GetComponent<RectTransform>("guidePointViewPort");
		m_limitCanvas = bind.GetComponent<Canvas>("limitCanvas");
	}

	private void OnGuidePointItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		GuidePointItem guidePointItem = m_GuidePointItemlist.Spawn(go, index);
		guidePointItem.m_guidePoint.InitCanvas(m_limitCanvas);
		int taskId = traceTasks.get_Item(index).TaskId;
		int nodeId = traceTasks.get_Item(index).NodeId;
		int index2 = traceTasks.get_Item(index).Index;
		int multiTraceDataIndex = traceTasks.get_Item(index).multiTraceDataIndex;
		TaskMapTriggerData triggerData = traceTasks.get_Item(index).TriggerData;
		ModelControl modelControl = null;
		WorldEntity worldEntity = AzurWorld.TaskMgr.GetTaskNpcInfo(taskId, triggerData.targetId, triggerData.sceneId, triggerData.isClientCreate)?.unit?.GetInstance<WorldEntity>();
		if (worldEntity != null && worldEntity.IsValid())
		{
			modelControl = worldEntity.transform.gameObject.GetComponent<ModelControl>();
		}
		guidePointItem.bind.SetBool(GuidePointItem.Const.guidePoint, val: true);
		guidePointItem.bind.SetBool(GuidePointItem.Const.targetDirection, val: true);
		guidePointItem.taskId = taskId;
		guidePointItem.nodeId = nodeId;
		guidePointItem.index = index2;
		guidePointItem.mapDataIndex = multiTraceDataIndex;
		guidePointItem.modelControl = modelControl;
		guidePointItem.charObjSkin = null;
		guidePointItem.bindEntityId = -1;
		if (modelControl != null)
		{
			guidePointItem.bindEntityId = modelControl.entityId;
			Component componentByType = modelControl.GetComponentByType(typeof(SkinnedMeshRenderer));
			if (componentByType != null)
			{
				guidePointItem.charObjSkin = componentByType.gameObject;
			}
		}
		RefreshGuidePoint(guidePointItem, traceTasks.get_Item(index));
	}

	private void RefreshGuidePoint(GuidePointItem sign, TraceInfoBase trace)
	{
		TDTaskType data = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(TDBaseTable<TDTaskTable, TDTask, int>.GetData(trace.TaskId).tabType);
		bool isUnneed = trace.GetTaskInfoData().isUnneed;
		string mapIconBg = data.GetMapIconBg(isUnneed);
		sign.bind.SetString(GuidePointItem.Const.imgIcon, data.GetMainCityIcon(isUnneed));
		sign.bind.SetString(GuidePointItem.Const.imgIconBg, mapIconBg);
		if (mapIconBg.Length > 0)
		{
			sign.SetNeedBg();
		}
		TaskMapTriggerData triggerData = trace.TriggerData;
		sign.traceInfoBase = trace;
		sign.triggerData = triggerData;
		sign.tiggerRange = ((triggerData.isNeedShowRange && !triggerData.inRangeShowGuide) ? ((float)triggerData.triggerRange) : (-1f));
		sign.RefreshTargetPoint(m_guidePointViewPort);
	}

	private void OnGuidePointItemlist_DeleteCall(GameObject go, int index, bool isAnim)
	{
	}

	private void OnGuideJourneyPointItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		CellJourneyPointItem cellJourneyPointItem = m_GuideJourneyPointItemlist.Spawn(go, index);
		cellJourneyPointItem.m_guidePoint.InitCanvas(m_limitCanvas);
		string journeyTraceIconPath = StoreManager.GetStore<JourneyStore>().GetJourneyTraceIconPath(traceJourneyTasks.get_Item(index).journeyTargetId);
		string[] mapIconBg = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(3).mapIconBg;
		cellJourneyPointItem.bind.SetString(CellJourneyPointItem.Const.imgIcon, journeyTraceIconPath);
		cellJourneyPointItem.bind.SetString(CellJourneyPointItem.Const.imgIconBg, mapIconBg[0]);
		cellJourneyPointItem.bind.SetBool(CellJourneyPointItem.Const.guidePoint, val: true);
		cellJourneyPointItem.bind.SetBool(CellJourneyPointItem.Const.targetDirection, val: true);
		cellJourneyPointItem.m_currentTraceJourneyTaskId = traceJourneyTasks.get_Item(index).journeyTargetId;
		cellJourneyPointItem.RefreshTargetPoint(m_guidePointViewPort);
	}

	private void OnGuideJourneyPointItemlist_DeleteCall(GameObject go, int index, bool isAnim)
	{
	}

	private void OnMapMarks_GuidePointItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		MarkMapGuidePointItem markMapGuidePointItem = m_MapMarks_GuidePointItemlist.Spawn(go, index);
		markMapGuidePointItem.m_guidePoint.InitCanvas(m_limitCanvas);
		markMapGuidePointItem.bind.SetBool(GuidePointItem.Const.guidePoint, mapMarksguidePoints.get_Item(index).guidePoint);
		markMapGuidePointItem.bind.SetBool(GuidePointItem.Const.targetDirection, mapMarksguidePoints.get_Item(index).targetDirection);
		markMapGuidePointItem.guid = mapMarksguidePoints.get_Item(index).guid;
		markMapGuidePointItem.bInit = false;
	}

	private void OnMapMarks_GuidePointItemlist_DeleteCall(GameObject go, int index, bool isAnim)
	{
	}

	private void OnNodeTarget_MapGuideNodeItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		MapGuideNodeItem mapGuideNodeItem = m_NodeTarget_MapGuideNodeItemlist.Spawn(go, index);
		mapGuideNodeItem.m_guidePoint.InitCanvas(m_limitCanvas);
		mapGuideNodeItem.bind.SetBool(GuidePointItem.Const.guidePoint, mapGuidePoints.get_Item(index).guidePoint);
		mapGuideNodeItem.bind.SetBool(GuidePointItem.Const.targetDirection, mapGuidePoints.get_Item(index).targetDirection);
		mapGuideNodeItem.nodeTargetInfo = mapGuidePoints.get_Item(index).nodeInfo;
		mapGuideNodeItem.SetSpecialKiboMainScreenRangeIds(m_SpecialKiboMainScreenRangeIds);
		mapGuideNodeItem.Init();
	}

	private void OnNodeTarget_MapGuideNodeItemlist_DeleteCall(GameObject go, int index, bool isAnim)
	{
	}

	private void OnExploreNodeTarget_MapGuideNodeItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		MapGuideExploreNodeItem mapGuideExploreNodeItem = m_NodeExploreTarget_MapGuideNodeItemlist.Spawn(go, index);
		mapGuideExploreNodeItem.m_guidePoint.InitCanvas(m_limitCanvas);
		mapGuideExploreNodeItem.bind.SetBool(GuidePointItem.Const.guidePoint, mapExploreGuidePoints.get_Item(index).guidePoint);
		mapGuideExploreNodeItem.bind.SetBool(GuidePointItem.Const.targetDirection, mapExploreGuidePoints.get_Item(index).targetDirection);
		mapGuideExploreNodeItem.nodeTargetInfo = mapExploreGuidePoints.get_Item(index).nodeInfo;
		mapGuideExploreNodeItem.SetSpecialKiboMainScreenRangeIds(m_SpecialKiboMainScreenRangeIds);
		mapGuideExploreNodeItem.Init();
	}

	private void OnExploreNodeTarget_MapGuideNodeItemlist_DeleteCall(GameObject go, int index, bool isAnim)
	{
	}

	private void OnDungeonPointItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		DungeonPointItem dungeonPointItem = m_DungeonPointItemlist.Spawn(go, index);
		dungeonPointItem.m_guidePoint.InitCanvas(m_limitCanvas);
		dungeonPointItem.bind.SetBool(DungeonPointItem.Const.guidePoint, val: true);
		dungeonPointItem.bind.SetBool(DungeonPointItem.Const.targetDirection, m_worldIDItems.get_Item(index).showFlag.HasFlag(EScreenGuideShowFlag.ShowDirection));
		dungeonPointItem.SwitchIconType(m_worldIDItems.get_Item(index).iconType);
	}

	private void OnDungeonPointItemlist_DeleteCall(GameObject go, int index, bool isAnim)
	{
	}

	private void OnEventMapAreaChangedNew(WorldAreaEventDefine id, VarList args)
	{
		onEvent_mapNodeTrace();
	}

	public override void OnOpen()
	{
		m_IsWorldClearing = false;
		UpdateSource.AddLateUpdateEventHandler(UpdateTrace, "UpdateTrace");
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshScreenUI, onEvent_taskUpdateHandle);
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.RefreshScreenUI, onEvent_journeyUpdateHandle);
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("refreshBuildingBag", OnHomeBuildChanged);
		LuaShitManager.L_HomeStore.DoStoreListenCallFunc("refreshBuildPetWorkState", OnHomeBuildChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshTracing, OnEvent_mapMarkTraceUpdate);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnEvent_mapNodeTargetTrace);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshExploreNodeTrace, OnEvent_mapExploreNodeTargetTrace);
		AzurWorld.areaManager.RegisterEvent(WorldAreaEventDefine.MapAreaChanged, OnEventMapAreaChangedNew);
		L_BattleDataManager.DoMgrAddListenerFunc<EPlayerFightState>("playerFightStateChange", setChallengeNodeActive);
		L_WorldChallengeManager.DoMgrAddListenerFunc<ScreenUIData>("generateChallengePoint", onEvent_generateChallengePoint);
		L_WorldChallengeManager.DoMgrAddListenerFunc<ScreenUIData>("disposeChallengePoint", onEvent_disposeChallengePoint);
		AzurWorld.ChallengeMgr.RegisterEvent(EChallengeEvent.ChallengeRefresh, onEvent_syncChallengeData);
		AzurWorld.ScreenGuideMgr.RegisterEvent(EScreenGuideEvent.ModuleUpdate, OnScreenGuideUpdate);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnStartSceneLoad);
		AzurWorld.ScreenUIMgr.RegisterEvent(EChallengeEvent.ShowScreenUI, OnShowScreenUI);
		AzurWorld.ScreenUIMgr.RegisterEvent(EChallengeEvent.HideScreenUI, OnHideScreenUI);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialKiboEnterMainScreenRange, OnSpecialKiboEnterMainScreenRange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialKiboExitMainScreenRange, OnSpecialKiboExitMainScreenRange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSpecialKiboMainScreenStateChanged, OnSpecialKiboMainScreenStateChanged);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnWorldClearStateChanged, OnWorldClearStateChanged);
	}

	public override void OnShow()
	{
		base.OnShow();
		m_timerComponent.RemoveTimer("ModuleScreenGuide.HomeBuildRefresh");
		Show();
	}

	public override void OnHide()
	{
		m_timerComponent.RemoveTimer("ModuleScreenGuide.HomeBuildRefresh");
		base.OnHide();
	}

	private void OnHomeBuildChanged()
	{
		if (bShow && gameObject.activeInHierarchy && !m_timerComponent.FindTimer("ModuleScreenGuide.HomeBuildRefresh"))
		{
			m_timerComponent.AddTimerOnce("ModuleScreenGuide.HomeBuildRefresh", OnDeferredHomeBuildRefresh, 0f);
		}
	}

	private void OnDeferredHomeBuildRefresh(float deltaTime)
	{
		if (bShow && gameObject.activeInHierarchy)
		{
			InitGuideJourneyPoints();
		}
	}

	private void Show()
	{
		InitNormalGuidePoints();
		InitGuidePoints();
		InitGuideJourneyPoints();
		InitMapMarkPoints();
		InitWorldChallengePoints();
		InitSpecialKiboGuidePoints();
		InitMapNodeTarget();
		InitMapExploreNodeTarget();
	}

	private void Hide()
	{
		m_worldIDItems = null;
		_challengeNodeLastStates.Clear();
		traceTasks.Clear();
		mapMarksguidePoints.Clear();
		traceJourneyTasks.Clear();
		mapGuidePoints.Clear();
		mapExploreGuidePoints.Clear();
		if (_guidePointItemlist != null)
		{
			_guidePointItemlist.totalCount = 0;
			_guidePointItemlist.ReloadData();
		}
		if (_mapMarks_GuidePointItemlist != null)
		{
			_mapMarks_GuidePointItemlist.totalCount = 0;
			_mapMarks_GuidePointItemlist.ReloadData();
		}
		if (_nodeTarget_MapGuideNodeItemlist != null)
		{
			_nodeTarget_MapGuideNodeItemlist.totalCount = 0;
			_nodeTarget_MapGuideNodeItemlist.ReloadData();
		}
		if (_dungeonPointItemlist != null)
		{
			_dungeonPointItemlist.totalCount = 0;
			_dungeonPointItemlist.ReloadData();
		}
		DisposeWorldChallengePoints();
		DisposeSpecialKiboGuidePoints();
		m_SpecialKiboMainScreenRangeIds.Clear();
	}

	public void Close()
	{
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("refreshBuildingBag", OnHomeBuildChanged);
		LuaShitManager.L_HomeStore.DoStoreUnListenCallFunc("refreshBuildPetWorkState", OnHomeBuildChanged);
		m_timerComponent.RemoveTimer("ModuleScreenGuide.HomeBuildRefresh");
		DisposeWorldChallengePoints();
		DisposeSpecialKiboGuidePoints();
		m_SpecialKiboMainScreenRangeIds.Clear();
		UpdateSource.RemoveLateUpdateEventHandler(UpdateTrace);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshScreenUI, onEvent_taskUpdateHandle);
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.RefreshScreenUI, onEvent_journeyUpdateHandle);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnEvent_mapMarkTraceUpdate);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnEvent_mapNodeTargetTrace);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshExploreNodeTrace, OnEvent_mapExploreNodeTargetTrace);
		AzurWorld.areaManager.UnregisterEvent(WorldAreaEventDefine.MapAreaChanged, OnEventMapAreaChangedNew);
		L_BattleDataManager.DoMgrRemoveListenerFunc<EPlayerFightState>("playerFightStateChange", setChallengeNodeActive);
		L_WorldChallengeManager.DoMgrRemoveListenerFunc<ScreenUIData>("generateChallengePoint", onEvent_generateChallengePoint);
		L_WorldChallengeManager.DoMgrRemoveListenerFunc<ScreenUIData>("disposeChallengePoint", onEvent_disposeChallengePoint);
		AzurWorld.ChallengeMgr.UnregisterEvent(EChallengeEvent.ChallengeRefresh, onEvent_syncChallengeData);
		AzurWorld.ScreenGuideMgr.UnregisterEvent(EScreenGuideEvent.ModuleUpdate, OnScreenGuideUpdate);
		AzurWorld.ScreenUIMgr.UnregisterEvent(EChallengeEvent.ShowScreenUI, OnShowScreenUI);
		AzurWorld.ScreenUIMgr.UnregisterEvent(EChallengeEvent.HideScreenUI, OnHideScreenUI);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialKiboEnterMainScreenRange, OnSpecialKiboEnterMainScreenRange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialKiboExitMainScreenRange, OnSpecialKiboExitMainScreenRange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSpecialKiboMainScreenStateChanged, OnSpecialKiboMainScreenStateChanged);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnWorldClearStateChanged, OnWorldClearStateChanged);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnStartSceneLoad);
	}

	private void UpdateTrace()
	{
		StoreManager.GetStore<MapStore>().TryTickBattleExploreTraceExpiry();
		SetTaskTracedPoint();
		SetJourneyTracedPoint();
		SetMapMarkTracedPoint();
		SetMapNodeTarget();
		SetMapExploreNodeTarget();
		SetDungeonChallengeNodeTarget();
		UpdateSpecialKiboGuidePoints();
	}

	private void onEvent_disposeChallengePoint(ScreenUIData tipData)
	{
		if (resKetDic.Count != 0 && resKetDic.TryGetValue(tipData.entityId, out var value))
		{
			int siblingIndex = value.transform.GetSiblingIndex();
			resKetDic.Remove(tipData.entityId);
			RemoveWorldChallengeItem(siblingIndex);
		}
	}

	private void onEvent_generateChallengePoint(ScreenUIData tipData)
	{
		SpawnTipsTarget(tipData);
	}

	private void InitWorldChallengePoints()
	{
		DisposeWorldChallengePoints();
		_worldChallengeItemlist.gameObject.ActiveTrans(isActive: true);
		foreach (KeyValuePair<int, ScreenUIData> allScreenUIDatum in AzurWorld.ScreenUIMgr.GetAllScreenUIData())
		{
			SpawnTipsTarget(allScreenUIDatum.Value);
		}
	}

	private void SpawnTipsTarget(ScreenUIData tipData)
	{
		if (!resKetDic.ContainsKey(tipData.entityId))
		{
			int count = m_worldChallengeItems.Count;
			m_worldChallengeItems.Add(new WorldChallengeItem(tipData));
			_worldChallengeItemlist.AddItemByIndex(count);
		}
	}

	private void OnWorldChallengeItemlist_AddCall(GameObject go, int index, bool isAnim)
	{
		WorldChallengeItem worldChallengeItem = m_worldChallengeItems.get_Item(index);
		go.transform.Reset();
		go.transform.SetScale(1f, 1f, 1f);
		if (worldChallengeItem.type == EWorldChallengeItemType.ScreenUI)
		{
			InitScreenUIItem(go, worldChallengeItem.screenUIData);
		}
		else
		{
			InitSpecialKiboItem(go, worldChallengeItem.worldMapId, worldChallengeItem.position);
		}
	}

	private void InitScreenUIItem(GameObject go, ScreenUIData tipData)
	{
		MainCityGuidePoint component = go.GetComponent<MainCityGuidePoint>();
		component.InitCanvas(m_limitCanvas);
		component.Init(m_guidePointViewPort, tipData.handle, isAutoUpdate: true, tipData.type);
		if (tipData.type == ScreenUIDefine.EScreenUIType.HeadTip)
		{
			component.HeightScale = 1f;
		}
		LImage component2 = go.transform.GetComponent<LImage>();
		go.transform.GetComponent<CanvasGroup>().alpha = 0f;
		TDWorldEntityTips data = TDBaseTable<TDWorldEntityTipsTable, TDWorldEntityTips, int>.GetData(tipData.cfgId);
		if (data != null)
		{
			component2.LoadSprite(data.resourcePath[0]);
		}
		resKetDic.set_Item(tipData.entityId, go);
	}

	private void InitSpecialKiboItem(GameObject go, int worldMapId, Vector3 position)
	{
		MainCityGuidePoint component = go.GetComponent<MainCityGuidePoint>();
		component.InitCanvas(m_limitCanvas);
		component.Init(m_guidePointViewPort, null);
		go.GetComponent<CanvasGroup>().alpha = 1f;
		go.GetComponent<LImage>().LoadSprite("UI/Atlas/MapNode/tex_icon_mapnode_specialqibo.png");
		m_SpecialKiboGuidePoints.Add(worldMapId, component);
		component.RefreshTargetPos(position.x, position.y, position.z, m_guidePointViewPort, 0f);
	}

	private void RemoveWorldChallengeItem(int index)
	{
		_worldChallengeItemlist.RemoveItemByIndex(index);
		m_worldChallengeItems.RemoveAt(index);
	}

	private void OnStartSceneLoad(EGameFlowEvent id, VarList args = null)
	{
		DisposeWorldChallengePoints();
		DisposeSpecialKiboGuidePoints();
		m_SpecialKiboMainScreenRangeIds.Clear();
	}

	private void DisposeWorldChallengePoints()
	{
		for (int num = m_worldChallengeItems.Count - 1; num >= 0; num--)
		{
			if (m_worldChallengeItems.get_Item(num).type == EWorldChallengeItemType.ScreenUI)
			{
				RemoveWorldChallengeItem(num);
			}
		}
		resKetDic.Clear();
	}

	private void InitSpecialKiboGuidePoints()
	{
		DisposeSpecialKiboGuidePoints();
		m_SpecialKiboMainScreenRangeIds.Clear();
		SpecialMonsterHudManager specialMonsterHudManager = AzurWorld.SpecialMonsterHudManager;
		if (specialMonsterHudManager != null)
		{
			m_SpecialKiboGuidePointIds.Clear();
			specialMonsterHudManager.CollectActiveMainScreenTipsTargets(m_SpecialKiboGuidePointIds);
			for (int i = 0; i < m_SpecialKiboGuidePointIds.Count; i++)
			{
				int num = m_SpecialKiboGuidePointIds.get_Item(i);
				m_SpecialKiboMainScreenRangeIds.Add(num);
				SpawnSpecialKiboGuidePoint(num);
			}
			m_SpecialKiboGuidePointIds.Clear();
		}
	}

	private void DisposeSpecialKiboGuidePoints()
	{
		for (int num = m_worldChallengeItems.Count - 1; num >= 0; num--)
		{
			if (m_worldChallengeItems.get_Item(num).type == EWorldChallengeItemType.SpecialKibo)
			{
				RemoveWorldChallengeItem(num);
			}
		}
		m_SpecialKiboGuidePoints.Clear();
		m_SpecialKiboGuidePointIds.Clear();
	}

	private void UpdateSpecialKiboGuidePoints()
	{
		if (m_SpecialKiboGuidePoints.Count == 0)
		{
			return;
		}
		SpecialMonsterHudManager specialMonsterHudManager = AzurWorld.SpecialMonsterHudManager;
		m_SpecialKiboGuidePointIds.Clear();
		foreach (int key in m_SpecialKiboGuidePoints.Keys)
		{
			m_SpecialKiboGuidePointIds.Add(key);
		}
		for (int i = 0; i < m_SpecialKiboGuidePointIds.Count; i++)
		{
			int num = m_SpecialKiboGuidePointIds.get_Item(i);
			MainCityGuidePoint value;
			if (specialMonsterHudManager == null || !specialMonsterHudManager.TryGetMainScreenTipsGuidePosition(num, out var position, out var _, out var state) || state != SpecialMonsterHudManager.EMainScreenTipsState.ScreenUI)
			{
				DisposeSpecialKiboGuidePoint(num);
			}
			else if (m_SpecialKiboGuidePoints.TryGetValue(num, out value) && value != null)
			{
				value.RefreshTargetPos(position.x, position.y, position.z, m_guidePointViewPort, 0f);
			}
		}
		m_SpecialKiboGuidePointIds.Clear();
	}

	private void OnSpecialKiboEnterMainScreenRange(EWorldEvent id, VarList args)
	{
		if (args != null && args.count != 0)
		{
			int num = args.GetInt(0);
			m_SpecialKiboMainScreenRangeIds.Add(num);
			SpawnSpecialKiboGuidePoint(num);
		}
	}

	private void OnSpecialKiboExitMainScreenRange(EWorldEvent id, VarList args)
	{
		if (args != null && args.count != 0)
		{
			int num = args.GetInt(0);
			m_SpecialKiboMainScreenRangeIds.Remove(num);
			DisposeSpecialKiboGuidePoint(num);
		}
	}

	private void OnSpecialKiboMainScreenStateChanged(EWorldEvent id, VarList args)
	{
		if (args != null && args.count >= 2)
		{
			int worldMapId = args.GetInt(0);
			if (args.GetInt(1) == 1)
			{
				SpawnSpecialKiboGuidePoint(worldMapId);
			}
			else
			{
				DisposeSpecialKiboGuidePoint(worldMapId);
			}
		}
	}

	private void OnWorldClearStateChanged(EWorldEvent id, VarList args)
	{
		m_IsWorldClearing = args.GetBool(0);
		if (m_IsWorldClearing)
		{
			DisposeSpecialKiboGuidePoints();
		}
		else
		{
			InitSpecialKiboGuidePoints();
		}
	}

	private void SpawnSpecialKiboGuidePoint(int worldMapId)
	{
		if (!m_IsWorldClearing && worldMapId > 0 && !m_SpecialKiboGuidePoints.ContainsKey(worldMapId))
		{
			SpecialMonsterHudManager specialMonsterHudManager = AzurWorld.SpecialMonsterHudManager;
			if (specialMonsterHudManager != null && specialMonsterHudManager.TryGetMainScreenTipsGuidePosition(worldMapId, out var position, out var _, out var state) && state == SpecialMonsterHudManager.EMainScreenTipsState.ScreenUI)
			{
				int count = m_worldChallengeItems.Count;
				m_worldChallengeItems.Add(new WorldChallengeItem(worldMapId, position));
				_worldChallengeItemlist.AddItemByIndex(count);
			}
		}
	}

	private void DisposeSpecialKiboGuidePoint(int worldMapId)
	{
		if (m_SpecialKiboGuidePoints.Remove(worldMapId, out var value))
		{
			int siblingIndex = value.transform.GetSiblingIndex();
			RemoveWorldChallengeItem(siblingIndex);
		}
	}

	private void onEvent_taskUpdateHandle(ETaskEvent id, VarList args)
	{
		if (bShow && gameObject.activeInHierarchy)
		{
			InitGuidePoints();
		}
	}

	private void onEvent_journeyUpdateHandle(EJourneyEvent id, VarList args)
	{
		InitGuideJourneyPoints();
	}

	private void onEvent_syncChallengeData(EChallengeEvent id, VarList args)
	{
	}

	private void OnScreenGuideUpdate(EScreenGuideEvent id, VarList args)
	{
		if (id == EScreenGuideEvent.ModuleUpdate)
		{
			InitNormalGuidePoints();
		}
	}

	private void OnShowScreenUI(EChallengeEvent id, VarList args)
	{
		if (args.GetObject(0) is ScreenUIData tipData)
		{
			SpawnTipsTarget(tipData);
		}
	}

	private void OnHideScreenUI(EChallengeEvent id, VarList args)
	{
		if (args.GetObject(0) is ScreenUIData tipData)
		{
			onEvent_disposeChallengePoint(tipData);
		}
	}

	private void onEvent_mapMarkTraceUpdate()
	{
		InitMapMarkPoints();
	}

	private void OnEvent_mapMarkTraceUpdate(EMapStoreEvent id, VarList args)
	{
		onEvent_mapMarkTraceUpdate();
	}

	private void onEvent_mapNodeTrace()
	{
		InitMapMarkPoints();
		InitMapNodeTarget();
		InitGuidePoints();
		InitGuideJourneyPoints();
	}

	private void OnEvent_mapNodeTargetTrace(EMapStoreEvent id, VarList args)
	{
		InitMapNodeTarget();
	}

	private void OnEvent_mapExploreNodeTargetTrace(EMapStoreEvent id, VarList args)
	{
		InitMapExploreNodeTarget();
	}

	private List<GuidePointItem> GetReusableGuidePoints()
	{
		int count = traceTasks.Count;
		if (_guidePointItemlist.totalCount != count)
		{
			return null;
		}
		Dictionary<(int, int, int, int), GuidePointItem> dictionary = new Dictionary<(int, int, int, int), GuidePointItem>(count);
		for (int i = 0; i < count; i++)
		{
			if (!m_GuidePointItemlist.TryGetCell(i, out var cell) || cell?.gameObject == null)
			{
				return null;
			}
			(int, int, int, int) key = (cell.taskId, cell.nodeId, cell.index, cell.mapDataIndex);
			if (dictionary.ContainsKey(key))
			{
				return null;
			}
			dictionary.Add(key, cell);
		}
		List<GuidePointItem> list = new List<GuidePointItem>(count);
		foreach (TraceInfoBase traceTask in traceTasks)
		{
			(int, int, int, int) key2 = (traceTask.TaskId, traceTask.NodeId, traceTask.Index, traceTask.multiTraceDataIndex);
			if (!dictionary.TryGetValue(key2, out var value))
			{
				return null;
			}
			dictionary.Remove(key2);
			list.Add(value);
		}
		return list;
	}

	private void InitGuidePoints()
	{
		try
		{
			if (AzurWorld.TaskMgr.IsBlockTraceInfo())
			{
				traceTasks.Clear();
				traceTasks = new List<TraceInfoBase>();
			}
			else
			{
				traceTasks = AzurWorld.TaskMgr.GetTaskTraceInfosBySceneId(AzurWorld.Instance.CurWorldId);
			}
			for (int num = traceTasks.Count - 1; num >= 0; num--)
			{
				if (AzurWorld.TaskMgr.CheckTaskNodeMutexOccupiedByOther(traceTasks.get_Item(num).TaskId))
				{
					traceTasks.RemoveAt(num);
				}
			}
			int count = traceTasks.Count;
			List<GuidePointItem> reusableGuidePoints = GetReusableGuidePoints();
			bool flag = reusableGuidePoints == null;
			bind.SetBool(Const.guidePoint, count > 0);
			if (flag)
			{
				_guidePointItemlist.totalCount = count;
				_guidePointItemlist.ReloadData();
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					GuidePointItem guidePointItem = reusableGuidePoints.get_Item(i);
					m_GuidePointItemlist.Spawn(guidePointItem.gameObject, i);
					RefreshGuidePoint(guidePointItem, traceTasks.get_Item(i));
				}
			}
			foreach (KeyValuePair<GameObject, GuidePointItem> cell in m_GuidePointItemlist.GetCells())
			{
				if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(cell.Value.taskId) && TDBaseTable<TDTaskTable, TDTask, int>.GetData(cell.Value.taskId).type == 1 && cell.Key != null)
				{
					cell.Key.transform.SetAsLastSibling();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("初始化traceTasks失败,原因:" + ex.Message);
		}
	}

	private void InitGuideJourneyPoints()
	{
		traceJourneyTasks.Clear();
		_journey_GuidePointItemlist.totalCount = 0;
		_journey_GuidePointItemlist.ReloadData();
		if (AzurWorld.JourneyMgr.TryGetCurrentTraceInfo(out var traceInfo) && traceInfo.canTrace && traceInfo.isCurrentScene)
		{
			traceJourneyTasks.Add(traceInfo);
			_journey_GuidePointItemlist.totalCount = traceJourneyTasks.Count;
			_journey_GuidePointItemlist.ReloadData();
		}
	}

	private void InitDungeonChallengePoints()
	{
	}

	private void InitNormalGuidePoints()
	{
		m_worldIDItems = AzurWorld.ScreenGuideMgr.GetGuideItems(EScreenGuideLogicType.WorldIDTarget);
		_challengeNodeLastStates.Clear();
		if (!_dungeonPointItemlist.IsNull() && !_dungeonPointItemlist.transform.IsNull())
		{
			_dungeonPointItemlist.totalCount = m_worldIDItems?.Count ?? 0;
			_dungeonPointItemlist.ReloadData();
		}
	}

	private void RenderChallengeItemDungeonList(List<ChallengeItem> itemList)
	{
	}

	private void InitMapMarkPoints()
	{
		try
		{
			int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
			if (mapAreaId <= 0)
			{
				return;
			}
			MapStore store = StoreManager.GetStore<MapStore>();
			Dictionary<uint, MapPointItem> dictionary = store?.GetMarkByMapAreaId(mapAreaId);
			if (dictionary == null)
			{
				return;
			}
			mapMarksguidePoints.Clear();
			foreach (KeyValuePair<uint, MapPointItem> item in dictionary)
			{
				MapPointItem value = item.Value;
				if (value != null && store.GetTracing(value.guid) && MarkMapGuidePointItem.TryGetMarkGuideEntityPos(value, out var _))
				{
					mapMarksguidePoints.Add(new MarkMapGuidePoint(_guidePoint: true, _targetDirection: true, (int)value.guid));
				}
			}
			_mapMarks_GuidePointItemlist.totalCount = mapMarksguidePoints.Count;
			_mapMarks_GuidePointItemlist.ReloadData();
		}
		catch (Exception ex)
		{
			Debug.LogError("初始化mapMarksguidePoints失败,原因:" + ex.Message);
		}
	}

	private void InitMapNodeTarget(NodeTargetInfo nodeInfo = null)
	{
		try
		{
			if (nodeInfo == null)
			{
				nodeInfo = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
			}
			_nodeTarget_MapGuideNodeItemlist.totalCount = 0;
			mapGuidePoints.Clear();
			if (nodeInfo == null || nodeInfo.id <= 0)
			{
				_nodeTarget_MapGuideNodeItemlist.ReloadData();
				return;
			}
			if (AzurWorld.Instance.CurWorldId != (int)nodeInfo.sceneId)
			{
				_nodeTarget_MapGuideNodeItemlist.ReloadData();
				return;
			}
			mapGuidePoints.Add(new MapGuideNode(_guidePoint: true, _targetDirection: true, nodeInfo));
			_nodeTarget_MapGuideNodeItemlist.totalCount = mapGuidePoints.Count;
			_nodeTarget_MapGuideNodeItemlist.ReloadData();
		}
		catch (Exception ex)
		{
			Debug.LogError("初始化mapGuidePoints失败,原因:" + ex.Message);
		}
	}

	private void InitMapExploreNodeTarget()
	{
		_nodeExploreTarget_MapGuideNodeItemlist.totalCount = 0;
		mapExploreGuidePoints.Clear();
		MapStore store = StoreManager.GetStore<MapStore>();
		IReadOnlyList<NodeTargetInfo> battleExploreTraceInfos = store.GetBattleExploreTraceInfos();
		if (battleExploreTraceInfos != null && battleExploreTraceInfos.Count > 0)
		{
			for (int i = 0; i < battleExploreTraceInfos.Count; i++)
			{
				NodeTargetInfo nodeTargetInfo = battleExploreTraceInfos.get_Item(i);
				if (nodeTargetInfo != null && nodeTargetInfo.sceneId != 0 && AzurWorld.Instance.CurWorldId == (int)nodeTargetInfo.sceneId)
				{
					mapExploreGuidePoints.Add(new MapGuideExploreNode(_guidePoint: true, _targetDirection: true, nodeTargetInfo));
				}
			}
		}
		IReadOnlyList<NodeTargetInfo> exploreNodeTargetTracings = store.GetExploreNodeTargetTracings();
		for (int j = 0; j < exploreNodeTargetTracings.Count; j++)
		{
			NodeTargetInfo nodeTargetInfo2 = exploreNodeTargetTracings.get_Item(j);
			if (nodeTargetInfo2 != null && nodeTargetInfo2.sceneId != 0 && nodeTargetInfo2.isTracing && AzurWorld.Instance.CurWorldId == (int)nodeTargetInfo2.sceneId && !ContainsExploreGuidePoint(nodeTargetInfo2))
			{
				mapExploreGuidePoints.Add(new MapGuideExploreNode(_guidePoint: true, _targetDirection: true, nodeTargetInfo2));
			}
		}
		_nodeExploreTarget_MapGuideNodeItemlist.totalCount = mapExploreGuidePoints.Count;
		_nodeExploreTarget_MapGuideNodeItemlist.ReloadData();
	}

	private bool ContainsExploreGuidePoint(NodeTargetInfo nodeInfo)
	{
		for (int i = 0; i < mapExploreGuidePoints.Count; i++)
		{
			NodeTargetInfo nodeInfo2 = mapExploreGuidePoints.get_Item(i).nodeInfo;
			if (nodeInfo2.nodeType == nodeInfo.nodeType && nodeInfo2.id == nodeInfo.id)
			{
				return true;
			}
		}
		return false;
	}

	private void SetTaskTracedPoint()
	{
		if (bShow && gameObject.activeInHierarchy && !(bind.Get<GameObject>(Const.guidePoint) == null) && bind.Get<GameObject>(Const.guidePoint).activeSelf)
		{
			for (int i = 0; i < traceTasks.Count; i++)
			{
				m_GuidePointItemlist.GetCellByIndex(i)?.RefreshTargetPoint(m_guidePointViewPort);
			}
		}
	}

	private void SetJourneyTracedPoint()
	{
		for (int i = 0; i < traceJourneyTasks.Count; i++)
		{
			m_GuideJourneyPointItemlist.GetCellByIndex(i)?.RefreshTargetPoint(m_guidePointViewPort);
		}
	}

	private void SetMapMarkTracedPoint()
	{
		for (int i = 0; i < mapMarksguidePoints.Count; i++)
		{
			m_MapMarks_GuidePointItemlist.GetCellByIndex(i)?.RefreshTargetPointMapMark(m_limitCanvas, m_guidePointViewPort);
		}
	}

	private void SetMapNodeTarget()
	{
		for (int i = 0; i < mapGuidePoints.Count; i++)
		{
			m_NodeTarget_MapGuideNodeItemlist.GetCellByIndex(i)?.RefreshTargetPointNodeTarget(m_limitCanvas, m_guidePointViewPort);
		}
	}

	private void SetMapExploreNodeTarget()
	{
		for (int i = 0; i < mapExploreGuidePoints.Count; i++)
		{
			m_NodeExploreTarget_MapGuideNodeItemlist.GetCellByIndex(i)?.RefreshTargetPointNodeTarget(m_limitCanvas, m_guidePointViewPort);
		}
	}

	private void SetDungeonChallengeNodeTarget()
	{
		if (bind.Get<GameObject>(Const.dungeonTargetActive) == null || !bind.Get<GameObject>(Const.dungeonTargetActive).activeSelf || m_worldIDItems == null || m_worldIDItems.Count == 0)
		{
			return;
		}
		bool flag = IsControllingHeroOverHurtOrDead();
		AzurCollectionPool<HashSet<int>, int>.Get(out var value);
		for (int i = 0; i < m_worldIDItems.Count; i++)
		{
			if (!m_DungeonPointItemlist.TryGetCell(i, out var cell) || cell == null)
			{
				LogChallengeNodeState(i, visible: false, EChallengeNodeHideReason.CellNotAvailable);
				continue;
			}
			if (flag)
			{
				cell.SetActive(isActive: false).Forget();
				LogChallengeNodeState(i, visible: false, EChallengeNodeHideReason.HeroOverHurtOrDead);
				continue;
			}
			if (!m_worldIDItems.get_Item(i).TryGetGuidePos(out var guidePos))
			{
				cell.SetActive(isActive: false).Forget();
				LogChallengeNodeState(i, visible: false, EChallengeNodeHideReason.GuidePosFailed);
				continue;
			}
			cell.SetActive(isActive: true).Forget();
			cell.RefreshChallengeTarget(m_guidePointViewPort, guidePos);
			LogChallengeNodeState(i, visible: true, EChallengeNodeHideReason.None);
			if (m_worldIDItems.get_Item(i) is ScreenGuideWorldIDItem screenGuideWorldIDItem)
			{
				value.Add(screenGuideWorldIDItem.worldID);
			}
		}
		_ = value.Count;
		_ = 1;
		AzurCollectionPool<HashSet<int>, int>.Release(value);
	}

	private void LogChallengeNodeState(int index, bool visible, EChallengeNodeHideReason reason)
	{
		if (!_challengeNodeLastStates.TryGetValue(index, out (bool, EChallengeNodeHideReason) value) || value.Item1 != visible || value.Item2 != reason)
		{
			_challengeNodeLastStates.set_Item(index, (visible, reason));
			if (m_worldIDItems.get_Item(index) is ScreenGuideWorldIDItem screenGuideWorldIDItem)
			{
				_ = screenGuideWorldIDItem.worldID;
			}
		}
	}

	private bool IsControllingHeroOverHurtOrDead()
	{
		if (!(EntityManager.ControllingHeroEntity?.entity is AliveEntity { state: not null } aliveEntity))
		{
			return false;
		}
		EFsmStateType currentStateType = aliveEntity.state.GetCurrentStateType();
		if (currentStateType == EFsmStateType.Dead || currentStateType == EFsmStateType.OverHurt)
		{
			return true;
		}
		return false;
	}

	private void setChallengeNodeActive(EPlayerFightState state)
	{
		if (!(_dungeonPointItemlist == null) && !_dungeonPointItemlist.transform.IsNull())
		{
			switch (state)
			{
			case EPlayerFightState.Idle:
				bind.SetBool(Const.dungeonTargetActive, val: true);
				InitNormalGuidePoints();
				break;
			case EPlayerFightState.Fighting:
				bind.SetBool(Const.dungeonTargetActive, val: false);
				break;
			}
		}
	}

	private Vector3 GetWorldMapPointPos(int worldMapId)
	{
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldMapId);
		if (worldMapUnit != null)
		{
			WorldEntity instance = worldMapUnit.GetInstance<WorldEntity>();
			if (instance != null)
			{
				int unitId = IdUtility.GetUnitId(instance.data);
				TDUnit value = ((unitId > 0) ? TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId) : default(TDUnit));
				if (value != null)
				{
					Vector4 offset = new Vector4(value.GetBloodBarPos().get_Item(0), (value.GetBloodBarPos().get_Item(1) > 0f) ? value.GetBloodBarPos().get_Item(1) : Const.HUD_DEFAULT_DELTA_Y, value.GetBloodBarPos().get_Item(2), (value.GetBloodBarPos().Count > 3) ? value.GetBloodBarPos().get_Item(3) : 0f);
					Transform transform = instance.model.GetTransform(value.bloodBarNode);
					if (transform != null)
					{
						return CalculatePosition(transform.position, offset);
					}
					transform = instance.model.GetTransform("TopHud");
					if (transform != null)
					{
						return CalculatePosition(transform.position, Vector4.zero);
					}
				}
			}
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			float y = Const.HUD_DEFAULT_DELTA_Y;
			if (data2 != null)
			{
				y = ((data2.objHeight > 0f) ? data2.objHeight : Const.HUD_DEFAULT_DELTA_Y);
			}
			return CalculatePosition(data.Position, new Vector4(0f, y, 0f, 0f));
		}
		return Vector3.zero;
	}

	private Vector3 CalculatePosition(Vector3 position, Vector4 offset)
	{
		Quaternion identity = Quaternion.identity;
		Vector3 zero = Vector3.zero;
		zero.y = offset.y;
		Vector4 vector = offset;
		vector.y = 0f;
		position = position + zero + identity * vector;
		return position;
	}

	public override void OnClose()
	{
		Close();
		Hide();
	}
}

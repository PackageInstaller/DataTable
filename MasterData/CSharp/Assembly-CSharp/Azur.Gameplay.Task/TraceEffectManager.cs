using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TraceEffectManager : BasePlay
{
	private const string ITEM_MEDIA_PACK_NAME = "pre_common_guide_yellow";

	private float SPACE = 1.5f;

	private float ENABLE_DISTANCE = 200f;

	private float SHOW_DISTANCE = 50f;

	private float HIDE_DISTANCE = 50f;

	private float AGENT_RADIUS = 1f;

	private float CHECK_TIME = 5f;

	private float EFFECT_CHECK_TIME = 0.1f;

	private float RETRACE_DISTANCE = 3f;

	private float FLOAT_DISTANCE = 0.15f;

	private float FOCUS_TIME = 5f;

	private string m_ItemPrefabPath;

	private float DETOUR_RATIO = 3f;

	private const float GROUND_UP_TOLERANCE = 0.75f;

	private const float GROUND_DOWN_TOLERANCE = 1.5f;

	private const float GROUND_CONTINUITY_TOLERANCE = 1.1f;

	private const float GROUND_OFFSET = 0.1f;

	private const float ARRIVAL_FALLBACK_RADIUS = 2.5f;

	private readonly RaycastHit[] m_GroundHits = new RaycastHit[8];

	private static readonly int GROUND_LAYER = LayerMask.GetMask("Default", "Water");

	private bool m_IsTransmit;

	private bool m_IsLoadingScene;

	private bool m_IsPlayingStory;

	private bool m_IsBattling;

	private bool m_IsInPlayable;

	private bool m_IsMountGround = true;

	private Transform m_Root;

	private Queue<GameObject> m_ItemsQueue = new Queue<GameObject>();

	private Queue<Vector3> m_PointsQueue = new Queue<Vector3>();

	private Vector3 m_LastPoint = Vector3.zero;

	private Vector3 m_TraceTarget = Vector3.zero;

	private Vector3 m_PlayerPos = Vector3.zero;

	private Vector3 m_PathTargetPos = Vector3.zero;

	private int m_FindPathId;

	private bool m_UseArrivalFallback;

	private float m_TryTraceDelay;

	private float m_FocusTimer;

	private int m_CacheCount;

	private int m_DelayStartTimerId;

	private int m_LoopTraceTimerId;

	private int m_LoopEffectTimerId;

	private int m_DelayRemoveTimerId;

	private int m_LastInvalidTraceTaskId;

	private List<TaskInfoData> m_NodeInfos = new List<TaskInfoData>();

	private bool m_EnableEffect = true;

	private bool m_FocusEnable;

	private ETraceEffectSettings m_Settings = ETraceEffectSettings.Disable;

	public ETraceEffectSettings settings
	{
		get
		{
			return m_Settings;
		}
		set
		{
			if (m_Settings != value)
			{
				m_Settings = value;
				m_EnableEffect = value == ETraceEffectSettings.Enable;
				if (m_EnableEffect)
				{
					StartTrace(0f);
				}
				else
				{
					RemoveTrace();
				}
			}
		}
	}

	public bool ignoreTaskGuideSettings { get; set; } = true;

	protected override void OnCreate()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStartScan, OnFocus);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnLateUpdateJourneyServerData);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryStart, OnStoryStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryEnd, OnStoryEnd);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTransmitOver, OnTransmitOver);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		TDMediaPackTable.TryGetVfxPrefab("pre_common_guide_yellow", out m_ItemPrefabPath);
		SPACE = TDGameTable.GetData("TRACE_ITEM_SPACE").floatVal;
		ENABLE_DISTANCE = TDGameTable.GetData("TRACE_ENABLE_DISTANCE").floatVal;
		SHOW_DISTANCE = TDGameTable.GetData("TRACE_SHOW_DISTANCE").floatVal;
		HIDE_DISTANCE = TDGameTable.GetData("TRACE_HIDE_DISTANCE").floatVal;
		AGENT_RADIUS = TDGameTable.GetData("TRACE_AGENT_RADIUS").floatVal;
		CHECK_TIME = TDGameTable.GetData("TRACE_CHECK_TIME").floatVal;
		RETRACE_DISTANCE = TDGameTable.GetData("TRACE_RETRACE_DISTANCE").floatVal;
		FLOAT_DISTANCE = TDGameTable.GetData("TRACE_ITEM_FLOAT_Y").floatVal;
		FOCUS_TIME = TDGameTable.GetData("TRACE_FOCUS_TIME").floatVal;
	}

	protected override void OnDispose()
	{
		RemoveTrace();
		if (m_Root != null)
		{
			UnityEngine.Object.Destroy(m_Root.gameObject);
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStartScan, OnFocus);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyTraceTask, OnLateUpdateJourneyServerData);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryStart, OnStoryStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryEnd, OnStoryEnd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitStart, OnTransmitStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTransmitOver, OnTransmitOver);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
	}

	private void OnLateUpdateTaskServerData(ETaskEvent tEvent, VarList args)
	{
		int currentTraceTaskId = GetCurrentTraceTaskId();
		if (CanTraceCurrentTarget(currentTraceTaskId))
		{
			DelayStartTrace();
		}
		else
		{
			RemoveTrace();
		}
	}

	private void OnLateUpdateJourneyServerData(EJourneyEvent tEvent, VarList args)
	{
		StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId();
		int currentTraceTaskId = GetCurrentTraceTaskId();
		if (CanTraceCurrentTarget(currentTraceTaskId))
		{
			DelayStartTrace();
		}
		else
		{
			RemoveTrace();
		}
	}

	private void OnSceneLoadStart(EWorldEvent tEvent, VarList args)
	{
		RemoveTrace();
		m_IsLoadingScene = true;
	}

	private void OnSceneLoaded(EWorldEvent tEvent, VarList args)
	{
		m_IsLoadingScene = false;
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			StartTrace(0f);
		}
		else
		{
			DelayStartTrace();
		}
	}

	private void OnStoryStart(EWorldEvent tEvent, VarList args)
	{
		m_IsPlayingStory = true;
		RemoveTrace();
	}

	private void OnStoryEnd(EWorldEvent tEvent, VarList args)
	{
		m_IsPlayingStory = false;
		DelayStartTrace();
	}

	private void OnTransmitStart(EWorldEvent tEvent, VarList args)
	{
		m_IsTransmit = true;
		RemoveTrace();
	}

	private void OnTransmitOver(EWorldEvent tEvent, VarList args)
	{
		m_IsTransmit = false;
		DelayStartTrace();
	}

	private void OnEnterBattle(EWorldEvent tEvent, VarList args)
	{
		m_IsBattling = true;
		RemoveTrace();
	}

	private void OnExitBattle(EWorldEvent tEvent, VarList args)
	{
		m_IsBattling = false;
		DelayStartTrace();
	}

	private void OnPlayableStateChanged(EWorldEvent tEvent, VarList args)
	{
		args.GetInt(0);
		if (args.GetInt(1) != 1)
		{
			m_IsInPlayable = false;
			DelayStartTrace();
		}
		else
		{
			m_IsInPlayable = true;
			RemoveTrace();
		}
	}

	private void OnFocus(EWorldEvent id, VarList args)
	{
		if (settings == ETraceEffectSettings.EnableWhileFocus)
		{
			m_FocusEnable = true;
			StartTrace(0f);
			m_DelayRemoveTimerId = AzurWorld.Instance.worldTimer.Once((float d) =>
			{
				m_FocusEnable = false;
				RemoveTrace();
			}, FOCUS_TIME);
		}
	}

	private void OnMountStateChange(BaseEventArgs arg = null)
	{
		bool flag = AzurWorld.playerMgr.myPlayerData.mainControlType == EPlayerMainControlType.Mount;
		bool flag2 = !flag;
		if (flag)
		{
			if (arg != null)
			{
				flag2 = (arg as MountStateChangeEventArgs)?.state == WorldMapPlayerMountStatusType.WmpmstGround;
			}
			else
			{
				EntityHandle mountEntity = AzurWorld.playerMgr.myPlayerData.mountData.GetMountEntity();
				if (mountEntity != null)
				{
					flag2 = mountEntity.GetEntity<MountEntity>().data.mountStatus == WorldMapPlayerMountStatusType.WmpmstGround;
				}
			}
		}
		if (flag2)
		{
			if (!m_IsMountGround)
			{
				m_IsMountGround = true;
				StartTrace(0f);
			}
		}
		else if (m_IsMountGround)
		{
			RemoveTrace();
			m_IsMountGround = false;
		}
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		OnMountStateChange();
	}

	private void DelayStartTrace()
	{
		ClearTimer();
		if (CheckCanTrace())
		{
			m_DelayStartTimerId = AzurWorld.Instance.worldTimer.Once(StartTrace, m_TryTraceDelay);
		}
	}

	private void StartTrace(float d)
	{
		ClearTimer();
		if (CheckCanTrace())
		{
			CreateRoot();
			CreateGoPool();
			m_LoopTraceTimerId = AzurWorld.Instance.worldTimer.Repeat(LoopPathFind, CHECK_TIME);
			m_LoopEffectTimerId = AzurWorld.Instance.worldTimer.Repeat(LoopEffect, EFFECT_CHECK_TIME);
			LoopPathFind(0f);
			LoopEffect(0f);
		}
	}

	private void LoopPathFind(float d)
	{
		if (EntityManager.ControllingEntity == null || !TryGetPlayerPos(out var playerPos))
		{
			return;
		}
		if (TryGetTraceTarget(out var targetPos, log: false) && (targetPos - playerPos).sqrMagnitude <= ENABLE_DISTANCE * ENABLE_DISTANCE)
		{
			if (m_PointsQueue.Count == 0 || m_ItemsQueue.Count == 0 || m_Settings == ETraceEffectSettings.EnableWhileFocus || (targetPos - m_TraceTarget).sqrMagnitude >= RETRACE_DISTANCE * RETRACE_DISTANCE || (playerPos - m_PlayerPos).sqrMagnitude >= RETRACE_DISTANCE * RETRACE_DISTANCE)
			{
				TraceTarget(targetPos);
			}
		}
		else
		{
			CancelTrace();
		}
	}

	private void LoopEffect(float d)
	{
		if (EntityManager.ControllingEntity == null || !TryGetPlayerPos(out var playerPos))
		{
			return;
		}
		if (m_PointsQueue.Count > 0)
		{
			Vector3 vector = m_PointsQueue.Peek();
			if ((vector - playerPos).sqrMagnitude <= SHOW_DISTANCE * SHOW_DISTANCE)
			{
				CreateItem(m_LastPoint, vector);
				m_PointsQueue.Dequeue();
				m_LastPoint = vector;
			}
		}
		if (m_ItemsQueue.Count > 0)
		{
			GameObject gameObject = m_ItemsQueue.Peek();
			if ((gameObject.transform.position - playerPos).sqrMagnitude >= HIDE_DISTANCE * HIDE_DISTANCE)
			{
				PrefabManager.Instance.defaultLoader.Recycle(gameObject);
				m_ItemsQueue.Dequeue();
			}
		}
	}

	private bool CheckCanTrace()
	{
		if (!m_IsTransmit && !m_IsLoadingScene && !m_IsPlayingStory && !m_IsBattling && !m_IsInPlayable && !KiboDuelAPI.IsInKiBoDuel() && CanTraceCurrentTarget(GetCurrentTraceTaskId()) && (m_EnableEffect || m_FocusEnable))
		{
			return m_IsMountGround;
		}
		return false;
	}

	private bool CanTraceCurrentTarget(int taskId)
	{
		if (taskId <= 0)
		{
			if (!IsDungeonTaskTraceContext())
			{
				return StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId() > 0;
			}
			return false;
		}
		return true;
	}

	private bool IsDungeonTaskTraceContext()
	{
		if (AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskInstance();
		}
		return false;
	}

	private int GetCurrentTraceTaskId()
	{
		if (!IsDungeonTaskTraceContext())
		{
			return AzurWorld.TaskMgr.GetNowTransTaskId();
		}
		int currentDungeonTaskId = AzurWorld.DungeonMgr.GetCurrentDungeonTaskId();
		int num = ((currentDungeonTaskId > 0) ? AzurWorld.TaskMgr.GetExcuteNode(currentDungeonTaskId) : 0);
		if (num <= 0 || AzurWorld.TaskMgr.GetNodeType(currentDungeonTaskId, num) == 50)
		{
			return 0;
		}
		return currentDungeonTaskId;
	}

	private void RemoveTrace()
	{
		m_FocusEnable = false;
		ClearTimer();
		CancelTrace();
	}

	private void CancelTrace()
	{
		ClearItems();
		NavMeshManager.StopFind(m_FindPathId);
		m_FindPathId = -1;
	}

	private void ClearTimer()
	{
		AzurWorld.Instance.worldTimer.Stop(m_DelayStartTimerId);
		AzurWorld.Instance.worldTimer.Stop(m_LoopTraceTimerId);
		AzurWorld.Instance.worldTimer.Stop(m_LoopEffectTimerId);
		AzurWorld.Instance.worldTimer.Stop(m_DelayRemoveTimerId);
		m_DelayStartTimerId = 0;
		m_LoopTraceTimerId = 0;
		m_LoopEffectTimerId = 0;
		m_DelayRemoveTimerId = 0;
	}

	private void CreateRoot()
	{
		if (!(m_Root != null))
		{
			m_Root = new GameObject("TraceEffectRoot").transform;
			AzurWorld.Instance.SetGameObjectAttachToNode(m_Root.gameObject, "[Node-TaskTarget]");
		}
	}

	private void CreateGoPool()
	{
	}

	private void TraceTarget(Vector3 targetPos)
	{
		m_TraceTarget = targetPos;
		m_FindPathId = -1;
		if (TryGetPlayerPos(out var playerPos))
		{
			m_PlayerPos = playerPos;
			m_PathTargetPos = targetPos;
			if (Physics.Raycast(targetPos + Vector3.up * 0.1f, Vector3.down, out var hitInfo, 3.2f, GROUND_LAYER, QueryTriggerInteraction.Ignore))
			{
				m_PathTargetPos = hitInfo.point;
			}
			m_UseArrivalFallback = false;
			FindPath();
		}
		else
		{
			ClearItems();
		}
	}

	private void FindPath(float arrivalRadius = 0f)
	{
		float wadeDepth = 0f;
		PathFinder.PathFindingParam param = new PathFinder.PathFindingParam
		{
			Start = m_PlayerPos,
			End = m_PathTargetPos,
			OnPathFound = OnFindPath,
			OnPathNotFind = OnFindPathFail,
			WadeDepth = wadeDepth,
			ArrivalRadius = arrivalRadius,
			GraphType = PathFinder.GraphType.World,
			Tag = (PathFinder.ETagFlag.WaterGround | PathFinder.ETagFlag.Road),
			OptimizedPath = true,
			CalculatePartial = false
		};
		m_FindPathId = NavMeshManager.CalculatePath(in param);
	}

	private bool TryGetTraceTarget(out Vector3 targetPos, bool log = true)
	{
		targetPos = Vector3.zero;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(curWorldId);
		if (data == null || !data.canTrace)
		{
			return false;
		}
		int currentTraceTaskId = GetCurrentTraceTaskId();
		bool flag = IsDungeonTaskTraceContext();
		if (flag && currentTraceTaskId <= 0)
		{
			return false;
		}
		if (!flag && (AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward() || currentTraceTaskId <= 0))
		{
			bool flag2 = AzurWorld.JourneyMgr.TryGetCurrentTraceInfo(out var traceInfo);
			if ((traceInfo?.isCurrentScene ?? false) & flag2)
			{
				targetPos = traceInfo.position;
				return true;
			}
			return false;
		}
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(currentTraceTaskId);
		if (excuteNode <= 0)
		{
			if (log && m_LastInvalidTraceTaskId != currentTraceTaskId)
			{
				m_LastInvalidTraceTaskId = currentTraceTaskId;
				MJLog.LogError("[TaskExec][Trace] 【任务追踪】任务前后端数据不一致，当前追踪任务没有执行节点 TaskId:{0}", currentTraceTaskId, ELogModule.Task);
			}
			return false;
		}
		m_LastInvalidTraceTaskId = 0;
		m_NodeInfos.Clear();
		List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(currentTraceTaskId, excuteNode);
		m_NodeInfos.AddRange(nodeInfoParam);
		float timeOfDay = GameTime.GetSceneTimeOfDay() / 100f;
		foreach (TaskInfoData nodeInfo in m_NodeInfos)
		{
			if (nodeInfo.isComplate || !IsNpcInShowTime(timeOfDay, nodeInfo.npcShowTime, nodeInfo.npcHideTime))
			{
				continue;
			}
			TraceInfoBase taskTraceInfo = AzurWorld.TaskMgr.GetTaskTraceInfo(currentTraceTaskId, excuteNode, nodeInfo.index);
			if (taskTraceInfo == null || taskTraceInfo?.TriggerData == null || taskTraceInfo.TriggerData.sceneId != curWorldId)
			{
				continue;
			}
			if (!taskTraceInfo.TriggerData.isGuide && !ignoreTaskGuideSettings)
			{
				if (!log)
				{
				}
			}
			else if (taskTraceInfo.TryGetPosition(addHeight: false, out targetPos))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsNpcInShowTime(float timeOfDay, float showTime, float hideTime)
	{
		if (showTime < hideTime)
		{
			if (timeOfDay >= showTime)
			{
				return timeOfDay <= hideTime;
			}
			return false;
		}
		if (!(timeOfDay <= hideTime))
		{
			return timeOfDay >= showTime;
		}
		return true;
	}

	private static bool TryGetPlayerPos(out Vector3 playerPos)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			playerPos = AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
			return false;
		}
		playerPos = aliveEntity.transform.position;
		return true;
	}

	private static float GetPlayerWadeDepths()
	{
		return (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.data.characterControlProperty.MinSwimmingDepth() ?? (EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.data.characterControlProperty.MinSwimmingDepth() ?? 1f;
	}

	private void OnFindPath(List<Vector3> points)
	{
		m_FindPathId = -1;
		ClearItems();
		if (points.Count <= 1)
		{
			return;
		}
		float num = Vector3.Distance(points.get_Item(0), points.get_Item(points.Count - 1));
		if (num > 0.001f)
		{
			float num2 = 0f;
			for (int i = 1; i < points.Count; i++)
			{
				num2 += Vector3.Distance(points.get_Item(i - 1), points.get_Item(i));
			}
			if (num2 / num > DETOUR_RATIO)
			{
				return;
			}
		}
		int gROUND_LAYER = GROUND_LAYER;
		Vector3 lastPoint = points.get_Item(0);
		float y = lastPoint.y;
		m_LastPoint = lastPoint;
		float num3 = 0f;
		for (int j = 1; j < points.Count; j++)
		{
			Vector3 vector = points.get_Item(j - 1);
			Vector3 vector2 = points.get_Item(j);
			float num4 = Vector3.Distance(vector, vector2);
			if (num4 <= 0f)
			{
				continue;
			}
			Vector3 vector3 = (vector2 - vector) / num4;
			float num5 = 0f;
			while (num4 + num3 >= SPACE)
			{
				num5 += SPACE - num3;
				Vector3 vector4 = vector + vector3 * num5;
				int num6 = Physics.RaycastNonAlloc(new Ray(vector4 + Vector3.up * 3f, Vector3.down), m_GroundHits, 9f, gROUND_LAYER, QueryTriggerInteraction.Ignore);
				float num7 = float.MinValue;
				bool flag = false;
				for (int k = 0; k < num6; k++)
				{
					float y2 = m_GroundHits[k].point.y;
					bool num8 = y2 >= vector4.y - 1.5f && y2 <= vector4.y + 0.75f;
					bool flag2 = Mathf.Abs(y2 + 0.1f - y) <= 1.1f;
					if ((num8 | flag2) && y2 > num7)
					{
						num7 = y2;
						flag = true;
					}
				}
				if (flag)
				{
					vector4.y = num7 + 0.1f;
					y = vector4.y;
				}
				else
				{
					vector4.y = y;
				}
				m_PointsQueue.Enqueue(vector4);
				num4 -= SPACE - num3;
				num3 = 0f;
			}
			num3 += num4;
		}
	}

	private void OnFindPathFail()
	{
		if (!m_UseArrivalFallback)
		{
			m_UseArrivalFallback = true;
			FindPath(2.5f);
		}
		else
		{
			m_FindPathId = -1;
			ClearItems();
		}
	}

	private void ClearItems()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		m_PointsQueue?.Clear();
		if (m_ItemsQueue == null)
		{
			return;
		}
		Enumerator<GameObject> enumerator = m_ItemsQueue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				GameObject current = enumerator.Current;
				PrefabManager.Instance.defaultLoader.Recycle(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_ItemsQueue.Clear();
	}

	private void CreateItem(Vector3 lastPos, Vector3 nextPos)
	{
		if (!string.IsNullOrEmpty(m_ItemPrefabPath))
		{
			GameObject gameObject = PrefabManager.Instance.defaultLoader.Spawn(m_ItemPrefabPath, m_Root);
			Vector3 localPosition = (lastPos + nextPos) * 0.5f;
			localPosition.y += FLOAT_DISTANCE;
			Quaternion localRotation = ((lastPos != nextPos) ? Quaternion.FromToRotation(Vector3.right, nextPos - lastPos) : Quaternion.identity);
			gameObject.transform.SetParent(m_Root);
			gameObject.transform.SetLocalPositionAndRotation(localPosition, localRotation);
			m_ItemsQueue.Enqueue(gameObject);
		}
	}

	public void GenerateStaticTrace(Vector3 startPos, Vector3 endPos, Transform parent, Action<List<Transform>> callback)
	{
		PathFinder.PathFindingParam param = new PathFinder.PathFindingParam
		{
			Start = startPos,
			End = endPos,
			OnPathFound = (List<Vector3> points) =>
			{
				OnStaticFind(points, parent, callback);
			},
			OnPathNotFind = OnStaticFail,
			Radius = AGENT_RADIUS,
			GraphType = PathFinder.GraphType.World,
			Tag = PathFinder.ETagFlag.Ground,
			OptimizedPath = true,
			CalculatePartial = false
		};
		NavMeshManager.CalculatePath(in param);
	}

	private void OnStaticFind(List<Vector3> points, Transform parent, Action<List<Transform>> callback)
	{
		if (points == null || points.Count <= 1)
		{
			MJLog.LogError("[TaskExec][Trace]  追踪线 寻路失败", ELogModule.Task);
		}
		else
		{
			if (string.IsNullOrEmpty(m_ItemPrefabPath))
			{
				return;
			}
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < points.Count - 1; i++)
			{
				Vector3 vector = points.get_Item(i);
				Vector3 vector2 = points.get_Item(i + 1);
				int num = Mathf.FloorToInt(Vector3.Distance(vector, vector2) / SPACE);
				if (num <= 0)
				{
					Transform item = CreateStaticItem(vector, vector2, parent, m_ItemPrefabPath);
					list.Add(item);
					continue;
				}
				Vector3 normalized = (vector2 - vector).normalized;
				for (int j = 0; j < num; j++)
				{
					Transform item2 = CreateStaticItem(vector + normalized * SPACE * j, vector + normalized * SPACE * (j + 1), parent, m_ItemPrefabPath);
					list.Add(item2);
				}
			}
			callback?.Invoke(list);
		}
	}

	private Transform CreateStaticItem(Vector3 lastPos, Vector3 nextPos, Transform parent, string itemPrefabPath)
	{
		Vector3 localPosition = (lastPos + nextPos) * 0.5f;
		localPosition.y += FLOAT_DISTANCE;
		Quaternion localRotation = ((lastPos != nextPos) ? Quaternion.FromToRotation(Vector3.right, nextPos - lastPos) : Quaternion.identity);
		GameObject gameObject = PrefabManager.Instance.defaultLoader.Spawn(itemPrefabPath, m_Root);
		gameObject.transform.SetParent(parent);
		gameObject.transform.SetLocalPositionAndRotation(localPosition, localRotation);
		return gameObject.transform;
	}

	private void OnStaticFail()
	{
	}
}

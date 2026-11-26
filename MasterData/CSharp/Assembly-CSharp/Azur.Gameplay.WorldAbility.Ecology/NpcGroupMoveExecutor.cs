using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class NpcGroupMoveExecutor : IClass
{
	private NpcGroupMoveData m_Data;

	public bool needUpdate;

	private List<int> m_NpcGroupWorldMapIds;

	private List<Vector3> m_PathNodes;

	private int m_LeaderWorldMapId;

	private Dictionary<int, List<NpcGroupMovePerformData>> m_PerformDataMap;

	private int m_CurPathNodeIndex = -1;

	private Dictionary<int, List<Vector3>> m_TargetPositions;

	private int m_NpcPresence;

	private int m_NpcArrived;

	private int m_NpcStateMask;

	private bool m_IsAllPerforming;

	private NpcGroupMoveJoinedOnOnceFinish m_JoinedOnOnceCompleted;

	private Dictionary<int, DoMoveHandler> m_MoveHandlerMap;

	private bool m_IsPing = true;

	private const float C_ARRIVE_THRESHOLD_GROWTH_FACTOR = 1.15f;

	private const float C_ARRIVE_THRESHOLD_MAX_MULTIPLIER = 2.5f;

	private float m_ThisPathNodePerformDuration;

	private float m_PerformTimer;

	private const float C_PERFORM_EXTRA_TIME = 1.5f;

	private Action<int> m_OnHumanoidNpcPlayWorldAnim;

	private List<int> m_PlayingAnimKiboNpcs;

	public int npcGroupId => m_Data?.npcGroupId ?? 0;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
		EcologyNpcGroupMoveSubManager.FreeNpcGroupMoveData(m_Data);
		m_Data = null;
		needUpdate = false;
		if (m_NpcGroupWorldMapIds != null)
		{
			AzurCollectionPool<List<int>, int>.Release(m_NpcGroupWorldMapIds);
			m_NpcGroupWorldMapIds = null;
		}
		if (m_PathNodes != null)
		{
			AzurCollectionPool<List<Vector3>, Vector3>.Release(m_PathNodes);
			m_PathNodes = null;
		}
		if (m_PerformDataMap != null)
		{
			foreach (KeyValuePair<int, List<NpcGroupMovePerformData>> item in m_PerformDataMap)
			{
				AzurCollectionPool<List<NpcGroupMovePerformData>, NpcGroupMovePerformData>.Release(item.Value);
			}
			m_PerformDataMap.Clear();
			AzurCollectionPool<Dictionary<int, List<NpcGroupMovePerformData>>, KeyValuePair<int, List<NpcGroupMovePerformData>>>.Release(m_PerformDataMap);
			m_PerformDataMap = null;
		}
		if (m_TargetPositions != null)
		{
			foreach (KeyValuePair<int, List<Vector3>> targetPosition in m_TargetPositions)
			{
				AzurCollectionPool<List<Vector3>, Vector3>.Release(targetPosition.Value);
			}
			m_TargetPositions.Clear();
			AzurCollectionPool<Dictionary<int, List<Vector3>>, KeyValuePair<int, List<Vector3>>>.Release(m_TargetPositions);
			m_TargetPositions = null;
		}
		m_CurPathNodeIndex = -1;
		m_NpcPresence = 0;
		m_NpcArrived = 0;
		m_NpcStateMask = 0;
		m_LeaderWorldMapId = 0;
		m_IsAllPerforming = false;
		m_JoinedOnOnceCompleted = null;
	}

	public bool Init(NpcGroupMoveData data)
	{
		m_Data = data;
		if (!PrepareData())
		{
			return false;
		}
		return true;
	}

	private bool PrepareData()
	{
		int num = m_Data.npcGroupId;
		TDNpcGroupAciton data = TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetData(num);
		if (data == null || data.performType != 4)
		{
			MJLog.LogError("NPC组移动错误: NpcGroupMoveExecutor: NpcGroupId: {0} 不存在或配置错误, 见<NpcGroupAction>表", num, ELogModule.WorldNpc);
			return false;
		}
		m_NpcGroupWorldMapIds = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < data.npcList.Count; i++)
		{
			float num2 = data.npcList.get_Item(i);
			m_NpcGroupWorldMapIds.Add((int)num2);
		}
		if (!int.TryParse(data.paramList, out var result))
		{
			MJLog.LogError("NPC组移动错误: NpcGroupMoveExecutor: NpcGroupId: {0} 配置错误, paramList参数错误, 见<NpcGroupAction>表", num, ELogModule.WorldNpc);
			return false;
		}
		TDWorldPathNode data2 = TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetData(result);
		if (data2 == null)
		{
			MJLog.LogError("NPC组移动错误: NpcGroupMoveExecutor: NpcGroupId: {0} 配置错误, 未知的WorldPathNodeId: {1}, 见<WorldPathNode>表", num, result, ELogModule.WorldNpc);
			return false;
		}
		m_PathNodes = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		IReadOnlyList<Vector3> pathNodeVector = data2.GetPathNodeVector();
		m_PathNodes.AddRange(pathNodeVector);
		m_NpcStateMask = (1 << m_NpcGroupWorldMapIds.Count) - 1;
		m_CurPathNodeIndex = -1;
		m_NpcPresence = 0;
		m_NpcArrived = 0;
		m_TargetPositions = AzurCollectionPool<Dictionary<int, List<Vector3>>, KeyValuePair<int, List<Vector3>>>.Get();
		for (int j = 0; j < m_NpcGroupWorldMapIds.Count; j++)
		{
			m_TargetPositions.Add(m_NpcGroupWorldMapIds.get_Item(j), AzurCollectionPool<List<Vector3>, Vector3>.Get());
		}
		m_PerformDataMap = AzurCollectionPool<Dictionary<int, List<NpcGroupMovePerformData>>, KeyValuePair<int, List<NpcGroupMovePerformData>>>.Get();
		m_JoinedOnOnceCompleted = null;
		return true;
	}

	public void Update(float dt)
	{
		if (IsAllPresented())
		{
			if (m_IsAllPerforming)
			{
				UpdateForPerforming(dt);
			}
			else
			{
				UpdateForMoving(dt);
			}
		}
	}

	public void Stop()
	{
		AllStopPerformance();
		StopMove();
	}

	public bool Join(int worldMapId, IReadOnlyList<NpcGroupMovePerformData> performData, NpcGroupMoveJoinedOnOnceFinish tOnceFinishCallback = null)
	{
		if (!SetNpcPresent(worldMapId, isPresent: true))
		{
			return false;
		}
		if (tOnceFinishCallback != null)
		{
			m_JoinedOnOnceCompleted = (NpcGroupMoveJoinedOnOnceFinish)Delegate.Remove(m_JoinedOnOnceCompleted, tOnceFinishCallback);
			m_JoinedOnOnceCompleted = (NpcGroupMoveJoinedOnOnceFinish)Delegate.Combine(m_JoinedOnOnceCompleted, tOnceFinishCallback);
		}
		if (m_PerformDataMap.TryGetValue(worldMapId, out var value))
		{
			value.Clear();
			value.AddRange(performData);
		}
		else
		{
			value = AzurCollectionPool<List<NpcGroupMovePerformData>, NpcGroupMovePerformData>.Get();
			value.AddRange(performData);
			m_PerformDataMap.Add(worldMapId, value);
		}
		if (IsAllPresented())
		{
			StartMove();
		}
		return true;
	}

	public bool Leave(int worldMapId, NpcGroupMoveJoinedOnOnceFinish tOnceFinishCallback = null)
	{
		if (SetNpcPresent(worldMapId, isPresent: false))
		{
			return false;
		}
		m_JoinedOnOnceCompleted = (NpcGroupMoveJoinedOnOnceFinish)Delegate.Remove(m_JoinedOnOnceCompleted, tOnceFinishCallback);
		if (m_PerformDataMap.TryGetValue(worldMapId, out var value))
		{
			value.Clear();
			AzurCollectionPool<List<NpcGroupMovePerformData>, NpcGroupMovePerformData>.Release(value);
			m_PerformDataMap.Remove(worldMapId);
		}
		if (!IsAllPresented())
		{
			AllStopPerformance();
			StopMove();
		}
		return true;
	}

	private void StartMove()
	{
		if (m_MoveHandlerMap == null)
		{
			m_MoveHandlerMap = AzurCollectionPool<Dictionary<int, DoMoveHandler>, KeyValuePair<int, DoMoveHandler>>.Get();
			m_PlayingAnimKiboNpcs = AzurCollectionPool<List<int>, int>.Get();
			AllMoveToNextPathPoint();
		}
	}

	private void StopMove()
	{
		if (m_MoveHandlerMap != null)
		{
			AllStopMove();
			AzurCollectionPool<Dictionary<int, DoMoveHandler>, KeyValuePair<int, DoMoveHandler>>.Release(m_MoveHandlerMap);
			AzurCollectionPool<List<int>, int>.Release(m_PlayingAnimKiboNpcs);
			m_MoveHandlerMap = null;
			m_PlayingAnimKiboNpcs = null;
		}
	}

	private void UpdateForMoving(float dt)
	{
		if (m_MoveHandlerMap == null)
		{
			return;
		}
		if (IsAllArrived())
		{
			AllStartPerformance();
			m_NpcArrived = 0;
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, DoMoveHandler> item in m_MoveHandlerMap)
		{
			int key = item.Key;
			DoMoveHandler value = item.Value;
			if (!value.IsValid || value.IsFinish())
			{
				num = key;
				break;
			}
		}
		if (num != 0)
		{
			SingleEntityDoMove(num);
		}
	}

	private void AllMoveToNextPathPoint()
	{
		if (IsCompleted())
		{
			return;
		}
		GenNextPathPointIndex();
		if (IsCompleted())
		{
			m_JoinedOnOnceCompleted?.Invoke();
			m_Data.finishCallback?.Invoke();
			return;
		}
		TryConfirmLeader();
		m_NpcArrived = 0;
		for (int i = 0; i < m_NpcGroupWorldMapIds.Count; i++)
		{
			int key = m_NpcGroupWorldMapIds.get_Item(i);
			if (m_TargetPositions.TryGetValue(key, out var value))
			{
				value.Insert(0, m_PathNodes.get_Item(m_CurPathNodeIndex));
			}
		}
		for (int j = 0; j < m_NpcGroupWorldMapIds.Count; j++)
		{
			int worldMapId = m_NpcGroupWorldMapIds.get_Item(j);
			SingleEntityDoMove(worldMapId);
		}
	}

	private void AllStopMove()
	{
		for (int i = 0; i < m_NpcGroupWorldMapIds.Count; i++)
		{
			int worldMapId = m_NpcGroupWorldMapIds.get_Item(i);
			SingleEntityStopMove(worldMapId);
		}
	}

	private void GenNextPathPointIndex()
	{
		switch (m_Data.pathLoopType)
		{
		case ENpcGroupMovePathLoopType.Once:
			m_CurPathNodeIndex++;
			if (m_CurPathNodeIndex >= m_PathNodes.Count)
			{
				m_CurPathNodeIndex = int.MinValue;
			}
			break;
		case ENpcGroupMovePathLoopType.Loop:
			m_CurPathNodeIndex++;
			if (m_CurPathNodeIndex >= m_PathNodes.Count)
			{
				m_CurPathNodeIndex = 0;
			}
			break;
		case ENpcGroupMovePathLoopType.PingPong:
			if (m_IsPing)
			{
				if (m_CurPathNodeIndex == m_PathNodes.Count - 1)
				{
					m_IsPing = false;
					m_CurPathNodeIndex--;
				}
				else
				{
					m_CurPathNodeIndex++;
				}
			}
			else if (m_CurPathNodeIndex == 0)
			{
				m_IsPing = true;
				m_CurPathNodeIndex++;
			}
			else
			{
				m_CurPathNodeIndex--;
			}
			break;
		case ENpcGroupMovePathLoopType.Random:
			m_CurPathNodeIndex = UnityEngine.Random.Range(0, m_PathNodes.Count);
			break;
		}
	}

	private void TryConfirmLeader()
	{
		if (m_LeaderWorldMapId != 0)
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		float num = float.MaxValue;
		for (int i = 0; i < m_NpcGroupWorldMapIds.Count; i++)
		{
			int num2 = m_NpcGroupWorldMapIds.get_Item(i);
			if (AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(curWorldId, num2, out var pos))
			{
				float num3 = Vector3.SqrMagnitude(pos - m_PathNodes.get_Item(m_CurPathNodeIndex));
				if (num3 < num)
				{
					num = num3;
					m_LeaderWorldMapId = num2;
				}
			}
		}
	}

	private void SingleEntityStopMove(int worldMapId)
	{
		if (m_MoveHandlerMap.TryGetValue(worldMapId, out var value) && value != null)
		{
			value.Kill();
			m_MoveHandlerMap.Remove(worldMapId);
		}
	}

	private bool SingleEntityDoMove(int worldMapId)
	{
		SingleEntityStopMove(worldMapId);
		if (!GetNextTargetPos(worldMapId, out var targetPos))
		{
			SetNpcArrived(worldMapId);
			return false;
		}
		if (!TryGetNpcEntity(worldMapId, out var npcEntity))
		{
			MJLog.LogError("Npc组移动: 卟队 没找到Entity, WorldMapId: {0}", worldMapId, ELogModule.WorldNpc);
			return false;
		}
		DoMoveHandler doMoveHandler = npcEntity.DoMoveToWorldPoint(targetPos);
		doMoveHandler.WithHandlerAutoFinish(autoFinish: false);
		doMoveHandler.WithAutoFinish(autoFinish: true);
		doMoveHandler.WithAngularVelocity(0f);
		doMoveHandler.WithDirChangeSlerpTime(0f);
		if (doMoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.NearWaypointThresh = GetDynamicArriveThreshold();
			worldPathMoveBehavior.FindPathInternalTime = m_Data.findPathInternalTime;
			worldPathMoveBehavior.StuckMaxTime = m_Data.maxStuckTime;
			worldPathMoveBehavior.SetWorldMoveSpeed(m_Data.moveType, m_Data.moveSpeed);
		}
		m_MoveHandlerMap.set_Item(worldMapId, doMoveHandler);
		return true;
	}

	private bool GetNextTargetPos(int worldMapId, out Vector3 targetPos)
	{
		targetPos = Vector3.zero;
		if (m_TargetPositions.TryGetValue(worldMapId, out var value) && value.Count > 0)
		{
			List<Vector3> list = value;
			targetPos = list.get_Item(list.Count - 1);
			value.RemoveAt(value.Count - 1);
			if (value.Count == 0 && worldMapId != m_LeaderWorldMapId && TryGetNpcEntity(worldMapId, out var npcEntity))
			{
				float num = npcEntity.data.RVOCtrl.radius * 1.5f;
				targetPos += UnityEngine.Random.insideUnitSphere * num;
			}
			return true;
		}
		return false;
	}

	private void RefreshMovingNpcArriveThreshold()
	{
		if (m_MoveHandlerMap == null || m_MoveHandlerMap.Count == 0)
		{
			return;
		}
		float dynamicArriveThreshold = GetDynamicArriveThreshold();
		foreach (KeyValuePair<int, DoMoveHandler> item in m_MoveHandlerMap)
		{
			DoMoveHandler value = item.Value;
			if (value != null && value.IsValid && !value.IsFinish() && value.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				worldPathMoveBehavior.NearWaypointThresh = dynamicArriveThreshold;
			}
		}
	}

	private float GetDynamicArriveThreshold()
	{
		float num = Mathf.Max(0.01f, m_Data.arriveThreshold);
		int arrivedNpcCount = GetArrivedNpcCount();
		if (arrivedNpcCount <= 0)
		{
			return num;
		}
		float a = Mathf.Pow(1.15f, arrivedNpcCount);
		a = Mathf.Min(a, 2.5f);
		return num * a;
	}

	private int GetArrivedNpcCount()
	{
		int num = m_NpcArrived;
		int num2 = 0;
		while (num != 0)
		{
			num &= num - 1;
			num2++;
		}
		return num2;
	}

	private void AllStartPerformance()
	{
		if (m_ThisPathNodePerformDuration != 0f)
		{
			m_ThisPathNodePerformDuration += 1.5f;
		}
		m_IsAllPerforming = true;
	}

	private void AllStopPerformance()
	{
		m_ThisPathNodePerformDuration = 0f;
		m_PerformTimer = 0f;
		m_IsAllPerforming = false;
		for (int i = 0; i < m_PlayingAnimKiboNpcs.Count; i++)
		{
			int worldMapId = m_PlayingAnimKiboNpcs.get_Item(i);
			if (TryGetNpcEntity(worldMapId, out var npcEntity))
			{
				npcEntity.SetAnimatorInteger(AnimParamHash.WorldAct, 0);
			}
		}
		m_PlayingAnimKiboNpcs.Clear();
	}

	private void UpdateForPerforming(float dt)
	{
		m_PerformTimer += dt;
		if (m_PerformTimer >= m_ThisPathNodePerformDuration)
		{
			AllStopPerformance();
			AllMoveToNextPathPoint();
		}
	}

	private void SingleEntityPlayPerform(int worldMapId)
	{
		if (GetPerformData(worldMapId, out var performData) && !(performData.duration <= 0f) && TryGetNpcEntity(worldMapId, out var npcEntity))
		{
			switch (npcEntity.worldData.worldType)
			{
			case EWorldObjectType.Npc:
				npcEntity.PlayWorldAnimation(performData.stringParam, performData.duration);
				break;
			case EWorldObjectType.NpcKiBo:
			{
				int actionActId = TDWorldMonsterActionMapTable.GetActionActId(npcEntity.data.unitConfig.id, performData.stringParam);
				npcEntity.SetAnimatorInteger(AnimParamHash.WorldAct, actionActId);
				m_PlayingAnimKiboNpcs.Add(worldMapId);
				break;
			}
			default:
				MJLog.LogError("Npc组移动: 未知的NPC类型, WorldMapId: {0}, WorldObjectType: {1}", worldMapId, npcEntity.worldData.worldType, ELogModule.WorldNpc);
				return;
			}
			m_ThisPathNodePerformDuration = Mathf.Max(performData.duration, m_ThisPathNodePerformDuration);
		}
	}

	private bool GetPerformData(int worldMapId, out NpcGroupMovePerformData performData)
	{
		performData = default;
		if (!m_PerformDataMap.TryGetValue(worldMapId, out var value))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			performData = value.get_Item(i);
			if (performData.pathNodeIndex == m_CurPathNodeIndex)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAllPresented()
	{
		return m_NpcPresence == m_NpcStateMask;
	}

	private bool SetNpcPresent(int worldMapId, bool isPresent)
	{
		int num = m_NpcGroupWorldMapIds.IndexOf(worldMapId);
		if (num < 0)
		{
			return false;
		}
		if (isPresent)
		{
			m_NpcPresence |= 1 << num;
		}
		else
		{
			m_NpcPresence &= ~(1 << num);
		}
		return true;
	}

	private bool IsAllArrived()
	{
		return m_NpcArrived == m_NpcStateMask;
	}

	private bool SetNpcArrived(int worldMapId)
	{
		if (IsArrived(worldMapId))
		{
			return false;
		}
		int num = m_NpcGroupWorldMapIds.IndexOf(worldMapId);
		if (num < 0)
		{
			return false;
		}
		m_NpcArrived |= 1 << num;
		RefreshMovingNpcArriveThreshold();
		if (!IsAllArrived() && AzurWorld.worldNpcMgr.TryGetNpcCurrentPos(AzurWorld.Instance.CurWorldId, worldMapId, out var pos))
		{
			for (int i = 0; i < m_NpcGroupWorldMapIds.Count; i++)
			{
				int num2 = m_NpcGroupWorldMapIds.get_Item(i);
				if (!IsArrived(num2) && m_TargetPositions.TryGetValue(num2, out var value))
				{
					value.Add(pos);
				}
			}
		}
		SingleEntityPlayPerform(worldMapId);
		return true;
	}

	private bool IsArrived(int worldMapId)
	{
		int num = m_NpcGroupWorldMapIds.IndexOf(worldMapId);
		if (num < 0)
		{
			return false;
		}
		return (m_NpcArrived & (1 << num)) != 0;
	}

	private bool IsCompleted()
	{
		return m_CurPathNodeIndex == int.MinValue;
	}

	private bool TryGetNpcEntity(int worldMapId, out NpcEntity npcEntity)
	{
		npcEntity = null;
		if (!AzurWorld.worldNpcMgr.TryGetEntity(worldMapId, out var entityHandle) || !entityHandle.IsValid())
		{
			return false;
		}
		npcEntity = entityHandle.GetEntity<NpcEntity>();
		return npcEntity != null;
	}
}

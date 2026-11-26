using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class GroupSnakeMoveStrategy : IGroupMoveStrategy, IClass
{
	private struct PointMoveData
	{
		public float precision;

		public float findPathInternalTime;

		public EWorldMoveSpeedType moveSpeedType;

		public float moveSpeed;

		public float speedAcceleration;

		public ESteeringTureMode turnMode;

		public float angularVelocity;

		public float dirChangeSlerpTime;

		public float stuckMaxTime;

		public float moveLimitTime;

		public void Init()
		{
			precision = 2f;
			findPathInternalTime = 500f;
			moveSpeedType = EWorldMoveSpeedType.Walk;
			moveSpeed = 1f;
			speedAcceleration = 0f;
			turnMode = ESteeringTureMode.ModVelSeparated;
			angularVelocity = 0f;
			dirChangeSlerpTime = 0f;
			stuckMaxTime = 5f;
		}
	}

	private struct MovePointData
	{
		public List<Vector3> movePosList;
	}

	private enum EMoveStatus
	{
		none,
		runing,
		success,
		fail
	}

	private List<int> m_EntityIds;

	private List<Vector3> m_TargetPosList;

	private Vector3 m_TargetPos;

	private Action<bool, Dictionary<int, List<Vector3>>> m_OnMoveComplete;

	private Dictionary<int, DoMoveHandler> m_MoveHandlerDict;

	private PointMoveData m_PointMoveData;

	private float m_MovePassTime;

	private List<int> m_FormationRids;

	private List<int> m_PendingRemovedEntityIds;

	private Dictionary<int, MovePointData> m_MovePointDataDict;

	private Dictionary<int, List<Vector3>> m_MovePointPointByEntityId;

	private List<int> m_OrderedMemberIndices;

	private Dictionary<int, int> m_MemberOrderByEntityId;

	private List<Vector3> m_OrderedMemberTargetPosList;

	private Vector3 m_GeneralMoveDir;

	private List<Vector3> m_OrderedMemberShifts;

	private bool m_IsAirMove;

	private bool m_IsHeightConsideredInFormation;

	private bool m_IsAvoidGround;

	private bool m_IsAvoidWaterSurface;

	private string m_WaitAnimName;

	public bool isMoveEnd;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool InitData(IEcologyMoveData data)
	{
		isMoveEnd = false;
		CreateData();
		m_PointMoveData.precision = data.GetPrecision();
		m_PointMoveData.moveSpeedType = data.GetMoveSpeedType();
		m_PointMoveData.moveSpeed = data.GetMoveSpeed();
		m_PointMoveData.speedAcceleration = data.GetAcceleration();
		m_PointMoveData.turnMode = data.GetTurnMode();
		m_PointMoveData.angularVelocity = data.GetAngularVelocity();
		m_PointMoveData.dirChangeSlerpTime = data.GetDirChangeSlerpTime();
		m_TargetPosList.AddRange(data.GetPathList());
		foreach (KeyValuePair<int, List<Vector3>> item in data.GetMovePosDict())
		{
			List<Vector3> list = new List<Vector3>();
			list.AddRange(item.Value);
			m_MovePointPointByEntityId.Add(item.Key, list);
		}
		m_OrderedMemberIndices.AddRange(data.GetOrderedMemberIndices());
		m_TargetPos = data.GetTargetPos();
		m_IsAirMove = data.IsAirMove();
		m_IsHeightConsideredInFormation = data.IsHeightConsideredInFormation();
		m_IsAvoidGround = data.IsAvoidGround();
		m_IsAvoidWaterSurface = data.IsAvoidWaterSurface();
		m_OnMoveComplete = data.GetFinishCallback();
		m_WaitAnimName = data.GetWaitAnimName();
		return true;
	}

	private void CreateData()
	{
		m_EntityIds = AzurCollectionPool<List<int>, int>.Get();
		m_TargetPosList = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_OrderedMemberIndices = AzurCollectionPool<List<int>, int>.Get();
		m_MemberOrderByEntityId = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		m_OrderedMemberTargetPosList = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_OrderedMemberShifts = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_MoveHandlerDict = AzurCollectionPool<Dictionary<int, DoMoveHandler>, KeyValuePair<int, DoMoveHandler>>.Get();
		m_FormationRids = AzurCollectionPool<List<int>, int>.Get();
		m_PendingRemovedEntityIds = AzurCollectionPool<List<int>, int>.Get();
		m_MovePointDataDict = AzurCollectionPool<Dictionary<int, MovePointData>, KeyValuePair<int, MovePointData>>.Get();
		m_MovePointPointByEntityId = AzurCollectionPool<Dictionary<int, List<Vector3>>, KeyValuePair<int, List<Vector3>>>.Get();
		m_PointMoveData = default;
		m_PointMoveData.Init();
	}

	private void ClearData()
	{
		for (int i = 0; i < m_EntityIds.Count; i++)
		{
			SetMonsterAnimInt(m_EntityIds.get_Item(i), 0);
		}
		m_EntityIds.Clear();
		AzurCollectionPool<List<int>, int>.Release(m_EntityIds);
		m_TargetPosList.Clear();
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_TargetPosList);
		AzurCollectionPool<List<int>, int>.Release(m_OrderedMemberIndices);
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_MemberOrderByEntityId);
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_OrderedMemberTargetPosList);
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_OrderedMemberShifts);
		m_MovePointDataDict.Clear();
		AzurCollectionPool<Dictionary<int, MovePointData>, KeyValuePair<int, MovePointData>>.Release(m_MovePointDataDict);
		foreach (KeyValuePair<int, DoMoveHandler> item in m_MoveHandlerDict)
		{
			item.Value.Kill();
		}
		m_MoveHandlerDict.Clear();
		AzurCollectionPool<Dictionary<int, DoMoveHandler>, KeyValuePair<int, DoMoveHandler>>.Release(m_MoveHandlerDict);
		m_FormationRids.Clear();
		AzurCollectionPool<List<int>, int>.Release(m_FormationRids);
		m_PendingRemovedEntityIds.Clear();
		AzurCollectionPool<List<int>, int>.Release(m_PendingRemovedEntityIds);
		m_MovePointPointByEntityId.Clear();
		AzurCollectionPool<Dictionary<int, List<Vector3>>, KeyValuePair<int, List<Vector3>>>.Release(m_MovePointPointByEntityId);
	}

	public void SetEnemyIds(IReadOnlyList<int> ids)
	{
		m_EntityIds.Clear();
		m_EntityIds.AddRange(ids);
		if (m_OrderedMemberIndices.Count == 0)
		{
			for (int i = 0; i < m_EntityIds.Count; i++)
			{
				m_OrderedMemberIndices.Add(i);
			}
		}
		if (m_EntityIds.Count == 0)
		{
			m_OnMoveComplete(arg1: false, null);
			return;
		}
		UpdateSource.AddUpdateEventHandler(OnUpdate, "GroupSnakeMoveStrategy");
		EntityManager.AddEntityOnRemoveHandler(OnEntityRemove);
		SetEntityMovePos(m_TargetPos);
	}

	private void OnEntityRemove(EntityHandle entityHandle)
	{
		Entity entity = entityHandle.entity;
		if (entity != null && entity.data != null && m_EntityIds.Contains(entity.data.entityId) && !m_PendingRemovedEntityIds.Contains(entity.data.entityId))
		{
			m_PendingRemovedEntityIds.Add(entity.data.entityId);
		}
	}

	private void ApplyPendingEntityRemovals()
	{
		for (int i = 0; i < m_PendingRemovedEntityIds.Count; i++)
		{
			RemoveEntityFromMove(m_PendingRemovedEntityIds.get_Item(i));
		}
		m_PendingRemovedEntityIds.Clear();
	}

	private void RemoveEntityFromMove(int entityId)
	{
		int num = m_EntityIds.IndexOf(entityId);
		if (num < 0)
		{
			return;
		}
		int num2 = m_OrderedMemberIndices.IndexOf(num);
		if (m_MoveHandlerDict.TryGetValue(entityId, out var value))
		{
			value.Kill();
			m_MoveHandlerDict.Remove(entityId);
		}
		m_EntityIds.RemoveAt(num);
		m_FormationRids.Remove(entityId);
		m_MovePointDataDict.Remove(entityId);
		m_MovePointPointByEntityId.Remove(entityId);
		if (num2 >= 0)
		{
			m_OrderedMemberIndices.RemoveAt(num2);
			if (num2 < m_OrderedMemberTargetPosList.Count)
			{
				m_OrderedMemberTargetPosList.RemoveAt(num2);
			}
			if (num2 < m_OrderedMemberShifts.Count)
			{
				m_OrderedMemberShifts.RemoveAt(num2);
			}
		}
		for (int i = 0; i < m_OrderedMemberIndices.Count; i++)
		{
			if (m_OrderedMemberIndices.get_Item(i) > num)
			{
				m_OrderedMemberIndices.get_Item(i)--;
			}
		}
		m_MemberOrderByEntityId.Clear();
		for (int j = 0; j < m_OrderedMemberIndices.Count; j++)
		{
			int num3 = m_OrderedMemberIndices.get_Item(j);
			if (num3 >= 0 && num3 < m_EntityIds.Count)
			{
				m_MemberOrderByEntityId.Add(m_EntityIds.get_Item(num3), j);
			}
		}
	}

	private void MoveNextPoint()
	{
		Dictionary<int, List<Vector3>> dictionary = AzurCollectionPool<Dictionary<int, List<Vector3>>, KeyValuePair<int, List<Vector3>>>.Get();
		foreach (KeyValuePair<int, MovePointData> item in m_MovePointDataDict)
		{
			dictionary.Add(item.Key, item.Value.movePosList);
		}
		m_OnMoveComplete(arg1: true, dictionary);
		dictionary.Clear();
		AzurCollectionPool<Dictionary<int, List<Vector3>>, KeyValuePair<int, List<Vector3>>>.Release(dictionary);
	}

	private bool PauseEntityGroup(int entityId)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		monsterEntity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
		return true;
	}

	private bool ResumeEntityGroup(int entityId)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Resume;
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		monsterEntity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
		return true;
	}

	private bool SetEntityAnimation(int entityId, string animName)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		monsterEntity.entity.PlayAnimation(animName);
		return true;
	}

	private bool SetEntityMoveToPos(int entityId, Vector3 pos)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return false;
		}
		if (m_MoveHandlerDict.TryGetValue(entityId, out var value))
		{
			value.Kill();
			m_MoveHandlerDict.Remove(entityId);
		}
		SetMonsterAnimInt(entityId, 0);
		AliveEntity entity = monsterEntity.GetEntity<AliveEntity>();
		DoMoveSystem.PostPipelineType ppType = ((entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air) ? DoMoveSystem.PostPipelineType.Air : DoMoveSystem.PostPipelineType.World);
		DoMoveHandler doMoveHandler = entity.DoMoveToWorldPoint(pos, isCloseRVO: false, null, ppType);
		SetPointMoveHandler(doMoveHandler);
		m_MoveHandlerDict.set_Item(entityId, doMoveHandler);
		return true;
	}

	private void SetPointMoveHandler(DoMoveHandler handler)
	{
		handler.WithHandlerAutoFinish(autoFinish: false);
		handler.WithAutoFinish(autoFinish: true);
		handler.WithSpeedAcceleration(m_PointMoveData.speedAcceleration);
		handler.SetPipelineParam("steeringTureMode", m_PointMoveData.turnMode);
		handler.WithAngularVelocity(m_PointMoveData.angularVelocity);
		handler.WithDirChangeSlerpTime(m_PointMoveData.dirChangeSlerpTime);
		if (handler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.IsAvoidGround = m_IsAvoidGround;
			worldPathMoveBehavior.IsAvoidWaterSurface = m_IsAvoidWaterSurface;
			worldPathMoveBehavior.NearWaypointThresh = m_PointMoveData.precision;
			worldPathMoveBehavior.FindPathInternalTime = m_PointMoveData.findPathInternalTime;
			worldPathMoveBehavior.StuckMaxTime = m_PointMoveData.stuckMaxTime;
			worldPathMoveBehavior.SetWorldMoveSpeed(m_PointMoveData.moveSpeedType, m_PointMoveData.moveSpeed);
		}
	}

	private void SetEntityMovePos(Vector3 pos)
	{
		InitPosData(pos);
	}

	private void InitPosData(Vector3 pos)
	{
		List<float> list = AzurCollectionPool<List<float>, float>.Get();
		float num = 0f;
		float num2 = 0f;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		for (int i = 0; i < m_OrderedMemberIndices.Count; i++)
		{
			int index = m_OrderedMemberIndices.get_Item(i);
			int num3 = m_EntityIds.get_Item(index);
			m_MemberOrderByEntityId.Add(num3, i);
			EntityHandle monsterEntity = EntityManager.GetMonsterEntity(num3);
			if (monsterEntity == null || !monsterEntity.IsValid())
			{
				continue;
			}
			AliveEntity entity = monsterEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				float num4 = 0f;
				if ((UnityEngine.Object)(object)entity.data.RVOCtrl != null && ((Behaviour)(object)entity.data.RVOCtrl).enabled)
				{
					num4 = entity.data.RVOCtrl.radius * 1.5f;
				}
				else if (entity.data.SpaceRVOAgent != null && entity.data.SpaceRVOAgent.enabled)
				{
					num4 = entity.data.SpaceRVOAgent.radius * 1.5f;
				}
				list.Add(num + num4);
				num += 2f * num4;
				if (list.Count == 1)
				{
					num2 = num4;
					vector = entity.transform.position;
					vector2 = entity.transform.forward;
				}
			}
		}
		Vector3 vector3 = pos - vector;
		if (!m_IsAirMove || !m_IsHeightConsideredInFormation)
		{
			vector3.y = 0f;
		}
		m_GeneralMoveDir = ((vector3.sqrMagnitude > 1E-06f) ? vector3.normalized : vector2);
		for (int j = 0; j < list.Count; j++)
		{
			m_OrderedMemberShifts.Add(m_GeneralMoveDir * (num2 - list.get_Item(j)));
		}
		for (int k = 0; k < m_OrderedMemberIndices.Count; k++)
		{
			int index2 = m_OrderedMemberIndices.get_Item(k);
			int num5 = m_EntityIds.get_Item(index2);
			if (!m_MovePointDataDict.TryGetValue(num5, out var value))
			{
				value = new MovePointData
				{
					movePosList = new List<Vector3>()
				};
				if (m_MovePointPointByEntityId.TryGetValue(num5, out var value2) && value2.Count > 0)
				{
					value.movePosList.AddRange(value2);
				}
				m_MovePointDataDict.Add(num5, value);
			}
			Vector3 vector4 = pos;
			if (k < list.Count)
			{
				vector4 = pos + m_OrderedMemberShifts.get_Item(k);
				if (!m_IsAirMove && GetNearestOnNavMesh(num5, vector4, out var correctedPos))
				{
					vector4 = correctedPos;
				}
			}
			m_OrderedMemberTargetPosList.Add(vector4);
			value.movePosList.Add(vector4);
			Vector3 pos2 = value.movePosList.get_Item(0);
			value.movePosList.RemoveAt(0);
			MovePoint(num5, pos2);
		}
		AzurCollectionPool<List<float>, float>.Release(list);
	}

	private void MovePoint(int entityId, Vector3 pos)
	{
		PauseEntityGroup(entityId);
		SetEntityMoveToPos(entityId, pos);
	}

	public void OnUpdate()
	{
		if (!isMoveEnd)
		{
			ApplyPendingEntityRemovals();
			EMoveStatus eMoveStatus = UpdatePointMove();
			switch (eMoveStatus)
			{
			case EMoveStatus.success:
				MoveEnd(isSuccess: true);
				break;
			case EMoveStatus.runing:
				return;
			}
			if (eMoveStatus == EMoveStatus.fail)
			{
				MoveEnd(isSuccess: false);
			}
			isMoveEnd = true;
		}
	}

	private void MoveEnd(bool isSuccess)
	{
		int count = m_OrderedMemberTargetPosList.Count;
		for (int i = 1; i < count; i++)
		{
			int key = m_EntityIds.get_Item(m_OrderedMemberIndices.get_Item(i));
			List<Vector3> movePosList = m_MovePointDataDict.get_Item(key).movePosList;
			for (int num = i - 1; num >= 0; num--)
			{
				movePosList.Add(m_OrderedMemberTargetPosList.get_Item(num));
			}
		}
		if (!isSuccess)
		{
			m_OnMoveComplete(arg1: false, null);
		}
		else
		{
			MoveNextPoint();
		}
	}

	private bool CheckEntityDistance(int entityId, int targetEntity, float dis)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			return true;
		}
		EntityHandle monsterEntity2 = EntityManager.GetMonsterEntity(targetEntity);
		if (monsterEntity2 == null || !monsterEntity2.IsValid())
		{
			return true;
		}
		return Vector3.Distance(monsterEntity.entity.transform.position, monsterEntity2.entity.transform.position) <= dis;
	}

	private bool CheckCurrentPointMoveEnd(int entityId)
	{
		if (!m_MoveHandlerDict.TryGetValue(entityId, out var value))
		{
			return false;
		}
		if (!value.IsValid || value.IsFinish())
		{
			return true;
		}
		if (value.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior && worldPathMoveBehavior.IsInStuck())
		{
			return true;
		}
		return false;
	}

	private bool CheckEntityMoveEnd(int entityId)
	{
		if (!m_MovePointDataDict.TryGetValue(entityId, out var value))
		{
			return false;
		}
		if (value.movePosList.Count > 0)
		{
			return false;
		}
		return true;
	}

	private bool RefreshPointMove(int entityId)
	{
		if (!m_MovePointDataDict.TryGetValue(entityId, out var value))
		{
			return false;
		}
		if (value.movePosList.Count > 0)
		{
			Vector3 pos = value.movePosList.get_Item(0);
			value.movePosList.RemoveAt(0);
			SetEntityMoveToPos(entityId, pos);
			return true;
		}
		return false;
	}

	private EMoveStatus UpdatePointMove()
	{
		m_MovePassTime += GameTime.DeltaTime;
		if (m_PointMoveData.moveLimitTime > 0f && m_MovePassTime >= m_PointMoveData.moveLimitTime)
		{
			return EMoveStatus.fail;
		}
		for (int i = 0; i < m_EntityIds.Count; i++)
		{
			if (!m_FormationRids.Contains(m_EntityIds.get_Item(i)) && CheckCurrentPointMoveEnd(m_EntityIds.get_Item(i)))
			{
				if (CheckEntityMoveEnd(m_EntityIds.get_Item(i)))
				{
					SetMoveEnd(m_EntityIds.get_Item(i));
				}
				else
				{
					RefreshPointMove(m_EntityIds.get_Item(i));
				}
			}
		}
		if (m_EntityIds.Count == m_FormationRids.Count)
		{
			return EMoveStatus.success;
		}
		return EMoveStatus.runing;
	}

	private void SetMoveEnd(int entityId)
	{
		if (m_MoveHandlerDict.TryGetValue(entityId, out var value))
		{
			value.Kill();
			m_MoveHandlerDict.Remove(entityId);
		}
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity == null || !monsterEntity.IsValid())
		{
			m_FormationRids.Add(entityId);
			return;
		}
		Vector3 position = monsterEntity.entity.transform.position;
		if (m_MemberOrderByEntityId.TryGetValue(entityId, out var value2) && (position - m_OrderedMemberTargetPosList.get_Item(value2)).sqrMagnitude > 5f * m_PointMoveData.precision * m_PointMoveData.precision)
		{
			Vector3 vector = m_OrderedMemberShifts.get_Item(value2);
			for (int i = 0; i < m_OrderedMemberIndices.Count; i++)
			{
				if (i == value2)
				{
					continue;
				}
				int num = m_EntityIds.get_Item(m_OrderedMemberIndices.get_Item(i));
				if (!m_FormationRids.Contains(num))
				{
					Vector3 vector2 = position - vector + m_OrderedMemberShifts.get_Item(i);
					if (!m_IsAirMove && GetNearestOnNavMesh(num, vector2, out var correctedPos))
					{
						vector2 = correctedPos;
					}
					m_OrderedMemberTargetPosList.set_Item(i, vector2);
					List<Vector3> movePosList = m_MovePointDataDict.get_Item(num).movePosList;
					if (movePosList.Count > 0)
					{
						movePosList.set_Item(movePosList.Count - 1, vector2);
					}
					else
					{
						SetEntityMoveToPos(num, vector2);
					}
				}
			}
		}
		MonsterPlayAnim(entityId, m_WaitAnimName);
		m_FormationRids.Add(entityId);
	}

	private bool GetNearestOnNavMesh(int entityId, Vector3 pos, out Vector3 correctedPos)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity != null && monsterEntity.IsValid())
		{
			AliveEntity entity = monsterEntity.GetEntity<AliveEntity>();
			if (entity != null)
			{
				PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
				if (entity.data.controlProperty.CanGround && !m_IsAvoidGround)
				{
					eTagFlag |= PathFinder.ETagFlag.Ground;
				}
				if (entity.data.controlProperty.CanWaterSurface && !m_IsAvoidWaterSurface)
				{
					eTagFlag |= PathFinder.ETagFlag.Water;
				}
				if (entity.data.controlProperty.IsRoadFirst && !m_IsAvoidGround)
				{
					eTagFlag |= PathFinder.ETagFlag.Road;
				}
				float agentWadeDepth = entity.data.characterControlProperty.MinSwimmingDepth();
				return WorldSceneManager.FindNearestNavPointWithTag(pos, out correctedPos, 2f, eTagFlag, agentWadeDepth);
			}
		}
		correctedPos = pos;
		return false;
	}

	private void MonsterPlayAnim(int entityId, string animName)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity != null && aliveEntity.entity != null && aliveEntity.entity.data != null && aliveEntity.entity is AliveEntity aliveEntity2)
		{
			int actionActId = TDWorldMonsterActionMapTable.GetActionActId(aliveEntity2.data.unitConfig.id, animName);
			SetMonsterAnimInt(entityId, actionActId);
		}
	}

	private void SetMonsterAnimInt(int entityId, int value)
	{
		EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityId);
		if (monsterEntity != null && monsterEntity.IsValid())
		{
			monsterEntity.GetEntity<MonsterEntity>().SetAnimatorInteger(AnimParamHash.WorldAct, value);
		}
	}

	private void OnStop()
	{
		ClearData();
		UpdateSource.RemoveUpdateEventHandler(OnUpdate);
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove);
	}

	public void Stop()
	{
		OnStop();
	}

	public void OnReset()
	{
		OnStop();
	}
}

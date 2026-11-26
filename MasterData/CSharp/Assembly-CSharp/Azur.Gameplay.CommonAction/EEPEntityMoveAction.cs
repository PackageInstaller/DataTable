using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.World;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityMoveAction : EEPEntityGroupAction
{
	private bool m_MoveToBornPos;

	private EEPPositionFindData m_PosFindData;

	private EWorldMoveSpeedType m_MoveSpeedType;

	private float m_MoveSpeed;

	private float m_ArrivalThreshold;

	private float m_StuckMaxTime;

	private EStuckProcess m_StuckProcess;

	private float m_SpeedAcceleration;

	private ESteeringTureMode m_TurnMode;

	private float m_AngularVelocity;

	private float m_DirChangeSlerpTime;

	private ECornerTurMode m_CornerturnMode;

	private float m_CornerturnAngle;

	private float m_CornerturnMaxSpeedRatio;

	private bool m_IsAutoChangeThreshold;

	private bool m_IsCloseRVO;

	private IEEPFindPoint m_FindPoint;

	private Dictionary<int, DoMoveHandler> m_MoveHandlers = new Dictionary<int, DoMoveHandler>();

	private Dictionary<int, bool> m_StuckFlags = new Dictionary<int, bool>();

	private Dictionary<int, bool> m_WaitingSpeedZeroFlags = new Dictionary<int, bool>();

	private HashSet<int> m_WalkOutEntityIds = new HashSet<int>();

	private Dictionary<int, Vector3> m_EntityTargetPositions = new Dictionary<int, Vector3>();

	private bool m_HasFoundTargets;

	private bool m_IsMoving;

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEntityMoveActionData configEEPData = GetConfigEEPData<EEPEntityMoveActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_MoveToBornPos = configEEPData.moveToBornPos;
		m_PosFindData = configEEPData.posFindData;
		m_MoveSpeedType = configEEPData.moveSpeedType;
		m_MoveSpeed = configEEPData.moveSpeed;
		m_ArrivalThreshold = configEEPData.arrivalThreshold;
		m_StuckMaxTime = configEEPData.stuckMaxTime;
		m_StuckProcess = configEEPData.stuckProcess;
		m_SpeedAcceleration = configEEPData.speedAcceleration;
		m_TurnMode = configEEPData.turnMode;
		m_AngularVelocity = configEEPData.angularVelocity;
		m_DirChangeSlerpTime = configEEPData.dirChangeSlerpTime;
		m_CornerturnMode = configEEPData.cornerturnMode;
		m_CornerturnAngle = configEEPData.cornerturnAngle;
		m_CornerturnMaxSpeedRatio = Mathf.Clamp(configEEPData.cornerturnMaxSpeedRatio, 0f, 1f);
		m_IsAutoChangeThreshold = configEEPData.isAutoChangeThreshold;
		m_IsCloseRVO = configEEPData.isCloseRVO;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		if (!InitActionEntities(configEEPData, list))
		{
			AzurCollectionPool<List<int>, int>.Release(list);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!GetBlackBoardValue<IEEPFindPoint>("EEP_FindPoint", out m_FindPoint) || m_FindPoint == null)
		{
			AzurCollectionPool<List<int>, int>.Release(list);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_EntityTargetPositions.Clear();
		if (m_MoveToBornPos)
		{
			foreach (int entityId in m_EntityIdList)
			{
				EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
				if (aliveEntity == null)
				{
					SetStatus(ECommonActionStatus.Fail);
					AzurCollectionPool<List<int>, int>.Release(list);
					return;
				}
				m_EntityTargetPositions.set_Item(entityId, aliveEntity.entity.data.bornPos);
			}
		}
		else
		{
			int num = Mathf.Max(wholeGroupSize, 1);
			float num2 = 360f / (float)num;
			Random.State state = Random.state;
			if (wholeGroupRandomSeed >= 0)
			{
				Random.InitState(wholeGroupRandomSeed);
			}
			float num3 = Random.Range(0f, 360f);
			if (wholeGroupRandomSeed >= 0)
			{
				Random.state = state;
			}
			List<Vector3> list2 = AzurCollectionPool<List<Vector3>, Vector3>.Get();
			if (m_PosFindData.useEntityGroupPos)
			{
				if (!GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out var value) || value == null)
				{
					SetStatus(ECommonActionStatus.Fail);
					AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
					AzurCollectionPool<List<int>, int>.Release(list);
					return;
				}
				m_PosFindData.GetTargetEntitiesPoses(value, list2);
				if (list2.Count == 0)
				{
					SetStatus(ECommonActionStatus.Fail);
					AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
					AzurCollectionPool<List<int>, int>.Release(list);
					return;
				}
			}
			for (int i = 0; i < m_EntityIdList.Count; i++)
			{
				int num4 = m_EntityIdList.get_Item(i);
				int num5 = list.get_Item(i);
				EntityHandle aliveEntity2 = EntityManager.GetAliveEntity(num4);
				if (aliveEntity2 == null)
				{
					SetStatus(ECommonActionStatus.Fail);
					AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
					AzurCollectionPool<List<int>, int>.Release(list);
					return;
				}
				Vector3 overridePosition = ((list2.Count == 0) ? Vector3.zero : list2.get_Item(num5 % list2.Count));
				float agentWadeDepth = aliveEntity2.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth();
				if (m_PosFindData.FindPosition(m_FindPoint, num5, out var position, overridePosition, num3 + (float)num5 * num2, agentWadeDepth))
				{
					m_EntityTargetPositions.set_Item(num4, position);
					continue;
				}
				SetStatus(ECommonActionStatus.Fail);
				AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
				AzurCollectionPool<List<int>, int>.Release(list);
				return;
			}
			AzurCollectionPool<List<Vector3>, Vector3>.Release(list2);
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		StartMoveAllEntities();
		m_HasFoundTargets = true;
		m_IsMoving = true;
		SetStatus(ECommonActionStatus.Running);
	}

	private void StartMoveAllEntities()
	{
		m_MoveHandlers.Clear();
		m_StuckFlags.Clear();
		m_WaitingSpeedZeroFlags.Clear();
		m_WalkOutEntityIds.Clear();
		foreach (int entityId in m_EntityIdList)
		{
			if (!m_EntityTargetPositions.TryGetValue(entityId, out var value))
			{
				continue;
			}
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
			if (aliveEntity == null)
			{
				continue;
			}
			aliveEntity.GetEntity<AliveEntity>().MarkManualSystemDirty<DoMoveSystem>(resetTime: true);
			DoMoveHandler doMoveHandler = aliveEntity.GetEntity<AliveEntity>().DoMoveToWorldPoint(value, m_IsCloseRVO);
			if (doMoveHandler != null)
			{
				doMoveHandler.WithHandlerAutoFinish(autoFinish: false);
				doMoveHandler.WithAutoFinish(autoFinish: true);
				doMoveHandler.WithSpeedAcceleration(m_SpeedAcceleration);
				doMoveHandler.WithAngularVelocity(m_AngularVelocity);
				doMoveHandler.WithDirChangeSlerpTime(m_DirChangeSlerpTime);
				doMoveHandler.SetPipelineParam("steeringTureMode", m_TurnMode);
				doMoveHandler.SetPipelineParam("conerTurnMode", m_CornerturnMode);
				doMoveHandler.SetPipelineParam("conerTurnAngle", m_CornerturnAngle);
				doMoveHandler.SetPipelineParam("cornerturnMaxSpeedRatio", m_CornerturnMaxSpeedRatio);
				SteeringBehavior steeringBehavior = doMoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>();
				if (steeringBehavior != null && steeringBehavior is WorldPathMoveBehavior worldPathMoveBehavior)
				{
					worldPathMoveBehavior.NearWaypointThresh = m_ArrivalThreshold;
					worldPathMoveBehavior.FindPathInternalTime = 3000f;
					worldPathMoveBehavior.StuckMaxTime = m_StuckMaxTime;
					worldPathMoveBehavior.AutoChangeThreshold = m_IsAutoChangeThreshold;
					worldPathMoveBehavior.SetWorldMoveSpeed(m_MoveSpeedType, m_MoveSpeed);
				}
				m_MoveHandlers.set_Item(entityId, doMoveHandler);
				m_StuckFlags.set_Item(entityId, false);
				m_WaitingSpeedZeroFlags.set_Item(entityId, false);
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsMoving || !m_HasFoundTargets)
		{
			return;
		}
		bool flag = true;
		bool flag2 = false;
		foreach (KeyValuePair<int, DoMoveHandler> moveHandler in m_MoveHandlers)
		{
			int key = moveHandler.Key;
			DoMoveHandler value = moveHandler.Value;
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(key);
			if (aliveEntity == null)
			{
				continue;
			}
			bool value2;
			if (value == null)
			{
				m_StuckFlags.set_Item(key, true);
				flag2 = true;
			}
			else if (m_WaitingSpeedZeroFlags.TryGetValue(key, out value2) & value2)
			{
				if (!CheckEntitySpeedZero(key))
				{
					flag = false;
				}
			}
			else
			{
				if (!value.IsValid)
				{
					continue;
				}
				SteeringBehavior steeringBehavior = value.GetSteeringBehavior<WorldPathMoveBehavior>();
				if (steeringBehavior == null || !(steeringBehavior is WorldPathMoveBehavior worldPathMoveBehavior))
				{
					m_StuckFlags.set_Item(key, true);
					flag2 = true;
				}
				else if (worldPathMoveBehavior.FindPathState == WorldPathMoveBehavior.EFindPathState.Fail || worldPathMoveBehavior.IsInStuck())
				{
					m_StuckFlags.set_Item(key, true);
					flag2 = true;
				}
				else if (!value.IsFinish())
				{
					flag = false;
				}
				else if (CheckEntityReachTarget(key))
				{
					value.Kill();
					m_WaitingSpeedZeroFlags.set_Item(key, true);
					if (!CheckEntitySpeedZero(key))
					{
						flag = false;
					}
				}
				else if (worldPathMoveBehavior.StuckMaxTime > 0f)
				{
					if (m_WalkOutEntityIds.Add(key))
					{
						_ = $"到达寻路终点但未达目标点，继续直线接近目标点。EntityId: {key}，原目标点: {m_EntityTargetPositions.get_Item(key)}，寻路终点: {worldPathMoveBehavior.FinalWayPoint}，当前位置: {aliveEntity.entity.data.GetPosition()}";
					}
					flag = false;
				}
				else
				{
					m_StuckFlags.set_Item(key, true);
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			m_IsMoving = false;
			SetStatus(ECommonActionStatus.Fail);
		}
		else if (flag)
		{
			m_IsMoving = false;
			SetStatus(ECommonActionStatus.Success);
		}
	}

	private bool CheckEntitySpeedZero(int entityId)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity == null)
		{
			return true;
		}
		AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return true;
		}
		return entity.data.moveProperty.CurMoveSpeed < 0.01f;
	}

	private bool CheckEntityReachTarget(int entityId)
	{
		if (!m_EntityTargetPositions.TryGetValue(entityId, out var value))
		{
			return true;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity == null)
		{
			return true;
		}
		AliveEntity entity = aliveEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return true;
		}
		Vector3 vector = entity.data.GetPosition() - value;
		vector.y = 0f;
		float num = m_ArrivalThreshold;
		if (entity.characterMovement.collider is CapsuleCollider { center: var center } capsuleCollider)
		{
			center.y = 0f;
			num += center.magnitude + capsuleCollider.radius + 0.5f;
		}
		return vector.sqrMagnitude <= num * num;
	}

	protected override void OnStop()
	{
		bool value2 = default;
		foreach (KeyValuePair<int, DoMoveHandler> moveHandler in m_MoveHandlers)
		{
			int key = moveHandler.Key;
			DoMoveHandler value = moveHandler.Value;
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(key);
			if (((aliveEntity != null && m_StuckProcess == EStuckProcess.TransferImmediately && m_StuckFlags.TryGetValue(key, out value2)) & value2) && m_EntityTargetPositions.TryGetValue(key, out var value3) && NavmeshHelper.SamplePosition(value3, out var nearest, 2f))
			{
				aliveEntity.GetEntity<AliveEntity>().SafeSetPosition(nearest);
			}
			bool flag = m_WaitingSpeedZeroFlags.TryGetValue(key, out var value4) & value4;
			if (value != null && !flag && EntityManager.GetAliveEntity(key) != null)
			{
				value.Kill();
			}
			aliveEntity?.GetEntity<AliveEntity>()?.data.moveProperty.SetCurMoveSpeed(0);
		}
		m_MoveHandlers.Clear();
		m_StuckFlags.Clear();
		m_WaitingSpeedZeroFlags.Clear();
		m_WalkOutEntityIds.Clear();
		m_EntityTargetPositions.Clear();
		m_FindPoint = null;
		m_HasFoundTargets = false;
		m_IsMoving = false;
		base.OnStop();
	}
}

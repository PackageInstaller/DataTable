using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class WorldPathMoveBehavior : WorldMoveBehavior
{
	public enum EFindPathState
	{
		None,
		Finding,
		Success,
		Fail
	}

	private Action<List<Vector3>> m_OnPathFindSuccessAction;

	private Action m_OnPathFindFailAction;

	private AliveData m_aliveData;

	private List<Vector3> m_wayPoints = new List<Vector3>();

	private List<Vector3> m_wayPointsCopy = new List<Vector3>();

	private List<float> m_wayPointRatioList = new List<float>();

	private int m_wayPointIdx;

	private int m_lockRepathIndex = -1;

	private float m_curFindPathTime;

	private bool m_wayPointChange;

	private EFindPathState m_findPathState;

	private bool m_reachAllWayPoint;

	private float m_disNear = 1.5f;

	private int m_curFindPathID;

	private Vector3 m_startPos;

	private Vector3 m_endPos;

	private Vector3 m_desiredVelocity;

	private float m_thresholdCorrectValue;

	private float m_stuckPassTime;

	private Vector3 m_stuckRecordPos;

	private float m_stuckCheckTime;

	private const float STUCK_MAX_DIS_SQR = 1f;

	private const float STUCK_CHECK_DELTA_TIME = 0.5f;

	private int m_SearchIndex;

	private Action<List<Vector3>> onPathFindSuccessAction => m_OnPathFindSuccessAction ?? (m_OnPathFindSuccessAction = OnPathFindSuccess);

	private Action onPathFindFailAction => m_OnPathFindFailAction ?? (m_OnPathFindFailAction = OnPathFindFail);

	public Vector3 Destination { get; set; }

	public bool IsAvoidGround { get; set; }

	public bool IsAvoidWaterSurface { get; set; }

	public float FindPathInternalTime { get; set; }

	public float NearWaypointThresh { get; set; } = 0.1f;

	public float StuckMaxTime { get; set; }

	public float Threshold => NearWaypointThresh + m_thresholdCorrectValue;

	public EFindPathState FindPathState => m_findPathState;

	public bool AutoChangeThreshold { get; set; }

	public Vector3 FinalWayPoint
	{
		get
		{
			if (m_wayPoints != null && m_wayPoints.Count > 0)
			{
				return m_wayPoints.get_Item(m_wayPoints.Count - 1);
			}
			return Destination;
		}
	}

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		m_aliveData = entity.GetEntity<AliveEntity>().data;
		InitThreshCorrectValue(entity);
		Priority = 1;
	}

	public override void OnStart()
	{
		base.OnStart();
		FindPath();
	}

	public override void Decorate(DoMoveState state)
	{
		if (state.CurrentSpeed == 0f && IsFinished())
		{
			state.TargetSpeed = 0f;
			return;
		}
		base.Decorate(state);
		if (!m_reachAllWayPoint)
		{
			FindPath();
			if (m_wayPoints != null && m_wayPoints.Count != 0)
			{
				if (m_wayPointChange)
				{
					m_wayPointsCopy.Clear();
					m_wayPointsCopy.AddRange(m_wayPoints);
					m_wayPointChange = false;
					m_wayPointIdx = 0;
				}
				UpdateNearWaypointThreshold(state.CurrentSpeed);
				if (!CheckWayPointReach())
				{
					m_reachAllWayPoint = true;
					return;
				}
				m_reachAllWayPoint = false;
				UpdateState(state, m_wayPointsCopy.get_Item(m_wayPointIdx));
			}
		}
		else
		{
			UpdateState(state, CalculateDestination());
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		FindPathInternalTime = 0f;
		m_wayPointIdx = 0;
		m_lockRepathIndex = -1;
		m_wayPoints.Clear();
		m_wayPointsCopy.Clear();
		m_wayPointRatioList.Clear();
		m_reachAllWayPoint = false;
		m_curFindPathTime = 0f;
		m_wayPointChange = false;
		m_findPathState = EFindPathState.None;
		StuckMaxTime = 0f;
		m_stuckPassTime = 0f;
		m_desiredVelocity = Vector3.zero;
		m_thresholdCorrectValue = 0f;
		AutoChangeThreshold = false;
		m_aliveData = null;
		NearWaypointThresh = 0.1f;
		StopFindPath();
	}

	public override bool IsFinished()
	{
		if (base.IsFinished())
		{
			return true;
		}
		return IsRealFinished();
	}

	public bool IsRealFinished()
	{
		if (m_findPathState == EFindPathState.Fail)
		{
			return true;
		}
		if (m_reachAllWayPoint)
		{
			return true;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 b = CalculateDestination();
		if (IsNearPoint(position, b))
		{
			return true;
		}
		return false;
	}

	public bool IsInStuck()
	{
		if (StuckMaxTime > 0f)
		{
			return m_stuckPassTime > StuckMaxTime;
		}
		return false;
	}

	protected virtual Vector3 CalculateDestination()
	{
		return Destination;
	}

	protected virtual void UpdateState(DoMoveState state, Vector3 target)
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 vector = target - position;
		vector.Normalize();
		float num = 1f;
		if (state.CurrentDirection != Vector3.zero)
		{
			num = Mathf.Clamp(Vector3.Dot(vector, state.CurrentDirection), 0.1f, 1f);
		}
		float num2 = Vector3.Distance(target, position) * num;
		float num3 = state.TargetSpeed * m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (num2 < num3)
		{
			state.TargetSpeed = num2 / num3 * state.TargetSpeed;
		}
		if (num2 < Threshold + num3)
		{
			state.TargetSpeed *= GetWaypointRatio(m_wayPointIdx);
		}
		state.FsmStateType = EFsmStateType.Run;
		state.TargetDirection = vector;
		state.TargetVelocity = vector * state.TargetSpeed;
		state.Destination = target;
		m_entity.GetEntity<AliveEntity>().data.moveProperty.m_currentNavIndex = m_wayPointIdx;
		DrawDesPosLine(target, state);
		CheckIsStuck(position);
	}

	private void FindPath()
	{
		if (m_lockRepathIndex >= 0 && m_lockRepathIndex < m_wayPointIdx)
		{
			return;
		}
		float num = TimeManager.globalTime - m_curFindPathTime;
		if (m_curFindPathTime <= 0f || (FindPathInternalTime >= 0f && num * 1000f > FindPathInternalTime))
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			Vector3 position = entity.data.transform.position;
			float radius = entity.characterMovement.radius;
			radius = Math.Min(radius, 3f);
			float agentWadeDepth = entity.data.characterControlProperty.MinSwimmingDepth();
			m_curFindPathTime = TimeManager.globalTime;
			m_findPathState = EFindPathState.Finding;
			StopFindPath();
			Vector3 to = CalculateDestination();
			if (m_aliveData is WorldEntityData worldEntityData && worldEntityData.PropertyVariable.GetRuntimeValue<int>("ContinuousFindPointFailCount", out var value) && value >= 3)
			{
				position += Vector3.up * 0.2f;
			}
			m_SearchIndex++;
			PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
			if (entity.data.controlProperty.CanGround && !IsAvoidGround)
			{
				eTagFlag |= PathFinder.ETagFlag.Ground;
			}
			if (entity.data.controlProperty.CanWaterSurface && !IsAvoidWaterSurface)
			{
				eTagFlag |= PathFinder.ETagFlag.Water;
			}
			if (entity.data.controlProperty.IsRoadFirst && !IsAvoidGround)
			{
				eTagFlag |= PathFinder.ETagFlag.Road;
			}
			PathFinder.GraphType graphType = PathFinder.GraphType.World;
			if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				graphType = PathFinder.GraphType.Air;
			}
			m_curFindPathID = NavMeshManager.CalculatePath(position, to, onPathFindSuccessAction, onPathFindFailAction, radius, agentWadeDepth, graphType, eTagFlag, optimizedPath: false);
		}
	}

	private void OnPathFindSuccess(List<Vector3> path)
	{
		m_SearchIndex--;
		if (m_entity == null)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		m_findPathState = EFindPathState.Success;
		m_wayPoints.Clear();
		m_wayPointRatioList.Clear();
		if (path.Count > 0)
		{
			int num = PathHelper.DetermineStartIndex(path, entity.transform.position, entity.transform.forward);
			Vector3 vector = path.get_Item(num);
			Vector3 vector2 = Vector3.zero;
			m_wayPoints.Add(vector);
			float num2 = 0f;
			for (int i = num + 1; i < path.Count - 1; i++)
			{
				Vector3 vector3 = path.get_Item(i);
				Vector3 vector4 = path.get_Item(i + 1);
				if (vector2 == Vector3.zero)
				{
					vector2 = (vector3 - vector).normalized;
				}
				Vector3 normalized = (vector4 - vector3).normalized;
				float num3 = Vector3.Dot(vector2, normalized);
				num2 += 1f - num3;
				if (num2 > 0.01f)
				{
					m_wayPoints.Add(vector3);
					m_wayPointRatioList.Add(Mathf.Clamp01(MathHelper.Remap(num3, 0f, 0.6f, 0.6f, 1f)));
					vector2 = normalized;
					vector = vector3;
					num2 = 0f;
				}
			}
			if (path.Count > 1)
			{
				m_wayPoints.Add(path.Last());
			}
		}
		if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			m_lockRepathIndex = m_wayPoints.Count - 1;
			m_wayPoints.Add(CalculateDestination());
		}
		m_aliveData.moveProperty.m_navPoint.Clear();
		m_aliveData.moveProperty.m_navPoint.AddRange(m_wayPoints);
		m_wayPointChange = true;
		m_reachAllWayPoint = false;
		m_curFindPathID = 0;
		DrawFindPath(m_wayPoints);
		if (m_aliveData is WorldEntityData worldEntityData)
		{
			worldEntityData.PropertyVariable.SetRuntimeData("ContinuousFindPointFailCount", 0);
		}
	}

	private void OnPathFindFail()
	{
		m_SearchIndex--;
		if (m_entity != null && m_entity.GetEntity<AliveEntity>() != null)
		{
			m_entity.GetEntity<AliveEntity>();
			m_findPathState = EFindPathState.Fail;
			m_aliveData.moveProperty.m_navPoint.Clear();
			m_curFindPathID = 0;
			if (m_aliveData is WorldEntityData worldEntityData)
			{
				worldEntityData.PropertyVariable.GetRuntimeValue<int>("ContinuousFindPointFailCount", out var value);
				worldEntityData.PropertyVariable.SetRuntimeData("ContinuousFindPointFailCount", value + 1);
			}
		}
	}

	private bool IsNearPoint(Vector3 a, Vector3 b, float ratio = 1f)
	{
		if (m_entity == null || m_entity.entity == null)
		{
			return false;
		}
		if (!(m_entity.entity.data is AliveData aliveData))
		{
			return false;
		}
		float num = Threshold * ratio;
		if (aliveData.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			return (a - b).sqrMagnitude < num * num;
		}
		return (a - b).ToVector2XZ().sqrMagnitude < num * num;
	}

	private bool CheckWayPointReach()
	{
		if (m_wayPointIdx >= m_wayPointsCopy.Count)
		{
			return false;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		Vector3 b = m_wayPointsCopy.get_Item(m_wayPointIdx);
		while (IsNearPoint(position, b, GetWaypointRatio(m_wayPointIdx)))
		{
			int wayPointIdx = m_wayPointIdx + 1;
			m_wayPointIdx = wayPointIdx;
			if (m_wayPointIdx >= m_wayPointsCopy.Count)
			{
				return false;
			}
			b = m_wayPointsCopy.get_Item(m_wayPointIdx);
		}
		return true;
	}

	private Vector3 GetLastWayPoint()
	{
		if (m_wayPointsCopy.Count == 0)
		{
			return CalculateDestination();
		}
		return m_wayPointsCopy.Last();
	}

	private void StopFindPath()
	{
		if (m_curFindPathID > 0)
		{
			m_curFindPathID = 0;
		}
	}

	public void TriggerFindPath()
	{
		m_curFindPathTime = 0f;
		m_reachAllWayPoint = false;
		m_lockRepathIndex = -1;
	}

	private void DrawDesPosLine(Vector3 desPos, DoMoveState state)
	{
	}

	private void DrawFindPath(List<Vector3> wayPoints)
	{
	}

	private void InitThreshCorrectValue(EntityHandle aliveEntity)
	{
		CapsuleCollider component = aliveEntity.GetEntity<AliveEntity>().transform.gameObject.GetComponent<CapsuleCollider>();
		if ((bool)component)
		{
			Vector3 center = component.center;
			center.y = 0f;
			m_thresholdCorrectValue = center.magnitude + component.radius - 0.6f;
			m_thresholdCorrectValue = Mathf.Max(0f, m_thresholdCorrectValue);
		}
	}

	private void CheckIsStuck(Vector3 curPos)
	{
		if (StuckMaxTime <= 0f || !LogicSetter.StateMachinesCanDo(m_entity.GetEntity<AliveEntity>()))
		{
			return;
		}
		if (m_stuckPassTime <= 0f)
		{
			m_stuckPassTime += m_aliveData.deltaTime;
			m_stuckRecordPos = curPos;
			m_stuckCheckTime = 0f;
			return;
		}
		m_stuckCheckTime += m_aliveData.deltaTime;
		if (!(m_stuckCheckTime < 0.5f))
		{
			m_stuckPassTime += m_stuckCheckTime;
			m_stuckCheckTime = 0f;
			if ((curPos - m_stuckRecordPos).sqrMagnitude > 1f)
			{
				m_stuckPassTime = 0f;
				m_stuckRecordPos = curPos;
			}
		}
	}

	private float GetWaypointRatio(int index)
	{
		index--;
		if (index >= 0 && index < m_wayPointRatioList.Count)
		{
			return m_wayPointRatioList.get_Item(index);
		}
		return 1f;
	}

	private void UpdateNearWaypointThreshold(float speed)
	{
		if (AutoChangeThreshold)
		{
			NearWaypointThresh = Mathf.Max(speed * 0.3f, 0.2f);
		}
	}
}

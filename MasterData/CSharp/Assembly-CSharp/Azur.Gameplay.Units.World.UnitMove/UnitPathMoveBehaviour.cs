using System;
using System.Collections.Generic;
using System.Linq;
using ASkyStreamLoad;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitPathMoveBehaviour : UnitMoveBehaviour
{
	private const float MIN_WAYPOINT_RATIO = 0.2f;

	private bool m_pathAdjust;

	private Action<List<Vector3>> m_onPathFindSuccessCallback;

	private Action m_onPathFindFailCallback;

	private Vector3 m_Destination;

	private float m_Precision;

	private float m_StuckMaxTime;

	private List<Vector3> m_WayPoints = new List<Vector3>();

	private List<Vector3> m_WayPointsCopy = new List<Vector3>();

	private List<float> m_WayPointRatioList = new List<float>();

	private int m_WayPointIdx;

	private float m_CurFindPathTime;

	private bool m_WayPointChange;

	private WorldPathMoveBehavior.EFindPathState m_FindPathState;

	private bool m_ReachAllWayPoint;

	private float m_ThresholdCorrectValue;

	private float m_StuckPassTime;

	private Vector3 m_StuckRecordPos;

	private float m_StuckCheckTime;

	private const float STUCK_MAX_DIS_SQR = 1f;

	private const float STUCK_CHECK_DELTA_TIME = 0.5f;

	private const float PARTIAL_PATH_ARRIVE_RATIO = 3f;

	private Action<List<Vector3>> onPathFindSuccessCallback => m_onPathFindSuccessCallback ?? (m_onPathFindSuccessCallback = OnPathFindSuccess);

	private Action onPathFindFailCallback => m_onPathFindFailCallback ?? (m_onPathFindFailCallback = OnPathFindFail);

	public float Threshold => m_Precision + m_ThresholdCorrectValue;

	public float FindPathInternalTime { get; set; } = 3000f;

	public WorldPathMoveBehavior.EFindPathState FindPathState => m_FindPathState;

	public Vector3 Destination
	{
		get
		{
			return m_Destination;
		}
		set
		{
			m_Destination = value;
		}
	}

	public Vector3 FinalWayPoint
	{
		get
		{
			if (m_WayPoints != null && m_WayPoints.Count > 0)
			{
				return m_WayPoints.get_Item(m_WayPoints.Count - 1);
			}
			return m_Destination;
		}
	}

	protected override void OnInit(VarList varList = null)
	{
		base.OnInit(varList);
		m_Destination = varList.GetV3(2);
		m_Precision = varList.GetFloat(3);
		m_StuckMaxTime = varList.GetFloat(4);
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_ReachAllWayPoint = false;
		m_WayPointIdx = 0;
		m_WayPoints.Clear();
		m_WayPointsCopy.Clear();
		m_WayPointRatioList.Clear();
		m_CurFindPathTime = 0f;
		m_WayPointChange = false;
		m_FindPathState = WorldPathMoveBehavior.EFindPathState.None;
		m_ThresholdCorrectValue = 0f;
		m_StuckPassTime = 0f;
		m_pathAdjust = false;
	}

	protected override void OnUpdate(UnitMoveState moveState, float deltaTime)
	{
		base.OnUpdate(moveState, deltaTime);
		moveState.EndOfPath = m_Destination;
		if (!m_ReachAllWayPoint)
		{
			FindPath();
			if (m_WayPoints == null || m_WayPoints.Count == 0)
			{
				return;
			}
			if (m_WayPointChange)
			{
				m_WayPointsCopy.Clear();
				m_WayPointsCopy.AddRange(m_WayPoints);
				m_WayPointChange = false;
				m_WayPointIdx = 0;
				m_pathAdjust = false;
			}
			if (!CheckWayPointReach())
			{
				if (m_FindPathState == WorldPathMoveBehavior.EFindPathState.Success && !IsNearPoint(FinalWayPoint, m_Destination, 3f))
				{
					OnPathFindFail();
				}
				else if (m_FindPathState != WorldPathMoveBehavior.EFindPathState.Fail)
				{
					m_ReachAllWayPoint = true;
				}
			}
			else
			{
				m_ReachAllWayPoint = false;
				UpdateState(moveState, deltaTime, m_WayPointsCopy.get_Item(m_WayPointIdx));
			}
		}
		else
		{
			UpdateState(moveState, deltaTime, m_Destination);
		}
	}

	public override bool IsFinished()
	{
		if (m_FindPathState == WorldPathMoveBehavior.EFindPathState.Fail)
		{
			return true;
		}
		if (m_ReachAllWayPoint)
		{
			return true;
		}
		Vector3 logicPosition = m_Owner.logicPosition;
		Vector3 destination = m_Destination;
		if (IsNearPoint(logicPosition, destination))
		{
			return true;
		}
		return false;
	}

	private void UpdateState(UnitMoveState state, float deltaTime, Vector3 targetPos)
	{
		Vector3 currentPosition = state.CurrentPosition;
		Vector3 vector = targetPos - currentPosition;
		float magnitude = vector.magnitude;
		if (magnitude <= Mathf.Epsilon)
		{
			state.TargetSpeed = 0f;
			state.TargetDirection = state.CurrentDirection;
			state.TargetVelocity = Vector3.zero;
			DrawDesPosLine(targetPos, state);
			CheckIsStuck(currentPosition, deltaTime);
			return;
		}
		Vector3 vector2 = vector / magnitude;
		float num = 1f;
		if (state.CurrentDirection != Vector3.zero)
		{
			num = Mathf.Clamp(Vector3.Dot(vector2, state.CurrentDirection), 0.1f, 1f);
		}
		float num2 = magnitude * num;
		float num3 = state.TargetSpeed;
		bool flag = false;
		if (deltaTime > Mathf.Epsilon)
		{
			float num4 = magnitude / deltaTime;
			if (num3 > num4)
			{
				num3 = num4;
				flag = true;
			}
		}
		float num5 = num3 * deltaTime;
		if (num2 < Threshold + num5)
		{
			num3 *= GetWaypointRatio(m_WayPointIdx);
		}
		state.TargetSpeed = num3;
		state.TargetDirection = vector2;
		state.TargetVelocity = vector2 * state.TargetSpeed;
		if (flag)
		{
			state.CurrentSpeed = state.TargetSpeed;
			state.CurrentDirection = vector2;
		}
		DrawDesPosLine(targetPos, state);
		CheckIsStuck(currentPosition, deltaTime);
	}

	private void FindPath()
	{
		float num = TimeManager.globalTime - m_CurFindPathTime;
		if (m_CurFindPathTime <= 0f || num * 1000f > FindPathInternalTime)
		{
			m_CurFindPathTime = TimeManager.globalTime;
			Vector3 logicPosition = m_Owner.logicPosition;
			float agentRadius = 0.1f;
			m_FindPathState = WorldPathMoveBehavior.EFindPathState.Finding;
			Vector3 destination = m_Destination;
			PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.Ground;
			if (m_Owner.ObjectType == EWorldObjectType.Npc)
			{
				eTagFlag |= PathFinder.ETagFlag.Road;
			}
			PathFinder.GraphType graphType = PathFinder.GraphType.World;
			NavMeshManager.CalculatePath(logicPosition, destination, onPathFindSuccessCallback, onPathFindFailCallback, agentRadius, 1f, graphType, eTagFlag, BattleManager.IsInKiBoBattle());
		}
	}

	private bool CheckWayPointReach()
	{
		Vector3 logicPosition = m_Owner.logicPosition;
		if (m_WayPointIdx >= m_WayPointsCopy.Count)
		{
			return false;
		}
		Vector3 vector = m_WayPointsCopy.get_Item(m_WayPointIdx);
		while (IsNearPoint(logicPosition, vector, GetWaypointRatio(m_WayPointIdx)) || HasPassedWayPoint(logicPosition, vector))
		{
			int wayPointIdx = m_WayPointIdx + 1;
			m_WayPointIdx = wayPointIdx;
			if (m_WayPointIdx >= m_WayPointsCopy.Count)
			{
				return false;
			}
			Vector3 vector2 = vector;
			vector = m_WayPointsCopy.get_Item(m_WayPointIdx);
			Vector3 normalized = (vector - vector2).toXZ().normalized;
			Vector3 normalized2 = (vector2 - logicPosition).toXZ().normalized;
			GraphLoader graphLoader = PathFinder.Loader.GetGraphLoader(0);
			if (graphLoader != null && graphLoader.Graph != null && graphLoader.Graph.Linecast(logicPosition, vector, null, out var hit) && Vector3.Dot(vector2 - hit.point, normalized) < 0f)
			{
				m_WayPointIdx--;
				m_WayPointsCopy.get_Item(m_WayPointIdx) += Threshold * GetWaypointRatio(m_WayPointIdx) * normalized2;
				if (!m_pathAdjust)
				{
					m_pathAdjust = true;
					m_WayPointsCopy.get_Item(m_WayPointIdx) -= normalized * 0.01f;
				}
				break;
			}
			m_pathAdjust = false;
		}
		return true;
	}

	private bool HasPassedWayPoint(Vector3 curPos, Vector3 wayPoint)
	{
		if (m_WayPointIdx <= 0 || m_WayPointIdx >= m_WayPointsCopy.Count)
		{
			return false;
		}
		Vector3 vector = m_WayPointsCopy.get_Item(m_WayPointIdx - 1);
		Vector2 rhs = (wayPoint - vector).ToVector2XZ();
		if (rhs.sqrMagnitude <= Mathf.Epsilon)
		{
			return false;
		}
		float num = Vector2.Dot((curPos - vector).ToVector2XZ(), rhs.normalized);
		float magnitude = rhs.magnitude;
		if (num <= magnitude)
		{
			return false;
		}
		return Vector2.Dot((wayPoint - curPos).ToVector2XZ(), rhs) < 0f;
	}

	private bool IsNearPoint(Vector3 a, Vector3 b, float ratio = 1f)
	{
		float num = Threshold * ratio;
		return (a - b).ToVector2XZ().sqrMagnitude < num * num;
	}

	private float GetWaypointRatio(int index)
	{
		index--;
		if (index >= 0 && index < m_WayPointRatioList.Count)
		{
			return m_WayPointRatioList.get_Item(index);
		}
		return 1f;
	}

	private void CheckIsStuck(Vector3 curPos, float deltaTime)
	{
		if (m_StuckMaxTime <= 0f || (m_Owner.WorldInstance is WorldEntity aliveEntity && !LogicSetter.StateMachinesCanDo(aliveEntity)))
		{
			return;
		}
		if (m_StuckPassTime <= 0f)
		{
			m_StuckPassTime += deltaTime;
			m_StuckRecordPos = curPos;
			m_StuckCheckTime = 0f;
			return;
		}
		m_StuckCheckTime += deltaTime;
		if (!(m_StuckCheckTime < 0.5f))
		{
			m_StuckPassTime += m_StuckCheckTime;
			m_StuckCheckTime = 0f;
			if ((curPos - m_StuckRecordPos).sqrMagnitude > 1f)
			{
				m_StuckPassTime = 0f;
				m_StuckRecordPos = curPos;
			}
		}
	}

	public void TriggerFindPath()
	{
		m_CurFindPathTime = 0f;
		m_ReachAllWayPoint = false;
	}

	public bool IsInStuck()
	{
		if (m_StuckMaxTime > 0f)
		{
			return m_StuckPassTime > m_StuckMaxTime;
		}
		return false;
	}

	private void OnPathFindSuccess(List<Vector3> path)
	{
		if (m_Owner == null)
		{
			return;
		}
		m_FindPathState = WorldPathMoveBehavior.EFindPathState.Success;
		m_WayPoints.Clear();
		m_WayPointRatioList.Clear();
		if (path.Count > 0)
		{
			int num = PathHelper.DetermineStartIndex(path, m_Owner.logicPosition, m_Owner.logicRotation * Vector3.forward);
			Vector3 vector = path.get_Item(num);
			Vector3 vector2 = Vector3.zero;
			m_WayPoints.Add(vector);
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
					if (num3 < 0f)
					{
						vector3 += (vector2 - normalized) * 0.1f;
					}
					m_WayPoints.Add(vector3);
					float value = MathHelper.Remap(num3, 0f, 0.6f, 0.6f, 1f);
					m_WayPointRatioList.Add(Mathf.Clamp(value, 0.2f, 1f));
					vector2 = normalized;
					vector = vector3;
					num2 = 0f;
				}
			}
			if (path.Count > 1)
			{
				m_WayPoints.Add(path.Last());
			}
		}
		m_WayPointChange = true;
		m_ReachAllWayPoint = false;
		m_pathAdjust = false;
		DrawFindPath(m_WayPoints);
	}

	private void OnPathFindFail()
	{
		m_FindPathState = WorldPathMoveBehavior.EFindPathState.Fail;
	}

	private void DrawDesPosLine(Vector3 desPos, UnitMoveState state)
	{
	}

	private void DrawFindPath(List<Vector3> wayPoints)
	{
	}
}

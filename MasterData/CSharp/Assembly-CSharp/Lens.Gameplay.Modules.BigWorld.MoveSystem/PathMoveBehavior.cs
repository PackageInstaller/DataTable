using System;
using System.Collections.Generic;
using AstarPathfindingProject.MjPatch;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class PathMoveBehavior : MoveBehavior
{
	private enum FindPathState
	{
		none,
		finding,
		succ,
		fail
	}

	private Vector3 destination;

	private Vector3 followEntityRight = Vector3.zero;

	private AliveData m_aliveData;

	private float nearWaypointThresh = 0.1f;

	private float offest;

	private float offsetAngle;

	private Vector3 m_lastRecordedPos;

	private float m_lastMoveTime;

	private const float StuckDistThresholdSqr = 0.0001f;

	private List<Vector3> wayPoints = new List<Vector3>();

	private int wayPointIdx;

	private float curFindPathTime;

	private bool wayPointChange;

	private FindPathState findPathState;

	private int findPathId = -2;

	private bool onlyFindPathOnce;

	private Action<List<Vector3>> _onPathFinded;

	private Action _onPathFindFail;

	private AvoidanceCircle[] _lastAvoidanceCircles;

	private float _lastArrivalRadius;

	public Vector3 NavStarPos;

	public Vector3 NavEndPos;

	private List<Vector3> wayPointsCopy = new List<Vector3>();

	private bool reachAllWayPoint;

	public Vector3 Destination
	{
		get
		{
			return destination;
		}
		set
		{
			destination = value;
		}
	}

	public Vector3 FollowEntityRight
	{
		get
		{
			return followEntityRight;
		}
		set
		{
			followEntityRight = value;
		}
	}

	public float NearWaypointThresh
	{
		get
		{
			return nearWaypointThresh;
		}
		set
		{
			nearWaypointThresh = value;
		}
	}

	public float Offest
	{
		get
		{
			return offest;
		}
		set
		{
			offest = value;
		}
	}

	public float OffsetAngle
	{
		get
		{
			return offsetAngle;
		}
		set
		{
			offsetAngle = value;
		}
	}

	public bool IsFindPath { get; set; }

	public bool IsFindPathFailUseStarEnd { get; set; } = true;

	public float FindPathInternalTime { get; set; }

	public float TargetEntityRadius { get; set; }

	public bool IsDrawPath { get; set; }

	public bool UseStuckBasedRepath { get; set; }

	public float StuckTimeThreshold { get; set; } = 500f;

	private static bool ShowWayPoint => false;

	public bool IsPreciseMove { get; set; }

	public float DisNear { get; set; } = 1.5f;

	public override void OnReset()
	{
		followEntityRight = Vector3.zero;
		offest = 0f;
		offsetAngle = 0f;
		IsFindPath = false;
		FindPathInternalTime = 0f;
		TargetEntityRadius = 0f;
		if (findPathId >= 0)
		{
			NavMeshManager.StopFind(findPathId);
			findPathId = -2;
		}
		wayPointIdx = 0;
		wayPoints.Clear();
		reachAllWayPoint = false;
		curFindPathTime = 0f;
		wayPointChange = false;
		findPathState = FindPathState.none;
		IsDrawPath = false;
		UseStuckBasedRepath = false;
		StuckTimeThreshold = 500f;
		m_lastRecordedPos = Vector3.zero;
		m_lastMoveTime = 0f;
		IsPreciseMove = false;
		DisNear = 1.5f;
		m_aliveData = null;
		_onPathFinded = null;
		_onPathFindFail = null;
		_lastAvoidanceCircles = null;
		_lastArrivalRadius = 0f;
		base.OnReset();
	}

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		m_aliveData = entity.entity.data as AliveData;
		Priority = 1;
		_onPathFinded = onPathFinded;
		_onPathFindFail = onPathFindFail;
	}

	public override void OnStart()
	{
		base.OnStart();
		FindPath();
	}

	public override void Decorate(DoMoveState state)
	{
		state.FsmStateType = EFsmStateType.Run;
		if (IsFindPath && !reachAllWayPoint)
		{
			FindPath();
			if (wayPoints == null || wayPoints.Count == 0)
			{
				return;
			}
			if (wayPointChange)
			{
				wayPointsCopy.Clear();
				wayPointsCopy.AddRange(wayPoints);
				wayPointChange = false;
				wayPointIdx = 0;
			}
			if (IsPreciseMove)
			{
				if (!checkWayPointReachPrecise())
				{
					reachAllWayPoint = true;
					return;
				}
			}
			else if (!checkWayPointReach())
			{
				reachAllWayPoint = true;
				return;
			}
			reachAllWayPoint = false;
			base.Decorate(state);
			Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
			Vector3 vector = wayPointsCopy.get_Item(wayPointIdx) - position;
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
			{
				vector.y = 0f;
			}
			vector.Normalize();
			state.TargetDirection = vector;
			state.TargetVelocity = vector * state.TargetSpeed;
		}
		else
		{
			if (IsFindPath && UseStuckBasedRepath)
			{
				FindPath();
			}
			base.Decorate(state);
			Vector3 position2 = m_entity.GetEntity<AliveEntity>().data.transform.position;
			Vector3 vector2 = CalOffsetDestination(position2, destination) - position2;
			if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
			{
				vector2.y = 0f;
			}
			vector2.Normalize();
			state.TargetDirection = vector2;
			state.TargetVelocity = vector2 * state.TargetSpeed;
		}
	}

	private Vector3 CalOffsetDestination(Vector3 start, Vector3 end)
	{
		if (offsetAngle != 0f)
		{
			Vector3 zero = Vector3.zero;
			Vector3 normalized = (start - end).normalized;
			if (Vector3.Dot(followEntityRight.toXZ(), normalized.toXZ()) >= 0f)
			{
				Vector3 vector = Quaternion.Euler(0f, 0f - offsetAngle, 0f) * followEntityRight.toXZ() * offest;
				return end + vector;
			}
			Vector3 vector2 = Quaternion.Euler(0f, offsetAngle, 0f) * -followEntityRight.toXZ() * offest;
			return end + vector2;
		}
		if (Vector3.Distance(start, end) > offest)
		{
			Vector3 normalized2 = (start - end).normalized;
			return end + normalized2 * offest;
		}
		return start;
	}

	private bool IsNearPoint(Vector3 a, Vector3 b)
	{
		return (a - b).ToVector2XZ().sqrMagnitude < nearWaypointThresh * nearWaypointThresh;
	}

	private bool CheckStuck()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 position = entity.data.transform.position;
		_ = m_lastRecordedPos;
		float sqrMagnitude = (position - m_lastRecordedPos).ToVector2XZ().sqrMagnitude;
		float num = (float)entity.data.moveProperty.CurMoveSpeed * StuckTimeThreshold / 1000f * 0.5f;
		float num2 = num * num;
		if (sqrMagnitude > num2)
		{
			m_lastRecordedPos = position;
			m_lastMoveTime = Time.realtimeSinceStartup;
		}
		return (Time.realtimeSinceStartup - m_lastMoveTime) * 1000f > StuckTimeThreshold;
	}

	private void navMeshFindPath()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 position = entity.data.transform.position;
		Vector3 vector = CalOffsetDestination(position, destination);
		float radius = entity.characterMovement.radius;
		float num = entity.data.characterControlProperty.MinSwimmingDepth();
		float num2 = Time.realtimeSinceStartup - curFindPathTime;
		bool flag = false;
		if (curFindPathTime <= 0f)
		{
			flag = true;
		}
		else if (UseStuckBasedRepath)
		{
			flag = CheckStuck();
		}
		else if (!onlyFindPathOnce && num2 * 1000f > FindPathInternalTime)
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		NavStarPos = position;
		NavEndPos = vector;
		curFindPathTime = Time.realtimeSinceStartup;
		findPathState = FindPathState.finding;
		if (BattleManager.IsInKiBoBattle())
		{
			if (entity.data.aiProperty.isOpenNavmeshCut)
			{
				position += entity.data.transform.forward * radius;
				NavStarPos = position;
			}
			AvoidanceCircle[] array = KiboPathMoveBehavior.CollectAvoidanceCircles(entity, 0.3f);
			float num3 = radius + TargetEntityRadius;
			_lastAvoidanceCircles = array;
			_lastArrivalRadius = num3;
			findPathId = NavMeshManager.CalculatePath(new PathFinder.PathFindingParam
			{
				Start = position,
				End = vector,
				OnPathFound = _onPathFinded,
				OnPathNotFind = _onPathFindFail,
				Radius = radius,
				WadeDepth = num,
				GraphType = PathFinder.GraphType.Kibo,
				Tag = PathFinder.ETagFlag.Ground,
				OptimizedPath = true,
				ArrivalRadius = num3,
				AvoidanceCircles = array,
				CalculatePartial = true
			});
		}
		else if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			findPathId = NavMeshManager.CalculatePath(position, vector, _onPathFinded, _onPathFindFail, radius, 1f, PathFinder.GraphType.Air);
		}
		else
		{
			PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
			if (entity.data.controlProperty.CanGround)
			{
				eTagFlag |= PathFinder.ETagFlag.Ground;
			}
			if (entity.data.controlProperty.CanWaterSurface)
			{
				eTagFlag |= PathFinder.ETagFlag.Water;
			}
			findPathId = NavMeshManager.CalculatePath(position, vector, _onPathFinded, _onPathFindFail, radius, num, PathFinder.GraphType.World, eTagFlag, optimizedPath: false);
		}
	}

	private void TrimBehindWaypoints(List<Vector3> path)
	{
		if (path.Count <= 1)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 position = entity.data.transform.position;
		Vector3 forward = entity.data.transform.forward;
		forward.y = 0f;
		float num = entity.characterMovement.radius * entity.characterMovement.radius;
		int num2 = 0;
		for (int i = 0; i < path.Count - 1; i++)
		{
			Vector3 rhs = path.get_Item(i) - position;
			rhs.y = 0f;
			if (!(Vector3.Dot(forward, rhs) <= 0f) && !(rhs.sqrMagnitude <= num))
			{
				break;
			}
			num2++;
		}
		if (num2 > 0)
		{
			path.RemoveRange(0, num2);
		}
	}

	private void onPathFinded(List<Vector3> path)
	{
		if (findPathId == -2)
		{
			return;
		}
		if (UseStuckBasedRepath)
		{
			m_lastMoveTime = Time.realtimeSinceStartup;
		}
		findPathState = FindPathState.succ;
		wayPoints.Clear();
		if (UseStuckBasedRepath)
		{
			TrimBehindWaypoints(path);
		}
		wayPoints.AddRange(path);
		wayPointChange = true;
		reachAllWayPoint = false;
		if (IsDrawPath || ShowWayPoint)
		{
			float num = 2f;
			for (int i = 0; i < wayPoints.Count; i++)
			{
				int value = i + 1;
				value = Mathf.Clamp(value, 0, wayPoints.Count - 1);
				Vector3 vector = wayPoints.get_Item(i);
				vector.y += 0.3f;
				Vector3 lineEnd = wayPoints.get_Item(value);
				lineEnd.y += 0.3f;
				VisualizeDebugManager.DrawCircle(vector, Quaternion.identity, 0.2f, 24, Color.yellow, num);
				VisualizeDebugManager.DrawLine(vector, lineEnd, Color.yellow, num);
			}
			DrawAvoidanceAndArrival(num);
		}
	}

	private bool checkWayPointReach()
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		Vector3 vector = wayPointsCopy.get_Item(wayPointIdx);
		float num = 0f;
		num = ((m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.WaterSurface && (!(m_entity.GetEntity<AliveEntity>().data is PetData petData) || !petData.IsFloatGun())) ? Vector3.Distance(position, vector) : Vector3.Distance(position.toXZ(), vector.toXZ()));
		if (num < DisNear)
		{
			int num2 = wayPointIdx + 1;
			wayPointIdx = num2;
			if (wayPointIdx >= wayPointsCopy.Count)
			{
				return false;
			}
		}
		return true;
	}

	private bool checkWayPointReachPrecise()
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		float num = float.PositiveInfinity;
		float num2 = 0f;
		int num3 = 0;
		for (int i = 0; i < wayPointsCopy.Count - 1; i++)
		{
			float num4 = ClosestPointOnLineFactor(wayPointsCopy.get_Item(i), wayPointsCopy.get_Item(i + 1), position);
			Vector3 vector = Vector3.Lerp(wayPointsCopy.get_Item(i), wayPointsCopy.get_Item(i + 1), num4);
			float sqrMagnitude = (position - vector).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				num2 = num4;
				num3 = i;
			}
		}
		if (num2 <= 0f)
		{
			wayPointIdx = num3;
			if (Vector3.Angle(m_entity.GetEntity<AliveEntity>().transform.forward, wayPointsCopy.get_Item(wayPointIdx) - position) > 30f)
			{
				wayPointIdx = num3 + 1;
			}
		}
		else if (0f < num2 && num2 < 1f)
		{
			wayPointIdx = num3 + 1;
		}
		else
		{
			wayPointIdx = num3 + 2;
		}
		while (wayPointIdx <= wayPointsCopy.Count - 2 && (wayPointsCopy.get_Item(wayPointIdx).ToVector2XZ() - position.ToVector2XZ()).sqrMagnitude <= 0.01f)
		{
			wayPointIdx++;
		}
		return wayPointIdx < wayPointsCopy.Count;
	}

	public float ClosestPointOnLineFactor(Vector3 lineStart, Vector3 lineEnd, Vector3 point)
	{
		Vector3 rhs = lineEnd - lineStart;
		float sqrMagnitude = rhs.sqrMagnitude;
		if (sqrMagnitude <= 1E-06f)
		{
			return 0f;
		}
		return Vector3.Dot(point - lineStart, rhs) / sqrMagnitude;
	}

	private void onPathFindFail()
	{
		if (findPathId != -2)
		{
			_ = m_aliveData;
		}
		if (!IsFindPathFailUseStarEnd)
		{
			findPathId = -1;
			findPathState = FindPathState.fail;
		}
		else
		{
			if (findPathId == -2)
			{
				return;
			}
			if (UseStuckBasedRepath)
			{
				m_lastMoveTime = Time.realtimeSinceStartup;
			}
			findPathState = FindPathState.succ;
			wayPoints.Clear();
			wayPoints.Add(NavStarPos);
			wayPoints.Add(NavEndPos);
			wayPointChange = true;
			reachAllWayPoint = false;
			if (IsDrawPath || ShowWayPoint)
			{
				for (int i = 0; i < wayPoints.Count; i++)
				{
					int value = i + 1;
					value = Mathf.Clamp(value, 0, wayPoints.Count - 1);
					VisualizeDebugManager.DrawCircle(wayPoints.get_Item(i), Quaternion.identity, 0.2f, 24, Color.yellow, 1f);
					VisualizeDebugManager.DrawLine(wayPoints.get_Item(i), wayPoints.get_Item(value), Color.yellow, 1f);
				}
				DrawAvoidanceAndArrival(1f);
			}
		}
	}

	private void FindPath()
	{
		if (IsFindPath)
		{
			navMeshFindPath();
		}
	}

	public override bool IsFinished()
	{
		bool result = base.IsFinished();
		if (IsFindPath && findPathState == FindPathState.fail)
		{
			result = true;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 end = destination;
		end = CalOffsetDestination(position, end);
		if (IsNearPoint(position, end))
		{
			result = true;
		}
		return result;
	}

	public void ChangeDestination(Vector3 dest)
	{
		if (!(destination == dest))
		{
			destination = dest;
			OnStart();
		}
	}

	private void DrawAvoidanceAndArrival(float duration)
	{
		if (_lastAvoidanceCircles != null)
		{
			for (int i = 0; i < _lastAvoidanceCircles.Length; i++)
			{
				AvoidanceCircle avoidanceCircle = _lastAvoidanceCircles[i];
				Vector3 position = avoidanceCircle.Position;
				position.y += 0.2f;
				VisualizeDebugManager.DrawCircle(position, Quaternion.identity, avoidanceCircle.Radius, 24, Color.red, duration);
			}
		}
		if (_lastArrivalRadius > 0f)
		{
			Vector3 center = destination;
			center.y += 0.2f;
			VisualizeDebugManager.DrawCircle(center, Quaternion.identity, _lastArrivalRadius, 32, Color.cyan, duration);
		}
	}

	public int GetWayPointIdx()
	{
		return wayPointIdx;
	}

	public Vector3 GetWayPoint()
	{
		if (wayPointIdx >= wayPoints.Count)
		{
			return destination;
		}
		return wayPoints.get_Item(wayPointIdx);
	}
}

using System;
using System.Collections.Generic;
using AstarPathfindingProject.MjPatch;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class KiboPathMoveBehavior : MoveBehavior
{
	private enum FindPathState
	{
		none,
		finding,
		succ,
		fail
	}

	private Vector3 destination;

	private AliveData m_aliveData;

	private float nearWaypointThresh = 0.1f;

	private Vector3 m_lastRecordedPos;

	private float m_lastMoveTime;

	private const float StuckDistThresholdSqr = 0.0001f;

	private List<Vector3> wayPoints = new List<Vector3>();

	private int wayPointIdx;

	private float curFindPathTime;

	private bool wayPointChange;

	private FindPathState findPathState;

	private int findPathId = -1;

	private float flatTime;

	private Action<List<Vector3>> _onPathFinded;

	private Action<string> _onPathFindFail;

	private AvoidanceCircle[] _lastAvoidanceCircles;

	private float _lastArrivalRadius;

	private float disNear = 1.5f;

	private List<Vector3> wayPointsCopy = new List<Vector3>();

	private bool reachAllWayPoint;

	private static readonly List<EntityHandle> _tempKiboList = new List<EntityHandle>();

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

	public Vector3 SegementDir { get; set; }

	public KiboMove.MoveActionType MoveActionType { get; set; }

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

	public bool IsFindPath { get; set; }

	public float FindPathInternalTime { get; set; }

	public float TargetEntityRadius { get; set; }

	public bool IsDrawPath { get; set; }

	public bool UseStuckBasedRepath { get; set; }

	public float StuckTimeThreshold { get; set; } = 500f;

	private static bool ShowWayPoint => false;

	public override void OnReset()
	{
		IsFindPath = false;
		FindPathInternalTime = 0f;
		if (findPathId != -1)
		{
			NavMeshManager.StopFind(findPathId);
			findPathId = -1;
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
		flatTime = float.MaxValue;
		m_aliveData = null;
		_onPathFinded = null;
		_onPathFindFail = null;
		_lastAvoidanceCircles = null;
		_lastArrivalRadius = 0f;
		TargetEntityRadius = 0f;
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
		if (MoveActionType == KiboMove.MoveActionType.EngageForward)
		{
			state.FsmStateType = EFsmStateType.Engage;
		}
		if (IsFindPath && !reachAllWayPoint)
		{
			FindPath();
			if (wayPoints != null && wayPoints.Count != 0)
			{
				if (wayPointChange)
				{
					wayPointsCopy.Clear();
					wayPointsCopy.AddRange(wayPoints);
					wayPointChange = false;
					wayPointIdx = 0;
				}
				if (!checkWayPointReach())
				{
					reachAllWayPoint = true;
					return;
				}
				reachAllWayPoint = false;
				base.Decorate(state);
				Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
				Vector3 vector = wayPointsCopy.get_Item(wayPointIdx) - position;
				vector.y = 0f;
				vector.Normalize();
				state.TargetDirection = vector;
				state.TargetVelocity = vector * state.TargetSpeed;
			}
		}
		else
		{
			if (IsFindPath && UseStuckBasedRepath)
			{
				FindPath();
			}
			base.Decorate(state);
			Vector3 position2 = m_entity.GetEntity<AliveEntity>().data.transform.position;
			Vector3 vector2 = destination - position2;
			vector2.y = 0f;
			vector2.Normalize();
			state.TargetDirection = vector2;
			state.TargetVelocity = vector2 * state.TargetSpeed;
		}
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
			m_lastMoveTime = TimeManager.globalTime;
		}
		return (TimeManager.globalTime - m_lastMoveTime) * 1000f > StuckTimeThreshold;
	}

	private void navMeshFindPath()
	{
		if (curFindPathTime <= 0f || ((!UseStuckBasedRepath) ? ((TimeManager.globalTime - curFindPathTime) * 1000f > FindPathInternalTime) : CheckStuck()))
		{
			curFindPathTime = TimeManager.globalTime;
			findPathState = FindPathState.finding;
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			Vector3 position = entity.data.transform.position;
			float radius = entity.characterMovement.radius;
			float wadeDepth = entity.data.characterControlProperty.MinSwimmingDepth();
			if (entity.data.aiProperty.isOpenNavmeshCut)
			{
				position += entity.data.transform.forward * radius;
			}
			AvoidanceCircle[] array = CollectAvoidanceCircles(entity, 0.3f);
			float num = radius + TargetEntityRadius;
			_lastAvoidanceCircles = array;
			_lastArrivalRadius = num;
			PathFinder.GraphType graphType = PathFinder.GraphType.Kibo;
			findPathId = NavMeshManager.CalculatePath(new PathFinder.PathFindingParam
			{
				Start = position,
				End = destination,
				OnPathFound = _onPathFinded,
				OnPathNotFindWithReason = _onPathFindFail,
				Radius = radius,
				WadeDepth = wadeDepth,
				GraphType = graphType,
				Tag = PathFinder.ETagFlag.Ground,
				OptimizedPath = true,
				ArrivalRadius = num,
				AvoidanceCircles = array,
				CalculatePartial = true
			});
			flatTime = Time.realtimeSinceStartup;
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
		if (IsDrawPath || ShowWayPoint)
		{
			int num = 2;
			for (int i = 0; i < path.Count; i++)
			{
				int value = i + 1;
				value = Mathf.Clamp(value, 0, path.Count - 1);
				Vector3 vector = path.get_Item(i);
				vector.y += 0.3f;
				Vector3 lineEnd = path.get_Item(value);
				lineEnd.y += 0.3f;
				VisualizeDebugManager.DrawCircle(vector, Quaternion.identity, 0.15f, 24, Color.yellow, num);
				VisualizeDebugManager.DrawLine(vector, lineEnd, Color.yellow, num);
			}
			DrawAvoidanceAndArrival(num);
		}
		if (!(Time.realtimeSinceStartup - flatTime < 0f) && findPathId != -1)
		{
			if (UseStuckBasedRepath)
			{
				m_lastMoveTime = TimeManager.globalTime;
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
		}
	}

	private bool checkWayPointReach()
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
		while (wayPointIdx <= wayPointsCopy.Count - 2 && (wayPointsCopy.get_Item(wayPointIdx).ToVector2XZ() - position.ToVector2XZ()).sqrMagnitude <= 4f)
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

	public float LineCircleIntersectionFactor(Vector3 circleCenter, Vector3 linePoint1, Vector3 linePoint2, float radius)
	{
		Vector3 rhs = Normalize(linePoint2 - linePoint1, out var magnitude);
		Vector3 lhs = linePoint1 - circleCenter;
		float num = Vector3.Dot(lhs, rhs);
		float num2 = num * num - (lhs.sqrMagnitude - radius * radius);
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		float num3 = 0f - num + Mathf.Sqrt(num2);
		if (!(magnitude > 1E-05f))
		{
			return 1f;
		}
		return num3 / magnitude;
	}

	public Vector3 Normalize(Vector3 v, out float magnitude)
	{
		magnitude = v.magnitude;
		if (magnitude > 1E-05f)
		{
			return v / magnitude;
		}
		return Vector3.zero;
	}

	private void onPathFindFail(string reason)
	{
		if (m_aliveData != null)
		{
			findPathId = -1;
			findPathState = FindPathState.fail;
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
		Vector3 vector = destination;
		if (IsNearPoint(position, vector))
		{
			result = true;
		}
		if (SegementDir != Vector3.zero)
		{
			Vector3 vec = position - vector;
			if (Vector3.Dot(SegementDir.toXZ(), vec.toXZ()) > 0f)
			{
				result = true;
			}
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

	internal static AvoidanceCircle[] CollectAvoidanceCircles(AliveEntity self, float margin = 0f)
	{
		_tempKiboList.Clear();
		EntityManager.GetKiBoList(_tempKiboList);
		AvoidanceCircle[] array = null;
		int num = 0;
		for (int i = 0; i < _tempKiboList.Count; i++)
		{
			KiBoVersusBaseEntity entity = _tempKiboList.get_Item(i).GetEntity<KiBoVersusBaseEntity>();
			if (entity != null && entity.data.entityId != self.data.entityId && entity.data.kiBoCardProperty.state == KiBoCardProperty.State.Battle)
			{
				float radius = entity.characterMovement.radius + margin;
				if (array == null)
				{
					array = new AvoidanceCircle[_tempKiboList.Count];
				}
				array[num++] = new AvoidanceCircle
				{
					Position = entity.LogicPosition,
					Radius = radius
				};
			}
		}
		_tempKiboList.Clear();
		if (array != null && num < array.Length)
		{
			Array.Resize(ref array, num);
		}
		return array;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class NavMeshAgent
{
	public static bool isUpdate = true;

	public EntityHandle entity;

	public bool autoBraking;

	public bool hasPath;

	public bool enable;

	private const float reachLimit = 0.1f;

	private const float CalculatedPathStuckProgressDistance = 0.05f;

	private const float CalculatedPathStuckTimeout = 1f;

	public float remainingDistanceLimit;

	public float remainingDistance;

	public float stoppingDistance;

	public float angularSpeed;

	private List<GameObject> _allPathPoints = new List<GameObject>();

	[SerializeField]
	private float m_speed = 3.5f;

	public float acceleration;

	public Vector3 velocity;

	public Vector3 nextPosition;

	public float radius;

	public float height;

	public bool isStopped;

	public Vector3 desiredVelocity;

	public bool updatePosition;

	public bool updateRotation;

	public bool updateUpAxis;

	public bool pathPending;

	private Vector3 m_nextPathPoint;

	private Vector3 m_destination;

	private float m_smoothTime;

	private Action startAction;

	private Action arriveAction;

	private Action stopAction;

	private Action failAction;

	private Action stuckAction;

	public bool isWalk;

	public bool isFindingPath;

	public Action<int> stopCall;

	private List<Vector3> m_path = new List<Vector3>();

	private int m_currentIndex;

	private float m_currentPathDistance;

	private float m_currentAgentPathDistance;

	private List<float> m_movementList = new List<float>();

	private Action<List<Vector3>> onPathFinded;

	private Action<List<Vector3>> onAutoRunPathsFinded;

	private Action onPathFindFail;

	private bool m_followingCalculatedPath;

	private bool m_followCalculatedPathIgnoreY;

	private Action<ECalculatedPathEndReason> m_calculatedPathEnded;

	private float m_calculatedPathProgressDistance;

	private float m_calculatedPathNoProgressTime;

	private Vector3 m_lastDestination;

	private LayerMask m_colliderLayerMask;

	public float m_colliderRayStartHeight = 0.5f;

	public float m_colliderRayDistance = 2f;

	private Vector3 m_lastPosition;

	private float _desireSpeed;

	private RaycastHit[] _hitInfos = new RaycastHit[10];

	private List<Vector3> _realPath = new List<Vector3>();

	private int _endIndex;

	public float speed
	{
		get
		{
			return m_speed;
		}
		set
		{
			if (value == 0f)
			{
				value = 3.5f;
			}
			m_speed = value;
		}
	}

	public Vector3 nextPathPoint
	{
		get
		{
			return m_nextPathPoint;
		}
		set
		{
			m_nextPathPoint = value;
		}
	}

	public Vector3 destination
	{
		get
		{
			return m_destination;
		}
		set
		{
			m_destination = value;
		}
	}

	public List<Vector3> path => m_path;

	public bool InPathing
	{
		get
		{
			if (!isStopped)
			{
				return hasPath;
			}
			return false;
		}
	}

	public void Init(EntityHandle aliveEntity)
	{
		entity = aliveEntity;
		onPathFinded = OnPathFind;
		onAutoRunPathsFinded = OnAutoRunPathsFind;
		onPathFindFail = OnPathFindFail;
		m_colliderLayerMask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Terrain"));
		AliveEntity aliveEntity2 = entity.GetEntity<AliveEntity>();
		m_lastPosition = aliveEntity2.transform.position;
	}

	public void OnEnable()
	{
		if (updatePosition)
		{
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			if (aliveEntity != null && NavMeshManager.SamplePosition(aliveEntity.transform.position, out var nearest))
			{
				nearest = FixPositionWithCollider(nearest, m_colliderRayStartHeight, m_colliderRayDistance);
				aliveEntity.SafeSetPosition(nearest);
			}
		}
	}

	public void SetDesireSpeed(float dSpeed)
	{
		_desireSpeed = dSpeed;
	}

	public void OnUpdate()
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null || !enable || !isUpdate || isStopped || !hasPath)
		{
			return;
		}
		if (m_movementList.Count > 5)
		{
			float num = 0f;
			for (int i = 0; i < 5; i++)
			{
				num += m_movementList.get_Item(m_movementList.Count - 1 - i);
			}
			if (num < 0.05f)
			{
				if (m_followingCalculatedPath)
				{
					EndCalculatedPath(ECalculatedPathEndReason.Stuck);
				}
				else
				{
					StopPathing();
				}
				return;
			}
		}
		Vector3 targetPosition = path.get_Item(m_currentIndex);
		m_nextPathPoint = FixPositionWithCollider(targetPosition, m_colliderRayStartHeight, m_colliderRayDistance);
		if (m_followingCalculatedPath && m_followCalculatedPathIgnoreY)
		{
			m_nextPathPoint.y = aliveEntity.transform.position.y;
		}
		float num2 = CalculatePathDistance(aliveEntity.transform.position, m_nextPathPoint);
		m_smoothTime = num2 / speed;
		Vector3 vector = Vector3.SmoothDamp(aliveEntity.transform.position, m_nextPathPoint, ref desiredVelocity, m_smoothTime);
		bool flag = NavmeshHelper.SamplePosition(vector, out var nearest);
		DrawDesPosLine(vector, Color.magenta);
		DrawFindPath(path);
		if (flag)
		{
			if ((nearest - m_nextPathPoint).sqrMagnitude >= num2 * num2)
			{
				vector = FixPositionWithCollider(vector, m_colliderRayStartHeight, m_colliderRayDistance);
			}
			else
			{
				nearest = FixPositionWithCollider(nearest, m_colliderRayStartHeight, m_colliderRayDistance);
			}
		}
		else
		{
			vector = FixPositionWithCollider(vector, m_colliderRayStartHeight, m_colliderRayDistance);
		}
		remainingDistance = CalculatePathDistance(aliveEntity.transform.position, m_nextPathPoint);
		float num3 = CalculatePathDistance(m_lastPosition, aliveEntity.transform.position);
		m_currentAgentPathDistance += num3;
		bool flag2 = remainingDistance <= remainingDistanceLimit;
		bool flag3 = m_currentAgentPathDistance > m_currentPathDistance && (!m_followingCalculatedPath || m_currentIndex < path.Count - 1);
		if (flag2 | flag3)
		{
			remainingDistance = 0f;
			m_currentIndex++;
			m_currentAgentPathDistance = 0f;
			if (m_currentIndex >= path.Count)
			{
				if (m_followingCalculatedPath)
				{
					EndCalculatedPath(ECalculatedPathEndReason.Arrived);
					return;
				}
				StopPathing();
			}
			else
			{
				m_currentPathDistance = CalculatePathDistance(path.get_Item(m_currentIndex), m_nextPathPoint);
				Vector3 lhs = path.get_Item(m_currentIndex) - m_nextPathPoint;
				lhs.Normalize();
				Vector3 normalized = desiredVelocity.normalized;
				if ((double)Vector3.Dot(lhs, normalized) < 0.5)
				{
					desiredVelocity = Vector3.zero;
				}
			}
		}
		m_lastPosition = aliveEntity.transform.position;
		if (m_followingCalculatedPath)
		{
			m_calculatedPathProgressDistance += num3;
			if (m_calculatedPathProgressDistance >= 0.05f)
			{
				m_calculatedPathProgressDistance = 0f;
				m_calculatedPathNoProgressTime = 0f;
				return;
			}
			m_calculatedPathNoProgressTime += Mathf.Max(0f, Time.deltaTime);
			if (m_calculatedPathNoProgressTime >= 1f)
			{
				EndCalculatedPath(ECalculatedPathEndReason.Stuck);
			}
		}
		else
		{
			m_movementList.Add(num3);
		}
	}

	private void OnDestroy()
	{
		onPathFinded = null;
		onPathFindFail = null;
	}

	private void SetDestination(Vector3 position, Action callback)
	{
		arriveAction = callback;
		hasPath = true;
		isStopped = false;
		m_nextPathPoint = position;
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		m_smoothTime = Vector3.Distance(aliveEntity.transform.position, m_nextPathPoint) / speed;
	}

	public void SetDestinationWithNavMesh(Vector3 position, Action onStartMove, Action arrive, Action stop = null, Action failed = null, Action onStuck = null, float reachDis = 0.1f)
	{
		CancelCalculatedPath();
		if (onPathFinded == null)
		{
			stop?.Invoke();
			return;
		}
		if (InPathing)
		{
			m_lastDestination = path.get_Item(path.Count - 1);
		}
		else
		{
			m_lastDestination = Vector3.zero;
		}
		destination = position;
		if (hasPath)
		{
			stopAction?.Invoke();
		}
		remainingDistanceLimit = reachDis;
		isFindingPath = true;
		arriveAction = arrive;
		startAction = onStartMove;
		stopAction = stop;
		failAction = failed;
		stuckAction = onStuck;
		NavMeshManager.CalculatePath(entity.GetEntity<AliveEntity>().transform.position, position, onPathFinded, onPathFindFail, 0f, 1f, BattleManager.IsInKiBoBattle() ? PathFinder.GraphType.Kibo : PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, BattleManager.IsInKiBoBattle(), 0f, failed == null);
	}

	public void SetDestinationWithNavMeshAutoRun(List<Vector3> wayPoints, Action onStartMove, Action arrive, Action stopAction = null)
	{
		CancelCalculatedPath();
		if (onAutoRunPathsFinded == null)
		{
			stopAction?.Invoke();
			return;
		}
		if (InPathing)
		{
			m_lastDestination = path.get_Item(path.Count - 1);
		}
		else
		{
			m_lastDestination = Vector3.zero;
		}
		destination = wayPoints.Last();
		if (hasPath)
		{
			this.stopAction?.Invoke();
		}
		isFindingPath = true;
		arriveAction = arrive;
		startAction = onStartMove;
		this.stopAction = stopAction;
		onAutoRunPathsFinded?.Invoke(wayPoints);
	}

	private Vector3 FixPositionWithCollider(Vector3 targetPosition, float halfHeight, float distance)
	{
		if (Physics.Raycast(new Ray(targetPosition + halfHeight * Vector3.up, Vector3.down), out var hitInfo, distance, m_colliderLayerMask) && Vector3.Dot(hitInfo.normal, Vector3.up) > 0.7f)
		{
			return hitInfo.point;
		}
		return targetPosition;
	}

	public void StopPathing(bool isInvoke = true, bool isStuck = false)
	{
		if (m_followingCalculatedPath)
		{
			EndCalculatedPath(ECalculatedPathEndReason.Canceled);
			return;
		}
		isFindingPath = false;
		hasPath = false;
		isStopped = true;
		desiredVelocity = Vector3.zero;
		path.Clear();
		m_movementList.Clear();
		if (isStuck)
		{
			stuckAction?.Invoke();
		}
		if (isInvoke)
		{
			arriveAction?.Invoke();
		}
	}

	private void OnPathFind(List<Vector3> list)
	{
		if (onPathFinded != null && isFindingPath && !m_followingCalculatedPath)
		{
			for (int i = 0; i < _allPathPoints.Count; i++)
			{
				UnityEngine.Object.DestroyImmediate(_allPathPoints.get_Item(i));
			}
			_allPathPoints.Clear();
			isFindingPath = false;
			path.Clear();
			m_movementList.Clear();
			CullNavPathPoint(list);
			path.AddRange(_realPath);
			m_currentIndex = 0;
			m_currentAgentPathDistance = 0f;
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			m_lastPosition = aliveEntity.transform.position;
			m_currentPathDistance = Vector3.Distance(path.get_Item(m_currentIndex), aliveEntity.transform.position);
			hasPath = true;
			isStopped = false;
			startAction?.Invoke();
			DrawFindPath(path);
		}
	}

	private void OnAutoRunPathsFind(List<Vector3> list)
	{
		if (onAutoRunPathsFinded != null && !m_followingCalculatedPath)
		{
			for (int i = 0; i < _allPathPoints.Count; i++)
			{
				UnityEngine.Object.DestroyImmediate(_allPathPoints.get_Item(i));
			}
			_allPathPoints.Clear();
			isFindingPath = false;
			path.Clear();
			m_movementList.Clear();
			path.AddRange(list);
			m_currentIndex = 0;
			m_currentAgentPathDistance = 0f;
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			m_lastPosition = aliveEntity.transform.position;
			m_currentPathDistance = Vector3.Distance(path.get_Item(m_currentIndex), aliveEntity.transform.position);
			hasPath = true;
			isStopped = false;
			startAction?.Invoke();
			DrawFindPath(path);
		}
	}

	private void CullNavPathPoint(List<Vector3> list)
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		int num = PathHelper.DetermineStartIndex(list, aliveEntity.transform.position, aliveEntity.transform.forward);
		_realPath.Clear();
		_endIndex = list.Count - 1;
		int num2 = 500;
		while (_endIndex > num && num2 > 0)
		{
			num2--;
			int i;
			for (i = num; i < _endIndex - 1; i++)
			{
				float maxDistance = Vector3.Distance(list.get_Item(i), list.get_Item(_endIndex));
				Vector3 vector = list.get_Item(_endIndex) - list.get_Item(i);
				int num3 = Physics.SphereCastNonAlloc(new Vector3(list.get_Item(i).x, list.get_Item(i).y + 0.7f, list.get_Item(i).z), 0.2f, vector.normalized, _hitInfos, maxDistance, m_colliderLayerMask);
				if (num3 <= 0)
				{
					_endIndex = i;
					_realPath.Insert(0, list.get_Item(i));
					break;
				}
				bool flag = false;
				for (int j = 0; j < num3; j++)
				{
					if (!_hitInfos[j].transform.name.Contains("Weather"))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					_endIndex = i;
					_realPath.Insert(0, list.get_Item(i));
					break;
				}
			}
			if (i == _endIndex - 1)
			{
				_endIndex = i;
				_realPath.Insert(0, list.get_Item(i));
			}
		}
		_realPath.Add(list.get_Item(list.Count - 1));
	}

	private void OnPathFindFail()
	{
		if (!isFindingPath || m_followingCalculatedPath)
		{
			return;
		}
		failAction?.Invoke();
		if (onPathFinded != null)
		{
			for (int i = 0; i < _allPathPoints.Count; i++)
			{
				UnityEngine.Object.DestroyImmediate(_allPathPoints.get_Item(i));
			}
			_allPathPoints.Clear();
			isFindingPath = false;
			path.Clear();
			m_movementList.Clear();
			path.Add(destination);
			m_currentIndex = 0;
			m_currentAgentPathDistance = 0f;
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			m_currentPathDistance = Vector3.Distance(path.get_Item(m_currentIndex), aliveEntity.transform.position);
			hasPath = true;
			isStopped = false;
			startAction?.Invoke();
			DrawFindPath(path);
		}
	}

	public void ResetPath()
	{
		StopPathing();
	}

	public void FollowCalculatedPath(IReadOnlyList<Vector3> pathPoints, float reachDistance, Action<ECalculatedPathEndReason> onEnded, bool ignoreY = false)
	{
		CancelCalculatedPath();
		m_followingCalculatedPath = true;
		m_followCalculatedPathIgnoreY = ignoreY;
		m_calculatedPathEnded = onEnded;
		isFindingPath = false;
		startAction = null;
		arriveAction = null;
		stopAction = null;
		failAction = null;
		stuckAction = null;
		path.Clear();
		m_movementList.Clear();
		m_calculatedPathProgressDistance = 0f;
		m_calculatedPathNoProgressTime = 0f;
		if (pathPoints == null || pathPoints.Count == 0)
		{
			EndCalculatedPath(ECalculatedPathEndReason.InvalidPath);
			return;
		}
		for (int i = 0; i < pathPoints.Count; i++)
		{
			Vector3 vector = pathPoints.get_Item(i);
			if (!IsFinite(vector))
			{
				EndCalculatedPath(ECalculatedPathEndReason.InvalidPath);
				return;
			}
			path.Add(vector);
		}
		AliveEntity aliveEntity = entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			EndCalculatedPath(ECalculatedPathEndReason.InvalidPath);
			return;
		}
		destination = path.get_Item(path.Count - 1);
		remainingDistanceLimit = Mathf.Max(0f, reachDistance);
		m_currentIndex = 0;
		m_currentAgentPathDistance = 0f;
		m_lastPosition = aliveEntity.transform.position;
		m_currentPathDistance = CalculatePathDistance(path.get_Item(0), m_lastPosition);
		remainingDistance = m_currentPathDistance;
		desiredVelocity = Vector3.zero;
		hasPath = true;
		isStopped = false;
		enable = true;
		DrawFindPath(path);
	}

	public void CancelCalculatedPath()
	{
		if (m_followingCalculatedPath)
		{
			EndCalculatedPath(ECalculatedPathEndReason.Canceled);
		}
	}

	private void EndCalculatedPath(ECalculatedPathEndReason reason)
	{
		Action<ECalculatedPathEndReason> calculatedPathEnded = m_calculatedPathEnded;
		m_calculatedPathEnded = null;
		m_followingCalculatedPath = false;
		m_followCalculatedPathIgnoreY = false;
		isFindingPath = false;
		hasPath = false;
		isStopped = true;
		desiredVelocity = Vector3.zero;
		remainingDistance = 0f;
		m_currentIndex = -1;
		path.Clear();
		m_movementList.Clear();
		m_calculatedPathProgressDistance = 0f;
		m_calculatedPathNoProgressTime = 0f;
		calculatedPathEnded?.Invoke(reason);
	}

	private float CalculatePathDistance(Vector3 from, Vector3 to)
	{
		if (!m_followingCalculatedPath || !m_followCalculatedPathIgnoreY)
		{
			return Vector3.Distance(from, to);
		}
		Vector3 vector = from - to;
		return Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
	}

	private static bool IsFinite(Vector3 value)
	{
		if (float.IsFinite(value.x) && float.IsFinite(value.y))
		{
			return float.IsFinite(value.z);
		}
		return false;
	}

	private void DrawDesPosLine(Vector3 desPos, Color debugCol)
	{
	}

	private void DrawFindPath(List<Vector3> wayPoints)
	{
	}
}

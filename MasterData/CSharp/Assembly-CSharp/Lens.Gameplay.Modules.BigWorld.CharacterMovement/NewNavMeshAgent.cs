using System;
using System.Collections.Generic;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class NewNavMeshAgent : MonoBehaviour
{
	public static bool isUpdate = true;

	public bool autoBraking;

	public bool hasPath;

	public float remainingDistanceLimit = 0.1f;

	public float remainingDistance;

	public float stoppingDistance;

	public float angularSpeed;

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

	private Vector3 m_destination;

	private float m_smoothTime;

	public Action startAction;

	public Action arriveAction;

	public Action stopAction;

	public bool isWalk;

	public bool isFindingPath;

	public Action<int> stopCall;

	private List<Vector3> m_path = new List<Vector3>();

	private int m_currentIndex;

	private Action<List<Vector3>> onPathFinded;

	private Action onPathFindFail;

	private Vector3 m_lastDestination;

	private LayerMask m_colliderLayerMask;

	public float m_colliderRayStartHeight = 0.5f;

	public float m_colliderRayDistance = 1f;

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

	private void Awake()
	{
		onPathFinded = OnPathFind;
		onPathFindFail = OnPathFindFail;
		m_colliderLayerMask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Terrain"));
	}

	public void OnEnable()
	{
		if (updatePosition && NavMeshManager.SamplePosition(transform.position, out var nearest))
		{
			nearest = FixPositionWithCollider(nearest, m_colliderRayStartHeight, m_colliderRayDistance);
			transform.position = nearest;
		}
	}

	public void Update()
	{
		if (!isUpdate || isStopped || !hasPath)
		{
			return;
		}
		m_destination = FixPositionWithCollider(path.get_Item(m_currentIndex), m_colliderRayStartHeight, m_colliderRayDistance);
		float num = Vector3.Distance(transform.position, m_destination);
		m_smoothTime = num / speed;
		Vector3 vector = Vector3.SmoothDamp(transform.position, m_destination, ref desiredVelocity, m_smoothTime);
		bool flag = NavmeshHelper.SamplePosition(vector, out var nearest);
		DrawDesPosLine(vector, Color.magenta);
		DrawFindPath(path);
		if (flag)
		{
			if ((nearest - m_destination).sqrMagnitude >= num * num)
			{
				vector = FixPositionWithCollider(vector, m_colliderRayStartHeight, m_colliderRayDistance);
				transform.position = vector;
			}
			else
			{
				nearest = FixPositionWithCollider(nearest, m_colliderRayStartHeight, m_colliderRayDistance);
				transform.position = nearest;
			}
		}
		else
		{
			vector = FixPositionWithCollider(vector, m_colliderRayStartHeight, m_colliderRayDistance);
			transform.position = vector;
		}
		remainingDistance = Vector3.Distance(transform.position, m_destination);
		if (!(remainingDistance <= remainingDistanceLimit))
		{
			return;
		}
		remainingDistance = 0f;
		m_currentIndex++;
		if (m_currentIndex >= path.Count)
		{
			StopPathing();
			return;
		}
		Vector3 lhs = path.get_Item(m_currentIndex) - m_destination;
		lhs.Normalize();
		Vector3 normalized = desiredVelocity.normalized;
		if ((double)Vector3.Dot(lhs, normalized) < 0.5)
		{
			desiredVelocity = Vector3.zero;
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
		m_destination = position;
		m_smoothTime = Vector3.Distance(transform.position, m_destination) / speed;
	}

	public void SetDestinationWithNavMesh(Vector3 position, Action onStartMove, Action arrive, Action stopAction = null)
	{
		if (onPathFinded == null)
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
		if (hasPath)
		{
			this.stopAction?.Invoke();
		}
		isFindingPath = true;
		arriveAction = arrive;
		startAction = onStartMove;
		this.stopAction = stopAction;
		NavMeshManager.CalculatePath(transform.position, position, onPathFinded, onPathFindFail, 0f, 1f, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, BattleManager.IsInKiBoBattle());
	}

	private Vector3 FixPositionWithCollider(Vector3 targetPosition, float halfHeight, float distance)
	{
		if (Physics.Raycast(new Ray(targetPosition + halfHeight * Vector3.up, Vector3.down), out var hitInfo, distance, m_colliderLayerMask) && Vector3.Dot(hitInfo.normal, Vector3.up) > 0.7f)
		{
			return hitInfo.point;
		}
		return targetPosition;
	}

	private void StopPathing()
	{
		isFindingPath = false;
		hasPath = false;
		isStopped = true;
		desiredVelocity = Vector3.zero;
		path.Clear();
		arriveAction?.Invoke();
	}

	private void OnPathFind(List<Vector3> list)
	{
		if (onPathFinded == null)
		{
			return;
		}
		isFindingPath = false;
		path.Clear();
		path.AddRange(list);
		m_currentIndex = 0;
		if (InPathing)
		{
			Vector3 vector = m_lastDestination - transform.position;
			vector.y = 0f;
			Vector3 vector2 = path.get_Item(path.Count - 1) - transform.position;
			vector2.y = 0f;
			float num = Vector3.SignedAngle(vector, vector2, Vector3.up);
			if (num >= -60f && num <= 60f)
			{
				Vector3 zero = Vector3.zero;
				for (int num2 = path.Count - 1; num2 >= 0; num2--)
				{
					zero = path.get_Item(num2) - transform.position;
					zero.y = 0f;
					float num3 = Vector3.SignedAngle(vector2, zero, Vector3.up);
					if (!(num3 >= -30f) || !(num3 <= 30f))
					{
						break;
					}
					m_currentIndex = num2;
				}
			}
		}
		hasPath = true;
		isStopped = false;
		startAction?.Invoke();
		DrawFindPath(path);
	}

	private void OnPathFindFail()
	{
		if (onPathFinded != null)
		{
			isFindingPath = false;
			path.Clear();
			hasPath = false;
			isStopped = true;
			m_currentIndex = -1;
			stopAction?.Invoke();
		}
	}

	public void ResetPath()
	{
		StopPathing();
	}

	private void DrawDesPosLine(Vector3 desPos, Color debugCol)
	{
	}

	private void DrawFindPath(List<Vector3> wayPoints)
	{
	}
}

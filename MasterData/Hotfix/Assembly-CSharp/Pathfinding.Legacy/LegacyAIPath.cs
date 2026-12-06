using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Legacy;

[RequireComponent(typeof(Seeker))]
[AddComponentMenu("Pathfinding/Legacy/AI/Legacy AIPath (3D)")]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_legacy_1_1_legacy_a_i_path.php")]
public class LegacyAIPath : AIPath
{
	public float forwardLook = 1f;

	public bool closestOnPathCheck = true;

	protected float minMoveScale = 0.05f;

	protected int currentWaypointIndex;

	protected Vector3 lastFoundWaypointPosition;

	protected float lastFoundWaypointTime = -9999f;

	protected new Vector3 targetDirection;

	protected override void Awake()
	{
		base.Awake();
		if (rvoController != null)
		{
			if (rvoController is LegacyRVOController)
			{
				(rvoController as LegacyRVOController).enableRotation = false;
			}
			else
			{
				Debug.LogError("The LegacyAIPath component only works with the legacy RVOController, not the latest one. Please upgrade this component", this);
			}
		}
	}

	public override void OnPathComplete(Path _p)
	{
		if (!(_p is ABPath aBPath))
		{
			throw new Exception("This function only handles ABPaths, do not use special path types");
		}
		canSearchAgain = true;
		aBPath.Claim(this);
		if (aBPath.error)
		{
			aBPath.Release(this);
			return;
		}
		if (path != null)
		{
			path.Release(this);
		}
		path = aBPath;
		currentWaypointIndex = 0;
		TargetReached = false;
		if (closestOnPathCheck)
		{
			Vector3 vector = ((Time.time - lastFoundWaypointTime < 0.3f) ? lastFoundWaypointPosition : aBPath.originalStartPoint);
			Vector3 vector2 = GetFeetPosition() - vector;
			float magnitude = vector2.magnitude;
			vector2 /= magnitude;
			int num = (int)(magnitude / pickNextWaypointDist);
			for (int i = 0; i <= num; i++)
			{
				CalculateVelocity(vector);
				vector += vector2;
			}
		}
	}

	protected override void Update()
	{
		if (canMove)
		{
			Vector3 vector = CalculateVelocity(GetFeetPosition());
			RotateTowards(targetDirection);
			if (rvoController != null)
			{
				rvoController.Move(vector);
			}
			else if (controller != null)
			{
				controller.SimpleMove(vector);
			}
			else if (rigid != null)
			{
				rigid.AddForce(vector);
			}
			else
			{
				tr.Translate(vector * Time.deltaTime, Space.World);
			}
		}
	}

	protected float XZSqrMagnitude(Vector3 a, Vector3 b)
	{
		float num = b.x - a.x;
		float num2 = b.z - a.z;
		return num * num + num2 * num2;
	}

	protected new Vector3 CalculateVelocity(Vector3 currentPosition)
	{
		if (path == null || path.vectorPath == null || path.vectorPath.Count == 0)
		{
			return Vector3.zero;
		}
		List<Vector3> vectorPath = path.vectorPath;
		if (vectorPath.Count == 1)
		{
			vectorPath.Insert(0, currentPosition);
		}
		if (currentWaypointIndex >= vectorPath.Count)
		{
			currentWaypointIndex = vectorPath.Count - 1;
		}
		if (currentWaypointIndex <= 1)
		{
			currentWaypointIndex = 1;
		}
		while (currentWaypointIndex < vectorPath.Count - 1 && XZSqrMagnitude(vectorPath.get_Item(currentWaypointIndex), currentPosition) < pickNextWaypointDist * pickNextWaypointDist)
		{
			lastFoundWaypointPosition = currentPosition;
			lastFoundWaypointTime = Time.time;
			currentWaypointIndex++;
		}
		Vector3 vector = vectorPath.get_Item(currentWaypointIndex) - vectorPath.get_Item(currentWaypointIndex - 1);
		Vector3 vector2 = CalculateTargetPoint(currentPosition, vectorPath.get_Item(currentWaypointIndex - 1), vectorPath.get_Item(currentWaypointIndex));
		vector = vector2 - currentPosition;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		float num = Mathf.Clamp01(magnitude / slowdownDistance);
		targetDirection = vector;
		targetPoint = vector2;
		if (currentWaypointIndex == vectorPath.Count - 1 && magnitude <= endReachedDistance)
		{
			if (!TargetReached)
			{
				TargetReached = true;
				OnTargetReached();
			}
			return Vector3.zero;
		}
		Vector3 forward = tr.forward;
		float a = Vector3.Dot(vector.normalized, forward);
		float num2 = speed * Mathf.Max(a, minMoveScale) * num;
		if (Time.deltaTime > 0f)
		{
			num2 = Mathf.Clamp(num2, 0f, magnitude / (Time.deltaTime * 2f));
		}
		return forward * num2;
	}

	protected void RotateTowards(Vector3 dir)
	{
		if (!(dir == Vector3.zero))
		{
			Quaternion rotation = tr.rotation;
			Quaternion b = Quaternion.LookRotation(dir);
			Vector3 eulerAngles = Quaternion.Slerp(rotation, b, turningSpeed * Time.deltaTime).eulerAngles;
			eulerAngles.z = 0f;
			eulerAngles.x = 0f;
			rotation = Quaternion.Euler(eulerAngles);
			tr.rotation = rotation;
		}
	}

	protected Vector3 CalculateTargetPoint(Vector3 p, Vector3 a, Vector3 b)
	{
		a.y = p.y;
		b.y = p.y;
		float magnitude = (a - b).magnitude;
		if (magnitude == 0f)
		{
			return a;
		}
		float num = Mathf.Clamp01(VectorMath.ClosestPointOnLineFactor(a, b, p));
		float magnitude2 = ((b - a) * num + a - p).magnitude;
		float num2 = Mathf.Clamp(forwardLook - magnitude2, 0f, forwardLook) / magnitude;
		num2 = Mathf.Clamp(num2 + num, 0f, 1f);
		return (b - a) * num2 + a;
	}
}

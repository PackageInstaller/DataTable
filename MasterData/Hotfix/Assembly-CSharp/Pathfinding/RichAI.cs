using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

[RequireComponent(typeof(Seeker))]
[AddComponentMenu("Pathfinding/AI/RichAI (3D, for navmesh)")]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_rich_a_i.php")]
public class RichAI : AIBase
{
	public Transform target;

	public bool repeatedlySearchPaths;

	public float repathRate = 0.5f;

	public float maxSpeed = 1f;

	public float acceleration = 5f;

	public float rotationSpeed = 360f;

	public float slowdownTime = 0.5f;

	public float endReachedDistance = 0.01f;

	public float wallForce = 3f;

	public float wallDist = 1f;

	public bool funnelSimplification;

	public Animation anim;

	public bool slowWhenNotFacingTarget = true;

	protected Vector3 prevPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);

	protected Vector3 realVelocity;

	protected readonly RichPath richPath = new RichPath();

	private Vector3 waypoint;

	protected bool waitingForPathCalc;

	protected bool canSearchPath;

	protected bool delayUpdatePath;

	protected bool traversingSpecialPath;

	protected bool lastCorner;

	protected float distanceToWaypoint = float.PositiveInfinity;

	protected readonly List<Vector3> nextCorners = new List<Vector3>();

	protected readonly List<Vector3> wallBuffer = new List<Vector3>();

	private bool startHasRun;

	protected float lastRepath = float.NegativeInfinity;

	protected static readonly Color GizmoColorPath = new Color(8f / 255f, 78f / 255f, 194f / 255f);

	public Vector3 Velocity => realVelocity;

	public bool TraversingSpecial => traversingSpecialPath;

	public Vector3 NextWaypoint => waypoint;

	public float DistanceToNextWaypoint => distanceToWaypoint;

	public bool TargetReached
	{
		get
		{
			if (ApproachingPathEndpoint)
			{
				return DistanceToNextWaypoint < endReachedDistance;
			}
			return false;
		}
	}

	public bool PathPending
	{
		get
		{
			if (!waitingForPathCalc)
			{
				return delayUpdatePath;
			}
			return true;
		}
	}

	public bool ApproachingPartEndpoint
	{
		get
		{
			if (lastCorner)
			{
				return nextCorners.Count == 1;
			}
			return false;
		}
	}

	public bool ApproachingPathEndpoint
	{
		get
		{
			if (ApproachingPartEndpoint)
			{
				return richPath.IsLastPart;
			}
			return false;
		}
	}

	[Obsolete("This property has been renamed to NextWaypoint")]
	public Vector3 TargetPoint => NextWaypoint;

	protected virtual void Start()
	{
		startHasRun = true;
		Init();
	}

	protected virtual void OnEnable()
	{
		Seeker seeker = base.seeker;
		seeker.pathCallback = (OnPathDelegate)Delegate.Combine(seeker.pathCallback, new OnPathDelegate(OnPathComplete));
		Init();
	}

	private void Init()
	{
		if (prevPosition != tr.position)
		{
			Teleport(tr.position);
		}
		if (startHasRun)
		{
			lastRepath = float.NegativeInfinity;
			StartCoroutine(SearchPaths());
		}
	}

	public void Teleport(Vector3 newPosition)
	{
		CancelCurrentPathRequest();
		NNInfo nearest = AstarPath.active.GetNearest(newPosition);
		movementPlane.ToPlane(newPosition, out var elevation);
		Vector3 vector = (tr.position = movementPlane.ToWorld(movementPlane.ToPlane((nearest.node != null) ? nearest.position : newPosition), elevation));
		prevPosition = vector;
		richPath.Clear();
		if (rvoController != null)
		{
			rvoController.Move(Vector3.zero);
		}
	}

	protected void CancelCurrentPathRequest()
	{
		canSearchPath = true;
		waitingForPathCalc = false;
		if (seeker != null)
		{
			seeker.CancelCurrentPathRequest();
		}
	}

	protected virtual void OnDisable()
	{
		CancelCurrentPathRequest();
		velocity2D = Vector3.zero;
		verticalVelocity = 0f;
		lastCorner = false;
		distanceToWaypoint = float.PositiveInfinity;
		Seeker seeker = base.seeker;
		seeker.pathCallback = (OnPathDelegate)Delegate.Remove(seeker.pathCallback, new OnPathDelegate(OnPathComplete));
	}

	public virtual void UpdatePath()
	{
		CancelCurrentPathRequest();
		waitingForPathCalc = true;
		lastRepath = Time.time;
		seeker.StartPath(tr.position, target.position);
	}

	private IEnumerator SearchPaths()
	{
		while (true)
		{
			if (!repeatedlySearchPaths || waitingForPathCalc || !canSearchPath || Time.time - lastRepath < repathRate)
			{
				yield return null;
				continue;
			}
			UpdatePath();
			yield return null;
		}
	}

	private void OnPathComplete(Path p)
	{
		waitingForPathCalc = false;
		p.Claim(this);
		if (p.error)
		{
			p.Release(this);
			return;
		}
		if (traversingSpecialPath)
		{
			delayUpdatePath = true;
		}
		else
		{
			richPath.Initialize(seeker, p, mergePartEndpoints: true, funnelSimplification);
			if (richPath.GetCurrentPart() is RichFunnel fn)
			{
				Vector2 vector = movementPlane.ToPlane(UpdateTarget(fn));
				if (lastCorner && nextCorners.Count == 1)
				{
					Vector2 vector2 = (waypoint = movementPlane.ToPlane(nextCorners.get_Item(0)));
					distanceToWaypoint = (vector2 - vector).magnitude;
					if (distanceToWaypoint <= endReachedDistance)
					{
						NextPart();
					}
				}
			}
		}
		p.Release(this);
	}

	protected void NextPart()
	{
		if (!richPath.CompletedAllParts)
		{
			if (!richPath.IsLastPart)
			{
				lastCorner = false;
			}
			richPath.NextPart();
			if (richPath.CompletedAllParts)
			{
				OnTargetReached();
			}
		}
	}

	protected virtual void OnTargetReached()
	{
	}

	protected virtual Vector3 UpdateTarget(RichFunnel fn)
	{
		nextCorners.Clear();
		Vector3 result = fn.Update(tr.position, nextCorners, 2, out lastCorner, out var requiresRepath);
		if (requiresRepath && !waitingForPathCalc)
		{
			UpdatePath();
		}
		return result;
	}

	protected override void MovementUpdate(float deltaTime)
	{
		RichPathPart currentPart = richPath.GetCurrentPart();
		if (currentPart is RichFunnel fn)
		{
			TraverseFunnel(fn, deltaTime);
		}
		else if (currentPart is RichSpecial)
		{
			if (!traversingSpecialPath)
			{
				StartCoroutine(TraverseSpecial(currentPart as RichSpecial));
			}
		}
		else
		{
			if (rvoController != null && rvoController.enabled)
			{
				rvoController.Move(Vector3.zero);
			}
			Move(tr.position, Vector3.zero);
		}
		Vector3 position = tr.position;
		realVelocity = ((deltaTime > 0f) ? ((position - prevPosition) / deltaTime) : Vector3.zero);
		prevPosition = position;
	}

	private void TraverseFunnel(RichFunnel fn, float deltaTime)
	{
		Vector2 vector = movementPlane.ToPlane(UpdateTarget(fn), out var elevation);
		if (Time.frameCount % 5 == 0 && wallForce > 0f && wallDist > 0f)
		{
			wallBuffer.Clear();
			fn.FindWalls(wallBuffer, wallDist);
		}
		Vector2 vector2 = (waypoint = movementPlane.ToPlane(nextCorners.get_Item(0)));
		Vector2 vector3 = vector2 - vector;
		bool num = lastCorner && nextCorners.Count == 1;
		Vector2 vector4 = VectorMath.Normalize(vector3, out distanceToWaypoint);
		Vector2 vector5 = CalculateWallForce(vector, elevation, vector4);
		Vector2 targetVelocity;
		if (num)
		{
			targetVelocity = ((slowdownTime > 0f) ? Vector2.zero : (vector4 * maxSpeed));
			vector5 *= Math.Min(distanceToWaypoint / 0.5f, 1f);
			if (distanceToWaypoint <= endReachedDistance)
			{
				NextPart();
			}
		}
		else
		{
			targetVelocity = (((nextCorners.Count > 1) ? movementPlane.ToPlane(nextCorners.get_Item(1)) : (vector + 2f * vector3)) - vector2).normalized * maxSpeed;
		}
		Vector2 vector6 = MovementUtilities.CalculateAccelerationToReachPoint(vector2 - vector, targetVelocity, velocity2D, acceleration, maxSpeed);
		velocity2D += (vector6 + vector5 * wallForce) * deltaTime;
		float distanceToEndOfPath = fn.DistanceToEndOfPath;
		float num2 = ((slowdownTime > 0f) ? (distanceToEndOfPath / (maxSpeed * slowdownTime)) : 1f);
		velocity2D = MovementUtilities.ClampVelocity(velocity2D, maxSpeed, num2, slowWhenNotFacingTarget, movementPlane.ToPlane(rotationIn2D ? tr.up : tr.forward));
		ApplyGravity(deltaTime);
		if (rvoController != null && rvoController.enabled)
		{
			Vector3 pos = movementPlane.ToWorld(vector + Vector2.ClampMagnitude(velocity2D, distanceToEndOfPath), elevation);
			rvoController.SetTarget(pos, velocity2D.magnitude, maxSpeed);
		}
		Vector2 vector7 = CalculateDeltaToMoveThisFrame(vector, distanceToEndOfPath, deltaTime);
		float num3 = (num ? Mathf.Clamp01(1.1f * num2 - 0.1f) : 1f);
		RotateTowards(vector7, rotationSpeed * num3 * deltaTime);
		Move(movementPlane.ToWorld(vector, elevation), movementPlane.ToWorld(vector7, verticalVelocity * deltaTime));
	}

	protected override Vector3 ClampToNavmesh(Vector3 position)
	{
		if (richPath != null && richPath.GetCurrentPart() is RichFunnel richFunnel)
		{
			return richFunnel.ClampToNavmesh(position);
		}
		return position;
	}

	private Vector2 CalculateWallForce(Vector2 position, float elevation, Vector2 directionToTarget)
	{
		if (wallForce <= 0f || wallDist <= 0f)
		{
			return Vector2.zero;
		}
		float num = 0f;
		float num2 = 0f;
		Vector3 vector = movementPlane.ToWorld(position, elevation);
		for (int i = 0; i < wallBuffer.Count; i += 2)
		{
			float sqrMagnitude = (VectorMath.ClosestPointOnSegment(wallBuffer.get_Item(i), wallBuffer.get_Item(i + 1), vector) - vector).sqrMagnitude;
			if (!(sqrMagnitude > wallDist * wallDist))
			{
				Vector2 normalized = movementPlane.ToPlane(wallBuffer.get_Item(i + 1) - wallBuffer.get_Item(i)).normalized;
				float num3 = Vector2.Dot(directionToTarget, normalized);
				float num4 = 1f - Math.Max(0f, 2f * (sqrMagnitude / (wallDist * wallDist)) - 1f);
				if (num3 > 0f)
				{
					num2 = Math.Max(num2, num3 * num4);
				}
				else
				{
					num = Math.Max(num, (0f - num3) * num4);
				}
			}
		}
		return new Vector2(directionToTarget.y, 0f - directionToTarget.x) * (num2 - num);
	}

	protected override void OnDrawGizmos()
	{
		base.OnDrawGizmos();
		if (tr != null)
		{
			Gizmos.color = GizmoColorPath;
			Vector3 vector = tr.position;
			for (int i = 0; i < nextCorners.Count; i++)
			{
				Gizmos.DrawLine(vector, nextCorners.get_Item(i));
				vector = nextCorners.get_Item(i);
			}
		}
	}

	protected virtual IEnumerator TraverseSpecial(RichSpecial rs)
	{
		traversingSpecialPath = true;
		velocity2D = Vector3.zero;
		AnimationLink link = rs.nodeLink as AnimationLink;
		if (link == null)
		{
			Debug.LogError("Unhandled RichSpecial");
			yield break;
		}
		while (Vector2.Angle(movementPlane.ToPlane(rotationIn2D ? tr.up : tr.forward), movementPlane.ToPlane(rs.first.forward)) > 5f)
		{
			RotateTowards(movementPlane.ToPlane(rs.first.forward), rotationSpeed * Time.deltaTime);
			yield return null;
		}
		tr.parent.position = tr.position;
		tr.parent.rotation = tr.rotation;
		tr.localPosition = Vector3.zero;
		tr.localRotation = Quaternion.identity;
		if (rs.reverse && link.reverseAnim)
		{
			anim.get_Item(link.clip).speed = 0f - link.animSpeed;
			anim.get_Item(link.clip).normalizedTime = 1f;
			anim.Play(link.clip);
			anim.Sample();
		}
		else
		{
			anim.get_Item(link.clip).speed = link.animSpeed;
			anim.Rewind(link.clip);
			anim.Play(link.clip);
		}
		tr.parent.position -= tr.position - tr.parent.position;
		yield return new WaitForSeconds(Mathf.Abs(anim.get_Item(link.clip).length / link.animSpeed));
		traversingSpecialPath = false;
		NextPart();
		if (delayUpdatePath)
		{
			delayUpdatePath = false;
			UpdatePath();
		}
	}
}

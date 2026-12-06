using System;
using System.Collections;
using Pathfinding;
using Pathfinding.RVO;
using Pathfinding.Util;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Seeker))]
[AddComponentMenu("Pathfinding/AI/AIPath (2D,3D)")]
[HelpURL("http://arongranberg.com/astar/docs/class_a_i_path.php")]
public class AIPath : AIBase
{
	public float repathRate = 0.5f;

	public Transform target;

	public bool canSearch = true;

	public bool canMove = true;

	public float speed = 3f;

	[FormerlySerializedAs("turningSpeed")]
	public float rotationSpeed = 360f;

	public float slowdownDistance = 0.6f;

	public float pickNextWaypointDist = 2f;

	public float endReachedDistance = 0.2f;

	public bool alwaysDrawGizmos;

	protected float lastRepath = -9999f;

	protected Path path;

	protected PathInterpolator interpolator = new PathInterpolator();

	protected bool canSearchAgain = true;

	private bool startHasRun;

	protected Vector3 targetPoint;

	protected Vector3 velocity;

	public bool TargetReached { get; protected set; }

	[Obsolete("This field has been renamed to #rotationSpeed and is now in degrees per second instead of a damping factor")]
	public float turningSpeed
	{
		get
		{
			return rotationSpeed / 90f;
		}
		set
		{
			rotationSpeed = value * 90f;
		}
	}

	[Obsolete("Only exists for compatibility reasons.")]
	public Vector3 targetDirection => (targetPoint - tr.position).normalized;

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
		if (startHasRun)
		{
			lastRepath = float.NegativeInfinity;
			StartCoroutine(RepeatTrySearchPath());
		}
	}

	public void OnDisable()
	{
		base.seeker.CancelCurrentPathRequest();
		if (path != null)
		{
			path.Release(this);
		}
		path = null;
		Seeker seeker = base.seeker;
		seeker.pathCallback = (OnPathDelegate)Delegate.Remove(seeker.pathCallback, new OnPathDelegate(OnPathComplete));
	}

	protected IEnumerator RepeatTrySearchPath()
	{
		while (true)
		{
			yield return new WaitForSeconds(TrySearchPath());
		}
	}

	public float TrySearchPath()
	{
		if (Time.time - lastRepath >= repathRate && canSearchAgain && canSearch && target != null)
		{
			SearchPath();
			return repathRate;
		}
		float num = repathRate - (Time.time - lastRepath);
		if (!(num < 0f))
		{
			return num;
		}
		return 0f;
	}

	public virtual void SearchPath()
	{
		if (target == null)
		{
			throw new InvalidOperationException("Target is null");
		}
		lastRepath = Time.time;
		Vector3 position = target.position;
		canSearchAgain = false;
		seeker.StartPath(GetFeetPosition(), position);
	}

	public virtual void OnTargetReached()
	{
	}

	public virtual void OnPathComplete(Path _p)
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
		if (path.vectorPath.Count == 1)
		{
			path.vectorPath.Add(path.vectorPath.get_Item(0));
		}
		interpolator.SetPath(path.vectorPath);
		ITransformedGraph transformedGraph = AstarData.GetGraph(path.path.get_Item(0)) as ITransformedGraph;
		movementPlane = ((transformedGraph != null) ? transformedGraph.transform : GraphTransform.identityTransform);
		TargetReached = false;
		interpolator.MoveToLocallyClosestPoint((GetFeetPosition() + aBPath.originalStartPoint) * 0.5f);
		interpolator.MoveToLocallyClosestPoint(GetFeetPosition());
	}

	public virtual Vector3 GetFeetPosition()
	{
		if (rvoController != null && rvoController.enabled && rvoController.movementPlane == MovementPlane.XZ)
		{
			return tr.position + tr.up * (rvoController.center - rvoController.height * 0.5f);
		}
		if (controller != null && controller.enabled)
		{
			return tr.TransformPoint(controller.center) - Vector3.up * controller.height * 0.5f;
		}
		return tr.position;
	}

	protected override void MovementUpdate(float deltaTime)
	{
		if (!canMove)
		{
			return;
		}
		if (!interpolator.valid)
		{
			velocity2D = Vector3.zero;
			return;
		}
		Vector3 position = tr.position;
		interpolator.MoveToLocallyClosestPoint(position, allowForwards: true, allowBackwards: false);
		interpolator.MoveToCircleIntersection2D(position, pickNextWaypointDist, movementPlane);
		targetPoint = interpolator.position;
		Vector2 deltaPosition = movementPlane.ToPlane(targetPoint - position);
		float num = deltaPosition.magnitude + interpolator.remainingDistance;
		float num2 = ((slowdownDistance > 0f) ? (num / slowdownDistance) : 1f);
		float acceleration = speed / 0.4f;
		velocity2D += MovementUtilities.CalculateAccelerationToReachPoint(deltaPosition, deltaPosition.normalized * speed, velocity2D, acceleration, speed) * deltaTime;
		velocity2D = MovementUtilities.ClampVelocity(velocity2D, speed, num2, slowWhenNotFacingTarget: true, movementPlane.ToPlane(rotationIn2D ? tr.up : tr.forward));
		ApplyGravity(deltaTime);
		if (num <= endReachedDistance && !TargetReached)
		{
			TargetReached = true;
			OnTargetReached();
		}
		float num3 = rotationSpeed * Mathf.Clamp01((Mathf.Sqrt(num2) - 0.3f) / 0.7f);
		RotateTowards(velocity2D, num3 * deltaTime);
		if (rvoController != null && rvoController.enabled)
		{
			Vector3 pos = position + movementPlane.ToWorld(Vector2.ClampMagnitude(velocity2D, num));
			rvoController.SetTarget(pos, velocity2D.magnitude, speed);
		}
		Vector2 p = CalculateDeltaToMoveThisFrame(movementPlane.ToPlane(position), num, deltaTime);
		Move(position, movementPlane.ToWorld(p, verticalVelocity * deltaTime));
		velocity = movementPlane.ToWorld(velocity2D, verticalVelocity);
	}

	[Obsolete("This method no longer calculates the velocity. Use the velocity property instead")]
	public Vector3 CalculateVelocity(Vector3 position)
	{
		return velocity;
	}

	protected override int OnUpgradeSerializedData(int version)
	{
		if (version < 1)
		{
			rotationSpeed *= 90f;
		}
		return 1;
	}
}

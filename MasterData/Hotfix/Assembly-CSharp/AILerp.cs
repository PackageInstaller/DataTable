using System;
using System.Collections;
using Pathfinding;
using Pathfinding.Util;
using UnityEngine;

[RequireComponent(typeof(Seeker))]
[AddComponentMenu("Pathfinding/AI/AILerp (2D,3D)")]
[HelpURL("http://arongranberg.com/astar/docs/class_a_i_lerp.php")]
public class AILerp : VersionedMonoBehaviour
{
	public float repathRate = 0.5f;

	public Transform target;

	public bool canSearch = true;

	public bool canMove = true;

	public float speed = 3f;

	public bool enableRotation = true;

	public bool rotationIn2D;

	public float rotationSpeed = 10f;

	public bool interpolatePathSwitches = true;

	public float switchPathInterpolationSpeed = 5f;

	protected Seeker seeker;

	protected Transform tr;

	protected float lastRepath = -9999f;

	protected ABPath path;

	protected bool canSearchAgain = true;

	protected Vector3 previousMovementOrigin;

	protected Vector3 previousMovementDirection;

	protected float previousMovementStartTime = -9999f;

	protected PathInterpolator interpolator = new PathInterpolator();

	private bool startHasRun;

	public bool targetReached { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		tr = transform;
		seeker = GetComponent<Seeker>();
		seeker.startEndModifier.adjustStartPoint = () => tr.position;
	}

	protected virtual void Start()
	{
		startHasRun = true;
		Init();
	}

	protected virtual void OnEnable()
	{
		Seeker seeker = this.seeker;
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
		if (this.seeker != null)
		{
			this.seeker.CancelCurrentPathRequest();
		}
		canSearchAgain = true;
		if (path != null)
		{
			path.Release(this);
		}
		path = null;
		Seeker seeker = this.seeker;
		seeker.pathCallback = (OnPathDelegate)Delegate.Remove(seeker.pathCallback, new OnPathDelegate(OnPathComplete));
	}

	protected IEnumerator RepeatTrySearchPath()
	{
		while (true)
		{
			float seconds = TrySearchPath();
			yield return new WaitForSeconds(seconds);
		}
	}

	public float TrySearchPath()
	{
		if (Time.time - lastRepath >= repathRate && canSearchAgain && canSearch && target != null)
		{
			SearchPath();
			return repathRate;
		}
		return Mathf.Max(0f, repathRate - (Time.time - lastRepath));
	}

	public virtual void SearchPath()
	{
		ForceSearchPath();
	}

	public virtual void ForceSearchPath()
	{
		if (target == null)
		{
			throw new InvalidOperationException("Target is null");
		}
		lastRepath = Time.time;
		Vector3 position = target.position;
		Vector3 start = GetFeetPosition();
		if (interpolator.valid)
		{
			float distance = interpolator.distance;
			interpolator.MoveToSegment(interpolator.segmentIndex, 1f);
			start = interpolator.position;
			interpolator.distance = distance;
		}
		canSearchAgain = false;
		seeker.StartPath(start, position);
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
		if (interpolatePathSwitches)
		{
			ConfigurePathSwitchInterpolation();
		}
		if (path != null)
		{
			path.Release(this);
		}
		path = aBPath;
		targetReached = false;
		if (path.vectorPath != null && path.vectorPath.Count == 1)
		{
			path.vectorPath.Insert(0, GetFeetPosition());
		}
		ConfigureNewPath();
	}

	protected virtual void ConfigurePathSwitchInterpolation()
	{
		bool flag = interpolator.valid && interpolator.remainingDistance < 0.0001f;
		if (interpolator.valid && !flag)
		{
			previousMovementOrigin = interpolator.position;
			previousMovementDirection = interpolator.tangent.normalized * interpolator.remainingDistance;
			previousMovementStartTime = Time.time;
		}
		else
		{
			previousMovementOrigin = Vector3.zero;
			previousMovementDirection = Vector3.zero;
			previousMovementStartTime = -9999f;
		}
	}

	public virtual Vector3 GetFeetPosition()
	{
		return tr.position;
	}

	protected virtual void ConfigureNewPath()
	{
		bool valid = interpolator.valid;
		Vector3 vector = (valid ? interpolator.tangent : Vector3.zero);
		interpolator.SetPath(path.vectorPath);
		interpolator.MoveToClosestPoint(GetFeetPosition());
		if ((interpolatePathSwitches && switchPathInterpolationSpeed > 0.01f) & valid)
		{
			float num = Mathf.Max(0f - Vector3.Dot(vector.normalized, interpolator.tangent.normalized), 0f);
			interpolator.distance -= speed * num * (1f / switchPathInterpolationSpeed);
		}
	}

	protected virtual void Update()
	{
		if (!canMove)
		{
			return;
		}
		Vector3 position = CalculateNextPosition(out var direction);
		if (enableRotation && direction != Vector3.zero)
		{
			if (rotationIn2D)
			{
				float b = Mathf.Atan2(direction.x, 0f - direction.y) * 57.29578f + 180f;
				Vector3 eulerAngles = tr.eulerAngles;
				eulerAngles.z = Mathf.LerpAngle(eulerAngles.z, b, Time.deltaTime * rotationSpeed);
				tr.eulerAngles = eulerAngles;
			}
			else
			{
				Quaternion rotation = tr.rotation;
				Quaternion b2 = Quaternion.LookRotation(direction);
				tr.rotation = Quaternion.Slerp(rotation, b2, Time.deltaTime * rotationSpeed);
			}
		}
		tr.position = position;
	}

	protected virtual Vector3 CalculateNextPosition(out Vector3 direction)
	{
		if (!interpolator.valid)
		{
			direction = Vector3.zero;
			return tr.position;
		}
		interpolator.distance += Time.deltaTime * speed;
		if (interpolator.remainingDistance < 0.0001f && !targetReached)
		{
			targetReached = true;
			OnTargetReached();
		}
		direction = interpolator.tangent;
		float num = switchPathInterpolationSpeed * (Time.time - previousMovementStartTime);
		if (interpolatePathSwitches && num < 1f)
		{
			return Vector3.Lerp(previousMovementOrigin + Vector3.ClampMagnitude(previousMovementDirection, speed * (Time.time - previousMovementStartTime)), interpolator.position, num);
		}
		return interpolator.position;
	}
}

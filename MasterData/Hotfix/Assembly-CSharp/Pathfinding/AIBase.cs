using Pathfinding.RVO;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public abstract class AIBase : VersionedMonoBehaviour
{
	public Vector3 gravity = new Vector3(float.NaN, float.NaN, float.NaN);

	public LayerMask groundMask = -1;

	public float centerOffset = 1f;

	public bool rotationIn2D;

	protected Vector2 velocity2D;

	protected float verticalVelocity;

	protected Seeker seeker;

	protected Transform tr;

	protected Rigidbody rigid;

	protected Rigidbody2D rigid2D;

	protected CharacterController controller;

	protected RVOController rvoController;

	protected IMovementPlane movementPlane = GraphTransform.identityTransform;

	protected static readonly Color GizmoColorRaycast = new Color(118f / 255f, 206f / 255f, 112f / 255f);

	protected bool usingGravity { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		seeker = GetComponent<Seeker>();
		controller = GetComponent<CharacterController>();
		rigid = GetComponent<Rigidbody>();
		rigid2D = GetComponent<Rigidbody2D>();
		rvoController = GetComponent<RVOController>();
		tr = transform;
	}

	protected virtual void Update()
	{
		if (rigid == null && rigid2D == null)
		{
			usingGravity = !(gravity == Vector3.zero);
			MovementUpdate(Time.deltaTime);
		}
	}

	protected virtual void FixedUpdate()
	{
		if (!(rigid == null) || !(rigid2D == null))
		{
			usingGravity = !(gravity == Vector3.zero) && (rigid == null || rigid.isKinematic) && (rigid2D == null || rigid2D.isKinematic);
			MovementUpdate(Time.fixedDeltaTime);
		}
	}

	protected abstract void MovementUpdate(float deltaTime);

	protected void ApplyGravity(float deltaTime)
	{
		if (usingGravity)
		{
			velocity2D += movementPlane.ToPlane(deltaTime * (float.IsNaN(gravity.x) ? Physics.gravity : gravity), out var elevation);
			verticalVelocity += elevation;
		}
		else
		{
			verticalVelocity = 0f;
		}
	}

	protected Vector2 CalculateDeltaToMoveThisFrame(Vector2 position, float distanceToEndOfPath, float deltaTime)
	{
		if (rvoController != null && rvoController.enabled)
		{
			return movementPlane.ToPlane(rvoController.CalculateMovementDelta(movementPlane.ToWorld(position), deltaTime));
		}
		return Vector2.ClampMagnitude(velocity2D * deltaTime, distanceToEndOfPath);
	}

	protected virtual void RotateTowards(Vector2 direction, float maxDegrees)
	{
		if (direction != Vector2.zero)
		{
			Quaternion to = Quaternion.LookRotation(movementPlane.ToWorld(direction), movementPlane.ToWorld(Vector2.zero, 1f));
			if (rotationIn2D)
			{
				to *= Quaternion.Euler(90f, 0f, 0f);
			}
			tr.rotation = Quaternion.RotateTowards(tr.rotation, to, maxDegrees);
		}
	}

	protected void Move(Vector3 position3D, Vector3 deltaPosition)
	{
		bool flag = false;
		if (controller != null && controller.enabled)
		{
			tr.position = position3D;
			controller.Move(deltaPosition);
			position3D = tr.position;
			if (controller.isGrounded)
			{
				verticalVelocity = 0f;
			}
		}
		else
		{
			movementPlane.ToPlane(position3D, out var elevation);
			position3D += deltaPosition;
			if (usingGravity)
			{
				position3D = RaycastPosition(position3D, elevation);
			}
			flag = true;
		}
		Vector3 vector = ClampToNavmesh(position3D);
		if ((vector - position3D).sqrMagnitude > 1.0000001E-06f)
		{
			Vector2 vector2 = movementPlane.ToPlane(vector - position3D);
			velocity2D -= vector2 * Vector2.Dot(vector2, velocity2D) / vector2.sqrMagnitude;
			if (rvoController != null && rvoController.enabled)
			{
				rvoController.SetCollisionNormal(vector2);
			}
			position3D = vector;
			flag = true;
		}
		if (flag)
		{
			if (rigid != null)
			{
				rigid.MovePosition(position3D);
			}
			else if (rigid2D != null)
			{
				rigid2D.MovePosition(position3D);
			}
			else
			{
				tr.position = position3D;
			}
		}
	}

	protected virtual Vector3 ClampToNavmesh(Vector3 position)
	{
		return position;
	}

	protected Vector3 RaycastPosition(Vector3 position, float lastElevation)
	{
		movementPlane.ToPlane(position, out var elevation);
		float num = centerOffset + Mathf.Max(0f, lastElevation - elevation);
		Vector3 vector = movementPlane.ToWorld(Vector2.zero, num);
		if (Physics.Raycast(position + vector, -vector, out var hitInfo, num, groundMask, QueryTriggerInteraction.Ignore))
		{
			verticalVelocity = 0f;
			return hitInfo.point;
		}
		return position;
	}

	protected virtual void OnDrawGizmos()
	{
		if (!Application.isPlaying && controller == null)
		{
			controller = GetComponent<CharacterController>();
			rigid = GetComponent<Rigidbody>();
			rigid2D = GetComponent<Rigidbody2D>();
		}
		if ((rigid == null || rigid.isKinematic) && (rigid2D == null || rigid2D.isKinematic) && !(gravity == Vector3.zero) && (controller == null || !controller.enabled))
		{
			Gizmos.color = GizmoColorRaycast;
			Gizmos.DrawLine(transform.position, transform.position + transform.up * centerOffset);
			Gizmos.DrawLine(transform.position - transform.right * 0.1f, transform.position + transform.right * 0.1f);
			Gizmos.DrawLine(transform.position - transform.forward * 0.1f, transform.position + transform.forward * 0.1f);
		}
	}
}

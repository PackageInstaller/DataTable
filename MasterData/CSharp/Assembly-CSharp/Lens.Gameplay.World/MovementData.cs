using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Lens.Gameplay.World;

[Serializable]
public class MovementData
{
	private int m_insId = -1;

	[SerializeField]
	private bool m_pathPending;

	[SerializeField]
	private bool m_pathFinding;

	[SerializeField]
	private Vector3 m_destination;

	[SerializeField]
	private Vector3 m_steeringTarget;

	private List<Vector3> m_path;

	public float stoppingDistance = 0.1f;

	private int m_pathIndex;

	private Action<int> m_moveEnd;

	public bool autoBraking;

	public bool updatePosition = true;

	public Vector3 nextPosition;

	public bool updateRotation = true;

	public Quaternion nextRotation;

	private EMoveMode m_moveMode;

	private bool m_isMoving;

	[SerializeField]
	private Vector3 m_controlVelocity;

	public Vector3 rootMotionVelocity;

	public float baseSpeed = 7f;

	public float fastRunRatio = 1.4f;

	public float longJumpRatio = 1.4f;

	public bool isFastRun;

	public bool isLongJump;

	public float jumpStandardFrameCount = 17f;

	public float jumpHeightStandardFrameCount = 10f;

	public float fallAniStartFrame;

	public float fallAniEndFrame = 5f;

	public float fallAniMaxSpeed = 1.2f;

	public float fallAniMinSpeed = 0.8f;

	public float gravity = 30f;

	public float resistance = 35f;

	public float mass = 50f;

	public float volume;

	public float waterDensity = 1f;

	[SerializeField]
	private float m_volumeFactor = 1f;

	[SerializeField]
	private float m_curDensity;

	public float fallHighStart = -9.2f;

	public LayerMask collisionMask = -17;

	[SerializeField]
	private float m_curGravitySpeed;

	public float groundedDistance = 0.1f;

	[SerializeField]
	private float m_groundDis;

	public float surfaceDis;

	[SerializeField]
	private int m_touchLayer;

	public Action<int, int> touchLayerChangedHandler;

	private Vector3 m_collisionNormal;

	private CharacterController m_controller;

	private ColliderProbe m_probe;

	private int m_collisionCount = -1;

	private bool m_tagetRotating;

	private Quaternion m_targetRotation;

	public float angularSpeed = 1000f;

	public int insId => m_insId;

	public bool pathPending => m_pathPending;

	public bool pathFinding => m_pathFinding;

	public bool pathing
	{
		get
		{
			if (!m_pathFinding)
			{
				return m_pathPending;
			}
			return true;
		}
	}

	public Vector3 destination => m_destination;

	public Vector3 steeringTarget => m_steeringTarget;

	public List<Vector3> path => m_path;

	public float approachDistance => stoppingDistance + 0.05f;

	public EMoveMode moveMode => m_moveMode;

	public bool isMoving
	{
		get
		{
			return m_isMoving;
		}
		set
		{
			if (m_isMoving != value)
			{
				m_isMoving = value;
			}
		}
	}

	public Vector3 controlVelocity
	{
		get
		{
			return m_controlVelocity;
		}
		set
		{
			if (!(m_controlVelocity == value))
			{
				_ = m_controlVelocity == Vector3.zero;
				_ = value == Vector3.zero;
				m_controlVelocity = value;
			}
		}
	}

	public virtual float speed
	{
		get
		{
			float num = baseSpeed;
			if (isLongJump)
			{
				num *= longJumpRatio;
			}
			if (isFastRun)
			{
				num *= fastRunRatio;
			}
			return num;
		}
	}

	public bool isControlMove => controlVelocity != Vector3.zero;

	public bool isHorizontalControlMove
	{
		get
		{
			if (controlVelocity.x == 0f)
			{
				return controlVelocity.z != 0f;
			}
			return true;
		}
	}

	public float curGravitySpeed => m_curGravitySpeed;

	public float groundDis => m_groundDis;

	public bool isFallHigh => m_curGravitySpeed < fallHighStart;

	public bool isFloating => m_groundDis != 0f;

	public int touchLayer => m_touchLayer;

	public Vector3 collisionNormal => m_collisionNormal;

	public bool isInSlope => m_collisionNormal != Vector3.zero;

	public bool isCollision => m_collisionCount == 1;

	public bool targetRotating => m_tagetRotating;

	public virtual Quaternion targetRotation => m_targetRotation;

	public void SetDestinationCalculatePath(Vector3 from, Vector3 to, Action<int> stopCall = null)
	{
		StopMoveByType(1);
		m_pathPending = true;
		m_moveEnd = stopCall;
		m_insId = NavmeshHelper.CalculatePath(from, to, Find_Success, Find_Failure);
	}

	public void SetDestinationUnCalculate(Vector3 to, Action<int> stopCall = null)
	{
		StopMoveByType(1);
		m_moveEnd = stopCall;
		_setDestination(to, to);
	}

	private void Find_Success(List<Vector3> path)
	{
		m_insId = -1;
		m_pathPending = false;
		_setDestination(path);
		RefreshDestination(nextPosition);
	}

	private void Find_Failure()
	{
		m_pathPending = false;
		StopMoveByType(3);
	}

	private bool _setDestination(List<Vector3> path)
	{
		if (m_path == null)
		{
			m_path = new List<Vector3>(path);
		}
		else
		{
			m_path.Clear();
			m_path.InsertRange(0, path);
		}
		return _setDestination(m_path.get_Item(0), m_path.get_Item(path.Count - 1));
	}

	private bool _setDestination(Vector3 streering, Vector3 des)
	{
		bool flag = true;
		if (m_pathFinding)
		{
			if (NeedSetDestination(des, m_destination))
			{
				return _setDes(streering, des);
			}
			return _setDes(m_steeringTarget, m_destination);
		}
		return NeedSetDestination(des, nextPosition) && _setDes(streering, des);
	}

	public bool NeedSetDestination(Vector3 targetPos, Vector3 comparePos)
	{
		return Vector3.Distance(targetPos, comparePos) > stoppingDistance + 0.1f;
	}

	private bool _setDes(Vector3 streeringTarget, Vector3 destination)
	{
		m_pathFinding = true;
		m_steeringTarget = streeringTarget;
		m_destination = destination;
		return true;
	}

	public void StopMove()
	{
		StopMoveByType(2);
	}

	public void StopMoveByType(int stopType)
	{
		if (m_pathFinding)
		{
			if (m_moveEnd == null)
			{
				ClearDestination();
				return;
			}
			Action<int> moveEnd = m_moveEnd;
			ClearDestination();
			moveEnd(stopType);
		}
	}

	private void ClearDestination()
	{
		if (m_pathPending)
		{
			NavmeshHelper.StopFind(m_insId);
		}
		m_insId = -1;
		m_pathPending = false;
		m_pathIndex = 0;
		m_pathFinding = false;
		m_moveEnd = null;
	}

	private void MoveNext()
	{
		if (m_path != null)
		{
			m_pathIndex++;
			if (m_pathIndex >= m_path.Count)
			{
				m_pathIndex--;
			}
			else
			{
				m_steeringTarget = m_path.get_Item(m_pathIndex);
			}
		}
	}

	public void RefreshDestination(Vector3 next)
	{
		if (!m_pathFinding)
		{
			return;
		}
		Vector3 vector = m_steeringTarget;
		if (vector.y - next.y <= 1f)
		{
			vector.y = next.y;
		}
		float num = Vector3.SqrMagnitude(vector - next);
		if (m_steeringTarget != m_destination)
		{
			if (num <= approachDistance * approachDistance)
			{
				MoveNext();
			}
		}
		else if (num <= stoppingDistance * stoppingDistance)
		{
			StopMoveByType(0);
		}
	}

	public Vector3 AlignAgentPosition(Vector3 curPosition, Vector3 velocity)
	{
		if (m_pathFinding)
		{
			if (autoBraking)
			{
				float num = MoveHelper.DampSpeedRateByRemainingDistance(Vector3.SqrMagnitude(m_steeringTarget - curPosition), approachDistance, stoppingDistance);
				curPosition += velocity * num;
			}
			else
			{
				Vector3 a = curPosition;
				Vector3 b = m_steeringTarget;
				if (a.y - b.y <= 1f)
				{
					a.y = b.y;
				}
				if (Vector3.Distance(a, b) <= velocity.magnitude)
				{
					curPosition = m_steeringTarget;
				}
				else
				{
					curPosition += velocity;
				}
			}
		}
		else
		{
			curPosition += velocity;
		}
		return curPosition;
	}

	public void UpdataNextPosition(Vector3 velocity, float deltaTime)
	{
		if ((bool)m_controller)
		{
			m_collisionCount = ((m_collisionCount == -1) ? (m_collisionCount = 0) : (m_collisionCount = 1));
		}
		else
		{
			m_collisionCount = -1;
		}
		float num = 0f;
		if (m_moveMode == EMoveMode.normal)
		{
			if (isCollision)
			{
				num = RecalculateGravitySpeed(deltaTime);
			}
			else if (isFloating)
			{
				num = RecalculateGravitySpeed(deltaTime);
			}
		}
		Vector3 vector = AlignAgentPosition(nextPosition, velocity);
		vector.y += num;
		isMoving = vector != nextPosition;
		if (isMoving)
		{
			MoveTo(vector);
		}
		if (m_moveMode == EMoveMode.normal)
		{
			Vector3 vector2 = RefreshPhysic(nextPosition);
			if (vector2 != Vector3.zero)
			{
				MoveTo(nextPosition + vector2 * Time.deltaTime);
			}
		}
		RefreshDestination(vector);
	}

	public void UpdataNextRotation(Quaternion rotation)
	{
		Quaternion next = AlignNextRotation(rotation, angularSpeed);
		WarpRotation(next);
		RefreshTargetRotation(next);
	}

	public void SetDestination(Vector3 targetPos, Action<int> stopCall = null)
	{
		if (m_moveMode == EMoveMode.freedom)
		{
			SetDestinationUnCalculate(targetPos, stopCall);
		}
		else if (isFloating)
		{
			SetDestinationUnCalculate(targetPos, stopCall);
		}
		else
		{
			SetDestinationCalculatePath(nextPosition, targetPos, stopCall);
		}
	}

	public bool MoveTo(Vector3 next, float maxDis = 1f)
	{
		return m_moveMode switch
		{
			EMoveMode.freedom => MoveTo_Freedom(next, maxDis), 
			EMoveMode.normal => MoveTo_Normal(next, maxDis), 
			_ => false, 
		};
	}

	private bool MoveTo_Freedom(Vector3 next, float maxDis = 1f)
	{
		if (isCollision)
		{
			MoveTo_Collision(next, maxDis);
		}
		else
		{
			nextPosition = next;
		}
		return true;
	}

	private bool MoveTo_Normal(Vector3 next, float maxDis = 1f)
	{
		bool result = true;
		if (isCollision)
		{
			MoveTo_Collision(next, maxDis);
		}
		else if (isFloating)
		{
			MoveTo_Floating(next, maxDis);
		}
		else
		{
			result = MoveTo_NavMesh(next, maxDis);
		}
		return result;
	}

	private void MoveTo_Floating(Vector3 next, float maxDis = 1f)
	{
		Warp_Floating(next, maxDis);
	}

	private void MoveTo_Collision(Vector3 next, float maxDis = 1f)
	{
		nextPosition = CollisionMove(next - nextPosition);
	}

	private bool MoveTo_NavMesh(Vector3 next, float maxDis = 1f)
	{
		return Warp_NavMesh(next, maxDis);
	}

	public bool Warp(Vector3 next, float maxDis = 1f)
	{
		return m_moveMode switch
		{
			EMoveMode.freedom => Warp_Freedom(next, maxDis), 
			EMoveMode.normal => Warp_Normal(next, maxDis), 
			_ => false, 
		};
	}

	private bool Warp_Freedom(Vector3 next, float maxDis = 1f)
	{
		if (isCollision)
		{
			Warp_Collision(next, maxDis);
		}
		else
		{
			nextPosition = next;
		}
		return true;
	}

	private bool Warp_Normal(Vector3 next, float maxDis = 1f)
	{
		bool result = true;
		if (isCollision)
		{
			Warp_Collision(next, maxDis);
		}
		else if (isFloating)
		{
			Warp_Floating(next, maxDis);
		}
		else
		{
			result = Warp_NavMesh(next, maxDis);
		}
		return result;
	}

	private void Warp_Floating(Vector3 next, float maxDis = 1f)
	{
		float num = groundDis;
		if (!NavmeshHelper.VerticalSamplePosition(next, out var hitPosition))
		{
			next.x = nextPosition.x;
			next.z = nextPosition.z;
			hitPosition = nextPosition;
			hitPosition.y = nextPosition.y - num;
		}
		num = next.y - hitPosition.y;
		if (m_curGravitySpeed <= 0f && num <= 0f)
		{
			next.y = hitPosition.y;
			num = 0f;
		}
		nextPosition = next;
		InjectGroundDis(num);
	}

	private void Warp_Collision(Vector3 next, float maxDis = 1f)
	{
		nextPosition = next;
	}

	private bool Warp_NavMesh(Vector3 next, float maxDis = 1f)
	{
		bool flag = NavmeshHelper.SamplePosition(next, out var nearest, maxDis);
		if (flag)
		{
			nextPosition = nearest;
		}
		InjectGroundDis(0f);
		return flag;
	}

	public void WarpRotation(Quaternion next)
	{
		nextRotation = next;
	}

	public void ChangeMoveMode(int moveIndex)
	{
		m_moveMode = (EMoveMode)moveIndex;
	}

	public int GetMoveMode()
	{
		return (int)m_moveMode;
	}

	public float CalculateGravitySpeed(float speed, float timeScale)
	{
		int num = ((speed > 0f) ? 1 : (-1));
		float num2 = volume * m_volumeFactor;
		float num3 = (mass - m_curDensity * num2) * gravity;
		float num4 = (0f - m_curDensity) * num2 * gravity;
		float num5 = (float)num * resistance * (m_curDensity + 1f) * speed * speed / 2f;
		float num6 = (num3 + num4 + num5) / mass;
		speed -= num6 * timeScale;
		return speed;
	}

	public void InitializeCollision(Transform transform)
	{
		if (!m_controller)
		{
			m_controller = transform.PickComponent<CharacterController>();
			m_probe = transform.PickComponent<ColliderProbe>();
			if (!m_controller.enabled)
			{
				m_controller.enabled = true;
			}
			if (!m_probe.enabled)
			{
				m_probe.enabled = true;
			}
		}
	}

	public void DisableCollision()
	{
		if ((bool)m_controller)
		{
			m_controller.enabled = false;
			m_controller = null;
			m_probe.enabled = false;
			m_probe = null;
		}
	}

	public void SetControllerHeight(float height)
	{
		if ((bool)m_controller)
		{
			m_controller.height = height;
			RefreshControllerCenter();
		}
	}

	public void SetControllerRadius(float radius)
	{
		if ((bool)m_controller)
		{
			m_controller.radius = radius;
			m_controller.skinWidth = radius * 0.15f;
			RefreshControllerCenter();
		}
	}

	private void RefreshControllerCenter()
	{
		Vector3 center = m_controller.center;
		center.y = m_controller.height * 0.5f + m_controller.skinWidth;
		m_controller.center = center;
		float radius = m_controller.radius;
		volume = (int)(radius * radius * m_controller.height * MathF.PI * 120f);
	}

	private void InjectGroundDis(float value)
	{
		if (value <= groundedDistance)
		{
			value = 0f;
		}
		if (m_groundDis != value)
		{
			_ = m_groundDis;
			m_groundDis = value;
		}
		if (m_groundDis == 0f && m_curGravitySpeed < 0f)
		{
			m_curGravitySpeed = 0f;
		}
	}

	private Vector3 CollisionMove(Vector3 dir)
	{
		if (m_controller.Move(dir) == CollisionFlags.Above && m_curGravitySpeed > 0f)
		{
			m_curGravitySpeed = 0f;
		}
		dir = m_controller.transform.position;
		return dir;
	}

	public void AddFloatingForce(float force)
	{
		m_curGravitySpeed = force;
		if (force > 0f)
		{
			InjectGroundDis(0.2f);
		}
	}

	private float RecalculateGravitySpeed(float timeScale)
	{
		m_curGravitySpeed = CalculateGravitySpeed(m_curGravitySpeed, timeScale);
		return m_curGravitySpeed * timeScale;
	}

	public int HeightOffsetToFrame(float heightOffset)
	{
		return Mathf.FloorToInt(Mathf.Sqrt(heightOffset * 2f / gravity / Time.deltaTime));
	}

	private Vector3 RefreshPhysic(Vector3 footPos)
	{
		m_collisionNormal = Vector3.zero;
		if (isCollision)
		{
			float height = m_controller.height;
			float num = height * 0.5f;
			float num2 = 10f;
			int layerIndex = 0;
			if (m_controller.isGrounded)
			{
				num2 = 0f;
			}
			if (Physics.SphereCast(footPos + new Vector3(0f, num, 0f), m_controller.radius, Vector3.down, out var hitInfo, 10f, collisionMask))
			{
				if (num2 != 0f)
				{
					num2 = hitInfo.distance - num + m_controller.radius;
				}
				if (num2 < groundedDistance)
				{
					if (Vector3.Angle(Vector3.up, hitInfo.normal) >= m_controller.slopeLimit)
					{
						m_collisionNormal = hitInfo.normal;
					}
					layerIndex = hitInfo.collider.gameObject.layer;
				}
			}
			InjectGroundDis(num2);
			layerIndex = LiquidLayerFilter(footPos, height, layerIndex);
			RefreshTouchLayer(layerIndex);
		}
		return m_collisionNormal;
	}

	private int LiquidLayerFilter(Vector3 footPos, float height, int layerIndex)
	{
		surfaceDis = 0f;
		m_volumeFactor = 1f;
		float num = height + 3f;
		Vector3 origin = footPos + new Vector3(0f, num, 0f);
		int layerMask = 16;
		if (Physics.SphereCast(origin, m_controller.radius, Vector3.down, out var hitInfo, num + 1f, layerMask))
		{
			surfaceDis = num - hitInfo.distance + m_controller.radius;
			if (surfaceDis > 0f && m_groundDis + surfaceDis > height)
			{
				m_volumeFactor = surfaceDis / height;
				layerIndex = 4;
			}
		}
		return layerIndex;
	}

	private void RefreshTouchLayer(int layer)
	{
		if (layer == 4)
		{
			m_curDensity = waterDensity;
		}
		else
		{
			m_curDensity = 0f;
		}
		if (m_touchLayer != layer)
		{
			int arg = m_touchLayer;
			m_touchLayer = layer;
			touchLayerChangedHandler?.Invoke(m_touchLayer, arg);
		}
	}

	public void SetTargetRotation(Quaternion target)
	{
		m_targetRotation = target;
		m_tagetRotating = true;
	}

	public void StopRotate()
	{
		m_tagetRotating = false;
	}

	public Quaternion AlignNextRotation(Quaternion next, float angularSpeed)
	{
		if (m_tagetRotating)
		{
			next = MoveHelper.DeltaLinnerRotate(next, m_targetRotation, angularSpeed);
		}
		return next;
	}

	public void RefreshTargetRotation(Quaternion next)
	{
		if (m_tagetRotating && m_targetRotation == next)
		{
			StopRotate();
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveProperty : BaseProperty
{
	public enum EMoveType
	{
		None,
		ToPoint,
		ToDirection,
		FollowTransform,
		Forward
	}

	private int m_ignoreEntityBlockCounter;

	private int m_ignoreEntityBeBlockerCounter;

	private int m_ignoreBarrierBlockCounter;

	private int m_cantPushCounter;

	private int m_cantBePushedCounter;

	private int m_ignoreSlideCounter;

	private bool m_forceOpenSlide;

	public bool isFastRun;

	public MyFloat runFactor { get; private set; }

	public MyFloat coefficient { get; set; }

	public MyFloat gravity { get; set; }

	public bool IsOpenORCA { get; set; }

	public EMoveType moveType { get; private set; }

	public MyVector3 faceTo { get; private set; }

	public MyVector3 point { get; private set; }

	public ERotationType rotationType { get; private set; }

	public Entity followingTarget { get; private set; }

	public MyVector3 followOffset { get; private set; }

	public MyVector3 randomOffset { get; private set; }

	public MyVector3 nextMoveTarget { get; set; }

	public MyVector3 resultantSpeed { get; private set; }

	public bool ignoreBarrier { get; private set; }

	public List<Vector3> m_navPoint { get; set; }

	public int m_currentNavIndex { get; set; }

	public MyFloat delay { get; private set; }

	public MyVector3 inputMoveDir { get; private set; }

	public MyFloat forwardMoveAngleOffset { get; private set; }

	public Vector3 moveDirection { get; private set; } = Vector3.zero;

	public MyVector3 logicPosition { get; set; }

	public bool isRotating { get; private set; }

	public MyFloat CurMoveSpeed { get; private set; } = MyFloat.Zero;

	public bool IsJumping { get; set; }

	public bool OnStableGround { get; set; }

	public bool OnAnyGround { get; set; }

	public Vector3 Velocity { get; private set; } = Vector3.zero;

	public Vector2 movementInput { get; set; }

	public EntityHandle followEntity { get; private set; }

	public RuntimeRail railControl { get; private set; }

	public Vector3 railOffset { get; set; }

	public bool IgnoreEntityBlock => m_ignoreEntityBlockCounter > 0;

	public bool IgnoreEntityBeBlocker => m_ignoreEntityBeBlockerCounter > 0;

	public bool IgnoreBarrierBlock => m_ignoreBarrierBlockCounter > 0;

	public bool cantPushCounter => m_cantPushCounter > 0;

	public bool cantBePushedCounter => m_cantBePushedCounter > 0;

	public bool IgnoreSlide
	{
		get
		{
			if (m_ignoreSlideCounter > 0)
			{
				return !m_forceOpenSlide;
			}
			return false;
		}
	}

	public void SetCurMoveSpeed(MyFloat _CurMoveSpeed)
	{
		CurMoveSpeed = _CurMoveSpeed;
	}

	public void SetCurVelocity(Vector3 _CurMoveVelocity)
	{
		Velocity = _CurMoveVelocity;
	}

	public void SetIsRotating(bool _isRotating)
	{
		isRotating = _isRotating;
	}

	public void SetCantPush(bool _cantPush)
	{
		if (_cantPush)
		{
			m_cantPushCounter++;
		}
		else
		{
			m_cantPushCounter = Mathf.Max(0, m_cantPushCounter - 1);
		}
	}

	public void SetCantBePushed(bool _cantBePushed)
	{
		if (_cantBePushed)
		{
			m_cantBePushedCounter++;
		}
		else
		{
			m_cantBePushedCounter = Mathf.Max(0, m_cantBePushedCounter - 1);
		}
	}

	public void SetIgnoreSlide(bool _ignoreSlide)
	{
		if (_ignoreSlide)
		{
			m_ignoreSlideCounter++;
		}
		else
		{
			m_ignoreSlideCounter = Mathf.Max(0, m_ignoreSlideCounter - 1);
		}
	}

	public void SetForceOpenSlide(bool _openSlide)
	{
		m_forceOpenSlide = _openSlide;
	}

	public void SetIgnoreBarrierBlock(bool _ignoreEntityBlock)
	{
		if (_ignoreEntityBlock)
		{
			m_ignoreBarrierBlockCounter++;
		}
		else
		{
			m_ignoreBarrierBlockCounter = Mathf.Max(0, m_ignoreBarrierBlockCounter - 1);
		}
	}

	public void SetIgnoreEntityBlock(bool _ignoreEntityBlock)
	{
		if (_ignoreEntityBlock)
		{
			m_ignoreEntityBlockCounter++;
		}
		else
		{
			m_ignoreEntityBlockCounter = Mathf.Max(0, m_ignoreEntityBlockCounter - 1);
		}
	}

	public void SetIgnoreEntityBeBlocker(bool _ignoreEntityBeBlocker)
	{
		if (_ignoreEntityBeBlocker)
		{
			m_ignoreEntityBeBlockerCounter++;
		}
		else
		{
			m_ignoreEntityBeBlockerCounter = Mathf.Max(0, m_ignoreEntityBeBlockerCounter - 1);
		}
	}

	public MoveProperty()
	{
		ignoreBarrier = true;
		IsOpenORCA = true;
		rotationType = ERotationType.MoveDirection;
		randomOffset = MyVector3.zero;
		m_navPoint = new List<Vector3>();
		m_currentNavIndex = -1;
		runFactor = 0;
		coefficient = 0;
		inputMoveDir = MyVector3.zero;
		m_ignoreBarrierBlockCounter = 0;
		m_ignoreEntityBlockCounter = 0;
		m_ignoreEntityBeBlockerCounter = 0;
	}

	public void SetMoveDirection(Vector3 _moveDirection)
	{
		moveDirection = _moveDirection;
	}

	public void SetForwardMoveAngleOffset(MyFloat v)
	{
		forwardMoveAngleOffset = v;
	}

	public void SetIgnoreBarrier(bool b)
	{
		ignoreBarrier = b;
	}

	public void SetInputMoveDir(MyVector3 v)
	{
		inputMoveDir = v;
	}

	public void SetRunFactor(MyFloat v)
	{
		runFactor = v;
	}

	public void SetRandomOffset(MyVector3 v)
	{
		randomOffset = v;
	}

	public void SetRotationType(ERotationType v)
	{
		rotationType = v;
	}

	public void SetMoveType(EMoveType type)
	{
		moveType = type;
	}

	public void SetFaceToDirection(MyVector3 value)
	{
		faceTo = value;
	}

	public void SetPoint(MyVector3 value)
	{
		point = value;
	}

	public void SetFollowingTarget(Entity value, MyVector3 offset)
	{
		followingTarget = value;
		followOffset = offset;
	}

	public void SetResultantSpeed(MyVector3 dir)
	{
		resultantSpeed = dir;
	}

	public void SetDelay(MyFloat value)
	{
		delay = value;
	}

	public void SetGravity(MyFloat value)
	{
		gravity = value;
	}

	public void SetCoefficient(MyFloat value)
	{
		coefficient = value;
	}

	public void SetRailControl(RuntimeRail railControl)
	{
		this.railControl = railControl;
	}

	public void SetFollowEntity(EntityHandle followEntity)
	{
		this.followEntity = followEntity;
	}

	public override void OnReset()
	{
		base.OnReset();
		railControl = null;
		followEntity = null;
		m_ignoreBarrierBlockCounter = 0;
		m_ignoreEntityBlockCounter = 0;
		m_ignoreEntityBeBlockerCounter = 0;
		CurMoveSpeed = MyFloat.Zero;
		inputMoveDir = MyVector3.zero;
		ignoreBarrier = false;
		resultantSpeed = MyVector3.zero;
		forwardMoveAngleOffset = 0;
		moveDirection = Vector3.zero;
		runFactor = MyFloat.Zero;
		coefficient = MyFloat.Zero;
		gravity = MyFloat.Zero;
		IsOpenORCA = false;
		moveType = EMoveType.None;
		faceTo = MyVector3.zero;
		point = MyVector3.zero;
		rotationType = ERotationType.MoveDirection;
		followingTarget = null;
		followOffset = MyVector3.zero;
		randomOffset = MyVector3.zero;
		nextMoveTarget = MyVector3.zero;
		delay = MyFloat.Zero;
		m_navPoint.Clear();
		m_currentNavIndex = -1;
		logicPosition = MyVector3.zero;
		isRotating = false;
		IsJumping = false;
		OnStableGround = false;
		OnAnyGround = false;
		Velocity = Vector3.zero;
		m_forceOpenSlide = false;
		m_ignoreSlideCounter = 0;
		m_cantPushCounter = 0;
		m_cantBePushedCounter = 0;
		isFastRun = false;
		movementInput = Vector2.zero;
	}
}

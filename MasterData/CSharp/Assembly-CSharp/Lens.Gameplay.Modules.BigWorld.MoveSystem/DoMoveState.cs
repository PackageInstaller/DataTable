using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class DoMoveState : IClass
{
	private float _targetSpeed;

	private Vector3 _currentDirection;

	private Vector3 _currentVelocity;

	private Vector3 _targetVelocity;

	private EFsmStateType fsmStateType;

	public float CurrentSpeed { get; set; }

	public float TargetSpeed
	{
		get
		{
			return _targetSpeed;
		}
		set
		{
			_targetSpeed = value;
		}
	}

	public Vector3 CurrentDirection
	{
		get
		{
			return _currentDirection;
		}
		set
		{
			_currentDirection = value;
		}
	}

	public Vector3 TargetDirection { get; set; }

	public Vector3 CurrentVelocity
	{
		get
		{
			return _currentVelocity;
		}
		set
		{
			_currentVelocity = value;
		}
	}

	public Vector3 TargetVelocity
	{
		get
		{
			return _targetVelocity;
		}
		set
		{
			_targetVelocity = value;
		}
	}

	public Quaternion CurrentRotation { get; set; }

	public Quaternion TargetRotation { get; set; }

	public Vector3 Destination { get; set; }

	public bool NeedRotateWithRootOffset { get; set; }

	public float LocomotionX { get; set; }

	public float LocomotionZ { get; set; }

	public bool NeedPhysic { get; set; }

	public ControlProperty.EMoveType TargetMoveType { get; set; }

	public EFsmStateType FsmStateType
	{
		get
		{
			return fsmStateType;
		}
		set
		{
			LastFsmStateType = fsmStateType;
			fsmStateType = value;
		}
	}

	public EFsmStateType LastFsmStateType { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		CurrentSpeed = 0f;
		TargetSpeed = 0f;
		CurrentDirection = Vector3.zero;
		TargetDirection = Vector3.zero;
		CurrentVelocity = Vector3.zero;
		TargetVelocity = Vector3.zero;
		CurrentRotation = Quaternion.identity;
		TargetRotation = Quaternion.identity;
		Destination = Vector3.zero;
		NeedRotateWithRootOffset = false;
		FsmStateType = EFsmStateType.None;
		LastFsmStateType = EFsmStateType.None;
		LocomotionX = 0f;
		LocomotionZ = 0f;
	}
}

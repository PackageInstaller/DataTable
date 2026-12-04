using System;
using System.Collections.Generic;
using BoBo.CharacterControllerFramework.Internal;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidBaseLayerFSM : IAnimationLayerFSM, IResetable
{
	[Header("归属的主状态机")]
	public HumanoidAnimationFSM OwnerFSM;

	[Header("角色状态机参数")]
	public HumanoidFsmParameter Parameter;

	[Header("当前基础层状态")]
	private IState currentState;

	[Header("当前基础层状态名称")]
	[SerializeField]
	private EHumanoidBaseLayerState currentStateType;

	[Header("基础层状态的注册列表")]
	private Dictionary<EHumanoidBaseLayerState, IState> states = new Dictionary<EHumanoidBaseLayerState, IState>();

	[Header("触发变向的阈值")]
	private float turnThreshold = 0.8f;

	private readonly Vector2 Up = new Vector2(1f, 0f);

	private readonly Vector2 Down = new Vector2(-1f, 0f);

	private readonly Vector2 Left = new Vector2(0f, 1f);

	private readonly Vector2 Right = new Vector2(0f, -1f);

	public World OwnerWorld { get; private set; }

	public Entity OwnerEntity { get; set; }

	public int GetCurrentStateType()
	{
		return (int)currentStateType;
	}

	public HumanoidBaseLayerFSM(World world, Entity ownerEntity, HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerWorld = world;
		OwnerEntity = ownerEntity;
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public HumanoidBaseLayerFSM()
	{
	}

	public void Init(World world, Entity ownerEntity, HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerWorld = world;
		OwnerEntity = ownerEntity;
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public void SetStates(Dictionary<EHumanoidBaseLayerState, IState> _states)
	{
		states = _states;
	}

	public void AddStates(EHumanoidBaseLayerState type, IState state)
	{
		states.set_Item(type, state);
	}

	public void SetCapacity(int capacity)
	{
		states.EnsureCapacity(capacity);
	}

	public void Start()
	{
		if (Parameter.bIsFallingState || (Parameter.AirState != EAirState.Grounded && !Parameter.bAirStateIsLanding))
		{
			TransitionState(EHumanoidBaseLayerState.BaseFalling, 0f);
		}
		else
		{
			TransitionState(EHumanoidBaseLayerState.BaseIdle, 0f);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (currentState != null)
		{
			CalcAnimation(deltaTime);
			currentState.OnUpdate(deltaTime);
		}
	}

	public void ClearState()
	{
		if (Parameter.bIsPlayer)
		{
			currentState.Reset();
			TransitionState(EHumanoidBaseLayerState.BaseIdle);
		}
	}

	public void ShutDown()
	{
		CommonObjectPool.Instance().RecycleContainerAllToPool(states);
		states.Clear();
	}

	private void CalcAnimation(float deltaTime)
	{
		if (Parameter.bIsPlayer)
		{
			GetVelocityToLerp(deltaTime);
		}
	}

	public bool BaseCheckTransition()
	{
		if (Parameter.bIsDead)
		{
			TransitionState(EHumanoidBaseLayerState.BaseIdle, 0f);
			return true;
		}
		if (Parameter.bIsRepelState)
		{
			TransitionState(EHumanoidBaseLayerState.BaseRepel);
			return true;
		}
		return false;
	}

	public void TransitionState(EHumanoidBaseLayerState state, float FadeInTime = 0.25f)
	{
		if (currentState != null)
		{
			currentState.OnExit();
		}
		currentStateType = state;
		currentState = states.get_Item(state);
		OwnerFSM.SetCurrentBaseLayerState(state);
		currentState.OnEnter(FadeInTime);
	}

	private float Remap(float value, float from1, float to1, float from2, float to2)
	{
		return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
	}

	public void GetVelocityToLerp(float deltaTime)
	{
		Vector3 vector = ((!Parameter.bIsLocalPlayer) ? BoBo.CharacterControllerFramework.Internal.Math.GetNewBaseAxisMatrix4x4(Parameter.Owner.transform.forward, new Vector3(0f, 1f, 0f)).MultiplyVector(Parameter.DesiredVelocity) : (new Vector3(Parameter.PlayerInput.y, 0f, Parameter.PlayerInput.x).normalized * Parameter.DesiredVelocity.magnitude));
		float num = 0f;
		bool flag = Mathf.Abs(vector.x) > Mathf.Abs(vector.z);
		if (vector.x != 0f && vector.z != 0f)
		{
			num = (flag ? (vector.z / vector.x) : (vector.x / vector.z));
		}
		float num2 = 0f;
		float num3 = 0f;
		if (flag)
		{
			num2 = Mathf.Sign(vector.x) * Mathf.Clamp01(Mathf.Abs(vector.x));
			num3 = num2 * num;
		}
		else
		{
			num3 = Mathf.Sign(vector.z) * Mathf.Clamp01(Mathf.Abs(vector.z));
			num2 = num3 * num;
		}
		Vector2 vector2 = new Vector2(num2, num3);
		Parameter.TargetVelocity = vector2;
		if (!Parameter.bUseLowLevelAnim && (Parameter.RawVelocity.magnitude > turnThreshold || Parameter.bShouldTurn))
		{
			if (Parameter.AirState == EAirState.Grounded && Parameter.bIsSprintState && Parameter.PlayerTheoryAcceleration != Vector3.zero && !Parameter.bIsDash)
			{
				float num4 = Vector2.Angle(Parameter.RawVelocity, vector2);
				Vector2 normalized = new Vector2(Parameter.PlayerTheoryAcceleration.x, Parameter.PlayerTheoryAcceleration.z).normalized;
				Vector2 normalized2 = new Vector2(Parameter.PlayerForwardVector.x, Parameter.PlayerForwardVector.z).normalized;
				Vector2 normalized3 = new Vector2(Parameter.PlayerRightVector.x, Parameter.PlayerRightVector.z).normalized;
				if (Parameter.bShouldTurn)
				{
					float num5 = 1f;
					num5 = ((!((double)(float)math.abs(Parameter.turnDirection) < 1.5)) ? math.abs(Vector2.Dot(normalized3, normalized)) : math.abs(Vector2.Dot(normalized2, normalized)));
					if (num5 < 0.15f)
					{
						Parameter.bShouldTurn = false;
						Parameter.turnDirection = 0;
					}
				}
				float num6 = Vector2.SignedAngle(normalized2, normalized);
				if (MathF.Abs(num6 - Parameter.lastFromForward) > 0.01f)
				{
					Parameter.lastDiffFromForward = Parameter.lastFromForward;
					Parameter.lastFromForward = num6;
				}
				if (num4 > 135f || Parameter.bShouldTurn)
				{
					Parameter.turnDirection = GetTurnDir(num6);
					if (!Parameter.bShouldTurn)
					{
						Parameter.bShouldTurn = true;
					}
				}
			}
			else
			{
				Parameter.bShouldTurn = false;
				Parameter.turnDirection = 0;
			}
		}
		if ((Parameter.LocomotionTarget == ELocomotionTarget.Sprint || Parameter.LocomotionTarget == ELocomotionTarget.Gallop) && Parameter.bIsPlayer && Parameter.AnimLocomotionTarget == ELocomotionTarget.Walk)
		{
			Parameter.RawVelocity = Parameter.TargetVelocity;
		}
		else if (!Parameter.stopUpdateVelocityInterp)
		{
			Parameter.RawVelocity = BoBo.CharacterControllerFramework.Internal.Math.FInterpTo(Parameter.RawVelocity, Parameter.TargetVelocity, deltaTime, Parameter.updateVelocityInterpSpeed);
		}
		float num7 = 0f;
		if (Parameter.RawVelocity.magnitude > 0.1f)
		{
			num7 = Vector2.SignedAngle(Up, Parameter.RawVelocity);
		}
		Vector2 forward = Parameter.RawVelocity.normalized;
		float x = Parameter.DefaultVelocityInterpSpeed;
		float moveCompensationYaw = 0f;
		if (Parameter.bShouldTurn)
		{
			if (OwnerFSM.BoneLeanController != null)
			{
				moveCompensationYaw = GetMoveLeanYawOnShouldTurn(num7, ref forward);
			}
			x = ((Mathf.Abs(num7) <= 90f) ? Parameter.forwardVelocityInterpSpeed : Parameter.backwardVelocityInterpSpeed);
		}
		else if ((Parameter.LocomotionTarget == ELocomotionTarget.Sprint || Parameter.LocomotionTarget == ELocomotionTarget.Gallop) && Parameter.bIsPlayer)
		{
			if (OwnerFSM.BoneLeanController != null)
			{
				if (Parameter.AnimLocomotionTarget == ELocomotionTarget.Walk && Mathf.Abs(Mathf.Abs(num7) - 135f) <= 0.01f)
				{
					float num8 = Mathf.Sign(num7);
					Parameter.lastAngleFromUp = num8 * 135.01f;
					Parameter.lastDifferentAngleFromUp = num8 * 135.01f;
				}
				moveCompensationYaw = ((!Mathf.Approximately(num7, 135f) && !Mathf.Approximately(num7, -135f)) ? GetMoveLeanYaw(num7, ref forward) : GetMoveLeanYaw(Parameter.lastDifferentAngleFromUp, ref forward));
			}
			x = ((Mathf.Abs(num7) <= 90f) ? Parameter.forwardVelocityInterpSpeed : Parameter.backwardVelocityInterpSpeed);
		}
		Parameter.moveCompensationYaw = moveCompensationYaw;
		if (MathF.Abs(num7 - Parameter.lastAngleFromUp) > 0.01f)
		{
			Parameter.lastDifferentAngleFromUp = Parameter.lastAngleFromUp;
			Parameter.lastAngleFromUp = num7;
		}
		x = math.clamp(x, 0f, 20f);
		Parameter.currentVelocityInterpSpeed = BoBo.CharacterControllerFramework.Internal.Math.FInterpTo(Parameter.currentVelocityInterpSpeed, x, deltaTime, 3f);
		Parameter.CurrentVelocity = BoBo.CharacterControllerFramework.Internal.Math.FInterpTo(Parameter.CurrentVelocity, forward * Parameter.RawVelocity.magnitude, deltaTime, Parameter.currentVelocityInterpSpeed);
	}

	public void Reset()
	{
		currentStateType = EHumanoidBaseLayerState.BaseIdle;
		currentState = null;
	}

	private float GetMoveLeanYawOnShouldTurn(float signedAngleFromUp, ref Vector2 forward)
	{
		float result = 0f;
		switch ((ETurnDirection)Parameter.turnDirection)
		{
		case ETurnDirection.L2R:
		case ETurnDirection.R2L:
			if (signedAngleFromUp >= 45f && signedAngleFromUp < 135f)
			{
				forward = Left;
				result = signedAngleFromUp - 90f;
			}
			else if (signedAngleFromUp <= -45f && signedAngleFromUp > -135f)
			{
				forward = Right;
				result = signedAngleFromUp + 90f;
			}
			break;
		case ETurnDirection.F2B:
		case ETurnDirection.B2F:
		{
			if (signedAngleFromUp <= 90f && signedAngleFromUp >= -90f)
			{
				result = signedAngleFromUp;
				break;
			}
			forward = Down;
			float num = 180f - signedAngleFromUp;
			if (signedAngleFromUp < 0f)
			{
				num = -180f - signedAngleFromUp;
			}
			num *= -1f;
			result = num;
			break;
		}
		}
		return result;
	}

	private int GetTurnDir(float angleFromForward)
	{
		if (angleFromForward < -45f && angleFromForward > -135f)
		{
			return -2;
		}
		if (angleFromForward > 45f && angleFromForward < 135f)
		{
			return 2;
		}
		if (angleFromForward <= 45f && angleFromForward >= -45f)
		{
			return 1;
		}
		if (angleFromForward >= 135f || angleFromForward <= -135f)
		{
			return -1;
		}
		return 0;
	}

	private float GetMoveLeanYaw(float signedAngleFromUp, ref Vector2 forward)
	{
		float result = 0f;
		if (signedAngleFromUp <= -90f && signedAngleFromUp > -135f)
		{
			forward = Right;
			result = signedAngleFromUp + 90f;
		}
		else if (signedAngleFromUp >= 90f && signedAngleFromUp < 135f)
		{
			forward = Left;
			result = signedAngleFromUp - 90f;
		}
		else if (signedAngleFromUp >= 135f || signedAngleFromUp <= -135f)
		{
			forward = Down;
			float num = 180f - signedAngleFromUp;
			if (signedAngleFromUp < 0f)
			{
				num = -180f - signedAngleFromUp;
			}
			num *= -1f;
			result = num;
		}
		return result;
	}
}

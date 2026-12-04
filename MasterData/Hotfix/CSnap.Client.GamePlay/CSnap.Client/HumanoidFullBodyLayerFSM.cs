using BoBo.CharacterControllerFramework.Internal;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyLayerFSM : IAnimationLayerFSM, IResetable
{
	[Header("归属的主状态机")]
	public HumanoidAnimationFSM OwnerFSM;

	[Header("角色状态机参数")]
	public HumanoidFsmParameter Parameter;

	[Header("当前全身层状态")]
	private IState currentState;

	[Header("当前全身层状态名称")]
	[SerializeField]
	private EHumanoidFullBodyLayerState currentStateType;

	[Header("基础层状态的注册列表")]
	private IState[] states = new IState[12];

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

	public bool GetIsInFalling()
	{
		if (!Parameter.bIsFallingState)
		{
			if (Parameter.AirState != EAirState.Grounded && !Parameter.bAirStateIsLanding)
			{
				return Parameter.AirState != EAirState.Suspend;
			}
			return false;
		}
		return true;
	}

	public HumanoidFullBodyLayerFSM()
	{
	}

	public HumanoidFullBodyLayerFSM(World world, Entity ownerEntity, HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerWorld = world;
		OwnerEntity = ownerEntity;
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public void Init(World world, Entity ownerEntity, HumanoidAnimationFSM ownerFsm, HumanoidFsmParameter parameter)
	{
		OwnerWorld = world;
		OwnerEntity = ownerEntity;
		OwnerFSM = ownerFsm;
		Parameter = parameter;
	}

	public void SetStates(IState[] _states)
	{
		states = _states;
	}

	public void AddStates(EHumanoidFullBodyLayerState type, IState state)
	{
		states[(int)type] = state;
	}

	public void TransitionState(EHumanoidFullBodyLayerState state, float FadeInTime = 0.25f)
	{
		if (currentState != null)
		{
			currentState.OnExit();
		}
		int num = (int)state;
		if (num < 0 || num >= states.Length)
		{
			state = EHumanoidFullBodyLayerState.BaseIdle;
			num = (int)state;
		}
		IState state2 = states[num];
		if (state2 == null)
		{
			state = EHumanoidFullBodyLayerState.BaseIdle;
			state2 = states[(int)state];
		}
		currentStateType = state;
		currentState = state2;
		OwnerFSM.SetCurrentGPUAnimLayerState(state);
		currentState.OnEnter(FadeInTime);
	}

	public void Start()
	{
		TransitionState(EHumanoidFullBodyLayerState.BaseIdle, 0f);
	}

	private void CalcAnimation(float deltaTime)
	{
		GetVelocityToLerp(deltaTime);
	}

	public void OnUpdate(float deltaTime)
	{
		if (currentState != null)
		{
			CalcAnimation(deltaTime);
			currentState.OnUpdate(deltaTime);
		}
	}

	private float Remap(float value, float from1, float to1, float from2, float to2)
	{
		return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
	}

	public void GetVelocityToLerp(float deltaTime)
	{
		float num = 0f;
		float magnitude = Parameter.DesiredVelocity.magnitude;
		if (magnitude > 0f)
		{
			float magnitude2 = Parameter.PlayerVelocity.magnitude;
			num = Remap(magnitude2, 0f, magnitude, Parameter.VelocityRemapRange.x, Parameter.VelocityRemapRange.y);
		}
		Vector3 vector = ((!Parameter.bIsLocalPlayer) ? BoBo.CharacterControllerFramework.Internal.Math.GetNewBaseAxisMatrix4x4(Parameter.Owner.transform.forward, new Vector3(0f, 1f, 0f)).MultiplyVector(Parameter.DesiredVelocity.normalized * num) : (new Vector3(Parameter.PlayerInput.y, 0f, Parameter.PlayerInput.x).normalized * num));
		float num2 = 0f;
		bool flag = Mathf.Abs(vector.x) > Mathf.Abs(vector.z);
		if (vector.x != 0f && vector.z != 0f)
		{
			num2 = (flag ? (vector.z / vector.x) : (vector.x / vector.z));
		}
		float num3 = 0f;
		float num4 = 0f;
		if (flag)
		{
			num3 = Mathf.Sign(vector.x) * Mathf.Clamp01(Mathf.Abs(vector.x));
			num4 = num3 * num2;
		}
		else
		{
			num4 = Mathf.Sign(vector.z) * Mathf.Clamp01(Mathf.Abs(vector.z));
			num3 = num4 * num2;
		}
		Vector2 vector2 = new Vector2(num3, num4);
		Parameter.TargetVelocity = vector2;
		if (Parameter.RawVelocity.magnitude > Parameter.turnThreshold)
		{
			float num5 = Vector2.Angle(Parameter.RawVelocity, vector2);
			Vector2 rhs = new Vector2(Parameter.PlayerTheoryAcceleration.x, Parameter.PlayerTheoryAcceleration.z);
			if (Parameter.AirState == EAirState.Grounded && Parameter.PlayerTheoryAcceleration != Vector3.zero && !Parameter.bIsDash)
			{
				Vector2 normalized = new Vector2(Parameter.PlayerForwardVector.x, Parameter.PlayerForwardVector.z).normalized;
				Vector2 normalized2 = new Vector2(Parameter.PlayerRightVector.x, Parameter.PlayerRightVector.z).normalized;
				if (Parameter.bShouldTurn)
				{
					float num6 = 1f;
					num6 = ((!((double)(float)math.abs(Parameter.turnDirection) < 1.5)) ? math.abs(Vector2.Dot(normalized2, rhs)) : math.abs(Vector2.Dot(normalized, rhs)));
					if (num6 < 0.15f)
					{
						Parameter.bShouldTurn = false;
						Parameter.turnDirection = 0;
					}
				}
				float num7 = Vector2.Dot(normalized, rhs);
				float num8 = Vector2.Dot(normalized2, rhs);
				if (num5 > 135f)
				{
					float num9 = math.abs(num7);
					float num10 = math.abs(num8);
					if (num9 >= num10)
					{
						if (num7 > 0.1f)
						{
							Parameter.turnDirection = 1;
						}
						else
						{
							Parameter.turnDirection = -1;
						}
					}
					else if (num8 > 0.1f)
					{
						Parameter.turnDirection = -2;
					}
					else
					{
						Parameter.turnDirection = 2;
					}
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
		if (!Parameter.stopUpdateVelocityInterp)
		{
			Parameter.RawVelocity = BoBo.CharacterControllerFramework.Internal.Math.FInterpTo(Parameter.RawVelocity, Parameter.TargetVelocity, deltaTime, Parameter.updateVelocityInterpSpeed);
		}
		Vector2 vector3 = Parameter.RawVelocity.normalized;
		float interpSpeed = Parameter.DefaultVelocityInterpSpeed;
		if ((Parameter.LocomotionTarget == ELocomotionTarget.Sprint || Parameter.LocomotionTarget == ELocomotionTarget.Gallop) && Parameter.bIsPlayer)
		{
			float num11 = 0f;
			if (Parameter.RawVelocity.magnitude > 0.1f)
			{
				num11 = Vector2.SignedAngle(Up, Parameter.RawVelocity);
			}
			if (OwnerFSM.BoneLeanController != null)
			{
				float moveCompensationYaw = 0f;
				if (num11 <= -90f && num11 > -135f)
				{
					vector3 = Right;
					moveCompensationYaw = num11 + 90f;
				}
				else if (num11 >= 90f && num11 < 135f)
				{
					vector3 = Left;
					moveCompensationYaw = num11 - 90f;
				}
				else if (num11 >= 135f || num11 <= -135f)
				{
					vector3 = Down;
					float num12 = 180f - num11;
					if (num11 < 0f)
					{
						num12 = -180f - num11;
					}
					num12 *= -1f;
					moveCompensationYaw = num12;
				}
				Parameter.moveCompensationYaw = moveCompensationYaw;
			}
			interpSpeed = ((Mathf.Abs(num11) <= 90f) ? Parameter.forwardVelocityInterpSpeed : Parameter.backwardVelocityInterpSpeed);
		}
		Vector2 target = vector3 * Parameter.RawVelocity.magnitude;
		target.x = Mathf.Clamp(target.x, -1f, 1f);
		target.y = Mathf.Clamp(target.y, -1f, 1f);
		Parameter.CurrentVelocity = BoBo.CharacterControllerFramework.Internal.Math.FInterpTo(Parameter.CurrentVelocity, target, deltaTime, interpSpeed);
	}

	public void ClearState()
	{
	}

	public void ShutDown()
	{
		if (states == null)
		{
			return;
		}
		for (int i = 0; i < states.Length; i++)
		{
			if (states[i] != null)
			{
				CommonObjectPool.Instance().RecycleToPool(ref states[i]);
				states[i] = null;
			}
		}
	}

	public void Reset()
	{
		currentState = null;
		currentStateType = EHumanoidFullBodyLayerState.BaseIdle;
	}
}

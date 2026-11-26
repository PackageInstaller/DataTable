using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class AnimatorSetter : IAnimatorSetter
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private static readonly string SpeedRate = "SpeedRate";

	private static readonly string MoveDirX = "MoveDirX";

	private static readonly string MoveDirZ = "MoveDirZ";

	private static readonly string RunTimeProperty = "RunTimeProperty";

	private static readonly string MoveStateEnum = "MoveStateEnum";

	private static readonly string InBattle = "InBattle";

	private static readonly string MoveDirection = "MoveDirection";

	private float m_moveDirXSharpness = 10f;

	private const string RunWorld = "Run_World";

	private const string RunBattle = "Run";

	private const string WalkBattle = "Walk";

	private const string RunStateParameter = "Run";

	private const string OnWalkParameter = "OnWalk";

	private const string RunSpeedRate = "RunSpeedRate";

	private const string WalkSpeedRate = "WalkSpeedRate";

	private const string Engage = "Engage";

	private const string EngageSpeedRate = "EngageSpeedRate";

	private const string EngageF = "EngageF";

	private const string EngageB = "EngageB";

	private MyFloat m_runWorldSpeed;

	private MyFloat m_SpeedReviseRatio;

	private MyFloat m_engageSpeed;

	private bool m_onWalk;

	private float m_Scale;

	private int m_RunSpeedRateHash;

	private int m_WalkSpeedRateHash;

	private int m_EngageSpeedRateHash;

	private int m_SpeedRateHash;

	private int m_MoveDirectionHash;

	private int m_MoveDirXHash;

	private int m_MoveDirZHash;

	private int m_RunTimePropertyHash;

	private int m_OnWalkParameterNameHash;

	private int m_RunStateParameterIndex;

	private int m_EngageIndex;

	private const float m_AbsChangeThreshold = 0.001f;

	private float m_LastRunSpeedRate;

	private float m_LastWalkSpeedRate;

	private float m_LastEngageSpeedRate;

	private float m_LastRunTimeProperty;

	private float m_LastSpeedRate;

	private float m_LastSpeedReviseRatio;

	private float m_runBattleRootMotionSpeed;

	private float m_runWorldRootMotionSpeed;

	private float m_engageFRootMotionSpeed;

	private float m_engageBRootMotionSpeed;

	private float m_engageRootMotionSpeed;

	private float m_walkBattleRootMotionSpeed;

	public void Init(EntityHandle _entity)
	{
		m_entity = _entity;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_data = entity.data;
		m_runWorldSpeed = m_data.aliveProperty.runWorldSpeed;
		m_SpeedReviseRatio = m_data.aliveProperty.SpeedReviseRatio;
		m_engageSpeed = m_data.aliveProperty.engageSpeed;
		m_Scale = m_data.GetModelScale().x;
		m_runBattleRootMotionSpeed = entity.GetStateRootMotionSpeed("Run", m_Scale);
		m_walkBattleRootMotionSpeed = entity.GetStateRootMotionSpeed("Walk", m_Scale);
		m_engageFRootMotionSpeed = entity.GetStateRootMotionSpeed("EngageF", m_Scale);
		m_engageBRootMotionSpeed = entity.GetStateRootMotionSpeed("EngageB", m_Scale);
		m_runWorldRootMotionSpeed = entity.GetStateRootMotionSpeed("Run_World", m_Scale);
		m_engageRootMotionSpeed = entity.GetStateRootMotionSpeed("Engage", m_Scale);
		m_RunSpeedRateHash = "RunSpeedRate".GetHashCode();
		m_WalkSpeedRateHash = "WalkSpeedRate".GetHashCode();
		m_EngageSpeedRateHash = "EngageSpeedRate".GetHashCode();
		m_SpeedRateHash = SpeedRate.GetHashCode();
		m_MoveDirectionHash = MoveDirection.GetHashCode();
		m_MoveDirXHash = MoveDirX.GetHashCode();
		m_MoveDirZHash = MoveDirZ.GetHashCode();
		m_RunTimePropertyHash = RunTimeProperty.GetHashCode();
		m_OnWalkParameterNameHash = "OnWalk".GetHashCode();
		m_RunStateParameterIndex = entity.state.GetIndex("Run");
		m_EngageIndex = entity.state.GetIndex("Engage");
	}

	public void SetAnimatorParam(DoMoveState m_state)
	{
		if (m_data.isMainControl)
		{
			bool flag = BattleManager.IsInBattle(m_entity);
			bool flag2 = m_entity.GetData<AliveData>().summonProperty.IsSummon();
			if (flag | flag2)
			{
				SetAnimatorParamLocalControlledBattle(m_state);
			}
			else
			{
				SetAnimatorParamLocalControlledWorld(m_state);
			}
		}
		else
		{
			SetAnimatorParamRemoteControlled(m_state);
		}
	}

	public void SetAnimatorParamLocalControlledBattle(DoMoveState m_state)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = entity.data.animator;
		if (!animator)
		{
			return;
		}
		float num = 0.001f;
		bool flag = true;
		bool flag2 = true;
		if (m_state.FsmStateType != EFsmStateType.None)
		{
			if (m_state.FsmStateType == EFsmStateType.Engage)
			{
				flag2 = false;
			}
			else if (m_state.FsmStateType == EFsmStateType.Run)
			{
				flag = false;
			}
		}
		m_SpeedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float num2 = 0f;
		num2 = ((entity.data.entityType != EEntityType.Pet || !(entity.data is PetData petData) || !petData.IsFloatGun()) ? m_state.CurrentVelocity.magnitude : Vector3.ProjectOnPlane(m_state.CurrentVelocity, Vector3.up).magnitude);
		if (flag2)
		{
			float num3 = (animator.hasRunBattle ? m_runBattleRootMotionSpeed : num2);
			float num4 = (animator.hasWalkBattle ? m_walkBattleRootMotionSpeed : num2);
			float num5 = Mathf.Clamp(num2 / num3, 0.5f, 5f);
			if (Mathf.Abs(num5 - m_LastRunSpeedRate) > num)
			{
				animator.SetFloat(m_RunSpeedRateHash, num5);
				m_LastRunSpeedRate = num5;
			}
			float num6 = Mathf.Clamp(num2 / num4, 0.5f, 3f);
			if (Mathf.Abs(num6 - m_LastWalkSpeedRate) > num)
			{
				animator.SetFloat(m_WalkSpeedRateHash, num6);
				m_LastWalkSpeedRate = num6;
			}
			bool flag3 = m_state.FsmStateType == EFsmStateType.Run || m_state.FsmStateType == EFsmStateType.RunWater || m_state.FsmStateType == EFsmStateType.RunWater;
			float num7 = (num3 - num4) * BattleConfigManager.Data.walkRunSpeedChangeRate + num4 + (float)((!flag3) ? 1 : (-1)) * num3 * BattleConfigManager.Data.walkRunSpeedBufferRate;
			bool flag4 = num2 < num7;
			if (m_onWalk != flag4)
			{
				animator.SetBool(m_OnWalkParameterNameHash, flag4);
				m_onWalk = flag4;
			}
			float num8 = 0f;
			if (m_runWorldSpeed == -1)
			{
				num8 = entity.GetTheoreticalSpeedNoScale(m_runWorldRootMotionSpeed, m_SpeedReviseRatio);
			}
			else
			{
				num8 = entity.GetTheoreticalSpeed(m_runWorldSpeed, m_SpeedReviseRatio, m_Scale);
				if (num8 == 0f)
				{
					num8 = 5f;
				}
			}
			float num9 = m_state.CurrentVelocity.magnitude / num8;
			if (Mathf.Abs(m_LastSpeedRate - num9) > num)
			{
				if (m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.MoveToPoint)
				{
					float deltaTime = Time.deltaTime;
					float t = 1f - Mathf.Exp((0f - m_moveDirXSharpness) * deltaTime);
					num9 = Mathf.Lerp(m_LastSpeedRate, num9, t);
				}
				animator.SetFloat(m_SpeedRateHash, num9);
				entity.data.doMoveProperty.speedRate = num9;
				m_LastSpeedRate = num9;
			}
		}
		if (entity.state.currentState.calculationVelocityType == EFsmCharacterVelocityType.RootMotion)
		{
			float num10 = (float)animator.GetCurrentStateNormalizedTime(0);
			float num11 = (float)animator.GetPreStateNormalizedTime(0);
			if (num11 > 0f)
			{
				num10 = num11;
			}
			float num12 = num10 % 1f;
			if (Mathf.Abs(num12 - m_LastRunTimeProperty) > num)
			{
				animator.SetFloat(m_RunTimePropertyHash, num12);
				m_LastRunTimeProperty = num12;
			}
		}
		Vector3 normalized = m_state.CurrentDirection.normalized;
		if (flag)
		{
			Vector3 vector = entity.transform.InverseTransformDirection(normalized);
			float deltaTime2 = Time.deltaTime;
			float t2 = 1f - Mathf.Exp((0f - m_moveDirXSharpness) * deltaTime2);
			float num13 = animator.GetFloat(m_MoveDirXHash);
			float num14 = Mathf.Lerp(num13, vector.x, t2);
			if (Mathf.Abs(num13 - num14) > num)
			{
				animator.SetFloat(m_MoveDirXHash, num14);
				entity.data.doMoveProperty.moveDirX = num14;
			}
			float num15 = animator.GetFloat(m_MoveDirZHash);
			float num16 = Mathf.Lerp(num15, vector.z, t2);
			if (Mathf.Abs(num15 - num16) > num)
			{
				animator.SetFloat(m_MoveDirZHash, num16);
				entity.data.doMoveProperty.moveDirZ = num16;
			}
			float num17 = num2;
			if (num16 >= 0f)
			{
				if (animator.HasEngageF)
				{
					num17 = m_engageFRootMotionSpeed;
				}
			}
			else if (animator.HasEngageB)
			{
				num17 = m_engageBRootMotionSpeed;
			}
			float num18 = Mathf.Clamp(num2 / num17, 0.5f, 3f);
			if (Mathf.Abs(num18 - m_LastEngageSpeedRate) > num)
			{
				animator.SetFloat(m_EngageSpeedRateHash, num18);
				m_LastEngageSpeedRate = num18;
			}
		}
		if (entity.data.entityType == EEntityType.Pet && entity.data is PetData petData2 && petData2.IsFloatGun())
		{
			if (m_state.TargetVelocity.magnitude == 0f && num2 < 0.0001f)
			{
				entity.state.SetBool(m_RunStateParameterIndex, v: false);
			}
			else if (num2 > 2f)
			{
				entity.state.SetBool(m_RunStateParameterIndex, v: true);
			}
			return;
		}
		Vector3 forward = m_data.transform.forward;
		Vector3 vector2 = Vector3.Cross(forward, normalized);
		float num19 = Vector3.Angle(forward.toXZ(), normalized.toXZ());
		animator.SetFloat(m_MoveDirectionHash, (vector2.y < 0f) ? (0f - num19) : num19);
		EFsmStateType eFsmStateType = entity.state.GetCurrentStateType();
		switch (eFsmStateType)
		{
		case EFsmStateType.RunWater:
		case EFsmStateType.RunAir:
			eFsmStateType = EFsmStateType.Run;
			break;
		case EFsmStateType.EngageWater:
		case EFsmStateType.EngageAir:
			eFsmStateType = EFsmStateType.Engage;
			break;
		}
		bool flag5 = m_data.controlProperty.currentMoveType != ControlProperty.EMoveType.Ground || m_data.characterControlProperty.IsGrounded();
		if ((m_state.FsmStateType != EFsmStateType.None && m_state.FsmStateType != eFsmStateType) & flag5)
		{
			if (m_state.FsmStateType == EFsmStateType.Run)
			{
				entity.state.SetBool(m_RunStateParameterIndex, v: true);
				entity.state.SetBool(m_EngageIndex, v: false);
			}
			else if (m_state.FsmStateType == EFsmStateType.Engage)
			{
				entity.state.SetBool(m_EngageIndex, v: true);
				entity.state.SetBool(m_RunStateParameterIndex, v: false);
			}
		}
		else if ((m_state.FsmStateType == EFsmStateType.None && (eFsmStateType == EFsmStateType.Run || eFsmStateType == EFsmStateType.Engage)) & flag5)
		{
			if (entity.state.currentState.calculationVelocityType != EFsmCharacterVelocityType.RootMotion)
			{
				float num20 = (animator.hasWalkBattle ? m_walkBattleRootMotionSpeed : num2);
				float num21 = ((eFsmStateType == EFsmStateType.Run) ? (0.5f * num20) : 0.01f);
				if (KiboDuelAPI.IsInKiBoDuel() || m_state.CurrentVelocity.magnitude < num21)
				{
					entity.state.SetBool(m_EngageIndex, v: false);
					entity.state.SetBool(m_RunStateParameterIndex, v: false);
				}
			}
		}
		else if (m_state.FsmStateType == EFsmStateType.None)
		{
			if (eFsmStateType != EFsmStateType.Engage)
			{
				entity.state.SetBool(m_EngageIndex, v: false);
			}
			if (eFsmStateType == EFsmStateType.Run)
			{
				entity.state.SetBool(m_RunStateParameterIndex, v: false);
			}
		}
	}

	public void SetAnimatorParamLocalControlledWorld(DoMoveState m_state)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = entity.data.animator;
		if (!animator)
		{
			return;
		}
		float num = 0.001f;
		if (entity.data.entityType == EEntityType.Monster && !BattleManager.IsInBattle(m_entity))
		{
			num *= 10f;
			if (entity.AOIDist3D > 45f)
			{
				num *= 10f;
			}
		}
		bool flag = true;
		bool flag2 = true;
		if (m_state.FsmStateType != EFsmStateType.None)
		{
			if (m_state.FsmStateType == EFsmStateType.Engage)
			{
				flag2 = false;
			}
			else if (m_state.FsmStateType == EFsmStateType.Run)
			{
				flag = false;
			}
		}
		m_SpeedReviseRatio = entity.data.aliveProperty.SpeedReviseRatio;
		float num2 = 0f;
		if (m_runWorldSpeed == -1)
		{
			num2 = entity.GetTheoreticalSpeedNoScale(m_runWorldRootMotionSpeed, m_SpeedReviseRatio);
		}
		else
		{
			num2 = entity.GetTheoreticalSpeed(m_runWorldSpeed, m_SpeedReviseRatio, m_Scale);
			if (num2 == 0f)
			{
				num2 = 5f;
			}
		}
		float num3 = m_state.CurrentVelocity.magnitude / num2;
		if (m_LastSpeedReviseRatio != m_SpeedReviseRatio)
		{
			m_LastSpeedReviseRatio = m_SpeedReviseRatio;
			if (animator.hasRunWorld & flag2)
			{
				float animationSpeed = entity.GetAnimationSpeed(m_runWorldRootMotionSpeed, m_runWorldSpeed, m_SpeedReviseRatio);
				if (Mathf.Abs(animationSpeed - m_LastRunSpeedRate) > num)
				{
					animator.SetFloat(m_RunSpeedRateHash, animationSpeed);
					m_LastRunSpeedRate = animationSpeed;
					entity.data.aliveProperty.hasRunRootmotion = true;
				}
			}
			if (animator.HasEngage & flag)
			{
				float animationSpeed2 = entity.GetAnimationSpeed(m_engageRootMotionSpeed, m_engageSpeed, m_SpeedReviseRatio);
				if (Mathf.Abs(animationSpeed2 - m_LastEngageSpeedRate) > num)
				{
					animator.SetFloat(m_EngageSpeedRateHash, animationSpeed2);
					m_LastEngageSpeedRate = animationSpeed2;
					entity.data.aliveProperty.hasEngageRootmotion = true;
				}
			}
			else if (animator.HasEngageF & flag)
			{
				float animationSpeed3 = entity.GetAnimationSpeed(m_engageFRootMotionSpeed, m_engageSpeed, m_SpeedReviseRatio);
				if (Mathf.Abs(animationSpeed3 - m_LastEngageSpeedRate) > num)
				{
					animator.SetFloat(m_EngageSpeedRateHash, animationSpeed3);
					entity.data.aliveProperty.hasEngageRootmotion = true;
				}
			}
		}
		else if (m_SpeedReviseRatio == 1 && (!(entity.data is PetData petData) || !petData.IsFloatGun()))
		{
			if (num3 > 1f)
			{
				if (animator.hasRunWorld & flag2)
				{
					float animationSpeed4 = entity.GetAnimationSpeed(m_runWorldRootMotionSpeed, m_state.CurrentVelocity.magnitude, m_SpeedReviseRatio);
					if (Mathf.Abs(animationSpeed4 - m_LastRunSpeedRate) > num)
					{
						animator.SetFloat(m_RunSpeedRateHash, animationSpeed4);
						m_LastRunSpeedRate = animationSpeed4;
						entity.data.aliveProperty.hasRunRootmotion = true;
					}
				}
			}
			else if ((animator.hasRunWorld & flag2) && Mathf.Abs(1f - m_LastRunSpeedRate) > num)
			{
				animator.SetFloat(m_RunSpeedRateHash, 1f);
				m_LastRunSpeedRate = 1f;
				entity.data.aliveProperty.hasRunRootmotion = true;
			}
		}
		if (entity.state.currentState.calculationVelocityType == EFsmCharacterVelocityType.RootMotion)
		{
			float num4 = (float)animator.GetCurrentStateNormalizedTime(0);
			float num5 = (float)animator.GetPreStateNormalizedTime(0);
			if (num5 > 0f)
			{
				num4 = num5;
			}
			float num6 = num4 % 1f;
			if (Mathf.Abs(num6 - m_LastRunTimeProperty) > num)
			{
				animator.SetFloat(m_RunTimePropertyHash, num6);
				m_LastRunTimeProperty = num6;
			}
		}
		if (flag2 && Mathf.Abs(m_LastSpeedRate - num3) > num)
		{
			if (m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.MoveToPoint)
			{
				float deltaTime = Time.deltaTime;
				float t = 1f - Mathf.Exp((0f - m_moveDirXSharpness) * deltaTime);
				num3 = Mathf.Lerp(m_LastSpeedRate, num3, t);
			}
			animator.SetFloat(m_SpeedRateHash, num3);
			entity.data.doMoveProperty.speedRate = num3;
			m_LastSpeedRate = num3;
		}
		Vector3 normalized = m_state.CurrentDirection.normalized;
		if (flag)
		{
			Vector3 vector = entity.transform.InverseTransformDirection(normalized);
			float deltaTime2 = Time.deltaTime;
			float t2 = 1f - Mathf.Exp((0f - m_moveDirXSharpness) * deltaTime2);
			float num7 = animator.GetFloat(m_MoveDirXHash);
			float num8 = Mathf.Lerp(num7, vector.x, t2);
			if (Mathf.Abs(num7 - num8) > num)
			{
				animator.SetFloat(m_MoveDirXHash, num8);
				entity.data.doMoveProperty.moveDirX = num8;
			}
			float num9 = animator.GetFloat(m_MoveDirZHash);
			float num10 = Mathf.Lerp(num9, vector.z, t2);
			if (Mathf.Abs(num9 - num10) > num)
			{
				animator.SetFloat(m_MoveDirZHash, num10);
				entity.data.doMoveProperty.moveDirZ = num10;
			}
		}
		if (entity.data.entityType == EEntityType.Pet && entity.data is PetData petData2 && petData2.IsFloatGun())
		{
			if (Mathf.Abs(1f - m_LastRunSpeedRate) > num)
			{
				animator.SetFloat(m_RunSpeedRateHash, 1f);
				m_LastRunSpeedRate = 1f;
			}
			float num11 = Vector3.ProjectOnPlane(m_state.CurrentVelocity, Vector3.up).magnitude / num2;
			if (Mathf.Abs(num11 - m_LastSpeedRate) > num)
			{
				animator.SetFloat(m_SpeedRateHash, num11);
				entity.data.doMoveProperty.speedRate = num11;
				m_LastSpeedRate = num11;
			}
			entity.state.SetBool(m_RunStateParameterIndex, v: true);
			return;
		}
		Vector3 forward = m_data.transform.forward;
		Vector3 vector2 = Vector3.Cross(forward, normalized);
		float num12 = Vector3.Angle(forward.toXZ(), normalized.toXZ());
		animator.SetFloat(m_MoveDirectionHash, (vector2.y < 0f) ? (0f - num12) : num12);
		EFsmStateType eFsmStateType = entity.state.GetCurrentStateType();
		switch (eFsmStateType)
		{
		case EFsmStateType.RunWater:
		case EFsmStateType.RunAir:
			eFsmStateType = EFsmStateType.Run;
			break;
		case EFsmStateType.EngageWater:
		case EFsmStateType.EngageAir:
			eFsmStateType = EFsmStateType.Engage;
			break;
		}
		bool flag3 = m_data.controlProperty.currentMoveType != ControlProperty.EMoveType.Ground || m_data.characterControlProperty.IsGrounded();
		if ((m_state.FsmStateType != EFsmStateType.None && m_state.FsmStateType != eFsmStateType) & flag3)
		{
			if (m_state.FsmStateType == EFsmStateType.Run)
			{
				entity.state.SetBool(m_RunStateParameterIndex, v: true);
				entity.state.SetBool(m_EngageIndex, v: false);
			}
			else if (m_state.FsmStateType == EFsmStateType.Engage)
			{
				entity.state.SetBool(m_EngageIndex, v: true);
				entity.state.SetBool(m_RunStateParameterIndex, v: false);
			}
		}
		else if ((m_state.FsmStateType == EFsmStateType.None && (eFsmStateType == EFsmStateType.Run || eFsmStateType == EFsmStateType.Engage)) & flag3)
		{
			if (entity.state.currentState.calculationVelocityType != EFsmCharacterVelocityType.RootMotion && (KiboDuelAPI.IsInKiBoDuel() || m_state.CurrentVelocity.magnitude < 0.01f))
			{
				entity.state.SetBool(m_EngageIndex, v: false);
				entity.state.SetBool(m_RunStateParameterIndex, v: false);
			}
		}
		else if (m_state.FsmStateType == EFsmStateType.None)
		{
			if (eFsmStateType != EFsmStateType.Engage)
			{
				entity.state.SetBool(m_EngageIndex, v: false);
			}
			if (eFsmStateType == EFsmStateType.Run)
			{
				entity.state.SetBool(m_RunStateParameterIndex, v: false);
			}
		}
	}

	public void SetAnimatorParamRemoteControlled(DoMoveState m_state)
	{
	}

	public void Clear()
	{
		m_LastRunSpeedRate = 0f;
		m_LastWalkSpeedRate = 0f;
		m_LastEngageSpeedRate = 0f;
		m_LastRunTimeProperty = 0f;
		m_LastSpeedRate = 0f;
		m_LastSpeedReviseRatio = 0f;
	}
}

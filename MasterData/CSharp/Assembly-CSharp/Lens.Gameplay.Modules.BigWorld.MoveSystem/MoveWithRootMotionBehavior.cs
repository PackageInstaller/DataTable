using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class MoveWithRootMotionBehavior : SteeringBehavior
{
	private bool turnAroundExcuted;

	private float turnAroundValue;

	private int m_modeId;

	public Vector3 Destination { get; set; }

	public float LeftThreshHold { get; set; }

	public float RightThreshHold { get; set; }

	public bool IsTurnAround { get; set; }

	public bool IsForceWalk { get; set; }

	public bool IsBack { get; set; }

	public override void OnStart()
	{
		base.OnStart();
		if (m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "Locomotion")
		{
			if (m_modeId != -1)
			{
				m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Run, m_modeId);
				m_modeId = -1;
			}
			m_modeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveWithRootMotion, EFsmStateType.Run, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.RootMotion, EFsmRotationModeType.OrientWithRootMotion);
		}
		else if (!m_entity.GetEntity<AliveEntity>().data.animator.GetBool(AnimParamHash.Breaking))
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Locomotion", 0.25f);
		}
	}

	public override void Decorate(DoMoveState state)
	{
		AliveData data = m_entity.GetData<AliveData>();
		if (data.controlProperty.inWeakState || data.controlProperty.inLittleWeakState)
		{
			return;
		}
		if (m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "Locomotion")
		{
			if (m_modeId != -1)
			{
				m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Run, m_modeId);
				m_modeId = -1;
			}
			m_modeId = m_entity.GetEntity<AliveEntity>().state.SetStateMoveRotateMode(ESettingType.MoveWithRootMotion, EFsmStateType.Run, MoveRotateModeBehaviorData.ECombineType.Cover, EFsmCharacterVelocityType.RootMotion, EFsmRotationModeType.OrientWithRootMotion);
		}
		else if (!m_entity.GetEntity<AliveEntity>().data.animator.GetBool(AnimParamHash.Breaking))
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Locomotion", 0.25f);
		}
		state.FsmStateType = EFsmStateType.Run;
		bool isBattle = m_entity.GetEntity<AliveEntity>().data.animator.blackBoard.isBattle;
		float num = Vector3.Distance(m_entity.GetEntity<AliveEntity>().transform.position, Destination);
		string text = string.Empty;
		float locomotionZ;
		if (num <= LeftThreshHold || IsTurnAround)
		{
			locomotionZ = 0f;
		}
		else if (IsBack)
		{
			locomotionZ = -1f;
			text = "Walk";
		}
		else if ((LeftThreshHold < num && num < RightThreshHold) || IsForceWalk)
		{
			locomotionZ = 1f;
			text = "Walk";
		}
		else
		{
			locomotionZ = 2f;
			text = ((isBattle || !m_entity.GetEntity<AliveEntity>().data.animator.blackBoard.hasRunWorld) ? "Run" : "Run_World");
		}
		if (m_entity.entity is AliveEntity aliveEntity)
		{
			if (text == string.Empty)
			{
				state.TargetSpeed = 10f;
			}
			else if (aliveEntity.data.aliveProperty.runBattleSpeed == -1f)
			{
				float stateRootMotionSpeed = aliveEntity.GetStateRootMotionSpeed(text, aliveEntity.data.GetModelScale().x);
				stateRootMotionSpeed = aliveEntity.GetTheoreticalSpeedNoScale(stateRootMotionSpeed, aliveEntity.data.aliveProperty.SpeedReviseRatio);
				state.TargetSpeed = ((stateRootMotionSpeed > 0f) ? stateRootMotionSpeed : 10f);
			}
			else
			{
				float theoreticalSpeed = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeed(isBattle ? aliveEntity.data.aliveProperty.runBattleSpeed : aliveEntity.data.aliveProperty.runWorldSpeed, aliveEntity.data.aliveProperty.SpeedReviseRatio, aliveEntity.data.GetModelScale().x);
				state.TargetSpeed = ((theoreticalSpeed > 0f) ? theoreticalSpeed : 10f);
			}
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Vector3 vector = Destination - position;
		vector.y = 0f;
		vector.Normalize();
		state.TargetDirection = vector;
		state.TargetVelocity = vector * state.TargetSpeed;
		state.LocomotionZ = locomotionZ;
		Vector3 vector2 = m_entity.GetEntity<AliveEntity>().transform.InverseTransformDirection(vector);
		float num2 = Vector3.Angle(m_entity.GetEntity<AliveEntity>().transform.forward, vector) / 90f;
		if (!IsTurnAround)
		{
			num2 = Mathf.Min(Mathf.Abs(num2), 0.5f);
		}
		if (vector2.x < 0f)
		{
			num2 = 0f - num2;
		}
		if (IsTurnAround || IsBack)
		{
			if (!turnAroundExcuted)
			{
				state.LocomotionX = num2;
				turnAroundValue = num2;
				turnAroundExcuted = true;
			}
			else if (turnAroundExcuted)
			{
				state.LocomotionX = turnAroundValue;
			}
		}
		else
		{
			state.LocomotionX = num2;
		}
	}

	public void ChangeDestination(Vector3 dest)
	{
		if (!(Destination == dest))
		{
			Destination = dest;
		}
	}

	public override void OnReset()
	{
		if (m_modeId != -1)
		{
			m_entity.GetEntity<AliveEntity>().state.UnSetStateMoveRotateMode(EFsmStateType.Run, m_modeId);
			m_modeId = -1;
		}
		base.OnReset();
		turnAroundExcuted = false;
		turnAroundValue = 0f;
	}
}

using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class KnockUpState : BaseState
{
	private bool hasLeave;

	private Vector3 m_dir;

	private float m_currentTime;

	private float m_duration;

	private AnimationCurve m_heightCurve;

	private AnimationCurve m_distanceCurve;

	private Vector3 m_velocity;

	private float m_lastTime;

	private float m_startHeight;

	private int m_knockUpId;

	private bool m_isLimitHeight;

	private float m_limitHeight;

	private bool m_hitIgnoreTimeScale;

	private float randomDistanceRatio;

	private float randomHeightRatio;

	private float m_lastDistanceSpeed;

	private float m_lastHeightSpeed;

	private float m_limitFallSpeed;

	private bool m_isPreRemote;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		if (m_currentTime > m_duration)
		{
			m_currentTime = m_duration;
			m_lastTime = m_currentTime - TimeManager.fixedDeltaTime;
		}
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 zero = Vector3.zero;
		if (m_distanceCurve != null && m_distanceCurve.keys.Length != 0)
		{
			if (m_currentTime <= m_duration)
			{
				float num = m_distanceCurve.Evaluate(m_currentTime) - m_distanceCurve.Evaluate(m_lastTime);
				num *= randomDistanceRatio;
				m_lastDistanceSpeed = num / blackBoard.deltaTime;
			}
			zero += m_dir * m_lastDistanceSpeed;
		}
		if (m_heightCurve != null && m_heightCurve.keys.Length != 0)
		{
			if (m_currentTime <= m_duration)
			{
				float num2 = m_heightCurve.Evaluate(m_currentTime) - m_heightCurve.Evaluate(m_lastTime);
				num2 *= randomHeightRatio;
				if (m_isLimitHeight && num2 > 0f)
				{
					AliveEntity entity = m_entity.GetEntity<AliveEntity>();
					if (entity.transform.position.y + num2 > entity.data.controlProperty.knockUpStartHeight + m_limitHeight)
					{
						num2 = entity.data.controlProperty.knockUpStartHeight + m_limitHeight - entity.transform.position.y;
						num2 = Mathf.Max(num2, 0f - m_limitFallSpeed);
					}
				}
				m_lastHeightSpeed = num2 / blackBoard.deltaTime;
			}
			zero.y = m_lastHeightSpeed;
		}
		return zero;
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.preRemoteEnableMovement)
		{
			OnLateFixedUpdate();
		}
		else
		{
			base.LateFixedUpdate();
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Enter(IFsmArgs args)
	{
		KnockUpStateArgs knockUpStateArgs = blackBoard.knockUpStateArgs;
		m_currentTime = 0f;
		m_lastTime = 0f;
		if (knockUpStateArgs != null && knockUpStateArgs.knockBackConfig != null)
		{
			m_duration = knockUpStateArgs.knockBackConfig.duration;
			m_distanceCurve = knockUpStateArgs.knockBackConfig.distanceCurve;
			m_heightCurve = knockUpStateArgs.knockBackConfig.heightCurve;
			m_dir = knockUpStateArgs.dir;
			m_knockUpId = knockUpStateArgs.id;
			m_isLimitHeight = knockUpStateArgs.knockBackConfig.isLimitHeight;
			m_limitHeight = knockUpStateArgs.knockBackConfig.limitHeight;
			m_hitIgnoreTimeScale = knockUpStateArgs.hitIgnoreTimeScale;
			m_limitFallSpeed = knockUpStateArgs.knockBackConfig.limitFallSpeed;
			m_isPreRemote = knockUpStateArgs.isPreRemote;
			knockUpStateArgs.isPreRemote = false;
		}
		int index = Random.Range(0, BattleConfigManager.Data.hitDistanceRandomRatio.Count);
		int index2 = Random.Range(0, BattleConfigManager.Data.hitHeightRandomRatio.Count);
		randomDistanceRatio = BattleConfigManager.Data.hitDistanceRandomRatio.get_Item(index);
		randomHeightRatio = BattleConfigManager.Data.hitHeightRandomRatio.get_Item(index2);
		base.Enter(args);
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		OnLeave();
		base.Leave(toStateId);
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.KnockUp);
			if (m_data is HeroData heroData)
			{
				heroData.SetUnderControlWarningState(EUnderControlWarningType.EKnockUp, isAdd: false);
			}
			if (m_hitIgnoreTimeScale)
			{
				TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, m_entity.GetEntity<AliveEntity>().data.entityId);
			}
			hasLeave = true;
			EnableMovement(enable: false);
			m_isPreRemote = false;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_heightCurve = null;
		m_distanceCurve = null;
	}

	protected override void EnterDefaultPose()
	{
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.KnockUp);
		if (m_data is HeroData heroData)
		{
			heroData.SetUnderControlWarningState(EUnderControlWarningType.EKnockUp, isAdd: true);
		}
		switch (m_data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			m_data.animator.Play("KnockUp", -1, BattleConfigManager.Data.knockUpNormalizedTime);
			break;
		case ControlProperty.EMoveType.Air:
			m_data.animator.Play("KnockUp_Air", -1, BattleConfigManager.Data.knockUpNormalizedTime);
			break;
		case ControlProperty.EMoveType.WaterSurface:
			m_data.animator.Play("KnockUp_Water", -1, BattleConfigManager.Data.knockUpNormalizedTime);
			break;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.PauseGroundConstraint();
		if (m_hitIgnoreTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, entity.data.entityId);
		}
		EnableMovement(enable: true);
		entity.state.SetBool(entity.state.globalData.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.data.animator.SetBool(AnimParamHash.OnGround, entity.data.characterControlProperty.IsGrounded());
	}

	private void EnableMovement(bool enable)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.isMainControl && !Macro.IsBattleSimulator && m_isPreRemote)
		{
			entity.data.characterControlProperty.PreRemoteEnableMovement(enable);
		}
	}

	public override void UpdateMovementDirectionType()
	{
		if (stateDataType != StateDataType.State || !(config is FsmStateData fsmStateData))
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.controlProperty.movementDirectionType == EMovementDirectionType.RemoteControlled && !entity.data.characterControlProperty.preRemoteEnableMovement)
		{
			calculationVelocityType = EFsmCharacterVelocityType.None;
			rotationModeType = EFsmRotationModeType.None;
			return;
		}
		EMovementDirectionTypeFlags eMovementDirectionTypeFlags = (EMovementDirectionTypeFlags)(1 << (int)m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType);
		foreach (MovementControlData movementDirectionDatum in fsmStateData.movementDirectionData)
		{
			if ((movementDirectionDatum.movementDirectionTypeFlags & eMovementDirectionTypeFlags) != 0)
			{
				calculationVelocityType = movementDirectionDatum.calculationVelocityType;
				rotationModeType = movementDirectionDatum.rotationModeType;
			}
		}
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.velocity = m_velocity;
		if (m_currentTime >= m_duration)
		{
			entity.state.ChangeState(EFsmStateType.Down);
		}
		entity.characterMovement.Move(blackBoard.deltaTime);
	}
}

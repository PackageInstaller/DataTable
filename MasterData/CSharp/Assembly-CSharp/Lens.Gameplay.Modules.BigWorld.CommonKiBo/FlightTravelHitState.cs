using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class FlightTravelHitState : BaseState
{
	private bool hasLeave;

	private bool resetEvade;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_velocity;

	private Vector3 m_lastVelocity;

	private Vector3 m_rootMotionVelocity;

	private float m_hitCompleteTime;

	private bool m_hitIgnoreTimeScale;

	private Transform m_hips;

	private float m_offset = 1f;

	private float m_clipLenghth;

	private float m_duration;

	public override void Enter(IFsmArgs args)
	{
		HitStateArgs hitStateArgs = blackBoard.hitStateArgs;
		hasLeave = false;
		resetEvade = false;
		float value = 0f;
		if (hitStateArgs.hitType == 1)
		{
			value = 1f;
		}
		else if (hitStateArgs.hitType == 2)
		{
			value = -1f;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!DebugCmdManager.blockDamagePerformance)
		{
			entity.data.animator.SetFloat(AnimParamHash.HitProperty, value);
		}
		string currentStateName = entity.data.animator.GetCurrentStateName(0);
		float fixedTime = 0.01f;
		TDBattleHitAnim data = TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetData(entity.data.unitConfig.id);
		bool flag = (double)m_hitCompleteTime * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap;
		if ((currentStateName == "FlightTravelHit") & flag)
		{
			fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
		}
		if (!DebugCmdManager.blockDamagePerformance)
		{
			entity.data.animator.PlayInFixedTime("FlightTravelHit", -1, fixedTime);
		}
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_hitIgnoreTimeScale = hitStateArgs.hitIgnoreTimeScale;
		m_hitCompleteTime = hitStateArgs.hitProtectedTime;
		base.Enter(args);
	}

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			if (m_currentTime >= BattleConfigManager.Data.hitProtectedTime)
			{
				OnLeave();
			}
			if (m_currentTime >= BattleConfigManager.Data.hitEvadeProtectedTime)
			{
				SetReceiveDodge();
			}
		}
		m_velocity = CalcDesiredVelocity();
		if (time >= m_hitCompleteTime)
		{
			OnLeave();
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

	public override void Leave(long toStateId)
	{
		OnLeave();
		if (resetEvade)
		{
			m_data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: false);
		}
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		base.Leave(toStateId);
	}

	private void SetReceiveDodge()
	{
		if (!resetEvade)
		{
			m_data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: true);
			resetEvade = true;
		}
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			m_data.controlProperty.SetCanAttack(canAttack: true);
			m_data.controlProperty.SetCanSkill(canSkill: true);
			hasLeave = true;
			if (m_hitIgnoreTimeScale)
			{
				TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, m_entity.GetEntity<AliveEntity>().data.entityId);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_hips = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_data.controlProperty.SetCanAttack(canAttack: false);
		m_data.controlProperty.SetCanSkill(canSkill: false);
		if (m_hitIgnoreTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, entity.data.entityId);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.velocity = m_velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 vector = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			vector += m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.RailMove) == EFsmCharacterVelocityType.RailMove && blackBoard.deltaTime > 0f)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			Vector3 vector2 = vector;
			vector2.z = 0f;
			Vector3 vector3 = entity.data.moveProperty.railOffset + vector2 * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector3, currentRadius);
			vector = (entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset) - entity.transform.position) / blackBoard.deltaTime;
			vector += blackBoard.skillVelocity;
		}
		return vector;
	}
}

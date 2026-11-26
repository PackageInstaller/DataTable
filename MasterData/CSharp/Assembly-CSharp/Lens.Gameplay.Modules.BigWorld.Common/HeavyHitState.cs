using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class HeavyHitState : BaseState
{
	private bool hasLeave;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_dir;

	private Vector3 m_velocity;

	private bool resetEvade;

	private float m_hitCompleteTime;

	private bool m_hitIgnoreTimeScale;

	private float m_duration;

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			if (m_currentTime >= BattleConfigManager.Data.heavyHitProtectedTime)
			{
				OnLeave();
			}
			if (m_currentTime >= BattleConfigManager.Data.heavyHitEvadeProtectedTime)
			{
				SetReceiveDodge();
			}
		}
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
		if (time >= m_hitCompleteTime)
		{
			OnLeave();
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 result = Vector3.zero;
		if (m_distanceCurve != null && m_currentTime <= m_duration)
		{
			float num = m_distanceCurve.Evaluate(m_currentTime);
			result = m_dir * (num - m_distanceCurve.Evaluate(m_lastTime)) / blackBoard.deltaTime;
		}
		return result;
	}

	public override void OnFixedUpdate()
	{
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
		HeavyHitStateArgs heavyHitStateArgs = blackBoard.heavyHitStateArgs;
		hasLeave = false;
		resetEvade = false;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_dir = heavyHitStateArgs.dir;
		m_hitIgnoreTimeScale = heavyHitStateArgs.hitIgnoreTimeScale;
		hasLeave = false;
		if (heavyHitStateArgs.knockBackConfig != null)
		{
			m_duration = heavyHitStateArgs.knockBackConfig.duration;
			m_distanceCurve = heavyHitStateArgs.knockBackConfig.distanceCurve;
		}
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero)
		{
			m_hitCompleteTime = BattleConfigManager.Data.hitProtectedTime;
		}
		else
		{
			float? stateLength = m_entity.GetEntity<AliveEntity>().data.animator.GetStateLength("Hit_H");
			if (stateLength.HasValue)
			{
				m_hitCompleteTime = stateLength.Value;
			}
			else
			{
				m_hitCompleteTime = heavyHitStateArgs.floatParam1;
			}
		}
		base.Enter(heavyHitStateArgs);
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		if (resetEvade)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: false);
		}
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		base.Leave(toStateId);
	}

	private void SetReceiveDodge()
	{
		if (!resetEvade)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Dodge, b: true);
			resetEvade = true;
		}
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.HeavyHit);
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
		m_distanceCurve = null;
		hasLeave = false;
		resetEvade = false;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_dir = Vector3.zero;
		m_velocity = Vector3.zero;
		m_hitCompleteTime = 0f;
		m_hitIgnoreTimeScale = false;
		m_duration = 0f;
	}

	protected override void EnterDefaultPose()
	{
		if (!DebugCmdManager.blockDamagePerformance)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			string currentStateName = entity.data.animator.GetCurrentStateName(0);
			float fixedTime = 0.01f;
			if (currentStateName == "Hit_H" && (double)m_hitCompleteTime * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap)
			{
				TDBattleHitAnim data = TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetData(entity.data.unitConfig.id);
				fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitHStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
			}
			entity.data.animator.PlayInFixedTime("Hit_H", -1, fixedTime);
		}
		ControlPropertyUtility.AddControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.HeavyHit);
		if (m_hitIgnoreTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, m_entity.GetEntity<AliveEntity>().data.entityId);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		SetVelocity(m_velocity, immediatelyMove: true, blackBoard.deltaTime);
	}
}

using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class HitState : BaseState
{
	private bool hasLeave;

	private bool resetEvade;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_dir;

	private Vector3 m_velocity;

	private Vector3 m_lastVelocity;

	private Vector3 m_rootMotionVelocity;

	private float m_hitCompleteTime;

	private bool m_hitIgnoreTimeScale;

	private float m_duration;

	public override void Enter(IFsmArgs args)
	{
		HitStateArgs hitStateArgs = blackBoard.hitStateArgs;
		hasLeave = false;
		resetEvade = false;
		if (!DebugCmdManager.blockDamagePerformance)
		{
			float value = 0f;
			if (hitStateArgs.hitType == 1)
			{
				value = 1f;
			}
			else if (hitStateArgs.hitType == 2)
			{
				value = -1f;
			}
			m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.HitProperty, value);
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			string currentStateName = entity.data.animator.GetCurrentStateName(0);
			float fixedTime = 0.01f;
			if (currentStateName == "Hit" && (double)m_hitCompleteTime * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap)
			{
				TDBattleHitAnim data = TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetData(entity.data.unitConfig.id);
				fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
			}
			entity.data.animator.PlayInFixedTime("Hit", -1, fixedTime);
		}
		m_distanceCurve = hitStateArgs.knockBackConfig?.distanceCurve;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_dir = hitStateArgs.dir;
		m_hitIgnoreTimeScale = hitStateArgs.hitIgnoreTimeScale;
		m_hitCompleteTime = hitStateArgs.hitProtectedTime;
		if (hitStateArgs.knockBackConfig != null)
		{
			m_duration = hitStateArgs.knockBackConfig.duration;
		}
		base.Enter(args);
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 result = Vector3.zero;
		if (m_distanceCurve != null && m_currentTime <= m_duration)
		{
			float num = m_distanceCurve.Evaluate(m_currentTime);
			result = m_dir * (num - m_distanceCurve.Evaluate(m_lastTime)) / blackBoard.deltaTime;
			m_lastTime = m_currentTime;
		}
		return result;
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
			ControlPropertyUtility.RemoveControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.Hit);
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
		m_lastVelocity = Vector3.zero;
		m_rootMotionVelocity = Vector3.zero;
		m_hitCompleteTime = 0f;
		m_hitIgnoreTimeScale = false;
		m_duration = 0f;
	}

	protected override void EnterDefaultPose()
	{
		ControlPropertyUtility.AddControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.Hit);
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

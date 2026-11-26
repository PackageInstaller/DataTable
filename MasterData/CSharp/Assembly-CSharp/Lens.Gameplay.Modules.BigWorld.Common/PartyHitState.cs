using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PartyHitState : BaseState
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
			if (currentStateName == "PartyHit" && (double)m_hitCompleteTime * entity.data.animator.GetCurrentStateNormalizedTime(0) < 0.001 * (double)BattleConfigManager.Data.continuousHitGap)
			{
				TDBattleHitAnim data = TDBaseTable<TDBattleHitAnimTable, TDBattleHitAnim, int>.GetData(entity.data.unitConfig.id);
				fixedTime = ((!(data == default(TDBattleHitAnim))) ? ((float)data.hitStartFrame * TimeManager.fixedDeltaTime) : ((float)BattleConfigManager.Data.continuousHitStartFrame * TimeManager.fixedDeltaTime));
			}
			entity.data.animator.PlayInFixedTime("PartyHit", -1, fixedTime);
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
		m_velocity = CalcDesiredVelocity();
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
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			ControlPropertyUtility.RemoveControlProperty(entity.data, EControlElementType.Hit);
			hasLeave = true;
			if (m_hitIgnoreTimeScale)
			{
				TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, entity.data.entityId);
			}
			entity.data.animator.SetBool(AnimParamHash.OverHurt, value: false);
		}
	}

	public override void OnReset()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OverHurt, value: false);
		base.OnReset();
		m_distanceCurve = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		ControlPropertyUtility.AddControlProperty(entity.data, EControlElementType.Hit);
		if (m_hitIgnoreTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, entity.data.entityId);
		}
		if (!DebugCmdManager.blockDamagePerformance)
		{
			entity.data.animator.SetBool(AnimParamHash.OverHurt, value: true);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		SetVelocity(m_velocity, immediatelyMove: true, blackBoard.deltaTime);
	}
}

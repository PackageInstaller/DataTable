using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class PlayerMoveAction : EntityAction
{
	private Vector3 m_playerStartPos;

	private Vector3 m_playerEndPos;

	private Vector3 m_targetPos;

	private float m_duration;

	private float m_time;

	private float m_evadeAnimDuartion;

	private MyCurve m_curve;

	private bool m_isFront;

	private bool m_animCompleted;

	private int m_collisionType;

	public override void OnEnter()
	{
		base.OnEnter();
		m_collisionType = m_entity.entity.data.collisionType;
		m_entity.entity.data.SetCollisionType(1024);
		m_time = 0f;
		m_curve = BattleConfigManager.Data.jointStrikeSkillDisplacementCurve;
		m_duration = BattleConfigManager.Data.jointStrikeSkillDisplacementTime;
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_playerStartPos = m_entity.entity.transform.worldPosition;
			m_playerEndPos = p_blackBoard.GetVector3Parameter("playerPlacePosition");
			m_targetPos = p_blackBoard.GetVector3Parameter("targetWorldPosition");
			m_entity.entity.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(m_targetPos - m_playerStartPos, Vector3.up));
			m_isFront = p_blackBoard.GetBoolParameter("isFront");
		}
		else
		{
			m_isFront = Vector3.Dot(m_entity.entity.transform.forward, m_entity.entity.state.globalData.movementDirection) > 0f;
		}
		m_entity.GetEntity<AliveEntity>().CrossFade(m_isFront ? "Evade_Front" : "Evade_Back", 0.1f);
		m_evadeAnimDuartion = m_entity.entity.data.animator.GetAnimatorStateLength(m_isFront ? "Evade_Front" : "Evade_Back", 0).Value;
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_entity.entity.deltaTimeFrame > 0f)
		{
			float time = m_time;
			m_time = Mathf.Clamp(m_time + m_entity.entity.deltaTimeFrame, 0f, m_duration);
			if (m_time > m_evadeAnimDuartion && !m_animCompleted)
			{
				m_animCompleted = true;
				m_entity.GetEntity<AliveEntity>().Play(m_isFront ? "Evade_FrontEnd" : "Evade_BackEnd");
			}
			if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
			{
				MyFloat myFloat = m_curve.Evaluate(m_time / m_duration);
				MyFloat myFloat2 = m_curve.Evaluate(time / m_duration);
				m_entity.GetEntity<AliveEntity>().Translate((m_playerEndPos - m_playerStartPos) * (myFloat - myFloat2) / m_entity.entity.deltaTimeFrame, -1f, accumulatedVelocity: true, ignoreGlobalTimeScale: true);
			}
		}
	}

	public override bool IsFinished()
	{
		return m_time >= m_duration;
	}

	public override void OnEnd()
	{
		base.OnEnd();
		m_entity.entity.data.SetCollisionType(m_collisionType);
		m_animCompleted = false;
	}
}

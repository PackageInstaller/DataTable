using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class PassiveMoveHandler
{
	private SceneActorBase m_actor;

	private Vector3 m_startPos;

	private Vector3 m_targetPos;

	private float m_curTime;

	public float duration;

	public Grid2D targetGridPos;

	public int actorId;

	public bool m_hideInMoveProcess;

	public bool IsEnd { get; set; }

	public void Start()
	{
		m_actor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		m_targetPos = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(targetGridPos);
		m_actor.SetHorizontalMotionRootRatio(0f);
		m_actor.SetVerticalMotionRootRatio(0f);
		m_startPos = m_actor.transform.position;
		m_curTime = 0f;
		if (m_hideInMoveProcess)
		{
			BattleSceneActor battleSceneActor = m_actor as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.ShowOrHideActorInCombatImmediately(_1: false);
			}
		}
	}

	public void Tick(float _1)
	{
		if (IsEnd)
		{
			return;
		}
		m_curTime += _1;
		float t = 1f;
		if (duration > 0f)
		{
			t = m_curTime / duration;
		}
		m_actor.transform.position = Vector3.Lerp(m_startPos, m_targetPos, t);
		if (m_curTime >= duration)
		{
			m_actor.transform.position = m_targetPos;
			m_actor.BattleActorInfo.RawLocation = targetGridPos;
			m_actor.BattleActorInfo._0024jtb(targetGridPos);
			if (m_hideInMoveProcess)
			{
				BattleSceneActor battleSceneActor = m_actor as BattleSceneActor;
				if (battleSceneActor != null)
				{
					battleSceneActor.ShowOrHideActorInCombatImmediately(_1: true);
				}
			}
			Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(actorId);
			IsEnd = true;
		}
		m_actor.AdjustActorPhysicsHeight();
	}
}

using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using DG.Tweening;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class PassiveMoveProcessClip : ActionProcessClip
{
	private SceneActorBase m_actor;

	private Grid2D m_targetLocation;

	public bool isHandledBefore;

	public bool isNeedHideActor;

	public override void OnRelease()
	{
		base.OnRelease();
		m_actor = null;
		isHandledBefore = false;
		isNeedHideActor = false;
	}

	protected override void OnStartClip()
	{
		ActionProcessPassiveMove actionProcessPassiveMove = m_actionProcess as ActionProcessPassiveMove;
		if (isHandledBefore)
		{
			End();
			return;
		}
		m_actor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessPassiveMove.m_owner._0024wgC());
		if (m_actor == null)
		{
			End();
			return;
		}
		m_targetLocation = actionProcessPassiveMove.m_location;
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_targetLocation);
		if (isInstant)
		{
			m_actor.transform.position = posFollowGrid2D;
			m_actor.BattleActorInfo.RawLocation = m_targetLocation;
			m_actor.BattleActorInfo._0024vTb(m_targetLocation);
			End();
		}
		else
		{
			isNeedHideActor = actionProcessPassiveMove.m_hideInMoveProcess;
			m_actor.SetHorizontalMotionRootRatio(0f);
			m_actor.SetVerticalMotionRootRatio(0f);
			BattleActorInfoManager.Instance.UpdateBattleActorVisibleState();
			Singleton<EventManager>.Instance._0024BOb(EventID.BattleSceneFogOfWarUpdate, isInstant);
			BeforeStartTween();
			DOTween.To(GetActorPos, SetActorPos, posFollowGrid2D, BattlePipelineTimeSetting.Instance.m_protectedForwardTime).OnUpdate(OnUpdateTween).OnComplete(OnEndTween);
		}
	}

	private void BeforeStartTween()
	{
		if (isNeedHideActor)
		{
			BattleSceneActor battleSceneActor = m_actor as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.ShowOrHideActorInCombatImmediately(p1: false);
			}
		}
	}

	protected override void OnEndClip()
	{
		Singleton<BattleSceneEffectManager>.Instance.UpdateChainEffectById(m_actionProcess.m_owner._0024wgC());
		base.OnEndClip();
	}

	private void OnEndTween()
	{
		m_actor.BattleActorInfo.RawLocation = m_targetLocation;
		m_actor.BattleActorInfo._0024vTb(m_targetLocation);
		if (isNeedHideActor)
		{
			BattleSceneActor battleSceneActor = m_actor as BattleSceneActor;
			if (battleSceneActor != null)
			{
				battleSceneActor.ShowOrHideActorInCombatImmediately(p1: true);
			}
		}
		End();
	}

	private void OnUpdateTween()
	{
		m_actor.AdjustActorPhysicsHeight();
	}

	private void SetActorPos(Vector3 p1)
	{
		m_actor.transform.position = p1;
	}

	private Vector3 GetActorPos()
	{
		return m_actor.transform.position;
	}
}

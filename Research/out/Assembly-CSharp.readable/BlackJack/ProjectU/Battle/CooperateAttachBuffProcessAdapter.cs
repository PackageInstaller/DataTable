using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class CooperateAttachBuffProcessAdapter : CooperateBaseProcessAdapter
{
	public override bool needWaitMainDramaTimelineEnd => true;

	public override bool needBlendTriggerOnEnd => false;

	protected override ProcessClip OnGetPerformanceClip()
	{
		SequenceProcessClip sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		if (!isScenePerformance && !needShowAnimation)
		{
			sequenceProcessClip.Add(CombatUIPerformProcessClip.Create(m_attackProcess));
			sequenceProcessClip.Add(GetOtherProcessClip());
			return sequenceProcessClip;
		}
		sequenceProcessClip.Add(CameraStartSceneOverlayProcessClip.Create(0.2f, 0.1f, SceneOverlayType.Cooperate));
		sequenceProcessClip.Add(GetCallbackClip(ShowActor));
		DramaTimeline handledDrama = GetHandledDrama("Cooperate_In01", p2: false, null);
		if (handledDrama != null)
		{
			sequenceProcessClip.Add(WaitDramaTimelineProcessClip.Create(handledDrama));
		}
		sequenceProcessClip.Add(m_dramaHandler.GetDramaTimelineProcessClip(out var p));
		handledDrama = GetHandledDrama("Cooperate_Out01", p2: false, null);
		if (handledDrama != null)
		{
			sequenceProcessClip.Add(WaitDramaTimelineProcessClip.Create(GetHandledDrama("Cooperate_Out01", p2: false, null), p2: false, HandleEnd));
		}
		else
		{
			sequenceProcessClip.Add(CallbackProcessClip.Create(HandleEnd));
		}
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		parallelProcessClip.Add(sequenceProcessClip);
		parallelProcessClip.Add(GetLastDramaFinishClip(p));
		return parallelProcessClip;
	}

	protected void ShowActor()
	{
		Vector3 point = new Vector3((float)m_cooperatePerformance.OffsetX / m_leader.transform.localScale.x, (float)m_cooperatePerformance.OffsetY / m_leader.transform.localScale.y, (float)m_cooperatePerformance.OffsetZ / m_leader.transform.localScale.z);
		Vector3 position = m_leader.transform.localToWorldMatrix.MultiplyPoint(point);
		m_attacker.transform.position = position;
		m_attacker.transform.forward = m_leader.transform.forward;
		m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene;
		if (Singleton<BattleSceneManager>.Instance.CurrentMapType == MapType.E_BATTLE)
		{
			Singleton<BattleSceneEffectManager>.Instance.ShowOrHideEffectWithActorId(m_attacker.ActorId, p2: false, p3: true);
		}
	}

	public void HandleEnd()
	{
		Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(0.5f, SceneOverlayType.Cooperate);
		attacker.SetAnimatorTrigger(attacker.AnimCtrl.cutIdleImmTriggerName);
		attacker.ResumeActorNormalPosition(p1: true);
		attacker.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
		attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene;
		attacker.ShowOrHideActor(p1: false);
	}
}

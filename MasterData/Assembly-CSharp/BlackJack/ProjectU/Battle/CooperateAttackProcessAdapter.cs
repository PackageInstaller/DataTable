using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CooperateAttackProcessAdapter : CooperateBaseProcessAdapter
{
	private bool m_isHandleEndOver;

	public override bool isLastProcess => true;

	public override bool needWaitMainDramaTimelineEnd => true;

	public override bool needBlendTriggerOnEnd => false;

	public override bool needFullAnim => true;

	public override void OnRelease()
	{
		m_isHandleEndOver = false;
		base.OnRelease();
	}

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
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		parallelProcessClip.Add(sequenceProcessClip);
		parallelProcessClip.Add(GetLastDramaFinishClip(p));
		return parallelProcessClip;
	}

	protected void ShowActor()
	{
		if (m_hitter != null)
		{
			m_attacker.transform.position = m_hitter.transform.position;
			m_attacker.transform.forward = m_hitter.transform.forward;
		}
	}

	protected override ProcessClip GetEndProcessClip()
	{
		if (!BattleStaticVar.isSkippingBattlePerformance)
		{
			return GetLoopDrama();
		}
		return null;
	}

	public override void ManualOver()
	{
		HandleEnd();
	}

	public void HandleEnd()
	{
		if (!m_isHandleEndOver)
		{
			m_isHandleEndOver = true;
			Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(0.5f, SceneOverlayType.Cooperate);
			attacker.SetAnimatorTrigger(attacker.AnimCtrl.cutIdleImmTriggerName);
			attacker.ResumeActorNormalPosition(p1: true);
			attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene;
			MonoSingleton<TimelineManager>.Instance.StopTimeline();
		}
	}

	protected ProcessClip GetLoopDrama()
	{
		DramaTimeline handledDrama = GetHandledDrama("Cooperate_Skill01_Loop", p2: true, null);
		if (handledDrama == null)
		{
			return null;
		}
		return WaitDramaTimelineProcessClip.Create(handledDrama);
	}
}

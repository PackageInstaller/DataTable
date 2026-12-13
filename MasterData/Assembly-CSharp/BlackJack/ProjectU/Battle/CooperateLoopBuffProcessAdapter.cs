using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class CooperateLoopBuffProcessAdapter : CooperateBaseProcessAdapter
{
	protected bool m_hasNextAttack;

	private bool m_isHandleEndOver;

	private DramaTimeline m_leaveSceneTimeline;

	public override bool needWaitMainDramaTimelineEnd => true;

	public override bool needBlendTriggerOnEnd => false;

	public override void OnRelease()
	{
		m_leaveSceneTimeline = null;
		m_isHandleEndOver = false;
		base.OnRelease();
	}

	protected override void OnPrepareGetClip()
	{
		base.OnPrepareGetClip();
		if (m_nextAttackProcessAdapter != null)
		{
			m_nextAttackProcessAdapter.overrideAttackEfxId = m_cooperatePerformance.OverrideHitEffectId;
		}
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
		ManualEndProcessClip endClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		DramaTimeline handledDrama = GetHandledDrama("Cooperate_In01", _1: false, ShowActor);
		if (handledDrama != null)
		{
			sequenceProcessClip.Add(WaitDramaTimelineProcessClip.Create(handledDrama, _1: true, () =>
			{
				endClip.End();
			}));
		}
		else
		{
			sequenceProcessClip.Add(CallbackProcessClip.Create(() =>
			{
				endClip.End();
			}));
		}
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		parallelProcessClip.Add(sequenceProcessClip);
		sequenceProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<SequenceProcessClip>();
		parallelProcessClip.Add(sequenceProcessClip);
		sequenceProcessClip.Add(GetLastDramaFinishClip(endClip));
		return parallelProcessClip;
	}

	protected override ProcessClip GetPreEndClip()
	{
		ProcessClip ;
		return m_dramaHandler.GetDramaTimelineProcessClip(out );
	}

	protected void ShowActor()
	{
		Vector3 point = new Vector3((float)m_cooperatePerformance.OffsetX / m_leader.transform.localScale.x, (float)m_cooperatePerformance.OffsetY / m_leader.transform.localScale.y, (float)m_cooperatePerformance.OffsetZ / m_leader.transform.localScale.z);
		Vector3 position = m_leader.transform.localToWorldMatrix.MultiplyPoint(point);
		m_attacker.transform.position = position;
		m_attacker.transform.forward = m_leader.transform.forward;
		m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene;
	}

	protected override ProcessClip GetEndProcessClip()
	{
		if (!BattleStaticVar.isSkippingBattlePerformance)
		{
			m_nextAttackProcessAdapter.RegisterEnd(CooperateEnd);
			return GetLoopDrama();
		}
		return null;
	}

	public virtual void CooperateEnd()
	{
		Singleton<BattleSceneManager>.Instance.FinishSceneOverlay(0.5f, SceneOverlayType.Cooperate);
		if (!m_isHandleEndOver)
		{
			m_leaveSceneTimeline = GetHandledDrama("Cooperate_Out01", _1: false, null);
			if (m_leaveSceneTimeline == null)
			{
				HandleEnd();
			}
			else
			{
				m_leaveSceneTimeline.Start(HandleEnd);
			}
		}
	}

	public void HandleEnd()
	{
		if (!m_isHandleEndOver)
		{
			m_isHandleEndOver = true;
			attacker.SetAnimatorTrigger(attacker.AnimCtrl.cutIdleImmTriggerName);
			attacker.ResumeActorNormalPosition(_1: true);
			attacker.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
			attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene;
			attacker.ShowOrHideActor(false, false);
		}
	}

	public override void ManualOver()
	{
		if (m_leaveSceneTimeline != null && m_leaveSceneTimeline.State == UnitState.Running)
		{
			m_leaveSceneTimeline.CallActionOnTimeLineEnd();
		}
		else
		{
			HandleEnd();
		}
	}

	protected ProcessClip GetLoopDrama()
	{
		DramaTimeline handledDrama = GetHandledDrama("Cooperate_Skill01_Loop", _1: true, null);
		if (handledDrama == null)
		{
			return null;
		}
		return WaitDramaTimelineProcessClip.Create(handledDrama);
	}
}

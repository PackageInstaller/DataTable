using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class CooperateBaseProcessAdapter : AttackBaseProcessAdapter
{
	protected const string m_inAnimName = "Cooperate_In01";

	protected const string m_outAnimName = "Cooperate_Out01";

	protected const string m_loopAnimName = "Cooperate_Skill01_Loop";

	protected static int[] m_skillAnnounceEfxIds = new int[2] { 10000010, 10000011 };

	protected ConfigDataCooperateAttackPerformance m_cooperatePerformance;

	protected SceneActorBase m_leader;

	protected SceneActorBase m_hitter;

	public virtual bool isLastProcess => false;

	protected override void OnInit()
	{
		base.OnInit();
		if (m_attackProcess is ActionProcessCooperateProcess { m_processSkillId: not 0 } actionProcessCooperateProcess)
		{
			m_cooperatePerformance = ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(actionProcessCooperateProcess.m_processSkillId);
		}
		else
		{
			m_cooperatePerformance = ConfigDataLoader.Instance.GetConfigDataCooperateAttackPerformance(m_attackProcess.m_skillId);
		}
	}

	protected override void OnPrepareGetClip()
	{
		base.OnPrepareGetClip();
		if (FindActionProcessByProcessType(ProcessType.ProcessType_OnHit) is ActionProcessOnHit actionProcessOnHit)
		{
			int p = actionProcessOnHit.m_owner._0024wgC();
			m_hitter = BattleSceneActorManager.Instance.GetSceneActor(p);
		}
		else if (FindActionProcessByProcessType(ProcessType.ProcessType_AttachBuf) is ActionProcessAttachBuf actionProcessAttachBuf)
		{
			int p2 = actionProcessAttachBuf.m_owner._0024wgC();
			m_hitter = BattleSceneActorManager.Instance.GetSceneActor(p2);
		}
		int p3 = GetParentOf(ProcessType.ProcessType_SkillHead).openProcess.m_owner._0024wgC();
		m_leader = BattleSceneActorManager.Instance.GetSceneActor(p3);
		m_dramaHandler.SetLeader(m_leader);
	}

	public override void OnRelease()
	{
		m_cooperatePerformance = null;
		m_leader = null;
		m_hitter = null;
		base.OnRelease();
	}

	public virtual void ManualOver()
	{
	}

	protected DramaTimeline GetHandledDrama(string p1, bool p2, Action p3)
	{
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = m_attacker.DramaContainer._0024VUb(p1);
		if (dramaSequenceAnimationWrap == null)
		{
			Debug.LogError("cannot find drama: " + p1 + " in " + m_attacker.name);
			return null;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(m_attacker);
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		dramaPlayAnimation.actor = m_attacker;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		if (p2)
		{
			dramaPlayAnimation.validTime = 0f;
		}
		dramaPlayAnimation.actionOnStart = (Action)Delegate.Combine(dramaPlayAnimation.actionOnStart, p3);
		DramaPlayUnityTimeline dramaPlayUnityTimeline = dramaTimeline.FindDrama<DramaPlayUnityTimeline>();
		if (dramaPlayUnityTimeline != null)
		{
			dramaPlayUnityTimeline.Set("actorRoot", m_attacker.gameObject);
			dramaPlayUnityTimeline.ParseData();
		}
		List<DramaCallFunction> list = dramaTimeline.FindDramas<DramaCallFunction>();
		for (int i = 0; i < list.Count; i++)
		{
			HandleDramaCallFunction(list.get_Item(i));
		}
		return dramaTimeline;
	}

	protected void HandleDramaCallFunction(DramaCallFunction p1)
	{
		if (p1.Tag == "Dead")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				m_attacker.IsDead = true;
			});
		}
		else if (p1.Tag == "CombatShow")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene;
			});
		}
		else if (p1.Tag == "CombatHide")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene;
			});
		}
		else if (p1.Tag == "Hide")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				m_attacker.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
			});
		}
	}
}

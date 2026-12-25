using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class DeadProcessClip : ActionProcessClip
{
	public int skillId;

	public ActorSign attackSign;

	public AttackBaseProcessAdapter attackAdapter;

	public bool skipHandle;

	private bool m_isFinal;

	private DramaTimeline dramaTimeline;

	protected override void OnStartClip()
	{
		if (skipHandle)
		{
			End();
			return;
		}
		Singleton<EventManager>.Instance._0024cOb<ActionProcess, Action>(EventID.CombatUIShowDetail, m_actionProcess, null);
		int p = m_actionProcess.m_owner._0024wgC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p);
		ActionProcessDead actionProcessDead = m_actionProcess as ActionProcessDead;
		m_isFinal = actionProcessDead.m_finalDead;
		if (sceneActor == null)
		{
			if (m_isFinal)
			{
				BattleSceneActorManager.Instance.AppendToDeathList(new DeadActorEffectData
				{
					DeadActorId = actionProcessDead.m_owner._0024wgC(),
					KillerActorId = actionProcessDead.m_killerActorId,
					KillEffectId = actionProcessDead.m_killEffectId
				});
			}
			Debug.LogError("角色已死亡:" + p);
			End();
			return;
		}
		bool flag = ((attackAdapter != null) ? attackAdapter.needShowAnimation : BattleUtility.CanShowPerformance(null));
		if (sceneActor.IsDying && actionProcessDead.m_finalDead)
		{
			End();
			return;
		}
		if (sceneActor.IsDead)
		{
			End();
			return;
		}
		if (isInstant)
		{
			if (actionProcessDead.m_finalDead)
			{
				End();
				return;
			}
			OnAnimStart();
			OnDramaEnd();
			return;
		}
		MotionParams motionParams = null;
		if (sceneActor.CharacterMotionParams != null)
		{
			motionParams = ((!(!isScenePerformance & flag)) ? sceneActor.CharacterMotionParams.m_sceneDeadActs.GetValueSafely(0) : sceneActor.CharacterMotionParams.m_combatDeadActs.GetValueSafely(0));
		}
		AnimationClip animationClip = motionParams?.m_anmationClip;
		if (animationClip == null)
		{
			End();
			return;
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024VUb(animationClip.name);
		if (dramaSequenceAnimationWrap != null)
		{
			dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
		}
		else
		{
			dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		}
		if (dramaTimeline == null)
		{
			Debug.LogError("找不到死亡Drama" + p);
			End();
			return;
		}
		sceneActor.IsDying = true;
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation == null)
		{
			DramaSequence dramaSequence = new DramaSequence();
			dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
			dramaTimeline.AddDramaSequence(dramaSequence);
		}
		List<DramaCallFunction> list = dramaTimeline.FindDramas<DramaCallFunction>();
		for (int i = 0; i < list.Count; i++)
		{
			DramaCallFunction dramaCallFunction = list.get_Item(i);
			if (dramaCallFunction.Tag == "Dead")
			{
				dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
				{
					sceneActor.IsDead = true;
				});
			}
			else if (dramaCallFunction.Tag == "Hide")
			{
				dramaCallFunction.SetAction((Dictionary<string, object> dictionary) =>
				{
					sceneActor.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
				});
			}
		}
		List<DramaPlayEfx> list2 = dramaTimeline.FindDramas<DramaPlayEfx>();
		for (int num = 0; num < list2.Count; num++)
		{
			DramaPlayEfx dramaPlayEfx = list2.get_Item(num);
			dramaPlayEfx.isScenePerformance = isScenePerformance;
			DramaAttachType p2 = DramaAttachType.Self;
			dramaPlayEfx.TryGet("attachType", ref p2);
			if (p2 == DramaAttachType.Self)
			{
				dramaPlayEfx.AddActorId(p);
			}
			else
			{
				dramaPlayEfx.Set("mute", p2: true);
			}
			dramaPlayEfx.ParseData();
		}
		dramaPlayAnimation.actor = sceneActor;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		dramaPlayAnimation.replaceName = animationClip.name;
		dramaPlayAnimation.blendIdleTrigger = sceneActor.CharacterMotionParams != null && sceneActor.CharacterMotionParams.m_deadIdleActs.Count > 0;
		dramaPlayAnimation.actionOnStart = OnAnimStart;
		dramaTimeline.Start(OnDramaEnd);
	}

	private void OnAnimStart()
	{
		int p = m_actionProcess.m_owner._0024wgC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p);
		if (sceneActor != null && sceneActor.CharacterMotionParams != null)
		{
			MotionParams valueSafely = sceneActor.CharacterMotionParams.m_deadIdleActs.GetValueSafely(0);
			if (valueSafely != null && valueSafely.m_anmationClip != null)
			{
				sceneActor.SetClipOverrideName(sceneActor.AnimCtrl.normalIdleClipName, EIdleOverridePriority.Dead, valueSafely.m_anmationClip.name);
				sceneActor.SetClipOverrideName(sceneActor.AnimCtrl.combatIdleClipName, EIdleOverridePriority.Dead, valueSafely.m_anmationClip.name);
			}
		}
	}

	private void OnDramaEnd()
	{
		End();
	}

	protected override void OnEndClip()
	{
		if (m_isFinal)
		{
			int num = m_actionProcess.m_owner._0024wgC();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
			if (sceneActor != null && sceneActor.ActorType != ActorType.Actor)
			{
				sceneActor.IsDead = true;
			}
			ActionProcessDead actionProcessDead = m_actionProcess as ActionProcessDead;
			BattleSceneActorManager.Instance.AppendToDeathList(new DeadActorEffectData
			{
				DeadActorId = num,
				KillerActorId = actionProcessDead.m_killerActorId,
				KillEffectId = actionProcessDead.m_killEffectId
			});
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
	}

	public override void OnRelease()
	{
		base.OnRelease();
		skillId = 0;
		m_isFinal = false;
		attackSign = ActorSign.ActorSign_None;
		attackAdapter = null;
		skipHandle = false;
		dramaTimeline = null;
	}
}

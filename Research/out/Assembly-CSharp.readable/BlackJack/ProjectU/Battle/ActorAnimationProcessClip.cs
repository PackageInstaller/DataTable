using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ActorAnimationProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessActorAnimation actionProcessActorAnimation))
		{
			End();
			return;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actionProcessActorAnimation.m_actorId);
		if (sceneActor == null)
		{
			End();
			return;
		}
		if (actionProcessActorAnimation.m_dramaBehaviorId != -1)
		{
			PlayWithDramaBehavior(sceneActor, actionProcessActorAnimation);
		}
		else
		{
			PlayWithAnimation(sceneActor, actionProcessActorAnimation);
		}
		if (isInstant)
		{
			End();
		}
		else
		{
			Singleton<TimerManager>.Instance.Start((float)actionProcessActorAnimation.m_lifeTime / 1000f, End);
		}
	}

	private void PlayWithDramaBehavior(SceneActorBase p1, ActionProcessActorAnimation p2)
	{
		if (isInstant)
		{
			return;
		}
		ConfigDataDramaBehavior configBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(p2.m_dramaBehaviorId);
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = p1.DramaContainer._0024VUb(configBehavior.Animation);
		if (!(dramaSequenceAnimationWrap != null))
		{
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(p1);
		List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
		list.Sort((DramaPlayEfx dramaPlayEfx, DramaPlayEfx dramaPlayEfx2) => (int)Mathf.Sign(dramaPlayEfx.miStartFrame - dramaPlayEfx2.miStartFrame));
		for (int num = 0; num < list.Count && num < configBehavior.CastEffect.Count; num++)
		{
			ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(configBehavior.CastEffect.get_Item(num));
			if (configDataCharacterEffectInfo != null)
			{
				list.get_Item(num).Set("efxId", configDataCharacterEffectInfo.ID);
				if ((double)configDataCharacterEffectInfo.HoldTime > 0.0001)
				{
					list.get_Item(num).Set("duration", configDataCharacterEffectInfo.HoldTime);
				}
				list.get_Item(num).AddActorId(p1.ActorId);
				list.get_Item(num).ParseData();
			}
		}
		dramaTimeline.FindDramas<DramaSkillPullScreen>().ForEach((DramaSkillPullScreen dramaSkillPullScreen) =>
		{
			dramaSkillPullScreen.Set("mute", p2: true);
			dramaSkillPullScreen.ParseData();
		});
		p1.SetRootMotionEnable();
		dramaTimeline.FindDramas<DramaPlayAnimation>().ForEach((DramaPlayAnimation dramaPlayAnimation) =>
		{
			dramaPlayAnimation.actor = p1;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaPlayAnimation.replaceName = configBehavior.Animation;
			dramaPlayAnimation.xzRatioRootMotion = p2.m_rootMotionRatio;
		});
		dramaTimeline.Start();
	}

	private void PlayWithAnimation(SceneActorBase p1, ActionProcessActorAnimation p2)
	{
		p1.SetRootMotionEnable();
		p1.SetHorizontalMotionRootRatio(p2.m_rootMotionRatio);
		if (!isInstant)
		{
			float p3 = p1.PlayDummyAnimation(p2.m_animationName, p2: false, 0.2f);
			if (p2.m_animationDuration == 0)
			{
				Singleton<TimerManager>.Instance.Start(p3, () =>
				{
					PlayIdleAnimation(p1);
				});
			}
			else if (p2.m_animationDuration > 0)
			{
				Singleton<TimerManager>.Instance.Start((float)p2.m_animationDuration / 1000f, () =>
				{
					PlayIdleAnimation(p1);
				});
			}
		}
		else if (p2.m_animationDuration >= 0)
		{
			PlayIdleAnimation(p1);
		}
		else
		{
			p1.PlayDummyAnimation(p2.m_animationName, p2: false, -1f);
		}
	}

	private void PlayIdleAnimation(SceneActorBase p1)
	{
		p1.PlayAnimation("Idle.NormalIdle", p2: false, isInstant ? 0f : 0.2f);
	}
}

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

	private void PlayWithDramaBehavior(SceneActorBase _1, ActionProcessActorAnimation _1)
	{
		if (isInstant)
		{
			return;
		}
		ConfigDataDramaBehavior configBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(_1.m_dramaBehaviorId);
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = _1.DramaContainer._0024Jub(configBehavior.Animation);
		if (!(dramaSequenceAnimationWrap != null))
		{
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(_1);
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
				list.get_Item(num).AddActorId(_1.ActorId);
				list.get_Item(num).ParseData();
			}
		}
		dramaTimeline.FindDramas<DramaSkillPullScreen>().ForEach((DramaSkillPullScreen dramaSkillPullScreen) =>
		{
			dramaSkillPullScreen.Set("mute", _1: true);
			dramaSkillPullScreen.ParseData();
		});
		_1.SetRootMotionEnable();
		dramaTimeline.FindDramas<DramaPlayAnimation>().ForEach((DramaPlayAnimation dramaPlayAnimation) =>
		{
			dramaPlayAnimation.actor = _1;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaPlayAnimation.replaceName = configBehavior.Animation;
			dramaPlayAnimation.xzRatioRootMotion = _1.m_rootMotionRatio;
		});
		dramaTimeline.Start();
	}

	private void PlayWithAnimation(SceneActorBase _1, ActionProcessActorAnimation _1)
	{
		_1.SetRootMotionEnable();
		_1.SetHorizontalMotionRootRatio(_1.m_rootMotionRatio);
		if (!isInstant)
		{
			float num = _1.PlayDummyAnimation(_1.m_animationName, _1: false, 0.2f);
			if (_1.m_animationDuration == 0)
			{
				Singleton<TimerManager>.Instance.Start(num, () =>
				{
					PlayIdleAnimation(_1);
				});
			}
			else if (_1.m_animationDuration > 0)
			{
				Singleton<TimerManager>.Instance.Start((float)_1.m_animationDuration / 1000f, () =>
				{
					PlayIdleAnimation(_1);
				});
			}
		}
		else if (_1.m_animationDuration >= 0)
		{
			PlayIdleAnimation(_1);
		}
		else
		{
			_1.PlayDummyAnimation(_1.m_animationName, _1: false, -1f);
		}
	}

	private void PlayIdleAnimation(SceneActorBase _1)
	{
		_1.PlayAnimation("Idle.NormalIdle", _1: false, isInstant ? 0f : 0.2f);
	}
}

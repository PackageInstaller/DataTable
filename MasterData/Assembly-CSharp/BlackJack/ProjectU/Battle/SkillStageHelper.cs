using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public static class SkillStageHelper
{
	public static bool PlaySkillStageOnStartOrEndDrama(bool _1, ActionProcessClip _1, ActionProcess _1, Action<int, int> _1)
	{
		int totalStage = 0;
		int currentStage = 0;
		try
		{
			if (_1 == null)
			{
				return false;
			}
			ConfigDataSkillInfo configDataSkillInfo = null;
			int skillId;
			int num;
			if (_1)
			{
				if (!(_1 is ActionProcessSkillStageBegin actionProcessSkillStageBegin))
				{
					return false;
				}
				skillId = actionProcessSkillStageBegin.m_skillId;
				currentStage = actionProcessSkillStageBegin.m_stage;
				num = actionProcessSkillStageBegin.m_owner._0024AFC();
			}
			else
			{
				if (!(_1 is ActionProcessSkillStageEnd actionProcessSkillStageEnd))
				{
					return false;
				}
				skillId = actionProcessSkillStageEnd.m_skillId;
				currentStage = actionProcessSkillStageEnd.m_stage;
				num = actionProcessSkillStageEnd.m_owner._0024AFC();
			}
			configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillId);
			if (configDataSkillInfo == null || configDataSkillInfo.CastSkillBehaviorIds.Count == 0)
			{
				return false;
			}
			int num2 = configDataSkillInfo.CastSkillBehaviorIds.get_Item(0);
			ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(num2);
			if (configDataDramaBehavior == null || currentStage < 0 || configDataDramaBehavior.MultiPerformDramaBehaviorList.Count < currentStage)
			{
				return false;
			}
			totalStage = configDataDramaBehavior.MultiPerformDramaBehaviorList.Count;
			int num3 = configDataDramaBehavior.MultiPerformDramaBehaviorList.get_Item(currentStage - 1);
			ConfigDataDramaBehavior configDataDramaBehavior2 = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(num3);
			if (configDataDramaBehavior2 == null)
			{
				return false;
			}
			string text = (_1 ? configDataDramaBehavior2.DramaOnSkillStageStart : configDataDramaBehavior2.DramaOnSkillStageEnd);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return PlayDrama(num, text, _1.isScenePerformance, () =>
			{
				if (_1 != null)
				{
					_1(totalStage, currentStage);
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	private static bool PlayDrama(int _1, string _1, bool _1, Action _1)
	{
		try
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
			DramaTimeline dramaTimeline = null;
			DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024oub(_1);
			if (dramaSequenceAnimationWrap != null)
			{
				dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
			}
			if (dramaTimeline == null)
			{
				return false;
			}
			DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
			if (dramaPlayAnimation == null)
			{
				DramaSequence dramaSequence = new DramaSequence();
				dramaPlayAnimation = (DramaPlayAnimation)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
				dramaTimeline.AddDramaSequence(dramaSequence);
			}
			List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
			for (int i = 0; i < list.Count; i++)
			{
				DramaPlayEfx dramaPlayEfx = list.get_Item(i);
				dramaPlayEfx.isScenePerformance = _1;
				DramaAttachType _2 = DramaAttachType.Self;
				dramaPlayEfx.TryGet("attachType", ref _2);
				if (_2 == DramaAttachType.Self)
				{
					dramaPlayEfx.AddActorId(sceneActor.ActorId);
				}
				else
				{
					dramaPlayEfx.Set("mute", _1: true);
				}
				dramaPlayEfx.ParseData();
			}
			dramaPlayAnimation.actor = sceneActor;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaTimeline.Start(_1);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	public static ConfigDataDramaBehavior GetSkillStageDrama(int _1, int _1)
	{
		try
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo == null || configDataSkillInfo.CastSkillBehaviorIds.Count == 0)
			{
				return null;
			}
			int num = configDataSkillInfo.CastSkillBehaviorIds.get_Item(0);
			ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(num);
			if (configDataDramaBehavior == null || _1 < 0 || configDataDramaBehavior.MultiPerformDramaBehaviorList.Count < _1)
			{
				return null;
			}
			int num2 = configDataDramaBehavior.MultiPerformDramaBehaviorList.get_Item(_1 - 1);
			return ConfigDataLoader.Instance.GetConfigDataDramaBehavior(num2);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}
}

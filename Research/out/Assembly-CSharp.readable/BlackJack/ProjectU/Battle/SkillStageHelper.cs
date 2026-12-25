using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public static class SkillStageHelper
{
	public static bool PlaySkillStageOnStartOrEndDrama(bool p1, ActionProcessClip p2, ActionProcess p3, Action<int, int> p4)
	{
		int totalStage = 0;
		int currentStage = 0;
		try
		{
			if (p2 == null)
			{
				return false;
			}
			ConfigDataSkillInfo configDataSkillInfo = null;
			int skillId;
			int p5;
			if (p1)
			{
				if (!(p3 is ActionProcessSkillStageBegin actionProcessSkillStageBegin))
				{
					return false;
				}
				skillId = actionProcessSkillStageBegin.m_skillId;
				currentStage = actionProcessSkillStageBegin.m_stage;
				p5 = actionProcessSkillStageBegin.m_owner._0024wgC();
			}
			else
			{
				if (!(p3 is ActionProcessSkillStageEnd actionProcessSkillStageEnd))
				{
					return false;
				}
				skillId = actionProcessSkillStageEnd.m_skillId;
				currentStage = actionProcessSkillStageEnd.m_stage;
				p5 = actionProcessSkillStageEnd.m_owner._0024wgC();
			}
			configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(skillId);
			if (configDataSkillInfo == null || configDataSkillInfo.CastSkillBehaviorIds.Count == 0)
			{
				return false;
			}
			int p6 = configDataSkillInfo.CastSkillBehaviorIds.get_Item(0);
			ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(p6);
			if (configDataDramaBehavior == null || currentStage < 0 || configDataDramaBehavior.MultiPerformDramaBehaviorList.Count < currentStage)
			{
				return false;
			}
			totalStage = configDataDramaBehavior.MultiPerformDramaBehaviorList.Count;
			int p7 = configDataDramaBehavior.MultiPerformDramaBehaviorList.get_Item(currentStage - 1);
			ConfigDataDramaBehavior configDataDramaBehavior2 = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(p7);
			if (configDataDramaBehavior2 == null)
			{
				return false;
			}
			string text = (p1 ? configDataDramaBehavior2.DramaOnSkillStageStart : configDataDramaBehavior2.DramaOnSkillStageEnd);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return PlayDrama(p5, text, p2.isScenePerformance, () =>
			{
				if (p4 != null)
				{
					p4(totalStage, currentStage);
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	private static bool PlayDrama(int p1, string p2, bool p3, Action p4)
	{
		try
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
			DramaTimeline dramaTimeline = null;
			DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024VUb(p2);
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
				dramaPlayEfx.isScenePerformance = p3;
				DramaAttachType p5 = DramaAttachType.Self;
				dramaPlayEfx.TryGet("attachType", ref p5);
				if (p5 == DramaAttachType.Self)
				{
					dramaPlayEfx.AddActorId(sceneActor.ActorId);
				}
				else
				{
					dramaPlayEfx.Set("mute", p2: true);
				}
				dramaPlayEfx.ParseData();
			}
			dramaPlayAnimation.actor = sceneActor;
			dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
			dramaTimeline.Start(p4);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	public static ConfigDataDramaBehavior GetSkillStageDrama(int p1, int p2)
	{
		try
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo == null || configDataSkillInfo.CastSkillBehaviorIds.Count == 0)
			{
				return null;
			}
			int p3 = configDataSkillInfo.CastSkillBehaviorIds.get_Item(0);
			ConfigDataDramaBehavior configDataDramaBehavior = ConfigDataLoader.Instance.GetConfigDataDramaBehavior(p3);
			if (configDataDramaBehavior == null || p2 < 0 || configDataDramaBehavior.MultiPerformDramaBehaviorList.Count < p2)
			{
				return null;
			}
			int p4 = configDataDramaBehavior.MultiPerformDramaBehaviorList.get_Item(p2 - 1);
			return ConfigDataLoader.Instance.GetConfigDataDramaBehavior(p4);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return null;
		}
	}
}

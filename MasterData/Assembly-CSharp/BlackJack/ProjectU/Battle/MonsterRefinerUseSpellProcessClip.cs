using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class MonsterRefinerUseSpellProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		ActionProcessMonsterRefinerUseSpell process = m_actionProcess as ActionProcessMonsterRefinerUseSpell;
		if (process == null)
		{
			Debug.LogError("MonsterRefinerUseSpellProcessClip process is null");
			End();
			return;
		}
		if (isInstant)
		{
			End();
			return;
		}
		Debug.Log("MonsterRefinerUseSpellProcessClip Start");
		if (BattleLocalManager.Instance.IsReplaying)
		{
			CardRecord record = process.m_record;
			if (record == null)
			{
				PlayRefinerSkillAnnounceDrama(process.m_controllerId);
			}
			BattleCardShowUITask.StartTask(record, () =>
			{
				PlayRefinerSkillAnnounceDrama(process.m_controllerId);
			});
		}
		else if (process.m_controllerId != Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			CardRecord record2 = process.m_record;
			if (record2 == null)
			{
				PlayRefinerSkillAnnounceDrama(process.m_controllerId);
			}
			BattleCardShowUITask.StartTask(record2, () =>
			{
				PlayRefinerSkillAnnounceDrama(process.m_controllerId);
			});
		}
		else
		{
			PlayRefinerSkillAnnounceDrama(process.m_controllerId);
		}
	}

	private void PlayRefinerSkillAnnounceDrama(ControllerId _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner._0024dHA() != null)
		{
			End();
			return;
		}
		int num = battleActorSouShenMonsterRefiner._0024AFC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		DramaTimeline dramaTimeline = null;
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024oub("SkillAnnounce");
		if (dramaSequenceAnimationWrap != null)
		{
			dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
		}
		if (dramaTimeline == null)
		{
			Debug.LogError("角色 找不到SkillAnnounce drama");
			End();
			return;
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
			dramaPlayEfx.isScenePerformance = true;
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
		dramaTimeline.Start(() =>
		{
			sceneActor.PlayAnimation("Idle.NormalIdle", _1: false, isInstant ? 0f : 0.2f);
		});
		DelayEnd(1f);
	}
}

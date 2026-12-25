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

	private void PlayRefinerSkillAnnounceDrama(ControllerId p1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner._0024RHA() != null)
		{
			End();
			return;
		}
		int p2 = battleActorSouShenMonsterRefiner._0024wgC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p2);
		DramaTimeline dramaTimeline = null;
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024VUb("SkillAnnounce");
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
			DramaAttachType p3 = DramaAttachType.Self;
			dramaPlayEfx.TryGet("attachType", ref p3);
			if (p3 == DramaAttachType.Self)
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
		dramaTimeline.Start(() =>
		{
			sceneActor.PlayAnimation("Idle.NormalIdle", p2: false, isInstant ? 0f : 0.2f);
		});
		DelayEnd(1f);
	}
}

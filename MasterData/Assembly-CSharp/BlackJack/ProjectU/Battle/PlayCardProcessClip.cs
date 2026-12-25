using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PlayCardProcessClip : ActionProcessClip
{
	private BattleSouShenCard m_cardInstance;

	public override void OnRelease()
	{
		base.OnRelease();
		m_cardInstance = null;
	}

	protected override void OnStartClip()
	{
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		if (!(m_actionProcess is ActionProcessPlayCard actionProcessPlayCard))
		{
			Debug.LogError("PlayCardProcessClip process is null");
			End();
			return;
		}
		if (isInstant)
		{
			End();
			return;
		}
		m_cardInstance = BattleStaticVar.mainBattle._0024BWC(actionProcessPlayCard.m_controllerId, actionProcessPlayCard.m_cardInstanceId);
		if (m_cardInstance == null)
		{
			Debug.LogError("PlayCardProcessClip cardInstance is null");
			End();
		}
		else if (actionProcessPlayCard.m_controllerId == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)
		{
			PlayerProcess(actionProcessPlayCard);
		}
		else
		{
			EnemyProcess(actionProcessPlayCard);
		}
	}

	private void PlayerProcess(ActionProcessPlayCard p1)
	{
		if (BattleUITask.GetUITask().CurrentLayoutState() != BattleUILayoutEnum.SouShenHandCard)
		{
			Singleton<SouShenBattleClientManager>.Instance.RemoveCardFromHand(p1.m_controllerId, p1.m_cardInstanceId);
			BattleUITask.GetUITask().SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
			PlayRefinerSkillAnnounceDrama(p1.m_controllerId);
		}
		else
		{
			Singleton<EventManager>.Instance._0024cOb<BattleSouShenCard, Action>(EventID.SouShenBattlePlayerPlayedCard, m_cardInstance, OnPlayerProcessEnd);
		}
	}

	private void OnPlayerProcessEnd()
	{
		ActionProcessPlayCard actionProcessPlayCard = m_actionProcess as ActionProcessPlayCard;
		PlayRefinerSkillAnnounceDrama(actionProcessPlayCard.m_controllerId);
	}

	private void EnemyProcess(ActionProcessPlayCard p1)
	{
		Singleton<SouShenBattleClientManager>.Instance.RemoveCardFromHand(p1.m_controllerId, p1.m_cardInstanceId);
		if (BattleStaticVar.mainBattle._0024EVC(p1.m_controllerId) == null)
		{
			Debug.LogError("activeTeamRefiner==null");
			End();
			return;
		}
		CardRecord record = p1.m_record;
		if (record == null)
		{
			EnemyAfterCardShow(p1);
			return;
		}
		BattleCardShowUITask.StartTask(record, () =>
		{
			EnemyAfterCardShow(p1);
		});
	}

	private void EnemyAfterCardShow(ActionProcessPlayCard p1)
	{
		BattleActorInfo refinerActorInfo = BattleActorInfoManager.Instance.GetRefinerActorInfo(p1.m_controllerId);
		if (refinerActorInfo == null)
		{
			EnemyAfterCameraFocusRefiner();
		}
		else
		{
			MonoSingleton<BattleSceneCameraManager>.Instance.SetCameraLookAtPos(refinerActorInfo.RawLocation, p2: true, p3: false, EnemyAfterCameraFocusRefiner);
		}
	}

	private void EnemyAfterCameraFocusRefiner()
	{
		if (!(m_actionProcess is ActionProcessPlayCard actionProcessPlayCard))
		{
			End();
		}
		else
		{
			PlayRefinerSkillAnnounceDrama(actionProcessPlayCard.m_controllerId);
		}
	}

	private void PlayRefinerSkillAnnounceDrama(ControllerId p1)
	{
		if (BattleCardGameHelper.IsNormalSkillSpellCard(m_cardInstance._0024hmA(), out var _))
		{
			End();
			return;
		}
		int num = BattleStaticVar.mainBattle._0024EVC(p1)._0024wgC();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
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
		DramaSkillPullScreen dramaSkillPullScreen = dramaTimeline.FindDrama<DramaSkillPullScreen>();
		if (dramaSkillPullScreen == null)
		{
			DramaSequence dramaSequence = new DramaSequence();
			dramaSkillPullScreen = (DramaSkillPullScreen)dramaSequence.CreateDrama(DramaBase.E_DramaType.E_DramaSkillPullScreen);
			dramaTimeline.AddDramaSequence(dramaSequence);
		}
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation == null)
		{
			DramaSequence dramaSequence2 = new DramaSequence();
			dramaPlayAnimation = (DramaPlayAnimation)dramaSequence2.CreateDrama(DramaBase.E_DramaType.E_PlayAnimation);
			dramaTimeline.AddDramaSequence(dramaSequence2);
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
		dramaSkillPullScreen.Set("skillId", m_cardInstance._0024hmA());
		dramaSkillPullScreen.Set("actorId", num);
		dramaSkillPullScreen.Set("processType", ProcessType.ProcessType_PlayCard);
		dramaSkillPullScreen.ParseData();
		dramaTimeline.Start(() =>
		{
			sceneActor.PlayAnimation("Idle.NormalIdle", p2: false, isInstant ? 0f : 0.2f);
		});
		End();
	}
}

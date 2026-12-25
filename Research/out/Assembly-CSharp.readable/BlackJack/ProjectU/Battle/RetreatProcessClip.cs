using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class RetreatProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessRetreat actionProcessRetreat))
		{
			End();
			return;
		}
		if (actionProcessRetreat.m_owner is BattleActorEnclosureBuf p)
		{
			if (!isInstant)
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.BattleEvent_EnclosureSkillRetreat, p);
			}
			End();
			return;
		}
		int actorId = actionProcessRetreat.m_owner._0024wgC();
		if (isInstant)
		{
			RemoveSceneActor(actorId);
			End();
			return;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		if (sceneActor == null)
		{
			End();
		}
		else
		{
			if (PlayDrama(sceneActor))
			{
				return;
			}
			if (actionProcessRetreat.m_isHaveEffect)
			{
				sceneActor.SceneActorMaterialHandle.IsRetreat = true;
				int efxId = ((actionProcessRetreat.m_effectId != 0) ? actionProcessRetreat.m_effectId : ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_CommonRetreatEffectId));
				if (sceneActor.ActorType == ActorType.Actor)
				{
					EfxOptions p2 = new EfxOptions
					{
						EfxId = efxId,
						ActorId = actorId,
						Offset = Vector3.zero,
						AddActorContainer = true
					};
					Singleton<ParticleManager>.Instance._0024epb(p2);
				}
				Singleton<TimerManager>.Instance.Start(0.6f, () =>
				{
					RemoveSceneActor(actorId);
					End();
				});
			}
			else
			{
				RemoveSceneActor(actorId);
				End();
			}
		}
	}

	private void RemoveSceneActor(int p1)
	{
		BattleSceneActorManager.Instance.RemoveSceneActor(p1);
		BattleActorInfoManager.Instance.RemoveBattleActorInfo(p1);
	}

	private bool PlayDrama(SceneActorBase p1)
	{
		DramaTimeline dramaTimeline = null;
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = p1.DramaContainer._0024VUb("Retreat");
		if (dramaSequenceAnimationWrap != null)
		{
			dramaTimeline = dramaSequenceAnimationWrap.Register(p1);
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
			dramaPlayEfx.isScenePerformance = isScenePerformance;
			DramaAttachType p2 = DramaAttachType.Self;
			dramaPlayEfx.TryGet("attachType", ref p2);
			if (p2 == DramaAttachType.Self)
			{
				dramaPlayEfx.AddActorId(p1.ActorId);
			}
			else
			{
				dramaPlayEfx.Set("mute", p2: true);
			}
			dramaPlayEfx.ParseData();
		}
		dramaPlayAnimation.actor = p1;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		dramaTimeline.Start(OnDramaEnd);
		return true;
	}

	private void OnDramaEnd()
	{
		if (m_actionProcess is ActionProcessRetreat actionProcessRetreat)
		{
			int p = actionProcessRetreat.m_owner._0024wgC();
			RemoveSceneActor(p);
		}
		End();
	}
}

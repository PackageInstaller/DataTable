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
		if (actionProcessRetreat.m_owner is BattleActorEnclosureBuf battleActorEnclosureBuf)
		{
			if (!isInstant)
			{
				Singleton<EventManager>.Instance._0024sNb(EventID.BattleEvent_EnclosureSkillRetreat, battleActorEnclosureBuf);
			}
			End();
			return;
		}
		int actorId = actionProcessRetreat.m_owner._0024EbC();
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
				int efxId = ((actionProcessRetreat.m_effectId != 0) ? actionProcessRetreat.m_effectId : ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_CommonRetreatEffectId));
				if (sceneActor.ActorType == ActorType.Actor)
				{
					EfxOptions efxOptions = new EfxOptions
					{
						EfxId = efxId,
						ActorId = actorId,
						Offset = Vector3.zero,
						AddActorContainer = true
					};
					Singleton<ParticleManager>.Instance._0024Uob(efxOptions);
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

	private void RemoveSceneActor(int _1)
	{
		BattleSceneActorManager.Instance.RemoveSceneActor(_1);
		BattleActorInfoManager.Instance.RemoveBattleActorInfo(_1);
	}

	private bool PlayDrama(SceneActorBase _1)
	{
		DramaTimeline dramaTimeline = null;
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = _1.DramaContainer._0024Jub("Retreat");
		if (dramaSequenceAnimationWrap != null)
		{
			dramaTimeline = dramaSequenceAnimationWrap.Register(_1);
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
			DramaAttachType _2 = DramaAttachType.Self;
			dramaPlayEfx.TryGet("attachType", ref _2);
			if (_2 == DramaAttachType.Self)
			{
				dramaPlayEfx.AddActorId(_1.ActorId);
			}
			else
			{
				dramaPlayEfx.Set("mute", _1: true);
			}
			dramaPlayEfx.ParseData();
		}
		dramaPlayAnimation.actor = _1;
		dramaPlayAnimation.path = ConstDefine.m_dummyStateName;
		dramaTimeline.Start(OnDramaEnd);
		return true;
	}

	private void OnDramaEnd()
	{
		if (m_actionProcess is ActionProcessRetreat actionProcessRetreat)
		{
			int num = actionProcessRetreat.m_owner._0024EbC();
			RemoveSceneActor(num);
		}
		End();
	}
}

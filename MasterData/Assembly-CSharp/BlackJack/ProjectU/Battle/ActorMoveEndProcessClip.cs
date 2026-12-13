using System.Collections.Generic;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class ActorMoveEndProcessClip : ProcessClip
{
	public int actorId;

	protected override void OnStartClip()
	{
		if (isInstant)
		{
			End();
			return;
		}
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		if (sceneActor == null)
		{
			End();
			return;
		}
		DramaSequenceAnimationWrap dramaSequenceAnimationWrap = sceneActor.DramaContainer._0024oub("MoveEnd");
		if (dramaSequenceAnimationWrap == null)
		{
			End();
			return;
		}
		DramaTimeline dramaTimeline = dramaSequenceAnimationWrap.Register(sceneActor);
		DramaPlayAnimation dramaPlayAnimation = dramaTimeline.FindDrama<DramaPlayAnimation>();
		if (dramaPlayAnimation != null)
		{
			dramaPlayAnimation.actor = sceneActor;
			dramaPlayAnimation.blendIdleTrigger = true;
		}
		List<DramaPlayEfx> list = dramaTimeline.FindDramas<DramaPlayEfx>();
		for (int i = 0; i < list.Count; i++)
		{
			DramaPlayEfx dramaPlayEfx = list.get_Item(i);
			dramaPlayEfx.isScenePerformance = true;
			DramaAttachType  = DramaAttachType.Self;
			dramaPlayEfx.TryGet("attachType", ref );
			if ( == DramaAttachType.Self)
			{
				dramaPlayEfx.AddActorId(actorId);
			}
			else
			{
				dramaPlayEfx.Set("mute", _1: true);
			}
			dramaPlayEfx.ParseData();
		}
		List<DramaPlayPhantom> list2 = dramaTimeline.FindDramas<DramaPlayPhantom>();
		for (int j = 0; j < list2.Count; j++)
		{
			DramaPlayPhantom dramaPlayPhantom = list2.get_Item(j);
			GameObject _2 = null;
			dramaPlayPhantom.TryGet("root", ref _2);
			if (_2 == null)
			{
				PhantomSpawner componentInChildren = sceneActor.transform.GetComponentInChildren<PhantomSpawner>();
				if (componentInChildren != null)
				{
					dramaPlayPhantom.Set("root", componentInChildren.gameObject);
					dramaPlayPhantom.ParseData();
				}
			}
		}
		dramaTimeline.Start(End);
	}
}

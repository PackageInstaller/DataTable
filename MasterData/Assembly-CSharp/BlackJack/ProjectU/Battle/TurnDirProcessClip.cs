using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class TurnDirProcessClip : ProcessClip
{
	public int actorId;

	public bool isNeedTurnDirAnimation;

	public Grid2D targetGrid;

	public int targetActorId;

	public bool isImmediate;

	public int duration;

	public override void OnRelease()
	{
		base.OnRelease();
		isNeedTurnDirAnimation = false;
		isImmediate = false;
		targetActorId = 0;
		duration = 0;
	}

	protected override void OnStartClip()
	{
		Grid2D rawLocation = targetGrid;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(targetActorId);
		if (sceneActor != null && sceneActor.BattleActorInfo != null)
		{
			if (sceneActor.BattleActorInfo._0024Ytb(SceneActorType.FaBaoActor))
			{
				End();
				return;
			}
			rawLocation = sceneActor.BattleActorInfo.RawLocation;
		}
		SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(actorId);
		if (sceneActor2 != null)
		{
			if (Grid2D._0024bfb(sceneActor2.BattleActorInfo.RawLocation, rawLocation))
			{
				sceneActor2.SaveActorCurrentDir();
				sceneActor2.UpdateActorPhysicalDir(sceneActor2.BattleActorInfo.Dir, 0, _1: false, _1: false, End);
			}
			else
			{
				Vector3 vector = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(rawLocation) - sceneActor2.transform.position;
				sceneActor2.UpdateActorPhysicalDir(vector, (!isInstant) ? duration : 0, _1: true, isNeedTurnDirAnimation, End, isImmediate);
			}
		}
		else
		{
			End();
		}
	}
}

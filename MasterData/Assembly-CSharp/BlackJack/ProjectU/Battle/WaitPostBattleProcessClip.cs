using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Battle;

public class WaitPostBattleProcessClip : ProcessClip
{
	public int attackerId;

	public int hitterId;

	public bool isBreak;

	public override bool canStart
	{
		get
		{
			if (!isInstant)
			{
				return !isBreak;
			}
			return false;
		}
	}

	protected override void OnStartClip()
	{
		float p = MonoSingleton<BattleSceneCameraManager>.Instance.Switch2SceneMapCamera(() =>
		{
			PlayableDirector playableDirector = (MonoSingleton<TimelineManager>.HasInstance() ? MonoSingleton<TimelineManager>.Instance.CurDirector : null);
			if (playableDirector != null)
			{
				TimelineCollection component = playableDirector.GetComponent<TimelineCollection>();
				if (component != null && (component.ContainsActor(attackerId) || component.ContainsActor(hitterId)))
				{
					component.ResetAllActor();
				}
			}
			Singleton<BattleSceneManager>.Instance.ToggleScene(MapType.E_MAIN);
			BattleSceneActorManager.Instance.RevertAllActorNormalPosition();
			SetActorExitCombatTrigger(attackerId);
			SetActorExitCombatTrigger(hitterId);
			if (!CheckActorOverrideSceneObj(attackerId) && !CheckActorOverrideSceneObj(hitterId))
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.Battle_SetAllSceneObjActive, p2: true);
			}
		});
		DelayEnd(p);
	}

	private bool CheckActorOverrideSceneObj(int p1)
	{
		return BattleSceneActorManager.Instance.GetSceneActor(p1) is BattleSceneActorOverride;
	}

	private void SetActorExitCombatTrigger(int p1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p1);
		if (sceneActor != null)
		{
			sceneActor.SetRootMotionDisable();
			sceneActor.SetAnimatorParam("IsInCombat", p2: false);
			BattleSceneActorManager.Instance.UpdateSceneActorInFogState(p1);
			if (sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo._0024Qub())
			{
				sceneActor.SetAnimatorSpeed(EActorAnimSpeedPriority.Stone, 0f);
				sceneActor.SceneActorMaterialHandle.IsStone = true;
			}
		}
	}
}

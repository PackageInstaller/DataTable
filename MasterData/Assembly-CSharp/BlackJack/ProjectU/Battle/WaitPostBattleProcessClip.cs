using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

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
		float num = MonoSingleton<BattleSceneCameraManager>.Instance.Switch2SceneMapCamera(() =>
		{
			Singleton<BattleSceneManager>.Instance.ToggleScene(MapType.E_MAIN);
			BattleSceneActorManager.Instance.RevertAllActorNormalPosition();
			SetActorExitCombatTrigger(attackerId);
			SetActorExitCombatTrigger(hitterId);
			if (!CheckActorOverrideSceneObj(attackerId) && !CheckActorOverrideSceneObj(hitterId))
			{
				Singleton<EventManager>.Instance._0024VNb(EventID.Battle_SetAllSceneObjActive, _1: true);
			}
		});
		DelayEnd(num);
	}

	private bool CheckActorOverrideSceneObj(int _1)
	{
		return BattleSceneActorManager.Instance.GetSceneActor(_1) is BattleSceneActorOverride;
	}

	private void SetActorExitCombatTrigger(int _1)
	{
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(_1);
		if (sceneActor != null)
		{
			sceneActor.SetRootMotionDisable();
			sceneActor.SetAnimatorParam("IsInCombat", _1: false);
			BattleSceneActorManager.Instance.UpdateSceneActorInFogState(_1);
			if (sceneActor.BattleActorInfo != null && sceneActor.BattleActorInfo._0024jTb())
			{
				sceneActor.SetAnimatorSpeed(EActorAnimSpeedPriority.Stone, 0f);
				sceneActor.SceneActorMaterialHandle.IsStone = true;
			}
		}
	}
}

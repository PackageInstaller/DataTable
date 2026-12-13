using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class GameCutSceneManager : Singleton<GameCutSceneManager>
{
	public void ExecuteCutSceneBegin()
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.TouchClickLockEvent, TouchLockType.CutScene, _1: true);
		Singleton<EventManager>.Instance._0024wNb(EventID.TouchMoveLockEvent, TouchLockType.CutScene, _1: true);
		Singleton<TimeScaleManager>.Instance.SetIgnorePerformTimeScale(_1: true);
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask != null && !uITask.IsAnyPipeLineRuning())
		{
			uITask.ShowOrHideBattleUIPrefab(_1: false);
		}
		Singleton<EventManager>.Instance._0024vNb(EventID.Battle_CutSceneBegin);
		Singleton<BattleSceneGridManager>.Instance.HideAllGrid();
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		BattleStaticVar.isCutsceneExcuting = true;
	}

	public void ExecuteCutSceneEnd()
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.TouchClickLockEvent, TouchLockType.CutScene, _1: false);
		Singleton<EventManager>.Instance._0024wNb(EventID.TouchMoveLockEvent, TouchLockType.CutScene, _1: false);
		Singleton<TimeScaleManager>.Instance.SetIgnorePerformTimeScale(_1: false);
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.ResetAllActorMorphAnim();
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (!BattleStaticVar.mainBattle._0024IXA() && uITask != null && !uITask.IsAnyPipeLineRuning() && !BattleStaticVar.isInCutSceneState && !BattleStaticVar.isPerformanceBattle)
		{
			uITask.ShowOrHideBattleUIPrefab(_1: true);
		}
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattleStateType == EBattleStateType.MainBattleScene)
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
		Singleton<EventManager>.Instance._0024vNb(EventID.Battle_CutSceneEnd);
		BattleStaticVar.isCutsceneExcuting = false;
	}
}

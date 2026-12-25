using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class GameCutSceneManager : Singleton<GameCutSceneManager>
{
	public void ExecuteCutSceneBegin()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.CutScene, p3: true);
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.CutScene, p3: true);
		Singleton<TimeScaleManager>.Instance.SetIgnorePerformTimeScale(p1: true);
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask != null && !uITask.IsAnyPipeLineRuning())
		{
			uITask.ShowOrHideBattleUIPrefab(p1: false);
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.Battle_CutSceneBegin);
		Singleton<BattleSceneGridManager>.Instance.HideAllGrid();
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
		BattleStaticVar.isCutsceneExcuting = true;
	}

	public void ExecuteCutSceneEnd()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.CutScene, p3: false);
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.CutScene, p3: false);
		Singleton<TimeScaleManager>.Instance.SetIgnorePerformTimeScale(p1: false);
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.ResetAllActorMorphAnim();
		}
		BattleUITask uITask = BattleUITask.GetUITask();
		if (!BattleStaticVar.mainBattle._0024CyA() && uITask != null && !uITask.IsAnyPipeLineRuning() && !BattleStaticVar.isInCutSceneState && !BattleStaticVar.isPerformanceBattle)
		{
			uITask.ShowOrHideBattleUIPrefab(p1: true);
		}
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.curBattleStateType == EBattleStateType.MainBattleScene)
		{
			Singleton<BattleModeHandler>.Instance.UpdateDangerRange();
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.Battle_CutSceneEnd);
		BattleStaticVar.isCutsceneExcuting = false;
	}
}

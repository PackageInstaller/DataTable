using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class MainBattleLoader : BattleStateLoader
{
	protected override void OnStartLoad(object[] _1)
	{
		Singleton<BattleSceneManager>.Instance.Reset();
		Singleton<BattleSceneEffectManager>.Instance.RemoveAllEffect();
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(true);
		if (!(m_battleState.stateMachine.GetState(EBattleStateType.Prepare) is PrepareState { isStarted: not false }) || BattleLocalManager.Instance.IsReplaying)
		{
			BattleSceneActorManager.Instance.ClearDeadList();
			BattleSceneActorManager.Instance.RemoveAllSceneActor();
			BattleActorInfoManager.Instance.RemoveAllBattleActorInfo();
			BattleActorInfoManager.Instance.InitBattleActorInfos(m_battleState.battleInstance);
			BattleSceneActorManager.Instance.Initialize(m_battleState.battleInstance);
			if (!BattleLocalManager.Instance.needSkipPerform)
			{
				Singleton<BattleSceneManager>.Instance.UpdateBattleSceneCamera(m_battleState.battleInstance, _1: true);
			}
		}
		MonoSingleton<TimelineManager>.Instance.StopTimeline();
		DialogUITask.DialogRecordClear();
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(_1: true);
		Singleton<BattleSceneManager>.Instance.ShowOrHideAllTreasureBox(_1: true);
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.ResetAllSceneObjs();
			if (BattleSceneTask.Instance.SceneOverlay != null)
			{
				BattleSceneTask.Instance.SceneOverlay.ResetLightDir();
			}
		}
		LoadEnd();
		Singleton<EventManager>.Instance._0024vNb(EventID.Reset_BattleBgm);
		if (m_battleState.battleSceneConfig != null && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			AudioPlayUtility.PlayBackGroundMusic(m_battleState.battleSceneConfig.AttackTeamBGM);
		}
	}

	protected override void OnStartUnload(object[] _1)
	{
		BattleSceneActorManager.Instance.ClearDeadList();
		DialogUITask.DialogRecordClear();
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveAllEffect();
			Singleton<BattleModeHandler>.Instance.ShowOrHideDangerRange(_1: false);
			Singleton<BattleModeHandler>.Instance.HideAllGridAndGridEffect();
			BattleUITask uITask = BattleUITask.GetUITask();
			if (uITask != null)
			{
				uITask.ResetOnBattleEnd();
				uITask.ShowOrHideBattleUIPrefab(_1: false);
			}
			Singleton<BattlePredictManager>.DestroyInstance();
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.ResetCamera();
		BattleStaticVar.activeTeam = null;
		BattleStaticVar.activeCamp = BattleCamp.Invalid;
		UnloadEnd();
	}
}

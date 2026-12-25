using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public abstract class CutSceneLoader : BattleStateLoader
{
	protected override void OnStartLoad(object[] p1)
	{
		if (MonoSingleton<VirtualCameraShake>.HasInstance())
		{
			VirtualCameraShake.Stop();
		}
		MonoSingleton<BattleSceneCameraManager>.Instance.ResetCameraToDefault();
		MonoSingleton<TimelineManager>.Instance.StopTimeline();
		BattleSceneActorManager.Instance.ClearDeadList();
		BattleSceneActorManager.Instance.RemoveAllSceneActor();
		BattleActorInfoManager.Instance.RemoveAllBattleActorInfo();
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(p1: false);
		Singleton<BattleSceneManager>.Instance.ShowOrHideAllTreasureBox(p1: false);
		BattleActorInfoManager.Instance.InitBattleActorInfos(m_battleState.battleInstance);
		BattleSceneActorManager.Instance.Initialize(m_battleState.battleInstance);
		Singleton<BattleSceneManager>.Instance.UpdateBattleSceneCamera(m_battleState.battleInstance, p2: true);
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(p1: false);
		DialogUITask.DialogRecordClear();
		SetActorCutSceneIdle(p1: true);
		LoadEnd();
		if (m_battleState.battleSceneConfig != null)
		{
			AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
			AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic("BGM_None");
			if (m_battleState.battleSceneConfig.IsCanSkipSceneAction)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Battle_ShowSkipCutSceneButton);
			}
		}
	}

	protected override void OnStartUnload(object[] p1)
	{
		if (MonoSingleton<VirtualCameraShake>.HasInstance())
		{
			VirtualCameraShake.Stop();
		}
		if (!(m_battleState is CutSceneState cutSceneState))
		{
			return;
		}
		DialogSkipBoxUITask.CloseDialogueSkipBox();
		DialogUITask.DialogRecordClear();
		Singleton<TimeScaleManager>.Instance.SetIgnorePerformTimeScale(p1: false);
		if (BattleStaticVar.isCutsceneExcuting)
		{
			Singleton<GameCutSceneManager>.Instance.ExecuteCutSceneEnd();
		}
		if (cutSceneState.isSkipped)
		{
			BattleSceneActorManager.Instance.StopAllMove();
			MonoSingleton<BattleSceneCameraManager>.Instance.SetFollowActor(null);
			DialogUITask.PauseUITask();
			Singleton<BattleSceneManager>.Instance.ToggleScene(MapType.E_MAIN);
			Singleton<EventManager>.Instance._0024bOb(EventID.Battle_HideSkipCutSceneButton);
			SetActorCutSceneIdle(p1: false);
			UnloadEnd();
		}
		else
		{
			SetActorCutSceneIdle(p1: false);
			if (m_battleState.battleSceneConfig.IsCanSkipSceneAction)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.Battle_HideSkipCutSceneButton);
			}
			UnloadEnd();
		}
	}

	private void SetActorCutSceneIdle(bool p1)
	{
		foreach (BattleSceneActor sceneActor in BattleSceneActorManager.Instance.GetSceneActors(ActorType.Actor))
		{
			if (!sceneActor)
			{
				continue;
			}
			if (p1)
			{
				string storyIdle = sceneActor.BattleActorInfo.CharacterShowInfo.StoryIdle;
				if (!string.IsNullOrEmpty(storyIdle))
				{
					sceneActor.SetClipOverrideName(sceneActor.AnimCtrl.normalIdleClipName, EIdleOverridePriority.CutScene, storyIdle);
				}
			}
			else
			{
				sceneActor.ResetClipOverrideName(sceneActor.AnimCtrl.normalIdleClipName, EIdleOverridePriority.CutScene);
				sceneActor.ResetMoveSpeedRate();
			}
		}
	}
}

using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public abstract class CutSceneLoader : BattleStateLoader
{
	protected override void OnStartLoad(object[] _1)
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
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(false);
		Singleton<BattleSceneManager>.Instance.ShowOrHideAllTreasureBox(_1: false);
		BattleActorInfoManager.Instance.InitBattleActorInfos(m_battleState.battleInstance);
		BattleSceneActorManager.Instance.Initialize(m_battleState.battleInstance);
		Singleton<BattleSceneManager>.Instance.UpdateBattleSceneCamera(m_battleState.battleInstance, _1: true);
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(_1: false);
		DialogUITask.DialogRecordClear();
		SetActorCutSceneIdle(_1: true);
		LoadEnd();
		if (m_battleState.battleSceneConfig != null)
		{
			AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
			AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
			AudioPlayUtility.PlayBackGroundMusic("BGM_None");
			if (m_battleState.battleSceneConfig.IsCanSkipSceneAction)
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.Battle_ShowSkipCutSceneButton);
			}
		}
	}

	protected override void OnStartUnload(object[] _1)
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
		Singleton<TimeScaleManager>.Instance.SetIgnorePerformTimeScale(_1: false);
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
			Singleton<EventManager>.Instance._0024vNb(EventID.Battle_HideSkipCutSceneButton);
			SetActorCutSceneIdle(_1: false);
			UnloadEnd();
		}
		else
		{
			SetActorCutSceneIdle(_1: false);
			if (m_battleState.battleSceneConfig.IsCanSkipSceneAction)
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.Battle_HideSkipCutSceneButton);
			}
			UnloadEnd();
		}
	}

	private void SetActorCutSceneIdle(bool _1)
	{
		foreach (BattleSceneActor sceneActor in BattleSceneActorManager.Instance.GetSceneActors(ActorType.Actor))
		{
			if (!sceneActor)
			{
				continue;
			}
			if (_1)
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

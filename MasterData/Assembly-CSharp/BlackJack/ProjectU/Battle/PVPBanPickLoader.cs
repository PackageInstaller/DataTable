using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class PVPBanPickLoader : BattleStateLoader
{
	protected override void OnStartLoad(object[] p1)
	{
		MonoSingleton<TimelineManager>.Instance.StopTimeline();
		BattleSceneActorManager.Instance.ClearDeadList();
		BattleSceneActorManager.Instance.RemoveAllSceneActor();
		BattleActorInfoManager.Instance.RemoveAllBattleActorInfo();
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			BattleActorInfoManager.Instance.InitBattleActorInfos(m_battleState.battleInstance);
			BattleSceneActorManager.Instance.Initialize(m_battleState.battleInstance);
		}
		if (!BattleLocalManager.Instance.needSkipPerform)
		{
			Singleton<BattleSceneManager>.Instance.UpdateBattleSceneCamera(m_battleState.battleInstance, p2: true);
		}
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.ResetAllSceneObjs();
			if (BattleSceneTask.Instance.SceneOverlay != null)
			{
				BattleSceneTask.Instance.SceneOverlay.ResetLightDir();
			}
		}
		if (m_battleState.battleSceneConfig != null)
		{
			AudioPlayUtility.PlayBackGroundMusic(m_battleState.battleSceneConfig.FormationBGM);
		}
		LoadEnd();
	}

	protected override void OnStartUnload(object[] p1)
	{
		if (Singleton<SceneActorLoadTask>.HasInstance && Singleton<SceneActorLoadTask>.Instance.IsLoadingCharacter)
		{
			Singleton<EventManager>.Instance._0024wob(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
		}
		else
		{
			UnloadEnd();
		}
	}

	private void OnSceneActorLoadEnd()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
		UnloadEnd();
	}
}

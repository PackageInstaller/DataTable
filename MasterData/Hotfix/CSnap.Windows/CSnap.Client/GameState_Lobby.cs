#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using CSnap.Performance;
using CSnap.Setting;
using CustomGamePlay;
using Model;
using UnityEngine;
using UnityEngine.SceneManagement;
using com.csnap.framework.asset;

namespace CSnap.Client;

[GameState(3)]
public class GameState_Lobby : GameState
{
	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		Debug.Log("[GameState_Lobby] Start:");
		AssetFacade4Battle.Clear();
		if (MonoSingleton<OutLineManager>.HasInstance())
		{
			MonoSingleton<OutLineManager>.Instance.ShutDown();
		}
		if (MonoSingleton<SceneScanEffectManager>.HasInstance())
		{
			MonoSingleton<SceneScanEffectManager>.Instance.ShutDown();
		}
		MonoSingleton<UIViewManager>.Instance.CloseExcept(new string[4] { "LoadingPanelController", "SystemMessageBoxPanelController", "BattleResultTipsPanelController", "BattleResultPanelController" }, animate: false, clearCache: true);
		MonoSingleton<UIViewManager>.Instance.ShowLoadingSceneMask(0.2f);
		bool sceneLoaded = false;
		AssetBundleManager.LoadSceneAsync("Assets/GameRes/Scenes/SimpleScene/02_Lobby.unity", LoadSceneMode.Single, (IUserAsset handle, object param) =>
		{
			sceneLoaded = true;
			MonoSingleton<QualityManager>.Instance.SetInGame(value: false);
			MonoSingleton<GuideManager>.Instance.StartLobbyGuideFlow();
			ModelFacade4All.GetModel<ModelGuide>()?.CheckGuideOnStartUp();
		}, null);
		yield return new WaitUntil(() => sceneLoaded);
		RoleDetailsGoController.OnInit();
		MonoSingleton<UIViewManager>.Instance.ShowLoadingSceneMask(0.6f);
		MainCamera.inst.SetLobbyNearClip();
		MainCamera.inst.SetCinemachine();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.Default);
		AudioManager.Instance.InitAkAudioListener();
		BgmManager.Instance.PlayBGM("play_bgm_main_interface", clearStack: true);
		SubpackageDownloadUnitManager.Instance.ResumeLastDownload();
		LobbySceneViewManager.Init();
		MonoSingleton<UIViewManager>.Instance.ShowLoadingSceneMask(0.8f);
		MonoSingleton<LobbyFactory>.Instance.CreateLobbyPool();
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
		ModelBattle model = ModelFacade4All.GetModel<ModelBattle>();
		model.ExitBattle();
		model.CheckPing();
		ModelBattleSettle model2 = ModelFacade4All.GetModel<ModelBattleSettle>();
		ModelLobby model3 = ModelFacade4Lobby.GetModel<ModelLobby>();
		if (model2 != null && model2.RecvData && model2.Source != eBattleSettleSource.History)
		{
			if (!ModelFacade4All.GetModel<ModelBattleSettle>().OpenBattleSettleView())
			{
				model.OnExitBattleSettle();
				model3.EnterLobbyMain();
			}
			ModelFacade4Lobby.GetModel<ModelStoreScore>()?.ShowMVPScoreView();
		}
		else
		{
			model.OnExitBattleSettle();
			model3.EnterLobbyMain();
		}
		MonoSingleton<UIViewManager>.Instance.HideLoadingSceneMask();
		ModelLogin model4 = ModelFacade4All.GetModel<ModelLogin>();
		model4.TCPCanReconnect = true;
		model4.CheckTCPReconnect();
		CSnapLogInstance.Publish("[Thinking] TAEvent_EnterGame");
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EnterGame();
		if (!MonoSingleton<DataAnalyticsManager>.Instance.AlreadyLogin)
		{
			if (QualityManager.HasInit)
			{
				int curDeviceLevel = (int)MonoSingleton<QualityManager>.Instance.CurDeviceLevel;
				float socScore = MonoSingleton<QualityManager>.Instance.SocScore;
				PerformancePathType performancePath = MonoSingleton<QualityManager>.Instance.PerformancePath;
				MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_DevicePerformance(curDeviceLevel, socScore, performancePath.ToString());
			}
			MonoSingleton<DataAnalyticsManager>.Instance.AlreadyLogin = true;
		}
		ModelFacade4Lobby.GetModel<ModelAnnouncement>().RefreshAnnouncement();
		ModelFacade4Lobby.GetModel<ModelCarouselPicture>().RefreshData();
		MonoSingleton<QualityManager>.Instance.SetCpuAffinityWhenInLobby();
		MonoSingleton<DataAnalyticsManager>.Instance.SetUpLogType();
		MonoSingleton<SystemScreenShotListener>.Instance.OnEnterLobby();
		MonoSingleton<CommandController>.Instance.Refresh();
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		Debug.Log("[GameState_Lobby] End:" + newState);
		if (MonoSingleton<SystemScreenShotListener>.HasInstance())
		{
			MonoSingleton<SystemScreenShotListener>.Instance.OnExitLobby();
		}
		if (MonoSingleton<ShareManager>.HasInstance())
		{
			MonoSingleton<ShareManager>.Instance.OnExitLobby();
		}
		if (RoleDetailsGoController.HasInstance())
		{
			RoleDetailsGoController.Instance.ClearAll();
		}
		ModelFacade4All.GetModel<ModelCommand>().SetInLobbyScene(isIn: false);
		ModelFacade4All.GetModel<ModelLogin>().TCPCanReconnect = false;
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenInGame(clearCache: true);
		LobbySceneViewManager.End();
		if (RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			ClientFlowService.RemoveFlowStatic(EFlowControllerType.Guide, 0);
		}
		yield break;
	}
}

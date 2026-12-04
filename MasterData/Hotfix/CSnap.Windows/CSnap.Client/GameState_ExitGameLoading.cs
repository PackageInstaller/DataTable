#define LOG_PUBLISH
using System;
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Performance;
using CSnap.UIFramework;
using CustomGamePlay;
using Main.Client;
using Model;
using ProtoCsmsg;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CSnap.Client;

[GameState(7)]
public class GameState_ExitGameLoading : GameState
{
	private uint _idMode;

	private uint _idMap;

	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_ExitGameLoading Start");
		PublishInfoPanelController.Instance.ExitBattle();
		MonoUtility.ClearCache();
		CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding = false;
		AssetFacade4Lobby.Clear();
		AssetFacade4Battle.Clear();
		if (CSnap.Core.MonoSingleton<OutLineManager>.HasInstance())
		{
			CSnap.Core.MonoSingleton<OutLineManager>.Instance.ShutDown();
		}
		if (CSnap.Core.MonoSingleton<SceneScanEffectManager>.HasInstance())
		{
			CSnap.Core.MonoSingleton<SceneScanEffectManager>.Instance.ShutDown();
		}
		if (CSnap.Core.MonoSingleton<AFKDebug>.HasInstance())
		{
			UnityEngine.Object.Destroy(CSnap.Core.MonoSingleton<AFKDebug>.Instance.gameObject);
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame(clearCache: true);
		GuideLine.RecycleAll();
		GuideVFX.RecycleAll();
		CSnap.Core.MonoSingleton<TriggerClientManager>.Instance.Clear();
		ModelFacade4Battle.Clear();
		ModelFacade4Lobby.Init();
		CSnap.Core.MonoSingleton<FunctionController>.Instance.Refresh();
		_idMode = additional.idMS;
		if (_idMode == 0)
		{
			_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
		}
		_idMap = LevelUtils.GetSceneIdByIdMS(DSConnectionBlackBoard.GameMapId);
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleResultTipsPanelController") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleResultPanelController"))
		{
			IUIScreenController iUIScreenController = CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenLoadingPanel();
			yield return iUIScreenController.WaitForFadeIn();
		}
		AssetBundleManager.LoadScene("Assets/GameRes/Scenes/SimpleScene/Empty.unity", LoadSceneMode.Single);
		GC.Collect();
		yield return Resources.UnloadUnusedAssets();
		GC.Collect();
		if (CSnap.Core.MonoSingleton<OutLineManager>.HasInstance())
		{
			CSnap.Core.MonoSingleton<OutLineManager>.Instance.ShutDown();
		}
		if (CSnap.Core.MonoSingleton<SceneScanEffectManager>.HasInstance())
		{
			CSnap.Core.MonoSingleton<SceneScanEffectManager>.Instance.ShutDown();
		}
		UploadFPSAndPing();
		yield return FakeLoading();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetInGame(value: false);
		CSnap.Core.MonoSingleton<QualityManager>.Instance.SetInGame(value: false);
		ModelBattle model = ModelFacade4All.GetModel<ModelBattle>();
		model.ExitBattle();
		model.OnEnterBattleSettle();
		if (_idMode == 1004 || _idMode == 1002)
		{
			ModelGM modelGM = ModelFacade4All.GetModel<ModelGM>();
			if (modelGM.IsTestPrologue)
			{
				yield return ReturnToLobby();
				modelGM.IsTestPrologue = false;
				ModelFacade4Lobby.GetModel<ModelRoom>().Req_ExitOfflineMode();
			}
			else if (_idMode == 1004)
			{
				Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Login>();
			}
			else
			{
				yield return ReturnToLobby();
			}
		}
		else
		{
			if (ModelLogin.IsLogined)
			{
				ModelFacade4Lobby.GetModel<ModelRoom>().CS_LeaveBattleRoom(quitRoom: false);
			}
			yield return ReturnToLobby();
		}
		ModelFacade4All.GetModel<ModelChat>()?.ExitBattle();
		Signals.Get<OnExitBattleSignal>().Dispatch();
		CS_ReqLoginMsg cS_ReqLoginMsg = GenericPool<CS_ReqLoginMsg>.Get();
		NetManager.Instance.Send(cS_ReqLoginMsg);
		GenericPool<CS_ReqLoginMsg>.Release(cS_ReqLoginMsg, collectionCheck: false);
	}

	private IEnumerator ReturnToLobby()
	{
		ModelLogin modelLogin = ModelFacade4All.GetModel<ModelLogin>();
		if (modelLogin.TcpConnected)
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Lobby>();
			yield break;
		}
		yield return new WaitForSeconds(2f);
		if (!modelLogin.TcpConnected)
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Login>();
		}
		else
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Lobby>();
		}
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_ExitGameLoading End");
		yield return new WaitForEndOfFrame();
		_idMode = 0u;
	}

	private void UploadFPSAndPing()
	{
		QualityManager.FPSSampleInfo fPSSamples = CSnap.Core.MonoSingleton<QualityManager>.Instance.FPSSamples;
		if (fPSSamples.Samples > 0)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_InGame_FPS((int)_idMap, fPSSamples.Samples, CSnap.Core.MonoSingleton<QualityManager>.Instance.SocScore, fPSSamples.FPS_0_5, fPSSamples.FPS_5_10, fPSSamples.FPS_10_15, fPSSamples.FPS_15_20, fPSSamples.FPS_20_25, fPSSamples.FPS_25_30, fPSSamples.FPS_30_45, fPSSamples.FPS_45_60, fPSSamples.FPS_60_plus);
		}
		QualityManager.PingSampleInfo pingSamples = CSnap.Core.MonoSingleton<QualityManager>.Instance.PingSamples;
		if (pingSamples.Samples > 0)
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_InGame_Ping((int)_idMap, pingSamples.Samples, pingSamples.Ping_0_50, pingSamples.Ping_50_100, pingSamples.Ping_100_200, pingSamples.Ping_200_300, pingSamples.Ping_300_plus);
		}
		CSnap.Core.MonoSingleton<QualityManager>.Instance.StopRecordFPSAndPing();
	}

	private IEnumerator FakeLoading()
	{
		yield return null;
	}
}

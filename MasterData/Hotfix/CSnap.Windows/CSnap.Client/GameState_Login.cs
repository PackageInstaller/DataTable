using System;
using System.Collections;
using CSnap.Core;
using CSnap.Performance;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using UnityEngine;
using UnityEngine.SceneManagement;
using com.csnap.framework.asset;

namespace CSnap.Client;

[GameState(2)]
public class GameState_Login : GameState
{
	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EnterLoginState();
		bool isLittleEndian = BitConverter.IsLittleEndian;
		Debug.Log("[GameState_Login] Start:" + isLittleEndian);
		PublishInfoPanelController.Instance.Clear();
		bool sceneLoaded = false;
		AssetBundleManager.LoadSceneAsync("Assets/GameRes/Scenes/SimpleScene/01_Login.unity", LoadSceneMode.Single, (IUserAsset handle, object param) =>
		{
			sceneLoaded = true;
			MonoSingleton<QualityManager>.Instance.SetInGame(value: false);
		}, null);
		yield return new WaitUntil(() => sceneLoaded);
		AudioManager.Instance.InitAkAudioListener();
		BgmManager.Instance.PlayBGM("play_bgm_gameloading", clearStack: true);
		MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		ModelFacade4Battle.Clear();
		ModelFacade4All.Reset();
		if (!ModelFacade4Lobby.IsInited)
		{
			Debug.Log("[GameState_Login] ReInit ModelFacade4Lobby!");
			ModelFacade4Lobby.Init();
		}
		ModelFacade4Lobby.Reset();
		MonoSingleton<FunctionController>.Instance.Refresh();
		MonoSingleton<UIViewManager>.Instance.CloseAll(animate: false, clearCache: true);
		ModelFacade4All.GetModel<ModelBattle>().ExitBattle();
		ModelFacade4All.GetModel<ModelLogin>().TCPCanReconnect = true;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LoginWindowController");
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
		}
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		Debug.Log("[GameState_Login] End:");
		ModelFacade4All.GetModel<ModelLogin>().TCPCanReconnect = false;
		IUIScreenController iUIScreenController = MonoSingleton<UIViewManager>.Instance.OpenLoadingPanel();
		yield return iUIScreenController.WaitForFadeIn();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("LoginWindowController");
		GC.Collect();
		yield return Resources.UnloadUnusedAssets();
		GC.Collect();
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			SubpackageDownloadUnitManager.Instance.AutoDownloadNecessaryModeMaps();
		}
	}
}

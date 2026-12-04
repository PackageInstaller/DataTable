using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Performance;
using CSnap.Setting;
using Com.CSnapHotfix.Subpackage;
using CustomGamePlay;
using Cysharp.Threading.Tasks;
using Main.Client;
using Model;
using UnityEngine;
using cfg.client;
using com.csnap.framework.asset;

namespace CSnap.Client;

[GameState(1)]
public class GameState_Prepare : GameState
{
	private bool CheckNeedDownload()
	{
		return PbConfigManager.GetTables().TbSubPackageAllAssets.DataList.Any((SubPackageAllAssets s) => s.IsNecessary);
	}

	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		Debug.Log("[$GameState_Prepare] Start:");
		Debug.Log("SystemInfo.graphicsDeviceName = " + SystemInfo.graphicsDeviceName + " \n " + $"SystemInfo.graphicsDeviceType={SystemInfo.graphicsDeviceType}\n" + "SystemInfo.graphicsDeviceVendor = " + SystemInfo.graphicsDeviceVendor + " \n" + $"SystemInfo.graphicsShaderLevel = {SystemInfo.graphicsShaderLevel} \n" + "SystemInfo.graphicsDeviceVersion = " + SystemInfo.graphicsDeviceVersion);
		AudioManager.Instance.InitAkAudioListener();
		PbConfigManager.Initialize();
		ModelFacade4All.Init();
		ModelFacade4Lobby.Init(doReset: false);
		CSnap.Core.MonoSingleton<FunctionController>.Instance.Refresh();
		yield return null;
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage())
		{
			List<string> allTags = SubpackageService.Instance.GetAllTags();
			Debug.Log("All Tags : " + string.Join("\n", allTags));
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
			}
			if (CheckNeedDownload() && SubpackageDownloadUnitManager.Instance.GetDownloadNecessaryAssets().Count > 0)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("PackageDownloadWindowController");
				if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MessageTipsPanelController"))
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MessageTipsPanelController");
				}
				SubpackageDownloadUnitManager.Instance.StartCoroutine(CSnap.Core.MonoSingleton<PreloadManager>.Instance.WarmupShaderVariantsAsync(0.2f, 0.8f, updateLoading: false, ignoreTimeOut: true));
				IEnumerable<SubPackageAllAssets> enumerable = PbConfigManager.GetTables().TbSubPackageAllAssets.DataList.Where((SubPackageAllAssets package) => package.IsEnable && package.IsNecessary);
				List<SubpackageDownloadUnit> necessaryPackages = new List<SubpackageDownloadUnit>();
				foreach (SubPackageAllAssets item in enumerable)
				{
					necessaryPackages.Add(SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(item.PackageName));
				}
				bool isDownloaded;
				do
				{
					isDownloaded = true;
					yield return new WaitForSeconds(0.1f);
					foreach (SubpackageDownloadUnit item2 in necessaryPackages)
					{
						if (item2.GetSubpackageDownloadUnitState() != SubpackageDownloadUnitState.Done)
						{
							isDownloaded = false;
							break;
						}
					}
				}
				while (!isDownloaded);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("PackageDownloadWindowController");
			}
		}
		if (!CSnap.Core.MonoSingleton<QualityManager>.Instance.BanCheck())
		{
			string language = LocalizationManager.Instance.GetLanguage(811uL);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(language, "", 6, OnBanDialogConfirm, null, null, null, "", 190051);
			yield break;
		}
		if (!PlayerPrefs.HasKey("FirstWarmupVariant"))
		{
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_ShaderPreload();
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("LoginLoadingPanelController");
			yield return CSnap.Core.MonoSingleton<PreloadManager>.Instance.WarmupShaderVariantsAsync(0.1f, 0.98f, updateLoading: true, ignoreTimeOut: false);
			Signals.Get<LoadingPanelSignal>().Dispatch(1f, arg2: true);
			CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_ShaderPreloadComplete();
		}
		ModelLogin modelLogin = ModelFacade4All.GetModel<ModelLogin>();
		Debug.Log($"[GameState_Prepare] startCheck GameSetting.enablePrologue = {RuntimeSetting<GameSetting>.inst.enablePrologue} modelLogin.IsFinishedPrologue={modelLogin.IsFinishedPrologue}");
		if (!modelLogin.IsFinishedPrologue)
		{
			modelLogin.PrologueVideoCompleted = false;
			if (LaunchVideoBg.Instance != null)
			{
				UnityEngine.Object.DestroyImmediate(LaunchVideoBg.Instance.gameObject);
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("PrologueVideoWindowController");
			yield return new WaitUntil(() => modelLogin.PrologueVideoCompleted);
		}
		EnterLoginScene();
		CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_LoadingComplete();
	}

	private void EnterLoginScene()
	{
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_Login>();
	}

	private void EnterPrologueScene()
	{
		ModelFacade4Lobby.GetModel<ModelRoom>().EnterOfflineMode(E_Battle_Mode_Lobby.Prologue);
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		if (PlayerPrefs.HasKey("FirstWarmupVariant"))
		{
			SubpackageDownloadUnitManager.Instance.StartCoroutine(CSnap.Core.MonoSingleton<PreloadManager>.Instance.WarmupShaderVariantsAsync(0.2f, 0.8f, updateLoading: false, ignoreTimeOut: true));
		}
		PlayerPrefs.SetString("FirstWarmupVariant", "true");
		Debug.Log("[$GameState_Prepare] End:");
		yield break;
	}

	private IEnumerator FakeLoading()
	{
		yield return null;
	}

	private void OnBanDialogConfirm()
	{
		Application.OpenURL(CSnap.Core.MonoSingleton<QualityManager>.Instance.deviceBanList.FireControlFaceBookURL);
		UploadBanDeviceInfo().Forget();
	}

	private async UniTaskVoid UploadBanDeviceInfo()
	{
		await CSnap.Core.MonoSingleton<QualityManager>.Instance.UploadBanSOCInfoAsync();
		try
		{
			new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity")?.Call("finish");
		}
		catch (Exception)
		{
			Application.Quit();
		}
	}
}

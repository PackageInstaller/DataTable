using System;
using AK.Wwise;
using Azur.Core.Generic;
using Azur.VersionCheck;
using CriWare;
using Cysharp.Threading.Tasks;
using Lens;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Azur;

public class AzurLoader : MonoBehaviour
{
	private GameConfig m_config;

	private AudioManager m_audioManager;

	private CriwareManager m_criwareManager;

	public AzurShell shell { get; private set; }

	public static void Startup(AzurShell shell)
	{
		ResCheckHelper.SetPcRestartDelayProvider((Func<int>)GetPcRestartDelayMilliseconds);
		new GameObject("AzurLoader").AddComponent<AzurLoader>();
	}

	private static int GetPcRestartDelayMilliseconds()
	{
		return 8000;
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		GlobalAppState.OnApplicationPause(pauseStatus);
	}

	private void OnApplicationQuit()
	{
		GlobalAppState.OnApplicationQuit();
	}

	private void OnAudioManagerInitialized(AudioManager audioManager)
	{
		m_audioManager = audioManager;
		m_criwareManager = CriwareManager.CreateInstance();
		GameObject gameObject = GameObject.Find("AzurShell");
		if (gameObject != null)
		{
			m_config = gameObject.GetComponent<AzurShell>().config;
		}
		GameRun();
	}

	private async void Start()
	{
		YooAssetSettings.ForceUnloadAssetBundleSync = true;
		AudioManager.manualDispose = true;
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		SettingUtility.GetSavingAudioOutput(out var isAuto, out var value);
		AudioManager.CreateInstance(OnAudioManagerInitialized, getSavingAudioOutput: true, isAuto, value);
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		WindowsIMEGuard.NotifyApplicationFocus(hasFocus);
		ResolutionUtility.SetExclusiveState(hasFocus);
	}

	private async void GameRun()
	{
		int playMode = ((Define.projectType == EProjectType.Bundle) ? 2 : 0);
		AzurAssets.SetOperationSystemMaxTimeSliceByCustom();
		GamePatchOperation gamePatchOperation = new GamePatchOperation((EPlayMode)playMode, m_config, null);
		YooAssets.StartOperation(gamePatchOperation);
		await gamePatchOperation.ToUniTask();
		await UniTask.Yield();
		AzurAssets.StartTimedUnloadUnusedAssetsOperation();
		YooLogger.StopFileLog();
	}
}

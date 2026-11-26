using System;
using Cysharp.Threading.Tasks;
using Lens;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using UnityEngine;
using YooAsset;

namespace Azur.GameRepatchUpdate;

public class GameRepatchUpdateManager
{
	public static GameRepatchUpdateManager m_Instance;

	public static GameRepatchUpdateManager Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new GameRepatchUpdateManager();
			}
			return m_Instance;
		}
	}

	public static GameRepatchUpdateManager GetInstance()
	{
		return Instance;
	}

	public static async void DownloadStartFSM()
	{
		_ = 1;
		try
		{
			GameConfig gameConfig = null;
			GameObject gameObject = GameObject.Find("AzurShell");
			if (gameObject != null)
			{
				gameConfig = gameObject.GetComponent<AzurShell>().config;
			}
			if (gameConfig != null)
			{
				int playMode = ((Define.projectType == EProjectType.Bundle) ? 2 : 0);
				AzurAssets.SetOperationSystemMaxTimeSliceByCustom();
				DownloadFileOperation downloadFileOperation = new DownloadFileOperation((EPlayMode)playMode, gameConfig, null);
				YooAssets.StartOperation(downloadFileOperation);
				await downloadFileOperation.ToUniTask();
				await UniTask.Yield();
				AzurAssets.StartTimedUnloadUnusedAssetsOperation();
				YooLogger.StopFileLog();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}

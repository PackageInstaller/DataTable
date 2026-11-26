using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmInitializePackage : IStateNode
{
	protected StateMachine _machine;

	protected FsmInfoData _fsmInfoData;

	protected float _totalInitializeProgressValue;

	protected Dictionary<string, float> _processValueDic = new Dictionary<string, float>();

	protected bool _initialized;

	protected VersionUpdateUI _proxy;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		InitPackages().Forget();
	}

	void IStateNode.OnUpdate()
	{
		if (_proxy != null)
		{
			if (_initialized)
			{
				_proxy.CheckingUpdateProgress = 1f;
				return;
			}
			float totalProgress = AzurAssets.GetTotalProgress(_processValueDic);
			_proxy.CheckingUpdateProgress = totalProgress;
		}
	}

	void IStateNode.OnExit()
	{
		_processValueDic.Clear();
	}

	private void InitProgressDic(List<string> packageNameList)
	{
		_processValueDic.Clear();
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string text = packageNameList.get_Item(i);
			if (!text.Equals(AzurAssets.StaticPackageName))
			{
				_processValueDic.set_Item(text, 0f);
			}
		}
	}

	private async UniTaskVoid InitPackages()
	{
		Dictionary<string, InitializationOperation> initializationOperationDic = new Dictionary<string, InitializationOperation>();
		_initialized = false;
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		_proxy = _fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		EPlayMode playMode = _fsmInfoData.PlayMode;
		List<string> packageNameList = _fsmInfoData.PackageNames;
		if (_proxy != null)
		{
			_proxy.OnInitializeStart();
		}
		InitProgressDic(packageNameList);
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string packageName = packageNameList.get_Item(i);
			ResourcePackage resourcePackage = YooAssets.TryGetPackage(packageName);
			if (resourcePackage == null)
			{
				resourcePackage = YooAssets.CreatePackage(packageName);
			}
			if (resourcePackage.InitializeStatus == EOperationStatus.Succeed)
			{
				continue;
			}
			InitializationOperation initializationOperation = null;
			_ = playMode;
			if (playMode == EPlayMode.OfflinePlayMode)
			{
				OfflinePlayModeParameters offlinePlayModeParameters = new OfflinePlayModeParameters();
				offlinePlayModeParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
				initializationOperation = resourcePackage.InitializeAsync(offlinePlayModeParameters);
			}
			if (playMode == EPlayMode.HostPlayMode)
			{
				IRemoteServices remoteServices = new RemoteServices(InfoManager.GetHostServerURL());
				HostPlayModeParameters hostPlayModeParameters = new HostPlayModeParameters();
				if (resourcePackage.PackageName.Equals(AzurAssets.RawStreamingPackageName))
				{
					hostPlayModeParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters();
					hostPlayModeParameters.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices, null, null, EFileVerifyLevel.Low, AzurAssets.InstallClearMode);
				}
				else if (resourcePackage.PackageName.Equals(AzurAssets.RawNonStreamingPackageName))
				{
					hostPlayModeParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters(new FileStreamDecryption());
					hostPlayModeParameters.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices, new FileStreamDecryption(), null, EFileVerifyLevel.Low, AzurAssets.InstallClearMode);
				}
				else
				{
					hostPlayModeParameters.BuildinFileSystemParameters = FileSystemParameters.CreateDefaultBuildinFileSystemParameters(new FileOffsetDecryption());
					hostPlayModeParameters.CacheFileSystemParameters = FileSystemParameters.CreateDefaultCacheFileSystemParameters(remoteServices, new FileOffsetDecryption(), null, EFileVerifyLevel.Low, AzurAssets.InstallClearMode);
				}
				initializationOperation = resourcePackage.InitializeAsync(hostPlayModeParameters);
			}
			if (playMode == EPlayMode.WebPlayMode)
			{
				WebPlayModeParameters webPlayModeParameters = new WebPlayModeParameters();
				webPlayModeParameters.WebServerFileSystemParameters = FileSystemParameters.CreateDefaultWebServerFileSystemParameters();
				initializationOperation = resourcePackage.InitializeAsync(webPlayModeParameters);
			}
			initializationOperationDic.Add(packageName, initializationOperation);
			if (initializationOperation == null)
			{
				continue;
			}
			if (_proxy != null)
			{
				FsmProgress<float> fsmProgress = new FsmProgress<float>();
				fsmProgress.OnProgress = (float value2) =>
				{
					_processValueDic.set_Item(packageName, value2);
				};
				await initializationOperation.ToUniTask(fsmProgress);
			}
			else
			{
				await initializationOperation.ToUniTask();
			}
		}
		_initialized = true;
		bool flag = true;
		foreach (KeyValuePair<string, InitializationOperation> item in initializationOperationDic)
		{
			InitializationOperation value = item.Value;
			if (value.Status != EOperationStatus.Succeed)
			{
				flag = false;
				MJLog.LogError("Package {0} initialize failed:{1}", item.Key, value.Error);
			}
		}
		if (!flag)
		{
			await UniTask.Delay(100);
			CommonUtil.OpenFailedTip(() =>
			{
				ProxyTryAgain();
			}, BuiltInLangStringUtility.Get("init_fail"));
		}
		else
		{
			ProxyTryToNext();
		}
	}

	protected virtual void ProxyTryAgain()
	{
		_machine.ChangeState<FsmInitializePackage>();
	}

	protected virtual async void ProxyTryToNext()
	{
		_ = 1;
		try
		{
			if (VersionCheckHelper.GetGamePackageVersionType() == EVersionType.LineReview && !AppConfigManager.IsCloudGame)
			{
				MJLog.LogImportant("[游戏初始化模块] 审核状态下, 直接采用包内的资源, 检查包内资源是否符合要求, 直接进入游戏", ELogModule.Login);
				_machine.ChangeState<FsmLoadLocalVersion>();
				return;
			}
			if (_proxy == null)
			{
				_machine.ChangeState<FsmLoadLocalVersion>();
				return;
			}
			await UniTask.Delay(100);
			_proxy.OnCheckingStop();
			if (!AppConfigManager.IsCloudGame)
			{
				await AzurAssets.ClearUnusedFilesAsync(AzurAssets.BeforeUpdateClearCachePackages);
			}
			MJLog.LogImportant("[游戏初始化模块] 正常游戏流程,下载等功能的正常推进", ELogModule.Login);
			_machine.ChangeState<FsmUpdatePackageVersion>();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmPreDownloadImportFiles : IStateNode
{
	protected StateMachine _machine;

	protected VersionUpdateUI _proxy;

	protected int _currentImportNum;

	protected int _totalImportNum;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		Start().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid Start()
	{
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		_proxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		List<string> packageNames = fsmInfoData.PackageNames;
		string yooDefaultCacheRoot = YooAssets.GetYooDefaultCacheRoot();
		string yooAssetManifestPrefix = YooAssets.GetYooAssetManifestPrefix(InfoManager.JobName);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < packageNames.Count; i++)
		{
			string text = packageNames.get_Item(i);
			list2.Add(text);
			string item = Path.Combine(yooDefaultCacheRoot, text, "PreDownloadBundleFiles", yooAssetManifestPrefix).Replace("\\", "/");
			list.Add(item);
		}
		Dictionary<string, List<string>> dictionary = await SearchImportFilesAsync(list2, list);
		Dictionary<string, ResourceImporterOperation> resourceImporterOperationDic = new Dictionary<string, ResourceImporterOperation>();
		foreach (KeyValuePair<string, List<string>> item2 in dictionary)
		{
			string packageName = item2.Key;
			List<string> value = item2.Value;
			ResourceImporterOperation resourceImporterOperation = await YooAssets.GetPackage(packageName).CreateResourceImporterAsync(value.ToArray(), AzurAssets.DownloadingMaxNum, 1, null);
			resourceImporterOperationDic.Add(packageName, resourceImporterOperation);
			_totalImportNum += resourceImporterOperation.TotalDownloadCount;
		}
		MJLog.LogImportant("FsmPreDownloadImportFiles TotalImportNum:{0}", _totalImportNum);
		if (_totalImportNum == 0)
		{
			Singleton<ResCheckManager>.GetInstance().GetAccountIsNewPlayer(SelectNextStage);
			return;
		}
		_proxy?.OnImportStart(_totalImportNum, BuiltInLangStringUtility.Get("importing_assets"));
		foreach (KeyValuePair<string, ResourceImporterOperation> item3 in resourceImporterOperationDic)
		{
			_ = item3.Key;
			ResourceImporterOperation operation = item3.Value;
			operation.DownloadErrorCallback = OnImportErrorCallback;
			operation.DownloadUpdateCallback = OnImportProgressCallback;
			operation.BeginDownload();
			await operation.ToUniTask();
			if (operation.Status == EOperationStatus.Succeed)
			{
				_currentImportNum += operation.TotalDownloadCount;
				continue;
			}
			break;
		}
		bool flag = true;
		foreach (KeyValuePair<string, ResourceImporterOperation> item4 in resourceImporterOperationDic)
		{
			if (item4.Value.Status != EOperationStatus.Succeed)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			await UniTask.Delay(100);
			if (_proxy != null)
			{
				_proxy.OnDownloadEnd();
			}
			CommonUtil.OpenFailedTip(() =>
			{
				ProxyToAgain();
			}, BuiltInLangStringUtility.Get("assets_importing_failed"));
		}
		else
		{
			ProxyToNextUpdatePackageVersion();
		}
	}

	private void OnImportErrorCallback(DownloadErrorData errorData)
	{
		MJLog.LogError("PackageName:{0} fileName:{1} error:{2}", errorData.PackageName, errorData.FileName, errorData.ErrorInfo);
	}

	private void OnImportProgressCallback(DownloadUpdateData updateData)
	{
		if (!(_proxy == null))
		{
			int num = _currentImportNum + updateData.CurrentDownloadCount;
			_proxy?.ImportSizeChange(num);
		}
	}

	public async Task<Dictionary<string, List<string>>> SearchImportFilesAsync(List<string> packageNames, List<string> folders)
	{
		Dictionary<string, List<string>> result = new Dictionary<string, List<string>>();
		List<Task> list = new List<Task>();
		object locker = new object();
		for (int i = 0; i < folders.Count; i++)
		{
			string text = folders.get_Item(i);
			string f = text;
			string packageName = packageNames.get_Item(i);
			Task item = Task.Run(() =>
			{
				List<string> list2 = new List<string>();
				if (Directory.Exists(f))
				{
					list2.AddRange(Directory.GetFiles(f, "*.*", SearchOption.AllDirectories));
				}
				lock (locker)
				{
					result.set_Item(packageName, list2);
				}
			});
			list.Add(item);
		}
		await Task.WhenAll(list);
		return result;
	}

	protected virtual void ProxyToAgain()
	{
		_machine.ChangeState<FsmPreDownloadImportFiles>();
	}

	protected virtual void ProxyToNext()
	{
		if (_proxy != null)
		{
			_machine.ChangeState<FsmCreatePackageDownloader>();
		}
		else
		{
			MJLog.LogError("不应该走到这里");
		}
	}

	protected virtual async void ProxyToNextUpdatePackageVersion()
	{
		_ = 1;
		try
		{
			if (_proxy != null)
			{
				await UniTask.Delay(100);
				_proxy.OnDownloadEnd();
				await AzurAssets.ClearAllPreDownloadFilesAsync(AzurAssets.AllPackageNames);
				Singleton<ResCheckManager>.GetInstance().GetAccountIsNewPlayer(SelectNextStage);
			}
			else
			{
				MJLog.LogError("不应该走到这里");
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void SelectNextStage(bool isSuccess, GameLaunchResponse data)
	{
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (data == null || !isSuccess)
		{
			fsmInfoData.DownloadType = EDownloadType.None;
			MJLog.LogImportant("[游戏初始化模块] 直接进入正常下载流程, 已经无需选择部分资料进入游戏了", ELogModule.Login);
			ProxyToNext();
		}
		else
		{
			PrxoyToDownloaderPackage(isSuccess, data);
		}
	}

	protected virtual void PrxoyToDownloaderPackage(bool isSuccess, GameLaunchResponse data)
	{
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (data.data.isOld)
		{
			fsmInfoData.DownloadType = EDownloadType.None;
			MJLog.LogImportant("[游戏初始化模块] 直接进入正常下载流程, 已经无需选择部分资料进入游戏了", ELogModule.Login);
			YooAssets.SetPlayWhileDownloadEnabled(enabled: false);
			ProxyToNext();
		}
		else
		{
			fsmInfoData.DownloadType = EDownloadType.None;
			YooAssets.SetPlayWhileDownloadEnabled(enabled: false);
			MJLog.LogImportant("[游戏初始化模块] PC PS5 等 直接进入正常下载流程, 已经无需选择部分资料进入游戏了", ELogModule.Login);
			ProxyToNext();
		}
	}
}

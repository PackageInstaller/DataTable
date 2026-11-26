using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmImportFiles : IStateNode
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
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < packageNames.Count; i++)
		{
			string text = packageNames.get_Item(i);
			list2.Add(text);
			string item = Path.Combine(yooDefaultCacheRoot, text, YooAssetSettings.ImportFilesFolderName).Replace("\\", "/");
			list.Add(item);
		}
		Dictionary<string, List<string>> dictionary = await SearchImportFilesAsync(list2, list);
		foreach (List<string> value2 in dictionary.Values)
		{
			_totalImportNum += value2.Count;
		}
		if (_totalImportNum == 0)
		{
			ProxyToNext();
			return;
		}
		Dictionary<string, ResourceImporterOperation> resourceImporterOperationDic = new Dictionary<string, ResourceImporterOperation>();
		_totalImportNum = 0;
		foreach (KeyValuePair<string, List<string>> item2 in dictionary)
		{
			string packageName = item2.Key;
			List<string> value = item2.Value;
			ResourceImporterOperation resourceImporterOperation = await YooAssets.GetPackage(packageName).CreateResourceImporterAsync(downloaderOp: fsmInfoData.DownloaderDic.get_Item("Downloader_" + packageName), filePaths: value.ToArray(), importerMaxNumber: AzurAssets.DownloadingMaxNum, failedTryAgain: 1);
			resourceImporterOperation.DownloadErrorCallback = OnImportErrorCallback;
			resourceImporterOperation.DownloadUpdateCallback = OnImportProgressCallback;
			resourceImporterOperationDic.Add(packageName, resourceImporterOperation);
			_totalImportNum += resourceImporterOperation.TotalDownloadCount;
		}
		_proxy?.OnImportStart(_totalImportNum, BuiltInLangStringUtility.Get("merging_assets"));
		foreach (KeyValuePair<string, ResourceImporterOperation> item3 in resourceImporterOperationDic)
		{
			ResourceImporterOperation operation = item3.Value;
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
				_machine.ChangeState<FsmCreatePackageDownloader>();
			}, BuiltInLangStringUtility.Get("assets_merging_failed"));
		}
		else
		{
			ProxyToNextDownloadOver();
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
					string[] files = Directory.GetFiles(f, "*.part");
					foreach (string text2 in files)
					{
						if (!text2.EndsWith(".r.part", StringComparison.OrdinalIgnoreCase))
						{
							list2.Add(text2);
						}
					}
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

	protected virtual void ProxyToNext()
	{
		if (_proxy != null)
		{
			_machine.ChangeState<FsmClearPackageCache>();
		}
		else
		{
			MJLog.LogError("不应该走到这里");
		}
	}

	protected virtual async void ProxyToNextDownloadOver()
	{
		try
		{
			if (_proxy != null)
			{
				await UniTask.Delay(100);
				_proxy.OnDownloadEnd();
				_machine.ChangeState<FsmClearPackageCache>();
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
}

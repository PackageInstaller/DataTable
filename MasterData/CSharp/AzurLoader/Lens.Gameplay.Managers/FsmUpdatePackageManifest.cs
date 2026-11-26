using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmUpdatePackageManifest : IStateNode
{
	protected StateMachine _machine;

	protected FsmInfoData _fsmInfoData;

	protected float _manifestProgress;

	protected int _totalManifestCount;

	protected int _completedManifestCount;

	protected VersionUpdateUI _proxy;

	protected bool _manifestUpdateCompleted;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		_manifestUpdateCompleted = false;
		_manifestProgress = 0f;
		_totalManifestCount = 0;
		_completedManifestCount = 0;
		UpdateManifest();
	}

	void IStateNode.OnUpdate()
	{
		if (!(_proxy == null))
		{
			_proxy.CheckingUpdateProgress = (_manifestUpdateCompleted ? 1f : _manifestProgress);
		}
	}

	void IStateNode.OnExit()
	{
		_manifestUpdateCompleted = false;
		_manifestProgress = 0f;
		_totalManifestCount = 0;
		_completedManifestCount = 0;
		_proxy = null;
	}

	private void InitProgress(List<string> packageNameList)
	{
		_manifestProgress = 0f;
		_totalManifestCount = 0;
		_completedManifestCount = 0;
		if (packageNameList == null)
		{
			return;
		}
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string text = packageNameList.get_Item(i);
			_totalManifestCount++;
			if (YooAssetSettingsData.Setting.NeedCombinePackageNames.Contains(text) && _fsmInfoData.HistoryCacheVersionDic.ContainsKey("CacheVersion_" + text))
			{
				_totalManifestCount++;
			}
		}
	}

	private FsmProgress<float> CreateProgressCallback()
	{
		return new FsmProgress<float>
		{
			OnProgress = (float value) =>
			{
				if (_totalManifestCount > 0)
				{
					_manifestProgress = Mathf.Clamp01(((float)_completedManifestCount + Mathf.Clamp01(value)) / (float)_totalManifestCount);
				}
			}
		};
	}

	private void CompleteCurrentManifest()
	{
		if (_totalManifestCount != 0)
		{
			_completedManifestCount = Mathf.Min(_completedManifestCount + 1, _totalManifestCount);
			_manifestProgress = (float)_completedManifestCount / (float)_totalManifestCount;
		}
	}

	private async UniTask UpdateManifest()
	{
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		_proxy = _fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		_proxy?.OnLoadManifestStart();
		List<string> packageNameList = _fsmInfoData.PackageNames;
		InitProgress(packageNameList);
		if (_proxy != null)
		{
			_proxy.CheckingUpdateProgress = 0f;
		}
		Dictionary<string, UpdatePackageManifestOperation> operations = new Dictionary<string, UpdatePackageManifestOperation>();
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string packageName = packageNameList.get_Item(i);
			string packageVersion = _fsmInfoData.PackageVersionDic.get_Item("PackageVersion_" + packageName);
			ResourcePackage package = YooAssets.GetPackage(packageName);
			UpdatePackageManifestOperation operation = package.UpdatePackageManifestAsync(packageVersion);
			operations.Add(packageName, operation);
			await operation.ToUniTask(CreateProgressCallback());
			if (operation.Status == EOperationStatus.Succeed)
			{
				package.ClearCache();
			}
			CompleteCurrentManifest();
			if (!YooAssetSettingsData.Setting.NeedCombinePackageNames.Contains(packageName))
			{
				continue;
			}
			string key = "CacheVersion_" + packageName;
			if (_fsmInfoData.HistoryCacheVersionDic.TryGetValue(key, out var value))
			{
				AsyncOperationBase lastOp = package.LoadHistoryManifestAsync(value);
				await lastOp.ToUniTask(CreateProgressCallback());
				CompleteCurrentManifest();
				if (lastOp.Status != EOperationStatus.Succeed)
				{
					package.ForceSyncHistoryManifest();
				}
			}
		}
		bool flag = true;
		bool diskIsFull = false;
		foreach (KeyValuePair<string, UpdatePackageManifestOperation> item in operations)
		{
			if (item.Value.Status != EOperationStatus.Succeed)
			{
				flag = false;
				MJLog.LogError("Package {0} Update Manifest failed:{1}", item.Key, item.Value.Error);
				if (!string.IsNullOrEmpty(item.Value.Error) && item.Value.Error.Contains("Unable to write data"))
				{
					diskIsFull = true;
				}
				break;
			}
		}
		if (!flag)
		{
			await UniTask.Delay(100);
			if (diskIsFull)
			{
				CommonUtil.OpenFailedTip(() =>
				{
					ProxyToAgain();
				}, BuiltInLangStringUtility.Get("out_of_disk_spac"));
			}
			else
			{
				CommonUtil.OpenFailedTip(() =>
				{
					ProxyToAgain();
				}, BuiltInLangStringUtility.Get("get_server_list_fail"));
			}
			return;
		}
		_manifestUpdateCompleted = true;
		AzurAssets.ClearCache();
		await UniTask.Delay(100);
		if (_proxy != null)
		{
			_proxy.OnLoadManifestEnd();
		}
		ProxyToNext();
	}

	protected virtual void ProxyToAgain()
	{
		_machine.ChangeState<FsmUpdatePackageManifest>();
	}

	protected virtual void ProxyToNext()
	{
		_machine.ChangeState<FsmPreDownloadImportFiles>();
	}
}

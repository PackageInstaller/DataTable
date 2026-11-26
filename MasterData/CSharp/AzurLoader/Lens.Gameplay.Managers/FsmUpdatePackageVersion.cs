using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility;
using YooAsset;

namespace Lens.Gameplay.Managers;

internal class FsmUpdatePackageVersion : IStateNode
{
	protected StateMachine _machine;

	protected FsmInfoData _fsmInfoData;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		UpdatePackageVersion();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTask UpdatePackageVersion()
	{
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (_fsmInfoData.VersionUpdateProxy != null)
		{
			(_fsmInfoData.VersionUpdateProxy as VersionUpdateUI)?.OnCheckVersionStart();
		}
		Dictionary<string, RequestPackageVersionOperation> operations = new Dictionary<string, RequestPackageVersionOperation>();
		List<string> packageNameList = _fsmInfoData.PackageNames;
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string packageName = packageNameList.get_Item(i);
			ResourcePackage package = YooAssets.GetPackage(packageName);
			if (YooAssetSettingsData.Setting.NeedCombinePackageNames.Contains(packageName))
			{
				LoadCacheVersionOperation historyOperation = package.LoadCacheVersion();
				await historyOperation.ToUniTask();
				if (historyOperation.Status == EOperationStatus.Succeed)
				{
					_fsmInfoData.HistoryCacheVersionDic.Add("CacheVersion_" + packageName, historyOperation.PackageVersion);
				}
				else
				{
					LoadBuildinVersionOperation buildinVersionOperation = package.LoadBuildinVersion();
					await buildinVersionOperation.ToUniTask();
					if (buildinVersionOperation.Status == EOperationStatus.Succeed)
					{
						_fsmInfoData.HistoryCacheVersionDic.Add("CacheVersion_" + packageName, buildinVersionOperation.PackageVersion);
					}
				}
			}
			RequestPackageVersionOperation requestPackageVersionOperation = package.RequestPackageVersionAsync(appendTimeTicks: false);
			operations.Add(packageName, requestPackageVersionOperation);
			await requestPackageVersionOperation.ToUniTask();
		}
		bool flag = true;
		foreach (KeyValuePair<string, RequestPackageVersionOperation> item in operations)
		{
			RequestPackageVersionOperation value = item.Value;
			if (value.Status != EOperationStatus.Succeed)
			{
				flag = false;
				MJLog.LogError("Package {0} Update Version failed:{1} 文件下载失败!请检查列表!", item.Key, item.Value.Error);
				break;
			}
			_fsmInfoData.PackageVersionDic.Add("PackageVersion_" + item.Key, value.PackageVersion);
			if (YooAssetSettingsData.Setting.NeedCombinePackageNames.Contains(item.Key))
			{
				string key = "CacheVersion_" + item.Key;
				if (_fsmInfoData.HistoryCacheVersionDic.TryGetValue(key, out var value2) && value.PackageVersion.Equals(value2))
				{
					_fsmInfoData.HistoryCacheVersionDic.Remove(key);
				}
			}
		}
		if (!flag)
		{
			MJLog.LogImportant("存在下载失败的文件!");
			await UniTask.Delay(100);
			CommonUtil.OpenFailedTip(() =>
			{
				ProxyToAgain();
			}, BuiltInLangStringUtility.Get("get_server_version_fail"));
		}
		else
		{
			await UniTask.Delay(100);
			ProxyToNext();
		}
	}

	protected virtual void ProxyToAgain()
	{
		_machine.ChangeState<FsmUpdatePackageVersion>();
	}

	protected virtual void ProxyToNext()
	{
		_machine.ChangeState<FsmUpdatePackageManifest>();
	}
}

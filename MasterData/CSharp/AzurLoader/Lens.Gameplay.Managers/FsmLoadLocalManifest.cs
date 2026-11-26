using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmLoadLocalManifest : IStateNode
{
	protected StateMachine _machine;

	protected FsmInfoData _fsmInfoData;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		UpdateManifest().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid UpdateManifest()
	{
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		List<string> packageNameList = _fsmInfoData.PackageNames;
		Dictionary<string, LoadCacheManifestOperation> cacheOperations = new Dictionary<string, LoadCacheManifestOperation>();
		Dictionary<string, bool> statusDic = new Dictionary<string, bool>();
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string text = packageNameList.get_Item(i);
			cacheOperations.Add(text, null);
			if (_fsmInfoData.FileSystemVersionDic.TryGetValue("CacheVersion_" + text, out var value))
			{
				LoadCacheManifestOperation loadCacheManifestOperation = YooAssets.GetPackage(text).LoadCacheManifestAsync(value);
				cacheOperations.set_Item(text, loadCacheManifestOperation);
				await loadCacheManifestOperation.ToUniTask();
			}
		}
		foreach (KeyValuePair<string, LoadCacheManifestOperation> item in cacheOperations)
		{
			LoadCacheManifestOperation value2 = item.Value;
			if (value2 != null && value2.Status == EOperationStatus.Succeed)
			{
				statusDic.Add(item.Key, value: true);
				continue;
			}
			statusDic.Add(item.Key, value: false);
			_ = item.Value;
		}
		Dictionary<string, LoadBuildinManifestOperation> buildinOperations = new Dictionary<string, LoadBuildinManifestOperation>();
		foreach (KeyValuePair<string, bool> item2 in statusDic)
		{
			if (!item2.Value)
			{
				string key = item2.Key;
				string packageVersion = _fsmInfoData.FileSystemVersionDic.get_Item("BuildinVersion_" + key);
				LoadBuildinManifestOperation loadBuildinManifestOperation = YooAssets.GetPackage(key).LoadBuildinManifestAsync(packageVersion);
				buildinOperations.Add(key, loadBuildinManifestOperation);
				await loadBuildinManifestOperation.ToUniTask();
			}
		}
		bool flag = true;
		foreach (KeyValuePair<string, LoadBuildinManifestOperation> item3 in buildinOperations)
		{
			if (item3.Value.Status != EOperationStatus.Succeed)
			{
				flag = false;
				MJLog.LogError("Package {0} Load Build-in Manifest failed:{1}", item3.Key, item3.Value.Error);
				break;
			}
		}
		if (!flag)
		{
			await UniTask.Delay(100);
			CommonUtil.OpenFailedTip(() =>
			{
				_machine.ChangeState<FsmLoadLocalManifest>();
			}, BuiltInLangStringUtility.Get("get_local_list_fail"));
			return;
		}
		GameConfig gameConfig = _fsmInfoData.GameConfig;
		if (gameConfig != null)
		{
			if (gameConfig.entryType == EEntryType.Game || gameConfig.entryType == EEntryType.GameWithoutGameplay)
			{
				YooAssets.SetDefaultPackage(YooAssets.GetPackage(AzurAssets.StaticPackageName));
				ProxyTryToNext();
			}
			else
			{
				YooAssets.SetDefaultPackage(YooAssets.GetPackage(AzurAssets.DefaultPackageName));
				_machine.ChangeState<FsmEditorLoadGameScene>();
			}
		}
	}

	protected virtual void ProxyTryToNext()
	{
		_machine.ChangeState<FsmCreatePackageDownloader>();
	}
}

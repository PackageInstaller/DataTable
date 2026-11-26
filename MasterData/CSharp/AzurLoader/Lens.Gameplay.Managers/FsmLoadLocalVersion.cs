using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Utility;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmLoadLocalVersion : IStateNode
{
	private StateMachine _machine;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		LoadLocalPackageVersion().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid LoadLocalPackageVersion()
	{
		Dictionary<string, LoadCacheVersionOperation> cacheOperations = new Dictionary<string, LoadCacheVersionOperation>();
		Dictionary<string, LoadBuildinVersionOperation> buildinOperations = new Dictionary<string, LoadBuildinVersionOperation>();
		FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		List<string> packageNameList = fsmInfoData.PackageNames;
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string text = packageNameList.get_Item(i);
			ResourcePackage package = YooAssets.GetPackage(text);
			LoadCacheVersionOperation loadCacheVersionOperation = package.LoadCacheVersion();
			cacheOperations.Add(text, loadCacheVersionOperation);
			LoadBuildinVersionOperation buildOperation = package.LoadBuildinVersion();
			buildinOperations.Add(text, buildOperation);
			await loadCacheVersionOperation.ToUniTask();
			await buildOperation.ToUniTask();
		}
		foreach (KeyValuePair<string, LoadCacheVersionOperation> item in cacheOperations)
		{
			LoadCacheVersionOperation value = item.Value;
			if (value.Status != EOperationStatus.Succeed)
			{
				break;
			}
			fsmInfoData.FileSystemVersionDic.set_Item("CacheVersion_" + item.Key, value.PackageVersion);
		}
		bool flag = true;
		foreach (KeyValuePair<string, LoadBuildinVersionOperation> item2 in buildinOperations)
		{
			LoadBuildinVersionOperation value2 = item2.Value;
			if (value2.Status != EOperationStatus.Succeed)
			{
				flag = false;
				break;
			}
			fsmInfoData.FileSystemVersionDic.set_Item("BuildinVersion_" + item2.Key, value2.PackageVersion);
		}
		if (!flag)
		{
			await UniTask.Delay(100);
			CommonUtil.OpenFailedTip(() =>
			{
				_machine.ChangeState<FsmLoadLocalVersion>();
			}, BuiltInLangStringUtility.Get("get_local_version_fail"));
		}
		else
		{
			_machine.ChangeState<FsmLoadLocalManifest>();
		}
	}
}

using System;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

internal class FsmOpenSelectServerView : IStateNode
{
	private StateMachine _machine;

	private FsmInfoData _fsmInfoData;

	private VersionUpdateUI _versionUpdateUI;

	private GameObject _pageServerChoose;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (_fsmInfoData.VersionUpdateProxy != null)
		{
			_versionUpdateUI = _fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		}
		OnCompleteCheck(result: true);
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private void OnCompleteCheck(bool result)
	{
		CheckAppVersionStatus();
	}

	private void CheckAppVersionStatus()
	{
		_versionUpdateUI?.OpenMask();
		Singleton<VersionCheckManager>.GetInstance().RequestGamePatchInfoFromServer((bool success, GameLaunchResponse response) =>
		{
			_versionUpdateUI?.CloseMask();
			if (success)
			{
				OpenVersionUpdatePage().Forget();
			}
			else
			{
				VersionCheckHelper.ShowErrorCodeBox(response, OnFailure);
			}
		});
	}

	private async UniTaskVoid OpenVersionUpdatePage()
	{
		if (VersionCheckHelper.IsShowAllServerUser())
		{
			GameObject uiRoot = GameObject.Find("[UI Root]");
			ResourceRequest request = Resources.LoadAsync<GameObject>("UI/StaticPages/SDKPage/PageServerChoose");
			await request.ToUniTask();
			_pageServerChoose = UnityEngine.Object.Instantiate(request.asset as GameObject);
			if (_pageServerChoose != null)
			{
				_pageServerChoose.transform.SetParent(uiRoot.transform, worldPositionStays: false);
				_pageServerChoose.GetComponent<PageServerChoose>().SetCallBack(OnSelectOver);
			}
			else
			{
				_machine.ChangeState<FsmInitializePackage>();
			}
		}
		else
		{
			_machine.ChangeState<FsmInitializePackage>();
		}
	}

	private bool TryQuickStartSkipServerChoose()
	{
		return false;
	}

	private static void ConsumeQuickStartFlags()
	{
	}

	private void OnSelectOver(GameLaunchResponseServer server, GameLaunchVersion version)
	{
		string assetVersion = InfoManager.AssetVersion;
		InfoManager.SetSelectServer(server);
		InfoManager.SetSelectVersion(version);
		if (_fsmInfoData.GameConfig.options.useHotUpdate)
		{
			if (string.Equals(version.version, "Simulate"))
			{
				YooAssets.SetAllCachePackageVersion(assetVersion);
				YooAssets.SetAllRemotePackageVersion(assetVersion);
			}
			else
			{
				InfoManager.SetAssetVersion(version.version);
				YooAssets.SetAllRemotePackageVersion(version.version);
			}
		}
		else
		{
			YooAssets.SetAllCachePackageVersion(assetVersion);
			YooAssets.SetAllRemotePackageVersion(assetVersion);
		}
		UnityEngine.Object.DestroyImmediate(_pageServerChoose);
		Resources.UnloadUnusedAssets();
		ConsumeQuickStartFlags();
		_machine.ChangeState<FsmInitializePackage>();
	}

	private async void OnFailure()
	{
		try
		{
			await UniTask.Delay(100);
			_machine.ChangeState<FsmRequestVersionClient>();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}

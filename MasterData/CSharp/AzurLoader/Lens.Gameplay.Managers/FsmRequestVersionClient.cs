using System;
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

internal class FsmRequestVersionClient : IStateNode
{
	private StateMachine _machine;

	private FsmInfoData _fsmInfoData;

	private VersionUpdateUI _versionUpdateUI;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		MJLog.LogImportant("[FsmRequestVersionClient] OnEnter", ELogModule.Login);
		_fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		if (_fsmInfoData.VersionUpdateProxy != null)
		{
			_versionUpdateUI = _fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		}
		CheckAppVersionStatus();
	}

	void IStateNode.OnUpdate()
	{
	}

	private void CheckAppVersionStatus()
	{
		MJLog.LogImportant("[FsmRequestVersionClient] 开始请求 PatchInfo", ELogModule.Login);
		_versionUpdateUI?.OpenMask();
		Singleton<VersionCheckManager>.GetInstance().RequestGamePatchInfoFromServer((bool success, GameLaunchResponse response) =>
		{
			MJLog.LogImportant("[FsmRequestVersionClient] PatchInfo 回调, success:{0} code:{1}", success, (response != null) ? response.code.ToString() : "null", ELogModule.Login);
			_versionUpdateUI?.CloseMask();
			if (success)
			{
				if (response.code == 0)
				{
					RequestVersionClient(response);
				}
				else
				{
					VersionCheckHelper.ShowErrorCodeBox(response, OnFailure);
				}
			}
			else
			{
				OnShowTipsFailure().Forget();
			}
		});
	}

	private void RequestVersionClient(GameLaunchResponse response)
	{
		_versionUpdateUI?.OpenMask();
		OnSuccess(response);
		_versionUpdateUI?.CloseMask();
	}

	void IStateNode.OnExit()
	{
	}

	private void OnSuccess(GameLaunchResponse response)
	{
		if (response.code == 0)
		{
			GameLaunchResponseData data = response.data;
			if (data != null)
			{
				string assetVersion = InfoManager.AssetVersion;
				GameLaunchVersion selectVersion = InfoManager.SelectVersion;
				if (_fsmInfoData.GameConfig.options.useHotUpdate)
				{
					if (!string.IsNullOrEmpty(_fsmInfoData.GameConfig.options.customHotUpdateVersion))
					{
						selectVersion.version = _fsmInfoData.GameConfig.options.customHotUpdateVersion;
					}
					InfoManager.SetAssetVersion(selectVersion.version);
					YooAssets.SetAllRemotePackageVersion(selectVersion.version);
				}
				else
				{
					YooAssets.SetAllCachePackageVersion(assetVersion);
					YooAssets.SetAllRemotePackageVersion(assetVersion);
				}
				MJLog.LogImportant("[FsmRequestVersionClient] 进入 FsmInitializePackage, assetVersion:{0}", InfoManager.AssetVersion, ELogModule.Login);
				_machine.ChangeState<FsmInitializePackage>();
			}
			else if (data.status == 0)
			{
				string message = BuiltInLangStringUtility.Get("quit_game_version_not_match");
				CommonUtil.OpenConnectFailedAlert(OnFailure, message);
			}
		}
		else
		{
			VersionCheckHelper.ShowErrorCodeBox(response, OnFailure);
		}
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

	private async UniTaskVoid OnShowTipsFailure()
	{
		await UniTask.Delay(100);
		CommonUtil.OpenConnectFailedAlert(() =>
		{
			_machine.ChangeState<FsmRequestVersionClient>();
		});
	}
}

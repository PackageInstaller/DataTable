using System;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmOpenVersionUpdateView : IStateNode
{
	protected StateMachine _machine;

	protected const string m_versionUpdataPagePath = "UI/StaticPages/pageVersionUpdate.prefab";

	private const string m_packageDownloadPagePath = "UI/StaticPages/PackageDownload/pagePackageDownload_mobile.prefab";

	protected InstantiateHandle _hdl;

	protected InstantiateHandle _packhdl;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	public virtual void OnEnter()
	{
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
		OpenVersionUpdatePage();
	}

	protected async void OpenVersionUpdatePage()
	{
		_ = 1;
		try
		{
			FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
			GameObject gameObject = GameObject.Find("[UI Root]");
			_hdl = AzurAssets.InstantiateAsync("UI/StaticPages/pageVersionUpdate.prefab", gameObject.transform);
			fsmInfoData.PackageDownloadPage = AzurAssets.InstantiateAsync("UI/StaticPages/PackageDownload/pagePackageDownload_mobile.prefab", gameObject.transform);
			await _hdl.ToUniTask();
			NeedPlayLoginMovie();
			GameObject gameObject2 = null;
			if (_hdl.Status == EOperationStatus.Succeed)
			{
				gameObject2 = _hdl.Result;
			}
			if (!(gameObject2 != null))
			{
				return;
			}
			fsmInfoData.VersionUpdatePage = _hdl;
			VersionUpdateUI versionUpdateUI = (VersionUpdateUI)(fsmInfoData.VersionUpdateProxy = gameObject2.GetComponent<VersionUpdateUI>());
			if (versionUpdateUI == null)
			{
				MJLog.LogError("Failed to get IVersionUpdate on {0}", gameObject2.name);
				await UniTask.Delay(100);
				CommonUtil.OpenFailedTip(() =>
				{
					ProxyToAgain();
				}, BuiltInLangStringUtility.Get("open_hotupdate_view_fail"));
				return;
			}
			if (InfoManager.DownloadType == EInGameUpdateType.InGamePrologueUpdate)
			{
				gameObject2.layer = 15;
			}
			versionUpdateUI.AppVersion = AppConfigManager.Channel + "." + AppConfigManager.AppVersion;
			versionUpdateUI.AssetVersion = AppConfigManager.Channel + "." + AppConfigManager.AssetVersion;
			fsmInfoData.PackageNames.Clear();
			fsmInfoData.PackageNames.AddRange(AzurAssets.AllPackageNames);
			versionUpdateUI?.OnBeginSdkLogin();
			ProxyToNext();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	protected virtual void ProxyToAgain()
	{
		_machine.ChangeState<FsmOpenVersionUpdateView>();
	}

	protected virtual void ProxyToNext()
	{
		_machine.ChangeState<FsmGameSDKLogin>();
	}

	protected virtual void NeedPlayLoginMovie()
	{
		LoginMovieHelper.PlayLoginMovie();
	}
}

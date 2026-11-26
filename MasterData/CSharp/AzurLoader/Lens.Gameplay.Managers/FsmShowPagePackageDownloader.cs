using System;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmShowPagePackageDownloader : IStateNode
{
	private StateMachine _machine;

	private VersionUpdateUI versionUpdateProxy;

	private InstantiateHandle _hdl;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		CreateDownloaderPrologue();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
		if (_hdl != null)
		{
			_hdl.Release();
			_hdl = null;
		}
	}

	private void CreateDownloaderPrologue()
	{
		Singleton<ResCheckManager>.GetInstance().GetAccountIsNewPlayer(IsOldPlayer);
	}

	private async void IsOldPlayer(bool isOld)
	{
		_ = 2;
		try
		{
			FsmInfoData fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
			long downLoadAllBytes = await Singleton<ResCheckManager>.GetInstance().GetAllDownloadBytes();
			long downLoadPrologueBytes = await Singleton<ResCheckManager>.GetInstance().GetPrologueDownloadBytes();
			_hdl = fsmInfoData.PackageDownloadPage;
			await _hdl.ToUniTask();
			if (!isOld && downLoadAllBytes > 0)
			{
				YooAssets.SetPlayWhileDownloadEnabled(enabled: true);
				GameObject gameObject = null;
				if (_hdl.Status == EOperationStatus.Succeed)
				{
					gameObject = _hdl.Result;
				}
				if (gameObject != null)
				{
					PackageDownloadUI component = gameObject.GetComponent<PackageDownloadUI>();
					if (component == null)
					{
						MJLog.LogError("Failed to get IPackageDownloadUI on {0}", gameObject.name);
						return;
					}
					versionUpdateProxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
					versionUpdateProxy?.OnPackageDownload();
					component.InitPackageDownloader(downLoadPrologueBytes, downLoadAllBytes);
					component.HideBtnClose();
					component.downloadPrologue = TryToDownloadPrologue;
					component.downloadIntegrity = TryToDownloadALL;
				}
			}
			else
			{
				TryToDownloadALL();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void TryToDownloadPrologue()
	{
		((FsmInfoData)_machine.GetBlackboardValue("FsmInfoData")).DownloadType = EDownloadType.DownloadPrologue;
		MJLog.LogImportant("[游戏初始化模块] 直接进入仅仅只下载序章的下载流程, 已经无需选择部分资料进入游戏了", ELogModule.Login);
		_machine.ChangeState<FsmCreatePackageDownloader>();
	}

	private void TryToDownloadALL()
	{
		((FsmInfoData)_machine.GetBlackboardValue("FsmInfoData")).DownloadType = EDownloadType.None;
		YooAssets.SetPlayWhileDownloadEnabled(enabled: false);
		MJLog.LogImportant("[游戏初始化模块] 直接进入正常下载流程, 已经无需选择部分资料进入游戏了", ELogModule.Login);
		_machine.ChangeState<FsmCreatePackageDownloader>();
	}
}

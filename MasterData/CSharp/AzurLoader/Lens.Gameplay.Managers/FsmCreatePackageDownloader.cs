using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azur.BackgroundDownload;
using Azur.Gameplay.Log;
using Azur.StatisticPoint;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using DataSizeUnits;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmCreatePackageDownloader : IStateNode
{
	protected StateMachine _machine;

	protected VersionUpdateUI _proxy;

	protected FsmInfoData fsmInfoData;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		CreateDownloader().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid CreateDownloader()
	{
		try
		{
			await CreateDownloaderAsync();
		}
		catch (Exception arg)
		{
			MJLog.LogError("CreateDownloader 执行异常：{0}", arg, ELogModule.Login);
		}
	}

	private async UniTask CreateDownloaderAsync()
	{
		if (fsmInfoData.GameConfig.options.enableBackgroundDownload)
		{
			ResourceDownloaderFactory.SetNotificationStrings(BuiltInLangStringUtility.Get("game_name"), BuiltInLangStringUtility.Get("background_downloading"), BuiltInLangStringUtility.Get("game_name"), BuiltInLangStringUtility.Get("background_download_success"), BuiltInLangStringUtility.Get("game_name"), BuiltInLangStringUtility.Get("background_download_failed"));
			foreach (DownloaderOperation value2 in fsmInfoData.DownloaderDic.Values)
			{
				value2.Dispose();
			}
		}
		_proxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		_proxy?.OnCompareAssetsStart();
		fsmInfoData.DownloaderDic.Clear();
		List<string> packageNameList = fsmInfoData.PackageNames;
		Dictionary<string, DownloaderOperation> downloaderDic = new Dictionary<string, DownloaderOperation>();
		for (int i = 0; i < packageNameList.Count; i++)
		{
			string packageName = packageNameList.get_Item(i);
			ResourcePackage package = YooAssets.GetPackage(packageName);
			if (package == null)
			{
				CheckPackageReportLog(packageName, status: false, result: false, "Can not found resource package");
			}
			DownloaderOperation value;
			if (VersionCheckHelper.GetGamePackageVersionType() == EVersionType.LineReview && !AppConfigManager.IsCloudGame)
			{
				value = await package.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.prologue, AzurAssets.DownloadingMaxNum, 1, 60, fsmInfoData.GameConfig.options.enableBackgroundDownload);
			}
			else if (fsmInfoData.DownloadType != EDownloadType.DownloadPrologue)
			{
				value = await package.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.Preload | YooAssetSettings.AssetTagFlag.Audio_chs | YooAssetSettings.AssetTagFlag.Audio_jp | YooAssetSettings.AssetTagFlag.Audio_kr | YooAssetSettings.AssetTagFlag.Audio_en, AzurAssets.DownloadingMaxNum, 1, 60, fsmInfoData.GameConfig.options.enableBackgroundDownload);
			}
			else
			{
				value = ((!packageName.Contains(AzurAssets.RawBasePackageName) && !packageName.Contains(AzurAssets.StaticPackageName)) ? (await package.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.Audio_chs | YooAssetSettings.AssetTagFlag.Audio_jp | YooAssetSettings.AssetTagFlag.Audio_kr | YooAssetSettings.AssetTagFlag.Audio_en | YooAssetSettings.AssetTagFlag.prologue | YooAssetSettings.AssetTagFlag.NoReviewPrologue, AzurAssets.DownloadingMaxNum, 1, 60, fsmInfoData.GameConfig.options.enableBackgroundDownload)) : (await package.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.Preload | YooAssetSettings.AssetTagFlag.Audio_chs | YooAssetSettings.AssetTagFlag.Audio_jp | YooAssetSettings.AssetTagFlag.Audio_kr | YooAssetSettings.AssetTagFlag.Audio_en, AzurAssets.DownloadingMaxNum, 1, 60, fsmInfoData.GameConfig.options.enableBackgroundDownload)));
			}
			fsmInfoData.DownloaderDic.set_Item("Downloader_" + packageName, value);
			downloaderDic.Add(packageName, value);
		}
		int totalDownloadCount = 0;
		long totalDownloadBytes = 0L;
		foreach (KeyValuePair<string, DownloaderOperation> item in downloaderDic)
		{
			totalDownloadCount += item.Value.TotalDownloadCount;
			totalDownloadBytes += item.Value.TotalDownloadBytes;
		}
		await IsShaderDownload();
		await NeedCloseGameAsync();
		fsmInfoData.TotalDownloadBytes = totalDownloadBytes;
		if (totalDownloadCount == 0)
		{
			if (downloaderDic.Count > 0)
			{
				foreach (KeyValuePair<string, DownloaderOperation> item2 in downloaderDic)
				{
					string key = item2.Key;
					CheckPackageReportLog(key, status: false, result: true);
				}
			}
			ProxyToNextDownloader();
			return;
		}
		long num = DiskInfoUtil.CheckDiskSpace();
		bool flag = DiskInfoUtil.CheckDiskCanupdate(totalDownloadBytes) || num <= -1;
		if (downloaderDic.Count > 0)
		{
			foreach (KeyValuePair<string, DownloaderOperation> item3 in downloaderDic)
			{
				string key2 = item3.Key;
				bool status = item3.Value.TotalDownloadBytes > 0;
				if (flag)
				{
					CheckPackageReportLog(key2, status, result: true);
				}
				else
				{
					CheckPackageReportLog(key2, status, result: false, "Disk space insufficient");
				}
			}
		}
		if (DiskInfoUtil.CheckDiskCanupdate(totalDownloadBytes) || num <= -1)
		{
			if (num <= -1)
			{
				MJLog.LogImportant("获取磁盘大小，返回-1");
			}
			else
			{
				DataSize dataSize = new DataSize(num).Normalize();
				MJLog.LogImportant("获取磁盘大小，返回{0}", dataSize.CustomToString());
			}
			if (NetworkTypeCheckerUtil.IsUsingWifiOrEthernet())
			{
				SetDownload(totalDownloadBytes);
				return;
			}
			CommonUtil.OpenFailedTip(() =>
			{
				SetDownload(totalDownloadBytes);
			}, BuiltInLangStringUtility.Get("network_alert_tips"), () =>
			{
				Application.Quit();
			});
		}
		else
		{
			await UniTask.Delay(100);
			DataSize dataSize2 = new DataSize((long)((double)totalDownloadBytes * 1.1)).Normalize();
			CommonUtil.OpenFailedTip(() =>
			{
				ProxyToAgain();
			}, string.Format(BuiltInLangStringUtility.Get("out_of_disk_spac_size"), dataSize2.CustomToString()));
		}
	}

	public async Task IsShaderDownload()
	{
		ResourcePackage resourcePackage = YooAssets.TryGetPackage(YooAssetSettings.DefaultPackageName);
		if (resourcePackage != null)
		{
			int totalDownloadCount = (await resourcePackage.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.Shader, AzurAssets.DownloadingMaxNum, 1)).TotalDownloadCount;
			fsmInfoData.TotalDownloadShaderCount = totalDownloadCount;
		}
	}

	public async Task NeedCloseGameAsync()
	{
		bool needCloseGame = false;
		ResourcePackage resourcePackage = YooAssets.TryGetPackage(YooAssetSettings.StaticPackageName);
		if (resourcePackage != null)
		{
			DownloaderOperation downloaderOperation = await resourcePackage.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.Preload, AzurAssets.DownloadingMaxNum, 1);
			int totalDownloadCount = downloaderOperation.TotalDownloadCount;
			long totalDownloadBytes = downloaderOperation.TotalDownloadBytes;
			if (totalDownloadCount > 0 || totalDownloadBytes > 0)
			{
				needCloseGame = true;
			}
		}
		ResourcePackage resourcePackage2 = YooAssets.TryGetPackage(YooAssetSettings.RawBasePackageName);
		if (resourcePackage2 != null)
		{
			DownloaderOperation downloaderOperation2 = await resourcePackage2.CreateResourceDownloaderAsync(YooAssetSettings.AssetTagFlag.Audio_init, AzurAssets.DownloadingMaxNum, 1);
			int totalDownloadCount2 = downloaderOperation2.TotalDownloadCount;
			long totalDownloadBytes2 = downloaderOperation2.TotalDownloadBytes;
			if (totalDownloadCount2 > 0 || totalDownloadBytes2 > 0)
			{
				needCloseGame = true;
			}
		}
		fsmInfoData.NeedCloseGameAfterUpdate |= needCloseGame;
	}

	protected virtual void ProxyToNextDownloader()
	{
		if (_proxy != null)
		{
			_machine.ChangeState<FsmDownloadPackageOver>();
		}
		else
		{
			_machine.ChangeState<FsmOpenSplashscreenView>();
		}
	}

	protected virtual void ProxyToDownloader()
	{
		_machine.ChangeState<FsmDownloadPackageFiles>();
	}

	protected virtual void ProxyToAgain()
	{
		_machine.ChangeState<FsmCreatePackageDownloader>();
	}

	private void CheckPackageReportLog(string packageName, bool status, bool result, string message = "")
	{
		Singleton<ResCheckManager>.Instance.SetPackageStartTime();
		int status2 = (status ? 1 : 0);
		int result2 = (result ? 1 : 0);
		int currentNetworkType = (int)NetworkTypeCheckerUtil.GetCurrentNetworkType();
		var eventObj = new
		{
			dlc_names = packageName,
			status = status2,
			result = result2,
			message = message,
			net = currentNetworkType
		};
		object baseObj = StaticEventLog.StatisticPointBaseData();
		StatisticPointMgr.LogEvent("patch_get_version_info", baseObj, eventObj);
	}

	private async UniTask SetDownload(long totalDownloadBytes)
	{
		if (_proxy == null)
		{
			ProxyToDownloader();
			return;
		}
		await UniTask.Delay(100);
		DataSize dataSize = new DataSize(totalDownloadBytes).Normalize();
		CommonUtil.OpenCommonTip(() =>
		{
			ProxyToDownloader();
		}, string.Format(BuiltInLangStringUtility.Get("download_info"), dataSize.CustomToString()));
	}
}

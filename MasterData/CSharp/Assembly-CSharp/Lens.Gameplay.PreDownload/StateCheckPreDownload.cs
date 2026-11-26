using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using DataSizeUnits;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Utility;
using YooAsset;

namespace Lens.Gameplay.PreDownload;

public class StateCheckPreDownload : StatePreDownloadBase
{
	private StatePreDownloadMachine m_preDownloadMachine;

	private CancellationTokenSource m_updateManifestCts;

	private int m_updateManifestVersion;

	public override void OnCreate(StatePreDownloadMachine preDownloadMachine)
	{
		m_preDownloadMachine = preDownloadMachine;
	}

	public override void OnEnter()
	{
		m_preDownloadMachine._preDownloadData.InitResHotUpdateVersion();
		if (m_preDownloadMachine._preDownloadData._hasPreDownload)
		{
			CommonUtil.OpenDefaultTip(null, string.Format(BuiltInLangStringUtility.Get("preload_notice"), BuiltInLangStringUtility.Get("preload_calculating")), OnDownloadEnd);
			StartUpdateManifest();
		}
		else
		{
			m_preDownloadMachine.ChangeState(EStateType.PreDownloadEnd);
		}
	}

	public override void OnUpdate()
	{
	}

	private void StartUpdateManifest()
	{
		CancelUpdateManifest();
		m_updateManifestCts = new CancellationTokenSource();
		UpdateManifestAsync(m_updateManifestCts.Token).Forget();
	}

	public override void OnExit()
	{
		CancelUpdateManifest();
	}

	private void CancelUpdateManifest()
	{
		if (m_updateManifestCts != null)
		{
			m_updateManifestCts.Cancel();
			m_updateManifestCts.Dispose();
			m_updateManifestCts = null;
		}
	}

	private async UniTask UpdateManifestAsync(CancellationToken cancellationToken)
	{
		PreDownloadData preDownloadData = m_preDownloadMachine?._preDownloadData;
		if (preDownloadData == null)
		{
			m_preDownloadMachine?.ChangeState(EStateType.PreDownloadEnd);
			return;
		}
		try
		{
			if (preDownloadData._versionDic != null)
			{
				preDownloadData.preDownloadUpdateManifest.Clear();
				preDownloadData.downloaderOperations.Clear();
				preDownloadData._package2VersionDic.Clear();
				for (int i = 0; i < AzurAssets.AllPackageNames.Count; i++)
				{
					string text = AzurAssets.AllPackageNames.get_Item(i);
					if (preDownloadData._versionDic.TryGetValue(text, out var value))
					{
						ResourcePackage package = YooAssets.GetPackage(text);
						ClearPreDownloadManifest(text, value, preDownloadData._manifestPrefix);
						PreDownloadContentOperation preDownloadContentOperation = package.PreDownloadContentAsync(value, preDownloadData._manifestPrefix);
						preDownloadData.preDownloadUpdateManifest.Add(text, preDownloadContentOperation);
						preDownloadData._package2VersionDic.Add(text, value);
						await preDownloadContentOperation.ToUniTask().AttachExternalCancellation(cancellationToken);
					}
				}
				bool flag = true;
				foreach (KeyValuePair<string, PreDownloadContentOperation> item in preDownloadData.preDownloadUpdateManifest)
				{
					if (item.Value.Status != EOperationStatus.Succeed)
					{
						flag = false;
						CommonUtil.OpenSimpleTip(OnDownloadEnd, BuiltInLangStringUtility.Get("get_server_list_fail"), OnDownloadEnd);
						break;
					}
				}
				if (!flag)
				{
					return;
				}
				await AzurAssets.ClearUnusedPreDownloadFilesAsync(preDownloadData._package2VersionDic, preDownloadData._manifestPrefix).AttachExternalCancellation(cancellationToken);
				foreach (KeyValuePair<string, PreDownloadContentOperation> info in preDownloadData.preDownloadUpdateManifest)
				{
					DownloaderOperation value2 = await info.Value.CreateResourceDownloaderAsync(preDownloadData._manifestPrefix, AzurAssets.DownloadingMaxNum, 1).AsUniTask().AttachExternalCancellation(cancellationToken);
					preDownloadData.downloaderOperations.Add(info.Key, value2);
				}
				int num = 0;
				long num2 = 0L;
				foreach (KeyValuePair<string, DownloaderOperation> downloaderOperation in preDownloadData.downloaderOperations)
				{
					num += downloaderOperation.Value.TotalDownloadCount;
					num2 += downloaderOperation.Value.TotalDownloadBytes;
				}
				preDownloadData._totalSize = num2;
				if (preDownloadData._totalSize > 0)
				{
					long num3 = DiskInfoUtil.CheckDiskSpace();
					if (DiskInfoUtil.CheckDiskCanupdate(preDownloadData._totalSize) || num3 <= -1)
					{
						if (num3 <= -1)
						{
							MJLog.LogImportant("获取磁盘大小，返回-1");
						}
						else
						{
							DataSize dataSize = new DataSize(num3).Normalize();
							MJLog.LogImportant("获取磁盘大小，返回{0}", dataSize.CustomToString());
						}
						DataSize dataSize2 = new DataSize(preDownloadData._totalSize).Normalize();
						CommonUtil.OpenSimpleTip(OpenPreDownload, string.Format(BuiltInLangStringUtility.Get("preload_notice"), dataSize2.CustomToString()), OnDownloadEnd);
					}
					else
					{
						DataSize dataSize3 = new DataSize((long)((double)preDownloadData._totalSize * 1.1)).Normalize();
						CommonUtil.OpenSimpleTip(OnDownloadEnd, string.Format(BuiltInLangStringUtility.Get("out_of_disk_spac_size"), dataSize3.CustomToString()), OnDownloadEnd);
					}
				}
				else
				{
					PlayerPrefsUtility.SetBool(preDownloadData._hasPreDownloadCompleted, state: true);
					CommonUtil.OpenSimpleTip(null, BuiltInLangStringUtility.Get("preload_finish"));
					OnDownloadEnd();
				}
			}
			else
			{
				m_preDownloadMachine?.ChangeState(EStateType.PreDownloadEnd);
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
	}

	private static void ClearPreDownloadManifest(string packageName, string packageVersion, string manifestPrefix)
	{
		string path = Path.Combine(YooAssets.GetYooDefaultCacheRoot(), packageName, "ManifestFiles");
		string path2 = Path.Combine(path, YooAssetSettingsData.GetPackageHashFileName(packageName, packageVersion, manifestPrefix));
		string path3 = Path.Combine(path, YooAssetSettingsData.GetManifestBinaryFileName(packageName, packageVersion, manifestPrefix));
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
		if (File.Exists(path3))
		{
			File.Delete(path3);
		}
	}

	private void OnDownloadEnd()
	{
		m_preDownloadMachine.ChangeState(EStateType.PreDownloadEnd);
	}

	private void OpenPreDownload()
	{
		m_preDownloadMachine.ChangeState(EStateType.PreDownloadOpen);
	}
}

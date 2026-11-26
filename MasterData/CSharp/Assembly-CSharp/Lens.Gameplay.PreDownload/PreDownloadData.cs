using System;
using System.Collections.Generic;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Managers;
using YooAsset;

namespace Lens.Gameplay.PreDownload;

public class PreDownloadData
{
	public PreDownloadVersionInfo _preDownloadVersionInfo;

	public Dictionary<string, string> _versionDic;

	public Dictionary<string, PreDownloadContentOperation> preDownloadUpdateManifest = new Dictionary<string, PreDownloadContentOperation>();

	public Dictionary<string, DownloaderOperation> downloaderOperations = new Dictionary<string, DownloaderOperation>();

	public Dictionary<string, long> _packageDownloadedBytes = new Dictionary<string, long>();

	public Dictionary<string, string> _package2VersionDic = new Dictionary<string, string>();

	public long _totalSize;

	public long _currentDownloadedBytes;

	public string _manifestPrefix = string.Empty;

	public string _hasPreDownloadRed = string.Empty;

	public string _hasPreDownloadCompleted = string.Empty;

	public bool _hasPreDownload;

	public Action _downloadCompleted;

	public void InitResHotUpdateVersion()
	{
		if (_hasPreDownload)
		{
			return;
		}
		EVersionType gamePackageVersionType = VersionCheckHelper.GetGamePackageVersionType();
		if (gamePackageVersionType == EVersionType.LineTest || gamePackageVersionType == EVersionType.LineGBTest)
		{
			_preDownloadVersionInfo = InfoManager.GaryData;
		}
		else
		{
			_preDownloadVersionInfo = InfoManager.FormalData;
		}
		if (_preDownloadVersionInfo != null)
		{
			bool flag = _preDownloadVersionInfo.IsInActivateRange();
			bool flag2 = !string.IsNullOrEmpty(_preDownloadVersionInfo.resHotUpdateVersion);
			bool flag3 = _preDownloadVersionInfo.IsSameVersion();
			_manifestPrefix = YooAssets.GetYooAssetManifestPrefix(_preDownloadVersionInfo.jobName);
			_hasPreDownloadRed = _preDownloadVersionInfo.resHotUpdateVersion + "_" + _preDownloadVersionInfo.jobName + "_Red";
			_hasPreDownloadCompleted = _preDownloadVersionInfo.resHotUpdateVersion + "_" + _preDownloadVersionInfo.jobName;
			if ((flag & flag2) && !flag3 && AzurAssets.GetPackagesVersionDic(_preDownloadVersionInfo.resHotUpdateVersion, out var versionDic))
			{
				_hasPreDownload = true;
				_versionDic = versionDic;
			}
		}
	}

	public void OnClear()
	{
		_preDownloadVersionInfo = null;
		_downloadCompleted = null;
		_versionDic?.Clear();
		_versionDic = null;
		foreach (KeyValuePair<string, DownloaderOperation> downloaderOperation in downloaderOperations)
		{
			DownloaderOperation value = downloaderOperation.Value;
			if (value != null)
			{
				value.DownloadUpdateCallback = null;
				value.DownloadErrorCallback = null;
				value.CancelDownload();
				value.Dispose();
			}
		}
		preDownloadUpdateManifest?.Clear();
		downloaderOperations?.Clear();
		_packageDownloadedBytes?.Clear();
		_package2VersionDic?.Clear();
		_totalSize = 0L;
		_currentDownloadedBytes = 0L;
		_hasPreDownloadRed = string.Empty;
		_manifestPrefix = string.Empty;
		_hasPreDownloadCompleted = string.Empty;
		_hasPreDownload = false;
	}
}

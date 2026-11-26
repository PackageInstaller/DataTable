using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Log;
using Azur.StatisticPoint;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class FsmDownloadPackageFiles : IStateNode
{
	protected StateMachine _machine;

	protected VersionUpdateUI _proxy;

	private float m_downloadInfoUpdateTimer = 1f;

	private double m_downloadSpeed;

	private long m_downloadedDataSize;

	private long m_downloadInfoUpdateInterval = 1L;

	protected long _totalDownloadBytes = 1L;

	protected long _currentDownloadedBytes;

	protected Dictionary<string, long> _packageDownloadedBytes = new Dictionary<string, long>();

	protected double process;

	protected int lastProcessTen;

	private int m_duration;

	private string m_download_ui = string.Empty;

	private const float DownloadStallTimeoutSeconds = 30f;

	private float m_downloadStallTimer;

	private long m_lastDownloadedBytes;

	private bool m_checkDownloadStall;

	private bool m_downloadStallTimedOut;

	protected FsmInfoData fsmInfoData;

	private Dictionary<string, DownloaderOperation> _downloaderDic = new Dictionary<string, DownloaderOperation>();

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		fsmInfoData = (FsmInfoData)_machine.GetBlackboardValue("FsmInfoData");
		BeginDownload().Forget();
	}

	void IStateNode.OnUpdate()
	{
		if (!m_checkDownloadStall)
		{
			return;
		}
		if (_currentDownloadedBytes != m_lastDownloadedBytes)
		{
			m_lastDownloadedBytes = _currentDownloadedBytes;
			m_downloadStallTimer = 0f;
			return;
		}
		m_downloadStallTimer += Time.deltaTime;
		if (m_downloadStallTimer < 30f)
		{
			return;
		}
		m_checkDownloadStall = false;
		bool flag = false;
		foreach (KeyValuePair<string, DownloaderOperation> item in _downloaderDic)
		{
			if (!item.Value.IsDone)
			{
				flag = true;
				item.Value.CancelDownload();
			}
		}
		if (flag)
		{
			m_downloadStallTimedOut = true;
			MJLog.LogImportant("Package download failed: downloaded bytes did not change for 30 seconds.");
		}
	}

	void IStateNode.OnExit()
	{
		m_checkDownloadStall = false;
		Singleton<ResCheckManager>.Instance.SetResourceDownloadType(EResourceDownloadType.NormalHotUpdate);
		Singleton<ResCheckManager>.Instance.SetOpenUiName(string.Empty);
	}

	private async UniTask BeginDownload()
	{
		m_checkDownloadStall = false;
		m_downloadStallTimedOut = false;
		m_downloadStallTimer = 0f;
		m_lastDownloadedBytes = 0L;
		_downloaderDic.Clear();
		_packageDownloadedBytes.Clear();
		process = 0.0;
		lastProcessTen = -1;
		_currentDownloadedBytes = 0L;
		_proxy = fsmInfoData.VersionUpdateProxy as VersionUpdateUI;
		m_download_ui = Singleton<ResCheckManager>.Instance.GetOpenUiName();
		_totalDownloadBytes = fsmInfoData.TotalDownloadBytes;
		if (_totalDownloadBytes > 0)
		{
			ReportLogResourceStart();
			if (_proxy != null)
			{
				_proxy?.OnDownloadStart(_totalDownloadBytes);
			}
			List<string> packageNames = fsmInfoData.PackageNames;
			List<UniTask> list = new List<UniTask>(packageNames.Count);
			for (int i = 0; i < packageNames.Count; i++)
			{
				string text = packageNames.get_Item(i);
				DownloaderOperation downloaderOperation = fsmInfoData.DownloaderDic.get_Item("Downloader_" + text);
				downloaderOperation.DownloadErrorCallback = OnDownloadErrorCallback;
				downloaderOperation.DownloadUpdateCallback = OnDownloadProgressCallback;
				downloaderOperation.DownloadFinishCallback = OnDownloadFinishCallback;
				downloaderOperation.BeginDownload();
				_downloaderDic.Add(text, downloaderOperation);
				_packageDownloadedBytes.Add(text, 0L);
				StartPackageReportLog(text, downloaderOperation.TotalDownloadBytes);
				list.Add(downloaderOperation.ToUniTask());
			}
			m_lastDownloadedBytes = _currentDownloadedBytes;
			m_checkDownloadStall = true;
			await UniTask.WhenAll(list);
			m_checkDownloadStall = false;
			bool flag = !m_downloadStallTimedOut;
			foreach (KeyValuePair<string, DownloaderOperation> item in _downloaderDic)
			{
				if (item.Value.Status != EOperationStatus.Succeed)
				{
					flag = false;
					break;
				}
			}
			foreach (KeyValuePair<string, DownloaderOperation> item2 in _downloaderDic)
			{
				item2.Value.Dispose();
			}
			_downloaderDic.Clear();
			string text2 = (m_downloadStallTimedOut ? "Downloaded bytes did not change for 30 seconds" : "Files that failed to download were detected");
			SuccessPackageReportLog(flag, flag ? "" : text2);
			if (!flag)
			{
				await UniTask.Delay(100);
				if (_proxy != null)
				{
					_proxy.OnDownloadEnd();
				}
				CommonUtil.OpenFailedTip(() =>
				{
					ProxyToNext();
				}, BuiltInLangStringUtility.Get("download_fail"));
			}
			else
			{
				ProxyDownloadOver();
			}
		}
		else
		{
			MJLog.LogError("version update view is null");
		}
	}

	private void OnDownloadErrorCallback(DownloadErrorData errorData)
	{
		FinishPackageReportLog(errorData.PackageName, result: false, errorData.ErrorInfo);
		MJLog.LogError("PackageName:{0}fileName:{1} error:{2}", errorData.PackageName, errorData.FileName, errorData.ErrorInfo);
	}

	private void OnDownloadFinishCallback(DownloaderFinishData finishData)
	{
		if (finishData.Succeed)
		{
			FinishPackageReportLog(finishData.PackageName, result: true);
		}
	}

	private void OnDownloadProgressCallback(DownloadUpdateData updateData)
	{
		string packageName = updateData.PackageName;
		if (_packageDownloadedBytes.TryGetValue(packageName, out var value))
		{
			_packageDownloadedBytes.set_Item(packageName, updateData.CurrentDownloadBytes);
			_currentDownloadedBytes += updateData.CurrentDownloadBytes - value;
			if (!(_proxy == null))
			{
				_proxy.DownloadSizeChange(_currentDownloadedBytes);
				ReportLog(_currentDownloadedBytes, packageName);
			}
		}
	}

	private void ReportLog(long curTotal, string packageName)
	{
		if (_totalDownloadBytes <= 0)
		{
			return;
		}
		process = (double)curTotal / (double)_totalDownloadBytes;
		int num = (int)Math.Floor(process * 10.0);
		if (m_downloadInfoUpdateTimer < (float)m_downloadInfoUpdateInterval)
		{
			m_downloadInfoUpdateTimer += Time.deltaTime;
		}
		else
		{
			m_duration++;
			m_downloadInfoUpdateTimer = 0f;
			long num2 = (curTotal - m_downloadedDataSize) / m_downloadInfoUpdateInterval;
			m_downloadSpeed = Math.Round((double)num2 / 1048576.0, 2);
			if (m_downloadSpeed < 0.0)
			{
				m_downloadSpeed = 0.0;
			}
			m_downloadedDataSize = curTotal;
		}
		if (num > lastProcessTen)
		{
			lastProcessTen = num;
			string text = InfoManager.AppVersion + "_" + InfoManager.AssetVersion;
			string client_version = text;
			try
			{
				client_version = Regex.Unescape(text);
			}
			catch (Exception)
			{
			}
			int resourceDownloadType = (int)Singleton<ResCheckManager>.Instance.GetResourceDownloadType();
			int currentNetworkType = (int)NetworkTypeCheckerUtil.GetCurrentNetworkType();
			var eventObj = new
			{
				client_version = client_version,
				client_network = currentNetworkType,
				package_id = packageName,
				package = _totalDownloadBytes.ToString(),
				progress = num * 10,
				download_speed = m_downloadSpeed,
				duration = m_duration,
				download_type = resourceDownloadType,
				download_ui = m_download_ui
			};
			object baseObj = StaticEventLog.StatisticPointBaseData();
			StatisticPointMgr.LogEvent("resource_loading", baseObj, eventObj);
			m_duration = 0;
		}
	}

	private void ReportLogResourceStart()
	{
		var customObj = new
		{
			channels = new
			{
				AppsFlyer = new { },
				Firebase = new { }
			}
		};
		StatisticPointMgr.LogEvent("resource_start", null, null, customObj);
	}

	protected virtual void DownloadPackageOver()
	{
		if (_proxy != null)
		{
			_proxy.OnDownloadEnd();
		}
		_machine.ChangeState<FsmDownloadPackageOver>();
	}

	protected virtual void ProxyDownloadOver()
	{
		if (_proxy != null)
		{
			DownloadPackageOver();
		}
		else
		{
			_machine.ChangeState<FsmOpenSplashscreenView>();
		}
	}

	protected virtual void ProxyToNext()
	{
		_machine.ChangeState<FsmCreatePackageDownloader>();
	}

	private void StartPackageReportLog(string packageName, long fileSizeBytes)
	{
		string eventName = "patch_start_download";
		double filesize = Math.Ceiling((double)fileSizeBytes / 1024.0);
		long stage_time = DateTimeOffset.Now.ToUnixTimeMilliseconds() - Singleton<ResCheckManager>.Instance.GetPackageStartTime();
		var logInfo = new
		{
			dlc_names = packageName,
			filesize = filesize,
			stage_time = stage_time
		};
		OnStatisticEvent(eventName, logInfo);
	}

	private void FinishPackageReportLog(string packageName, bool result, string message = "")
	{
		string eventName = "patch_download_finish";
		long stage_time = DateTimeOffset.Now.ToUnixTimeMilliseconds() - Singleton<ResCheckManager>.Instance.GetPackageStartTime();
		int result2 = (result ? 1 : 0);
		var logInfo = new
		{
			dlc_names = packageName,
			result = result2,
			message = message,
			stage_time = stage_time
		};
		OnStatisticEvent(eventName, logInfo);
	}

	private void SuccessPackageReportLog(bool result, string message = "")
	{
		string eventName = "patch_update_success";
		long stage_time = DateTimeOffset.Now.ToUnixTimeMilliseconds() - Singleton<ResCheckManager>.Instance.GetPackageStartTime();
		var logInfo = new { result, message, stage_time };
		OnStatisticEvent(eventName, logInfo);
	}

	private void OnStatisticEvent(string eventName, object logInfo)
	{
		object baseObj = StaticEventLog.StatisticPointBaseData();
		StatisticPointMgr.LogEvent(eventName, baseObj, logInfo);
	}
}

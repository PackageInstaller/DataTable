using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.StatisticPoint;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Setting;
using Lens.Gameplay.Utility;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.PreDownload;

public class StateStartPreDownload : StatePreDownloadBase
{
	private StatePreDownloadMachine m_preDownloadMachine;

	private float m_downloadInfoUpdateTimer = 1f;

	private double m_downloadSpeed;

	private long m_downloadedDataSize;

	private long m_downloadInfoUpdateInterval = 1L;

	private long _totalDownloadBytes = 1L;

	private long _currentDownloadedBytes;

	private double process;

	private int lastProcessTen;

	private int duration;

	private int download_type;

	private string download_ui = string.Empty;

	private CancellationTokenSource m_downloadCts;

	public override void OnCreate(StatePreDownloadMachine preDownloadMachine)
	{
		m_preDownloadMachine = preDownloadMachine;
	}

	public override void OnEnter()
	{
		CancelDownloadWait();
		m_downloadCts = new CancellationTokenSource();
		download_ui = Singleton<ResCheckManager>.Instance.GetOpenUiName();
		Singleton<ResCheckManager>.Instance.SetResourceDownloadType(EResourceDownloadType.PreDownloadUpdate);
		BeginDownload(m_downloadCts.Token).Forget();
	}

	public override void OnUpdate()
	{
	}

	public override void OnExit()
	{
		CancelDownloadWait();
		Singleton<ResCheckManager>.Instance.SetResourceDownloadType(EResourceDownloadType.NormalHotUpdate);
	}

	private void CancelDownloadWait()
	{
		CancellationTokenSource downloadCts = m_downloadCts;
		m_downloadCts = null;
		downloadCts?.Cancel();
		downloadCts?.Dispose();
	}

	private bool IsCurrentDownload(CancellationToken token)
	{
		if (!token.IsCancellationRequested && Singleton<PreDownloadManager>.Instance.m_stateMachine == m_preDownloadMachine && m_preDownloadMachine.curStateType == EStateType.PreDownloadStart)
		{
			return m_preDownloadMachine._preDownloadData != null;
		}
		return false;
	}

	private async UniTask BeginDownload(CancellationToken token)
	{
		try
		{
			if (!IsCurrentDownload(token))
			{
				return;
			}
			PreDownloadData preDownloadData = m_preDownloadMachine._preDownloadData;
			preDownloadData._currentDownloadedBytes = 0L;
			preDownloadData._packageDownloadedBytes.Clear();
			_totalDownloadBytes = preDownloadData._totalSize;
			List<UniTask> list = new List<UniTask>();
			foreach (KeyValuePair<string, DownloaderOperation> downloaderOperation in preDownloadData.downloaderOperations)
			{
				DownloaderOperation value = downloaderOperation.Value;
				string key = downloaderOperation.Key;
				value.DownloadUpdateCallback = (DownloadUpdateData update) =>
				{
					if (IsCurrentDownload(token))
					{
						OnDownloadProgressCallback(update);
					}
				};
				value.DownloadErrorCallback = (DownloadErrorData error) =>
				{
					if (IsCurrentDownload(token))
					{
						OnDownloadErrorCallback(error);
					}
				};
				preDownloadData._packageDownloadedBytes.Add(key, 0L);
				value.BeginDownload();
				list.Add(value.ToUniTask());
			}
			await UniTask.WhenAll(list).AttachExternalCancellation(token);
			if (!IsCurrentDownload(token))
			{
				return;
			}
			EOperationStatus eOperationStatus = EOperationStatus.Succeed;
			foreach (KeyValuePair<string, DownloaderOperation> downloaderOperation2 in preDownloadData.downloaderOperations)
			{
				if (downloaderOperation2.Value.Status != EOperationStatus.Succeed)
				{
					eOperationStatus = downloaderOperation2.Value.Status;
					break;
				}
			}
			foreach (KeyValuePair<string, DownloaderOperation> downloaderOperation3 in preDownloadData.downloaderOperations)
			{
				downloaderOperation3.Value.Dispose();
			}
			Action action = () =>
			{
				if (IsCurrentDownload(token))
				{
					OnCheckManifest();
				}
			};
			Action action2 = () =>
			{
				if (IsCurrentDownload(token))
				{
					OnDownloadEnd();
				}
			};
			switch (eOperationStatus)
			{
			case EOperationStatus.Failed:
				CommonUtil.OpenSimpleTip(action, BuiltInLangStringUtility.Get("download_fail"), action);
				break;
			case EOperationStatus.Succeed:
				PlayerPrefsUtility.SetBool(preDownloadData._hasPreDownloadCompleted, state: true);
				CommonUtil.OpenSimpleTip(action2, BuiltInLangStringUtility.Get("preload_finish"), action2);
				break;
			default:
				_ = 4;
				break;
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
	}

	private void OnCheckManifest()
	{
		m_preDownloadMachine.ChangeState(EStateType.PreDownloadCheck);
	}

	private void OnDownloadEnd()
	{
		if (AzurWorld.Instance.inGame)
		{
			AzurWorld.SettingManager.Dispatch(ESettingEvent.RefreshOption);
		}
		else
		{
			m_preDownloadMachine._preDownloadData?._downloadCompleted?.Invoke();
		}
		m_preDownloadMachine.ChangeState(EStateType.PreDownloadEnd);
	}

	private void OnDownloadProgressCallback(DownloadUpdateData updateData)
	{
		string packageName = updateData.PackageName;
		if (m_preDownloadMachine._preDownloadData != null && m_preDownloadMachine._preDownloadData._packageDownloadedBytes.TryGetValue(packageName, out var value))
		{
			m_preDownloadMachine._preDownloadData._packageDownloadedBytes.set_Item(packageName, updateData.CurrentDownloadBytes);
			m_preDownloadMachine._preDownloadData._currentDownloadedBytes += updateData.CurrentDownloadBytes - value;
			ReportLog(updateData.CurrentDownloadBytes, packageName);
		}
	}

	private void OnDownloadErrorCallback(DownloadErrorData errorData)
	{
		MJLog.LogError("PackageName:{0}fileName:{1} error:{2}", errorData.PackageName, errorData.FileName, errorData.ErrorInfo);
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
			duration++;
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
			string text2 = text;
			try
			{
				text2 = Regex.Unescape(text);
			}
			catch (Exception)
			{
			}
			int resourceDownloadType = (int)Singleton<ResCheckManager>.Instance.GetResourceDownloadType();
			int currentNetworkType = (int)NetworkTypeCheckerUtil.GetCurrentNetworkType();
			VarList args = VarList.Get() < text2 < currentNetworkType < packageName < _totalDownloadBytes.ToString() < num * 10 < m_downloadSpeed < duration < resourceDownloadType < download_ui;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EResourceDownload, args);
			duration = 0;
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.HotUpdate;

public class PatchDownloadParallel : IDisposable
{
	public enum PatchDownloadResult
	{
		Success,
		Failed
	}

	private DownloadSpeedCalculator downloadSpeedCalculator;

	private PatchLogicContext _patchLogicContext;

	private string _versionString;

	private ulong _lastDownloadBytes;

	private int _lastDownloadCount;

	private readonly int _downloadingMaxNumber;

	private readonly int _failedTryAgain;

	private float _timeout;

	private readonly Queue<PatchFileInfo> _waitDownloadFiles;

	private readonly HashSet<PatchFileInfo> _downloadingFiles = new HashSet<PatchFileInfo>();

	private PatchFileInfo _failedDownloadFile;

	private UniTaskCompletionSource<PatchDownloadResult> _taskCompleteSource;

	private CancellationTokenSource _cts;

	private CancellationTokenSource _speedCalcCts;

	public int TotalDownloadCount { get; private set; }

	public long TotalDownloadBytes { get; private set; }

	public int CurrentDownloadCount => _lastDownloadCount;

	public ulong CurrentDownloadBytes => _lastDownloadBytes;

	public PatchFileInfo failedDownloadFile => _failedDownloadFile;

	internal PatchDownloadParallel(PatchLogicContext patchLogicContext, List<PatchFileInfo> downloadList, int downloadingMaxNumber = 5, int failedTryAgain = 1, float timeout = 5f)
	{
		StartSpeedCalc().Forget();
		_patchLogicContext = patchLogicContext;
		_downloadingMaxNumber = downloadingMaxNumber;
		_failedTryAgain = failedTryAgain;
		_timeout = timeout;
		_versionString = patchLogicContext.remoteVersion.resVersion.ToString();
		_waitDownloadFiles = new Queue<PatchFileInfo>(downloadList.Count);
		for (int i = 0; i < downloadList.Count; i++)
		{
			_waitDownloadFiles.Enqueue(downloadList.get_Item(i));
		}
		CalculatDownloaderInfo(downloadList);
	}

	private async UniTaskVoid StartSpeedCalc()
	{
		downloadSpeedCalculator = new DownloadSpeedCalculator(3);
		_speedCalcCts = new CancellationTokenSource();
		CancellationToken token = _speedCalcCts.Token;
		while (!token.IsCancellationRequested)
		{
			try
			{
				downloadSpeedCalculator.CalculateSpeeds();
				UpdateUIMgr.ShowCurSpeed(downloadSpeedCalculator.GetTotalDownloadSpeed());
				await UniTask.Delay(1000, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
		downloadSpeedCalculator.Clear();
		downloadSpeedCalculator = null;
	}

	private void CalculatDownloaderInfo(List<PatchFileInfo> downloadList)
	{
		_lastDownloadBytes = 0uL;
		_lastDownloadCount = 0;
		TotalDownloadCount = downloadList.Count;
		TotalDownloadBytes = 0L;
		_downloadingFiles.Clear();
		foreach (PatchFileInfo download in downloadList)
		{
			TotalDownloadBytes += download.fileSize;
		}
	}

	public UniTask<PatchDownloadResult> StartDownloadAsync()
	{
		if (_cts != null)
		{
			_cts.Cancel();
			_cts.Dispose();
		}
		_cts = new CancellationTokenSource();
		if (_taskCompleteSource != null)
		{
			_taskCompleteSource.TrySetCanceled();
		}
		_taskCompleteSource = new UniTaskCompletionSource<PatchDownloadResult>();
		PatchFileInfo patchFileInfo = _failedDownloadFile;
		if (_downloadingFiles.Count > 0)
		{
			List<PatchFileInfo> list = new List<PatchFileInfo>();
			if (patchFileInfo != null)
			{
				list.Add(patchFileInfo);
				_downloadingFiles.Remove(patchFileInfo);
			}
			list.AddRange(_downloadingFiles);
			_downloadingFiles.Clear();
			foreach (PatchFileInfo item in list)
			{
				DownloadOneFile(item).Forget();
			}
		}
		_failedDownloadFile = null;
		DownloadFiles();
		return _taskCompleteSource.Task;
	}

	private void DownloadFiles()
	{
		if (CurrentDownloadCount >= TotalDownloadCount)
		{
			if (_taskCompleteSource != null)
			{
				_taskCompleteSource.TrySetResult(PatchDownloadResult.Success);
			}
		}
		else
		{
			while (_downloadingFiles.Count < _downloadingMaxNumber && _waitDownloadFiles.Count > 0)
			{
				PatchFileInfo patchFileInfo = _waitDownloadFiles.Dequeue();
				DownloadOneFile(patchFileInfo).Forget();
			}
		}
	}

	private async UniTask DownloadOneFile(PatchFileInfo patchFileInfo)
	{
		CancellationTokenSource cts = _cts;
		UniTaskCompletionSource<PatchDownloadResult> completionSource = _taskCompleteSource;
		CancellationToken token = cts.Token;
		_downloadingFiles.Add(patchFileInfo);
		try
		{
			int failedCount = 0;
			do
			{
				WebRequestFileDownload webRequestFileDownload = new WebRequestFileDownload(_timeout);
				string url = PatchLogicUtility.GetGameUpdateUrl(_versionString) + "/" + patchFileInfo.filePath;
				string cachePath = _patchLogicContext.GetPatchFileDownloadCachePath(patchFileInfo.filePath);
				webRequestFileDownload.onProcessUpdate = (WebRequestFileDownload info) =>
				{
					_lastDownloadBytes += info.reportFileDownloadedSize;
					UpdateUIMgr.ShowCurCount((long)_lastDownloadBytes, TotalDownloadBytes);
					downloadSpeedCalculator?.ReportDownloadProgress(info.reportFileDownloadedSize);
				};
				WebRequestFileDownload.FileDownloadResult fileDownloadResult = await webRequestFileDownload.DownloadFile(url, cachePath, (ulong)patchFileInfo.fileSize, token);
				switch (fileDownloadResult)
				{
				case WebRequestFileDownload.FileDownloadResult.Interrupt:
					_lastDownloadBytes -= webRequestFileDownload.fileDownloadedSize;
					UpdateUIMgr.ShowCurCount((long)_lastDownloadBytes, TotalDownloadBytes);
					return;
				default:
					failedCount++;
					_lastDownloadBytes -= webRequestFileDownload.fileDownloadedSize;
					UpdateUIMgr.ShowCurCount((long)_lastDownloadBytes, TotalDownloadBytes);
					LogGame.LogWarning($"download patch files result = {fileDownloadResult}, error file:{patchFileInfo.filePath}");
					break;
				case WebRequestFileDownload.FileDownloadResult.Success:
				{
					if (HashUtility.TryFileMD5(cachePath, out var result) && result == patchFileInfo.fileMd5)
					{
						if (token.IsCancellationRequested)
						{
							_lastDownloadBytes -= webRequestFileDownload.fileDownloadedSize;
							UpdateUIMgr.ShowCurCount((long)_lastDownloadBytes, TotalDownloadBytes);
							return;
						}
						_lastDownloadCount++;
						_downloadingFiles.Remove(patchFileInfo);
						_lastDownloadBytes += webRequestFileDownload.fileExistSize;
						UpdateUIMgr.ShowCurCount((long)_lastDownloadBytes, TotalDownloadBytes);
						await UniTask.Yield();
						DownloadFiles();
						return;
					}
					failedCount++;
					_lastDownloadBytes -= webRequestFileDownload.fileDownloadedSize;
					UpdateUIMgr.ShowCurCount((long)_lastDownloadBytes, TotalDownloadBytes);
					LogGame.LogWarning("download patch files md5, error file:" + patchFileInfo.filePath);
					if (File.Exists(cachePath))
					{
						File.Delete(cachePath);
					}
					break;
				}
				}
			}
			while (failedCount <= _failedTryAgain);
		}
		catch (Exception arg)
		{
			LogGame.LogWarning(string.Format("[{0}|{1}] Exception: {2}", "PatchDownloadParallel", "DownloadOneFile", arg));
		}
		_failedDownloadFile = patchFileInfo;
		try
		{
			cts.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
		completionSource?.TrySetResult(PatchDownloadResult.Failed);
	}

	public void Dispose()
	{
		if (_cts != null)
		{
			_cts.Cancel();
			_cts.Dispose();
			_cts = null;
		}
		if (_speedCalcCts != null)
		{
			_speedCalcCts.Cancel();
			_speedCalcCts.Dispose();
			_speedCalcCts = null;
		}
		if (_taskCompleteSource != null)
		{
			_taskCompleteSource.TrySetCanceled();
			_taskCompleteSource = null;
		}
	}
}

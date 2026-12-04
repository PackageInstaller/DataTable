using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace IQIGame.Onigao.Framework;

public class WebRequestFileDownload
{
	public enum FileDownloadResult
	{
		Success,
		HeaderError,
		DownloadError,
		DownloadTimeout,
		Exception,
		Interrupt
	}

	public Action<WebRequestFileDownload> onProcessUpdate;

	private float _timeout;

	public float progress { get; private set; }

	public ulong fileExistSize { get; private set; }

	public ulong fileDownloadedSize { get; private set; }

	public ulong reportFileDownloadedSize { get; private set; }

	public ulong fileTotalSize { get; private set; }

	public string error { get; private set; }

	public WebRequestFileDownload(float timeout = 5f)
	{
		_timeout = timeout;
	}

	public async UniTask<FileDownloadResult> DownloadFile(string url, string fileSavePath, CancellationToken cancellationToken = default(CancellationToken))
	{
		progress = 0f;
		error = null;
		if (cancellationToken.IsCancellationRequested)
		{
			return FileDownloadResult.Interrupt;
		}
		try
		{
			using UnityWebRequest headRequest = UnityWebRequest.Head(url);
			headRequest.timeout = Mathf.CeilToInt(_timeout);
			await headRequest.SendWebRequest().WithCancellation(cancellationToken);
			if (headRequest.result != UnityWebRequest.Result.Success || headRequest.responseCode != 200)
			{
				error = headRequest.error;
				return FileDownloadResult.HeaderError;
			}
			string responseHeader = headRequest.GetResponseHeader("Content-Length");
			if (responseHeader == null || "0".Equals(responseHeader))
			{
				throw new Exception("Content-Length Error");
			}
			ulong num = ulong.Parse(responseHeader);
			return await DownloadFile(url, fileSavePath, num, cancellationToken);
		}
		catch (UnityWebRequestException)
		{
			return FileDownloadResult.DownloadError;
		}
		catch (OperationCanceledException)
		{
			return FileDownloadResult.Interrupt;
		}
		catch (Exception ex3)
		{
			error = ex3.ToString();
			Debug.LogException(ex3);
			return FileDownloadResult.Exception;
		}
	}

	public async UniTask<FileDownloadResult> DownloadFile(string url, string fileSavePath, ulong fileTotalSize, CancellationToken cancellationToken = default(CancellationToken))
	{
		error = null;
		progress = 0f;
		fileExistSize = 0uL;
		fileDownloadedSize = 0uL;
		reportFileDownloadedSize = 0uL;
		if (cancellationToken.IsCancellationRequested)
		{
			return FileDownloadResult.Interrupt;
		}
		this.fileTotalSize = fileTotalSize;
		try
		{
			if (File.Exists(fileSavePath))
			{
				FileInfo fileInfo = new FileInfo(fileSavePath);
				fileExistSize = (ulong)fileInfo.Length;
				if (fileExistSize > fileTotalSize)
				{
					File.Delete(fileSavePath);
					fileExistSize = 0uL;
				}
				else if (fileExistSize == fileTotalSize)
				{
					return FileDownloadResult.Success;
				}
			}
			using UnityWebRequest request = UnityWebRequest.Get(url);
			bool flag = fileExistSize != 0;
			request.downloadHandler = new DownloadHandlerFile(fileSavePath, flag);
			if (flag)
			{
				request.SetRequestHeader("Range", "bytes=" + fileExistSize + "-");
				progress = (float)fileExistSize / (float)fileTotalSize;
				onProcessUpdate?.Invoke(this);
			}
			else
			{
				onProcessUpdate?.Invoke(this);
			}
			float timeoutTimer = Time.realtimeSinceStartup + _timeout;
			request.SendWebRequest();
			while (!request.isDone)
			{
				await UniTask.Yield();
				if (cancellationToken.IsCancellationRequested)
				{
					return FileDownloadResult.Interrupt;
				}
				ulong downloadedBytes = request.downloadedBytes;
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (downloadedBytes > fileDownloadedSize)
				{
					reportFileDownloadedSize = downloadedBytes - fileDownloadedSize;
					fileDownloadedSize = downloadedBytes;
					timeoutTimer = realtimeSinceStartup + _timeout;
				}
				else if (realtimeSinceStartup > timeoutTimer)
				{
					request.Abort();
					return FileDownloadResult.DownloadTimeout;
				}
				progress = (float)(fileDownloadedSize + fileExistSize) / (float)fileTotalSize;
				onProcessUpdate?.Invoke(this);
				reportFileDownloadedSize = 0uL;
			}
			if (request.result != UnityWebRequest.Result.Success || (request.responseCode != 200 && request.responseCode != 206))
			{
				error = request.error;
				return FileDownloadResult.DownloadError;
			}
			FileInfo fileInfo2 = new FileInfo(fileSavePath);
			if (!fileInfo2.Exists)
			{
				if (fileTotalSize == 0L)
				{
					using (File.Create(fileSavePath))
					{
					}
					return FileDownloadResult.Success;
				}
				error = "download file not exist: " + fileSavePath;
				return FileDownloadResult.DownloadError;
			}
			if (fileInfo2.Length != (long)fileTotalSize)
			{
				error = $"download file size mismatch: {fileInfo2.Length} != {fileTotalSize}, url: {url}";
				fileInfo2.Delete();
				return FileDownloadResult.DownloadError;
			}
			return FileDownloadResult.Success;
		}
		catch (UnityWebRequestException)
		{
			return FileDownloadResult.DownloadError;
		}
		catch (OperationCanceledException)
		{
			return FileDownloadResult.Interrupt;
		}
		catch (Exception ex3)
		{
			error = ex3.ToString();
			Debug.LogException(ex3);
			return FileDownloadResult.Exception;
		}
	}
}

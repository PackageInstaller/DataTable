using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Resource;

public class UnityWebRequestAsync : IDisposable
{
	private UnityWebRequest request;

	private readonly int timeout = 600;

	private ulong totalDownloadBytes;

	private ulong downloadedBytes;

	private int retryTime;

	public bool DownLoading
	{
		get
		{
			if (totalDownloadBytes != 0)
			{
				return downloadedBytes < totalDownloadBytes;
			}
			return false;
		}
	}

	public float Progress
	{
		get
		{
			if (totalDownloadBytes == 0)
			{
				return 0f;
			}
			return (float)ByteDownloaded / (float)totalDownloadBytes;
		}
	}

	public int RetryTime => retryTime;

	public UnityWebRequest UWRequest => request;

	public ulong ByteDownloaded
	{
		get
		{
			if (request != null)
			{
				return downloadedBytes + request.downloadedBytes;
			}
			return downloadedBytes;
		}
	}

	public IEnumerator DownloadAsync(string remotePath, string savePath, ulong _totalDownloadBytes, Action<bool> callBack, ulong _startDownloadBytes = 0uL)
	{
		totalDownloadBytes = _totalDownloadBytes;
		downloadedBytes = _startDownloadBytes;
		if (downloadedBytes == 0L)
		{
			UnityEngine.Debug.Log("first download start:" + remotePath);
			retryTime = 0;
		}
		else
		{
			UnityEngine.Debug.Log($"continue download start:{remotePath}, startBytes:{downloadedBytes}, retryTime:{retryTime}");
			retryTime++;
		}
		string directoryName = Path.GetDirectoryName(savePath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		SetRequest(remotePath, savePath);
		yield return request.SendWebRequest();
		if (request == null)
		{
			yield break;
		}
		if (request.downloadedBytes != 0)
		{
			downloadedBytes += request.downloadedBytes;
			if (retryTime > 0)
			{
				UnityEngine.Debug.Log($"continue download end:{remotePath}, startBytes:{downloadedBytes}, downloadedBytes:{downloadedBytes}, curRetryTime:{retryTime}");
			}
		}
		if (request.result != UnityWebRequest.Result.Success)
		{
			if (retryTime == 3)
			{
				UnityEngine.Debug.LogError("download failed after retry 3 times:" + remotePath);
				callBack(obj: false);
				Dispose();
			}
			else
			{
				UnityEngine.Debug.LogError("download error:" + request.error + " path:" + remotePath);
				Dispose();
				yield return new WaitForSeconds(0.5f);
				UnityEngine.Debug.LogWarning("retry download:" + remotePath);
				yield return DownloadAsync(remotePath, savePath, _totalDownloadBytes, callBack, downloadedBytes);
			}
		}
		else
		{
			UnityEngine.Debug.Log("download sucess:" + remotePath);
			callBack(obj: true);
			Dispose();
		}
	}

	private void SetRequest(string url, string savePath)
	{
		request = new UnityWebRequest(url);
		request.timeout = timeout;
		request.certificateHandler = new DownloadCertificateHandler();
		request.disposeDownloadHandlerOnDispose = true;
		request.disposeCertificateHandlerOnDispose = true;
		request.disposeUploadHandlerOnDispose = true;
		if (downloadedBytes != 0 && downloadedBytes < 4294967296L)
		{
			request.SetRequestHeader("Range", $"bytes={downloadedBytes}-");
			request.downloadHandler = new DownloadHandlerFile(savePath, append: true);
		}
		else
		{
			downloadedBytes = 0uL;
			request.downloadHandler = new DownloadHandlerFile(savePath);
		}
	}

	public void Dispose()
	{
		request?.Dispose();
		request = null;
	}
}

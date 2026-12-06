using System.Collections;
using System.Text;
using UnityEngine;

public class HotDownloader : HotBehaviour
{
	public delegate void OnProgress(float process);

	public delegate void OnCompleteText(string textDownloaded, string error);

	public delegate void OnCompleteBytes(byte[] byteDownloaded, string error);

	private static HotDownloader _inst;

	public static HotDownloader inst
	{
		get
		{
			if (_inst == null)
			{
				GameObject gameObject = new GameObject("HotDownloader");
				Object.DontDestroyOnLoad(gameObject);
				_inst = gameObject.RequireHotComponent<HotDownloader>();
			}
			return _inst;
		}
	}

	public void WWWDownloadText(string url, float timeoutSeconds, string localFullPath, bool encrypt, OnCompleteText onComplete)
	{
		StartCoroutine(WWWDownloadBytes(url, timeoutSeconds, localFullPath, encrypt, (byte[] bytes, string err) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				if (onComplete != null)
				{
					onComplete(null, err);
				}
			}
			else
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
				string textDownloaded = uTF8Encoding.GetString(bytes);
				if (onComplete != null)
				{
					onComplete(textDownloaded, err);
				}
			}
		}, null));
	}

	public void WWWGetText(string url, float timeoutSeconds, OnCompleteText onComplete)
	{
		StartCoroutine(WWWDownloadBytes(url, timeoutSeconds, null, needSaveEncrypt: false, (byte[] bytes, string err) =>
		{
			if (!string.IsNullOrEmpty(err))
			{
				if (onComplete != null)
				{
					onComplete(null, err);
				}
			}
			else
			{
				UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
				string textDownloaded = uTF8Encoding.GetString(bytes);
				if (onComplete != null)
				{
					onComplete(textDownloaded, err);
				}
			}
		}, null));
	}

	public void WWWDownloadFile(string url, float timeoutSeconds, string saveFullPath, bool needSaveEncrypt, OnCompleteBytes onComplete, OnProgress onProgress)
	{
		StartCoroutine(WWWDownloadBytes(url, timeoutSeconds, saveFullPath, needSaveEncrypt, onComplete, onProgress));
	}

	private IEnumerator WWWDownloadBytes(string url, float timeoutSeconds, string saveFullPath, bool needSaveEncrypt, OnCompleteBytes onComplete, OnProgress onProgress)
	{
		if (WMUtilPlatform.IsEditor)
		{
			Debug.Log("start download from url: " + url);
		}
		using WWW www = new WWW(url);
		int tick = WMUtils.Tick;
		while (!www.isDone)
		{
			if (timeoutSeconds > 0f && (float)(WMUtils.Tick - tick) > timeoutSeconds * 1000f)
			{
				onComplete?.Invoke(null, "timeout!");
				yield break;
			}
			onProgress?.Invoke(www.progress);
			yield return 0;
		}
		if (!string.IsNullOrEmpty(www.error))
		{
			Debug.LogError("download failed, url: " + url + ", error: " + www.error);
			onComplete?.Invoke(null, www.error);
			yield break;
		}
		byte[] array = www.bytes;
		if (!string.IsNullOrEmpty(saveFullPath))
		{
			if (needSaveEncrypt)
			{
				array = WMUtilEncrypt.DESEncrypt(array);
			}
			WMUtilFile.IOWriteBytes(saveFullPath, array);
		}
		if (WMUtilPlatform.IsEditor)
		{
			Debug.Log("download succuss from url: " + url);
			Debug.Log("download succuss to local: " + saveFullPath);
		}
		onComplete?.Invoke(array, null);
	}
}

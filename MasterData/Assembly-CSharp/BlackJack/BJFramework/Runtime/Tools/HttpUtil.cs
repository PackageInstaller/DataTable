using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Tools;

public class HttpUtil
{
	public static string GetUploadFileServerSaveName(RuntimePlatform _1, string _1, string _1, string _1, string _1, string _1, string _1, string _1)
	{
		if (_1 == null || _1 == "")
		{
			return $"{_1}_{_1}.{_1}.{_1}_{_1}_{_1}_{_1}";
		}
		return $"{_1}_{_1}.{_1}.{_1}_{_1}_{_1}_{_1}_{_1}";
	}

	public static IEnumerator DownloadFileFromHttp(string _1, Action<bool, WWW> _1, Action<WWW> _1 = null, int _1 = 3, int _1 = 5000)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1(arg1: false, null);
			yield break;
		}
		while (_1-- > 0)
		{
			WWW www = null;
			try
			{
				Debug.Log($"Start Download: {_1} Retry: {_1}");
				www = new WWW(CommonUtility.Url(_1));
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("{0} : {1}", "HttpUtil.DownloadFileFromHttp", arg));
				_1(arg1: false, null);
				yield break;
			}
			DateTime wwwStartTime = DateTime.Now;
			bool isTimeOut = false;
			yield return CorutineUtil.WaitUntil(() =>
			{
				if (_1 != null)
				{
					_1(www);
				}
				isTimeOut = !www.isDone && (DateTime.Now - wwwStartTime).TotalMilliseconds >= (double)_1;
				return www.isDone | isTimeOut;
			});
			if (!isTimeOut && www.isDone && string.IsNullOrEmpty(www.error))
			{
				_1?.Invoke(arg1: true, www);
				yield break;
			}
			if (isTimeOut)
			{
				Debug.LogError($"DownloadFileFromHttp: {_1} Error: TimeOut: {_1}");
			}
			else
			{
				Debug.LogError($"DownloadFileFromHttp: {_1} Error: {www.error}");
			}
			if (_1 > 0)
			{
				Debug.Log("DownloadFileFromHttp:Wait for 2 seconds and retry to download...");
				yield return CorutineUtil.WaitForSeconds(2f);
			}
		}
		_1?.Invoke(arg1: false, null);
	}

	public static IEnumerator UploadFileToHttp(string _1, string _1, string _1, Action<bool> _1)
	{
		byte[] array;
		try
		{
			array = CLZF.Compress(File.ReadAllBytes(_1));
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "HttpUtil.UploadFileToHttp", arg));
			_1?.Invoke(obj: false);
			yield break;
		}
		if (array == null || array.Length == 0)
		{
			_1?.Invoke(obj: false);
			yield break;
		}
		WWWForm wWWForm = new WWWForm();
		Dictionary<string, string> headers = wWWForm.headers;
		headers.Add("FileName", WWW.EscapeURL(_1));
		wWWForm.AddBinaryData("CompressedFile", Byte2HexByte(array));
		Debug.Log("compressed file lengh = " + array.Length);
		WWW www = null;
		try
		{
			www = new WWW(_1, wWWForm.data, headers);
		}
		catch (Exception arg2)
		{
			Debug.LogError(string.Format("{0} : {1}", "HttpUtil.UploadFileToHttp", arg2));
			_1?.Invoke(obj: false);
			yield break;
		}
		yield return CorutineUtil.WaitUntil(() => www.isDone);
		if (!string.IsNullOrEmpty(www.error))
		{
			_1?.Invoke(obj: false);
			Debug.LogWarning(string.Format("UploadFile {0} failed, error:{0}", www.error));
		}
		else
		{
			_1?.Invoke(obj: true);
			Debug.Log($"Response: {www.text}");
		}
	}

	private static byte[] Byte2HexByte(byte[] _1)
	{
		byte[] array = new byte[_1.Length * 2];
		for (int i = 0; i < _1.Length; i++)
		{
			string text = _1[i].ToString("X2");
			array[i * 2] += (byte)text.get_Chars(0);
			array[i * 2 + 1] += (byte)text.get_Chars(1);
		}
		return array;
	}
}

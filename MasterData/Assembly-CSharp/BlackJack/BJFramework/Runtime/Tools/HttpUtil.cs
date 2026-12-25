using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Tools;

public class HttpUtil
{
	public static string GetUploadFileServerSaveName(RuntimePlatform p1, string p2, string p3, string p4, string p5, string p6, string p7, string p8)
	{
		if (p7 == null || p7 == "")
		{
			return $"{p1}_{p2}.{p3}.{p4}_{p5}_{p6}_{p8}";
		}
		return $"{p1}_{p2}.{p3}.{p4}_{p5}_{p6}_{p7}_{p8}";
	}

	public static IEnumerator DownloadFileFromHttp(string p1, Action<bool, WWW> p2, Action<WWW> p3 = null, int p4 = 3, int p5 = 5000)
	{
		if (string.IsNullOrEmpty(p1))
		{
			p2(arg1: false, null);
			yield break;
		}
		while (p4-- > 0)
		{
			WWW www = null;
			try
			{
				Debug.Log($"Start Download: {p1} Retry: {p4}");
				www = new WWW(CommonUtility.Url(p1));
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("{0} : {1}", "HttpUtil.DownloadFileFromHttp", arg));
				p2(arg1: false, null);
				yield break;
			}
			DateTime wwwStartTime = DateTime.Now;
			bool isTimeOut = false;
			yield return CorutineUtil.WaitUntil(() =>
			{
				if (p3 != null)
				{
					p3(www);
				}
				isTimeOut = !www.isDone && (DateTime.Now - wwwStartTime).TotalMilliseconds >= (double)p5;
				return www.isDone | isTimeOut;
			});
			if (!isTimeOut && www.isDone && string.IsNullOrEmpty(www.error))
			{
				p2?.Invoke(arg1: true, www);
				yield break;
			}
			if (isTimeOut)
			{
				Debug.LogError($"DownloadFileFromHttp: {p1} Error: TimeOut: {p5}");
			}
			else
			{
				Debug.LogError($"DownloadFileFromHttp: {p1} Error: {www.error}");
			}
			if (p4 > 0)
			{
				Debug.Log("DownloadFileFromHttp:Wait for 2 seconds and retry to download...");
				yield return CorutineUtil.WaitForSeconds(2f);
			}
		}
		p2?.Invoke(arg1: false, null);
	}

	public static IEnumerator UploadFileToHttp(string p1, string p2, string p3, Action<bool> p4)
	{
		byte[] array;
		try
		{
			array = CLZF.Compress(File.ReadAllBytes(p1));
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "HttpUtil.UploadFileToHttp", arg));
			p4?.Invoke(obj: false);
			yield break;
		}
		if (array == null || array.Length == 0)
		{
			p4?.Invoke(obj: false);
			yield break;
		}
		WWWForm wWWForm = new WWWForm();
		Dictionary<string, string> headers = wWWForm.headers;
		headers.Add("FileName", WWW.EscapeURL(p3));
		wWWForm.AddBinaryData("CompressedFile", Byte2HexByte(array));
		Debug.Log("compressed file lengh = " + array.Length);
		WWW www = null;
		try
		{
			www = new WWW(p2, wWWForm.data, headers);
		}
		catch (Exception arg2)
		{
			Debug.LogError(string.Format("{0} : {1}", "HttpUtil.UploadFileToHttp", arg2));
			p4?.Invoke(obj: false);
			yield break;
		}
		yield return CorutineUtil.WaitUntil(() => www.isDone);
		if (!string.IsNullOrEmpty(www.error))
		{
			p4?.Invoke(obj: false);
			Debug.LogWarning(string.Format("UploadFile {0} failed, error:{0}", www.error));
		}
		else
		{
			p4?.Invoke(obj: true);
			Debug.Log($"Response: {www.text}");
		}
	}

	private static byte[] Byte2HexByte(byte[] p1)
	{
		byte[] array = new byte[p1.Length * 2];
		for (int i = 0; i < p1.Length; i++)
		{
			string text = p1[i].ToString("X2");
			array[i * 2] += (byte)text.get_Chars(0);
			array[i * 2 + 1] += (byte)text.get_Chars(1);
		}
		return array;
	}
}

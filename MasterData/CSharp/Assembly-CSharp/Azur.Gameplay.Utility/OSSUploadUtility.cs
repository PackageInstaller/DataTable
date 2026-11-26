using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Log;
using UnityEngine.Networking;

namespace Azur.Gameplay.Utility;

public class OSSUploadUtility
{
	public delegate void UploadCallback(bool success, string responseText, string errorMessage);

	private class BypassCertificate : CertificateHandler
	{
		protected override bool ValidateCertificate(byte[] certificateData)
		{
			return true;
		}
	}

	public static UnityWebRequest CurRequest;

	public static IEnumerator UploadFile(string ossUrl, string localFilePath, string targetPath, UploadCallback callback = null, int timeout = 30)
	{
		if (!File.Exists(localFilePath))
		{
			string text = "文件不存在: " + localFilePath;
			MJLog.LogError(text, ELogModule.GM);
			callback?.Invoke(success: false, null, text);
			yield break;
		}
		byte[] array;
		try
		{
			array = File.ReadAllBytes(localFilePath);
		}
		catch (Exception ex)
		{
			string text2 = "读取文件失败: " + localFilePath + ", 错误: " + ex.Message;
			MJLog.LogError(text2, ELogModule.GM);
			callback?.Invoke(success: false, null, text2);
			yield break;
		}
		if (array == null || array.Length == 0)
		{
			string text3 = "文件内容为空: " + localFilePath;
			MJLog.LogError(text3, ELogModule.GM);
			callback?.Invoke(success: false, null, text3);
		}
		else
		{
			string fileName = Path.GetFileName(localFilePath);
			yield return UploadBytes(ossUrl, array, fileName, targetPath, callback, timeout);
		}
	}

	public static IEnumerator UploadBytes(string ossUrl, byte[] fileData, string fileName, string targetPath, UploadCallback callback = null, int timeout = 30)
	{
		CurRequest = null;
		if (fileData == null || fileData.Length == 0)
		{
			string text = "文件数据为空";
			MJLog.LogError(text, ELogModule.GM);
			callback?.Invoke(success: false, null, text);
			yield break;
		}
		if (string.IsNullOrEmpty(fileName))
		{
			string text2 = "文件名不能为空";
			MJLog.LogError(text2, ELogModule.GM);
			callback?.Invoke(success: false, null, text2);
			yield break;
		}
		targetPath = NormalizePath(targetPath);
		string uri = ossUrl + "?path=" + UnityWebRequest.EscapeURL(targetPath);
		List<IMultipartFormSection> list = new List<IMultipartFormSection>();
		list.Add(new MultipartFormFileSection("file", fileData, fileName, "application/octet-stream"));
		using UnityWebRequest request = UnityWebRequest.Post(uri, list);
		CurRequest = request;
		request.timeout = timeout;
		request.certificateHandler = new BypassCertificate();
		yield return request.SendWebRequest();
		if (request.result != UnityWebRequest.Result.Success)
		{
			string text3 = "上传失败: " + request.error;
			MJLog.LogError(text3, ELogModule.GM);
			callback?.Invoke(success: false, null, text3);
		}
		else
		{
			string text4 = request.downloadHandler.text;
			callback?.Invoke(success: true, text4, null);
		}
		CurRequest = null;
	}

	private static string NormalizePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return string.Empty;
		}
		path = path.Trim('/', '\\');
		path = path.Replace('\\', '/');
		return path;
	}
}

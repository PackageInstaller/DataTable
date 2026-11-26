using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using BestHTTP;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CDNStrategy.ICDNSigner;
using LitJson;
using UnityEngine;

namespace Lens.Gameplay.Managers.CDNStrategy;

public class AwsKrStrategy : Singleton<AwsKrStrategy>, ICdnProvider
{
	private struct UploadInfo
	{
		public string uploadUrl;

		public string object_key;
	}

	private const string krRootCDNPath = "project-3/face/";

	private static Dictionary<string, UploadInfo> uploadQueue = new Dictionary<string, UploadInfo>();

	public string cdnType => "awsKr";

	public ICdnSigner cdnSigner => Singleton<SHA256Signer>.GetInstance();

	public void InitProvider()
	{
	}

	public void DownloadFromCdn(string keyPath, Action<byte[]> success, Action<string> failed)
	{
		string text = InfoManager.CdnUrl.TrimEnd('/');
		text = text.Substring(0, text.LastIndexOf('/'));
		text = text.Substring(0, text.LastIndexOf('/') + 1);
		string text2 = keyPath.Replace("contents/", "");
		string uriString = UrlComposer.Combine(text, text2);
		MJLog.LogImportant("这是cdn下载的路径{0}+++{1}", text, text2, ELogModule.Net);
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Get);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = CreateRequestFinishedCallback(success, failed);
		hTTPRequest.Send();
	}

	public void UploadToCdn(string uploadKey, byte[] data, Action<string> success, Action<string> failed)
	{
		RequestTmpUrlFromServer(data, uploadKey, success, failed);
	}

	public void RequestTmpUrlFromServer(byte[] data, string filename, Action<string> success = null, Action<string> failed = null)
	{
		string uriString = VersionClientUrlBuilder.Build(InfoManager.ApiUrl, "cdntoken");
		int num = data.Length;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"type\":\"aws\",");
		stringBuilder.Append("\"path\":\"project-3/face/\",");
		stringBuilder.Append("\"filename\":\"" + filename + "\",");
		stringBuilder.Append("\"contentType\":\"image/png\",");
		stringBuilder.Append($"\"fileSize\":\"{num}\"");
		stringBuilder.Append("}");
		uploadQueue.Add(filename, default);
		string text = stringBuilder.ToString();
		string value = cdnSigner.CreateSign(text, InfoManager.LaunchKey);
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post);
		hTTPRequest.AddHeader("client_sign", value);
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(text);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = RequestUrlFinishedCallback(data, filename, success, failed);
		hTTPRequest.Send();
	}

	private static OnRequestFinishedDelegate RequestUrlFinishedCallback(byte[] data, string filename, Action<string> success = null, Action<string> failed = null, string contentType = "")
	{
		return Callback;
		void Callback(HTTPRequest req, HTTPResponse resp)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					_OnRequestTmpUrlFromServerSuccess(resp.DataAsText, filename);
					DoUpload(data, filename, success, failed, contentType);
				}
				else
				{
					Debug.LogError($"{resp.StatusCode}-{resp.Message}");
					failed?.Invoke($"{resp.StatusCode}-{resp.Message}");
				}
				break;
			case HTTPRequestStates.Error:
				failed?.Invoke("Request Finished with Error! " + ((req.Exception != null) ? req.Exception.Message : "No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				failed?.Invoke("Request Aborted!");
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				failed?.Invoke("Connection Timed Out!");
				break;
			case HTTPRequestStates.TimedOut:
				failed?.Invoke("Processing the request Timed Out!");
				break;
			}
		}
	}

	private static void _OnRequestTmpUrlFromServerSuccess(string rsp, string filename)
	{
		GameTmpUrlResponse gameTmpUrlResponse = JsonMapper.ToObject<GameTmpUrlResponse>(rsp);
		if (gameTmpUrlResponse.code == 0)
		{
			GameUrlResponseData aws = gameTmpUrlResponse.data.aws;
			UploadInfo uploadInfo = uploadQueue.get_Item(filename);
			uploadInfo.uploadUrl = aws.upload_url;
			uploadInfo.object_key = aws.object_key;
		}
		else
		{
			_OnRequestTmpUrlFromServerFailed(rsp);
		}
	}

	private static void _OnRequestTmpUrlFromServerFailed(string rsp)
	{
		Debug.LogError("Request Failed. rsp=" + rsp);
	}

	private static void DoUpload(byte[] data, string filename, Action<string> success = null, Action<string> failed = null, string contentType = "")
	{
		UploadInfo uploadInfo = uploadQueue.get_Item(filename);
		string uploadUrl = uploadInfo.uploadUrl;
		string object_key = uploadInfo.object_key;
		if (uploadUrl == null)
		{
			failed?.Invoke("Upload Url is null");
			return;
		}
		try
		{
			string getKey = object_key;
			HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uploadUrl), HTTPMethods.Put);
			hTTPRequest.AddHeader("Content-Type", string.IsNullOrEmpty(contentType) ? "image/png" : contentType);
			hTTPRequest.RawData = data;
			hTTPRequest.Timeout = TimeSpan.FromSeconds(30.0);
			hTTPRequest.Callback = (HTTPRequest req, HTTPResponse resp) =>
			{
				switch (req.State)
				{
				case HTTPRequestStates.Finished:
					if (resp.IsSuccess)
					{
						success?.Invoke(getKey);
					}
					else
					{
						MJLog.LogError("Upload Failed: {0}-{1}", resp.StatusCode, resp.Message);
						failed?.Invoke($"{resp.StatusCode}-{resp.Message}");
					}
					break;
				case HTTPRequestStates.Error:
					failed?.Invoke("Upload Finished with Error! " + ((req.Exception != null) ? req.Exception.Message : "No Exception"));
					break;
				case HTTPRequestStates.Aborted:
					failed?.Invoke("Upload Aborted!");
					break;
				case HTTPRequestStates.ConnectionTimedOut:
					failed?.Invoke("Upload Connection Timed Out!");
					break;
				case HTTPRequestStates.TimedOut:
					failed?.Invoke("Upload Processing Timed Out!");
					break;
				}
			};
			hTTPRequest.Send();
			uploadQueue.Remove(filename);
		}
		catch (Exception ex)
		{
			Debug.LogError("DoUpload Exception: " + ex.Message);
			failed?.Invoke(ex.Message);
		}
	}

	private static OnRequestFinishedDelegate CreateRequestFinishedCallback(Action<byte[]> onSuccess = null, Action<string> onFailure = null)
	{
		return Callback;
		void Callback(HTTPRequest req, HTTPResponse resp)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					onSuccess?.Invoke(resp.Data);
				}
				else
				{
					MJLog.LogError("{0}-{1}", resp.StatusCode, resp.Message);
					onFailure?.Invoke($"{resp.StatusCode}-{resp.Message}");
				}
				break;
			case HTTPRequestStates.Error:
				onFailure?.Invoke("Request Finished with Error! " + ((req.Exception != null) ? req.Exception.Message : "No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				onFailure?.Invoke("Request Aborted!");
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				onFailure?.Invoke("Connection Timed Out!");
				break;
			case HTTPRequestStates.TimedOut:
				onFailure?.Invoke("Processing the request Timed Out!");
				break;
			}
		}
	}

	public void UploadToCdnByCustom(string uploadKey, byte[] data, Action<string> success, Action<string> failed, string fileName = "", string bucket = "", string contentType = "")
	{
		RequestTmpUrlFromServerByCustom(data, uploadKey, success, failed, fileName, bucket, contentType);
	}

	public void RequestTmpUrlFromServerByCustom(byte[] data, string path, Action<string> success = null, Action<string> failed = null, string fileName = "", string bucket = "", string contentType = "")
	{
		string uriString = VersionClientUrlBuilder.Build(InfoManager.ApiUrl, "cdntoken");
		int num = data.Length;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"type\":\"aws\",");
		stringBuilder.Append("\"path\":\"" + path + "\",");
		stringBuilder.Append("\"filename\":\"" + fileName + "\",");
		stringBuilder.Append("\"contentType\":\"" + contentType + "\",");
		stringBuilder.Append($"\"fileSize\":\"{num}\",");
		stringBuilder.Append("\"scene\":1");
		stringBuilder.Append("}");
		uploadQueue.Add(fileName, default);
		string text = stringBuilder.ToString();
		string value = cdnSigner.CreateSign(text, InfoManager.LaunchKey);
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post);
		hTTPRequest.AddHeader("client_sign", value);
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(text);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = RequestUrlFinishedCallback(data, fileName, success, failed, contentType);
		hTTPRequest.Send();
	}
}

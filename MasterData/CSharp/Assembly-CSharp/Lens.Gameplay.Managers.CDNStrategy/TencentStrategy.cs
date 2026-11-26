using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using BestHTTP;
using COSXML;
using COSXML.Auth;
using COSXML.CosException;
using COSXML.Model.Object;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CDNStrategy.ICDNSigner;
using LitJson;

namespace Lens.Gameplay.Managers.CDNStrategy;

public class TencentStrategy : Singleton<TencentStrategy>, ICdnProvider, ICancellableCdnProvider
{
	private struct uploadInfo
	{
		public byte[] data;

		public string key;

		public CancellationToken cancellationToken;

		public Action<string> succCb;

		public Action<string> failCb;
	}

	private const string rootCDNPath = "project-3/playerdata/";

	private static QCloudCredentialProvider cosCredentialProvider;

	private static CosXml cosXml;

	private static string appid = "1259416199";

	private static string region = "ap-shanghai";

	private static string bucketName = "p03-cdn-" + appid;

	private static string newBucketName = "";

	private static Action uploadFinishAction = () =>
	{
		List<uploadInfo> list = new List<uploadInfo>(uploadQueue);
		uploadQueue.Clear();
		foreach (uploadInfo item in list)
		{
			TransferUploadBytesAfterCheck(item.data, item.key, item.cancellationToken, item.succCb, item.failCb).Forget();
		}
	};

	private static List<uploadInfo> uploadQueue = new List<uploadInfo>();

	private static bool waitingToken = false;

	public string cdnType => "tencent";

	public ICdnSigner cdnSigner => Singleton<SHA256Signer>.GetInstance();

	public void InitProvider()
	{
		string secretId = InfoManager.SecretId;
		if (InfoManager.SecretKey == null || secretId == null)
		{
			RequestTmpTokenFromServer();
		}
	}

	public void DownloadFromCdn(string keyPath, Action<byte[]> success, Action<string> failed)
	{
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(UrlComposer.Combine(InfoManager.CdnUrl.Replace("/project-3", ""), keyPath)), HTTPMethods.Get);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = CreateRequestFinishedCallback(success, failed);
		if (hTTPRequest.Uri.AbsolutePath.IndexOf("/announcement/", StringComparison.OrdinalIgnoreCase) >= 0 && hTTPRequest.Uri.AbsolutePath.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
		{
			MJLog.LogImportant("[临时公告诊断][cdn.send][request:{0}][url:{1}]", hTTPRequest.GetHashCode(), hTTPRequest.Uri.GetLeftPart(UriPartial.Path), ELogModule.Announcement);
		}
		hTTPRequest.Send();
	}

	public void UploadToCdn(string uploadKey, byte[] data, Action<string> success, Action<string> failed)
	{
		UploadToCdn(uploadKey, data, CancellationToken.None, success, failed);
	}

	public void UploadToCdn(string uploadKey, byte[] data, CancellationToken cancellationToken, Action<string> success, Action<string> failed)
	{
		try
		{
			if (cancellationToken.IsCancellationRequested)
			{
				failed?.Invoke("Upload canceled.");
				return;
			}
			if (CheckSecretInfoBeforeUpload())
			{
				TransferUploadBytesAfterCheck(data, uploadKey, cancellationToken, success, failed).Forget();
				return;
			}
			uploadQueue.Add(new uploadInfo
			{
				data = data,
				key = uploadKey,
				cancellationToken = cancellationToken,
				succCb = success,
				failCb = failed
			});
			if (!waitingToken)
			{
				RequestTmpTokenFromServer();
			}
		}
		catch (CosClientException ex)
		{
			failed?.Invoke(ex.Message);
			MJLog.LogError(ex.ToString());
			long num = (long)TimeUtility.NowClient;
			string arg = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(num).ToString("yyyy-MM-dd HH:mm:ss");
			MJLog.LogError("cdn报错时间戳 {0} {1}", num, arg);
		}
		catch (CosServerException ex2)
		{
			MJLog.LogError(ex2.GetInfo());
			failed?.Invoke(ex2.errorCode);
		}
	}

	private void RequestTmpTokenFromServer()
	{
		waitingToken = true;
		string uriString = VersionClientUrlBuilder.Build(InfoManager.ApiUrl, "cdntoken");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"type\":\"" + cdnType + "\",");
		stringBuilder.Append("\"path\":\"project-3/playerdata/\"");
		stringBuilder.Append("}");
		string text = stringBuilder.ToString();
		string value = cdnSigner.CreateSign(text, InfoManager.LaunchKey);
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post);
		hTTPRequest.AddHeader("client_sign", value);
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(text);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = CreateRequestFinishedCallback(_OnRequestTmpTokenFromServerSuccess, _OnRequestTmpTokenFromServerFailed);
		hTTPRequest.Send();
	}

	private static void _OnRequestTmpTokenFromServerSuccess(string rsp, Action callBack = null, Action failed = null)
	{
		GameTmpTokenRespone gameTmpTokenRespone = JsonMapper.ToObject<GameTmpTokenRespone>(rsp);
		if (gameTmpTokenRespone.code == 0)
		{
			GameSecretInfoResponeData tc = gameTmpTokenRespone.data.tc;
			InfoManager.SetSecretId(tc.tmpSecretID);
			InfoManager.SetKeyTimeStamp(tc.expiredTime);
			InfoManager.SetSecretKey(tc.tmpSecretKey);
			InfoManager.SetToken(tc.sessionToken);
			appid = gameTmpTokenRespone.data.tc.appid;
			region = gameTmpTokenRespone.data.tc.region;
			bucketName = gameTmpTokenRespone.data.tc.bucket;
			InitCosXml();
			uploadFinishAction();
			callBack?.Invoke();
		}
		else
		{
			_OnRequestTmpTokenFromServerFailed(rsp);
		}
		waitingToken = false;
	}

	private static void _OnRequestTmpTokenFromServerFailed(string rsp)
	{
		MJLog.LogError("Request Failed. rsp={0}", rsp);
		waitingToken = false;
	}

	private static void InitCosXml()
	{
		string secretId = InfoManager.SecretId;
		string secretKey = InfoManager.SecretKey;
		string token = InfoManager.Token;
		long keyTimeStamp = InfoManager.KeyTimeStamp;
		CosXmlConfig config = new CosXmlConfig.Builder().IsHttps(isHttps: true).SetRegion(region).SetAppid(appid)
			.SetDebugLog(isDebug: true)
			.Build();
		cosCredentialProvider = new DefaultSessionQCloudCredentialProvider(secretId, secretKey, keyTimeStamp, token);
		cosXml = new CosXmlServer(config, cosCredentialProvider);
	}

	private static OnRequestFinishedDelegate CreateRequestFinishedCallback(Action<string, Action, Action> onSuccess = null, Action<string> onFailure = null, Action afterSuceess = null, Action afterFailed = null)
	{
		return Callback;
		void Callback(HTTPRequest req, HTTPResponse resp)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					onSuccess?.Invoke(resp.DataAsText, afterSuceess, afterFailed);
				}
				else
				{
					onFailure?.Invoke($"{resp.StatusCode}-{resp.Message}");
					afterFailed?.Invoke();
				}
				break;
			case HTTPRequestStates.Error:
				onFailure?.Invoke("Request Finished with Error! " + ((req.Exception != null) ? req.Exception.Message : "No Exception"));
				afterFailed?.Invoke();
				break;
			case HTTPRequestStates.Aborted:
				onFailure?.Invoke("Request Aborted!");
				afterFailed?.Invoke();
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				onFailure?.Invoke("Connection Timed Out!");
				afterFailed?.Invoke();
				break;
			case HTTPRequestStates.TimedOut:
				onFailure?.Invoke("Processing the request Timed Out!");
				afterFailed?.Invoke();
				break;
			}
		}
	}

	private static OnRequestFinishedDelegate CreateRequestFinishedCallback(Action<byte[]> onSuccess = null, Action<string> onFailure = null)
	{
		return Callback;
		void Callback(HTTPRequest req, HTTPResponse resp)
		{
			if (req.Uri.AbsolutePath.IndexOf("/announcement/", StringComparison.OrdinalIgnoreCase) >= 0 && req.Uri.AbsolutePath.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
			{
				byte[] array = resp?.Data;
				MJLog.LogImportant("[临时公告诊断][cdn.callback][request:{0}][url:{1}][state:{2}][http:{3}][正文头:{4}]", req.GetHashCode(), req.CurrentUri.GetLeftPart(UriPartial.Path), req.State, resp?.StatusCode ?? 0, (array == null || array.Length == 0) ? "<empty>" : BitConverter.ToString(array, 0, Math.Min(3, array.Length)), ELogModule.Announcement);
			}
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

	private static bool CheckSecretInfoBeforeUpload()
	{
		long num = (long)TimeUtility.NowClient;
		if (InfoManager.SecretId == null || InfoManager.SecretKey == null || (InfoManager.KeyTimeStamp > 0 && InfoManager.KeyTimeStamp <= num))
		{
			return false;
		}
		return true;
	}

	private static async UniTaskVoid TransferUploadBytesAfterCheck(byte[] data, string uploadKey, CancellationToken cancellationToken, Action<string> success = null, Action<string> failed = null)
	{
		string bucket = bucketName;
		string cosPath = uploadKey;
		CancellationTokenRegistration cancellationRegistration = default;
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			PutObjectRequest putObjectRequest = new PutObjectRequest(bucket, cosPath, data);
			if (cancellationToken.CanBeCanceled)
			{
				cancellationRegistration = cancellationToken.Register(() =>
				{
					try
					{
						cosXml.Cancel(putObjectRequest);
					}
					catch (Exception ex4)
					{
						MJLog.LogError("Tencent COS cancel failed, key={0}, error={1}", cosPath, ex4.Message);
					}
				});
			}
			cancellationToken.ThrowIfCancellationRequested();
			PutObjectResult result = null;
			await UniTask.RunOnThreadPool(() =>
			{
				result = cosXml.PutObject(putObjectRequest);
			});
			cancellationToken.ThrowIfCancellationRequested();
			success?.Invoke(result.Key);
			result.responseHeaders.GetValueOrDefault("x-cos-request-id").get_Item(0);
		}
		catch (CosClientException ex)
		{
			failed?.Invoke(cancellationToken.IsCancellationRequested ? "Upload canceled." : ex.Message);
			MJLog.LogError(ex.ToString());
			long num = (long)TimeUtility.NowClient;
			string arg = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(num).ToString("yyyy-MM-dd HH:mm:ss");
			MJLog.LogError("cdn报错时间戳 {0} {1}", num, arg);
		}
		catch (CosServerException ex2)
		{
			MJLog.LogError(ex2.GetInfo());
			failed?.Invoke(cancellationToken.IsCancellationRequested ? "Upload canceled." : ex2.errorCode);
		}
		catch (OperationCanceledException)
		{
			failed?.Invoke("Upload canceled.");
		}
		catch (Exception arg2) when (cancellationToken.IsCancellationRequested)
		{
			MJLog.LogError("Tencent COS upload failed, key={0}, error={1}", cosPath, arg2);
			failed?.Invoke("Upload canceled.");
		}
		finally
		{
			cancellationRegistration.Dispose();
		}
	}

	private static async void TransferUploadBytesAfterCheckByCustom(byte[] data, string uploadKey, Action<string> success = null, Action<string> failed = null, string fileName = "", string bucket = "", string contentType = "")
	{
		string cosPath = uploadKey + fileName;
		try
		{
			PutObjectRequest putObjectRequest = new PutObjectRequest(bucket, cosPath, data);
			PutObjectResult result = null;
			await UniTask.RunOnThreadPool(() =>
			{
				result = cosXml.PutObject(putObjectRequest);
			});
			success?.Invoke("https://" + bucket + ".cos." + region + ".myqcloud.com/" + cosPath);
			result.responseHeaders.GetValueOrDefault("x-cos-request-id").get_Item(0);
		}
		catch (CosClientException ex)
		{
			failed?.Invoke(ex.Message);
			MJLog.LogError(ex.ToString());
			long num = (long)TimeUtility.NowClient;
			string arg = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(num).ToString("yyyy-MM-dd HH:mm:ss");
			MJLog.LogError("cdn报错时间戳 {0} {1}", num, arg);
		}
		catch (CosServerException ex2)
		{
			MJLog.LogError(ex2.GetInfo());
			failed?.Invoke(ex2.errorCode);
		}
	}

	public void UploadToCdnByCustom(string uploadKey, byte[] data, Action<string> success, Action<string> failed, string fileName = "", string bucket = "", string contentType = "")
	{
		RequestCsutomTokenFromServer(uploadKey, data, success, failed, fileName);
	}

	private void RequestCsutomTokenFromServer(string path, byte[] data, Action<string> success, Action<string> failed, string fileName = "")
	{
		waitingToken = true;
		string uriString = VersionClientUrlBuilder.Build(InfoManager.ApiUrl, "cdntoken");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"type\":\"" + cdnType + "\",");
		stringBuilder.Append("\"path\":\"" + path + "\",");
		stringBuilder.Append("\"scene\":1");
		stringBuilder.Append("}");
		string text = stringBuilder.ToString();
		string value = cdnSigner.CreateSign(text, InfoManager.LaunchKey);
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post);
		hTTPRequest.AddHeader("client_sign", value);
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(text);
		hTTPRequest.Timeout = TimeSpan.FromSeconds(5.0);
		hTTPRequest.Callback = CreateRequestFinishedCallback(_OnRequestCustomTokenFromServerSuccess, _OnRequestTmpTokenFromServerFailed, () =>
		{
			TransferUploadBytesAfterCheckByCustom(data, path, success, failed, fileName, newBucketName);
		}, () =>
		{
			failed("");
		});
		hTTPRequest.Send();
	}

	private static void _OnRequestCustomTokenFromServerSuccess(string rsp, Action callBack = null, Action failed = null)
	{
		CdnTokenResponse cdnTokenResponse = JsonMapper.ToObject<CdnTokenResponse>(rsp);
		if (cdnTokenResponse.code == 0)
		{
			TencentSts tc = cdnTokenResponse.data.tc;
			InfoManager.SetSecretId(tc.tmpSecretID);
			InfoManager.SetKeyTimeStamp(tc.expiredTime);
			InfoManager.SetSecretKey(tc.tmpSecretKey);
			InfoManager.SetToken(tc.sessionToken);
			appid = cdnTokenResponse.data.tc.appid;
			region = cdnTokenResponse.data.tc.region;
			newBucketName = cdnTokenResponse.data.tc.bucket;
			InitCosXml();
			callBack?.Invoke();
		}
		else
		{
			_OnRequestTmpTokenFromServerFailed(rsp);
			failed?.Invoke();
		}
		waitingToken = false;
	}
}

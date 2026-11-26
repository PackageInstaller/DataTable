using System;
using System.Net;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using COSXML;
using COSXML.Auth;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CDNStrategy;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class CDNManager : Singleton<CDNManager>
{
	private static QCloudCredentialProvider cosCredentialProvider;

	private static CosXml cosXml;

	private static string appid = "1259416199";

	private static string region = "ap-shanghai";

	private static string bucketName = "p03-cdn-" + appid;

	private const string rootCDNPath = "project-3/playerdata/";

	public static Action sendAction;

	public static Action sucessAction;

	public static Action failedAction;

	private static ICdnProvider cdnProvider;

	private static bool s_cdnDomainLogged;

	public static Action uploadFinishAction = null;

	public static ICdnProvider CreateCdnProvider(string cdnType)
	{
		if (!(cdnType == "tencent"))
		{
			if (cdnType == "awsKr")
			{
				return Singleton<AwsKrStrategy>.GetInstance();
			}
			return null;
		}
		return Singleton<TencentStrategy>.GetInstance();
	}

	public override void Ctor()
	{
		base.Ctor();
	}

	public void Initialize()
	{
		base.Initialize();
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		cdnProvider = CreateCdnProvider("tencent");
		cdnProvider.InitProvider();
		LogCdnDomainOnce();
	}

	private static void LogCdnDomainOnce()
	{
		if (!s_cdnDomainLogged)
		{
			s_cdnDomainLogged = true;
			string arg = (string.IsNullOrEmpty(InfoManager.CdnUrl) ? "<empty>" : InfoManager.CdnUrl);
			string arg2 = ((InfoManager.StandbyCdnUrl == null || InfoManager.StandbyCdnUrl.Count == 0) ? "<empty>" : string.Join(",", InfoManager.StandbyCdnUrl));
			MJLog.LogImportant("[CDN] 首次连接CDN, provider={0}, cdnUrl={1}, standbyCdnUrl={2}", (cdnProvider != null) ? cdnProvider.cdnType : "<null>", arg, arg2, ELogModule.Net);
		}
	}

	public static void DownLoadFromCdn(string keyPath, Action<byte[]> success, Action<string> failed)
	{
		cdnProvider.DownloadFromCdn(keyPath, success, failed);
	}

	public static void TransferUploadBytes(byte[] data, string uploadKey, Action<string> success = null, Action<string> failed = null)
	{
		cdnProvider.UploadToCdn(uploadKey, data, success, failed);
	}

	public static void TransferUploadBytesWithCancellation(byte[] data, string uploadKey, CancellationToken cancellationToken, Action<string> success = null, Action<string> failed = null)
	{
		if (cdnProvider is ICancellableCdnProvider cancellableCdnProvider)
		{
			cancellableCdnProvider.UploadToCdn(uploadKey, data, cancellationToken, success, failed);
		}
		else
		{
			cdnProvider.UploadToCdn(uploadKey, data, success, failed);
		}
	}

	public static void TransferUploadBytesCustom(byte[] data, string uploadKey, Action<string> success = null, Action<string> failed = null, string filename = "", string bucket = "", string contentType = "")
	{
		cdnProvider.UploadToCdnByCustom(uploadKey, data, success, failed, filename, bucket, contentType);
	}

	public static void GetObject(string keyPath, Action<byte[]> success = null, Action<string> failed = null)
	{
		DownLoadFromCdn(keyPath, success, failed);
	}

	public static void DownloadToTex(string keyPath, Action<Texture2D> success = null, Action<string> failed = null)
	{
		GetObject(keyPath, (byte[] content) =>
		{
			Texture2D texture2D = AssetManager.Instance.NewTexture2D("CDN", 0, 0, TextureFormat.RGBA32, mipChain: false, linear: true);
			texture2D.name = "CDNManager.cs";
			texture2D.LoadImage(content, markNonReadable: true);
			success?.Invoke(texture2D);
		}, failed);
	}

	public static void AddSendAction(Action action)
	{
		sendAction = action;
	}

	public static void AddSuccessAction(Action action)
	{
		sucessAction = action;
	}

	public static void AddFailedAction(Action action)
	{
		failedAction = action;
	}

	public static void RequestTmpTokenFromServer()
	{
		MJLog.LogError("CDN Deprecated method");
	}

	public static void InitCosXml()
	{
		MJLog.LogError("CDN Deprecated method");
	}
}

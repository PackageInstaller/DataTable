#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.IO;
using CSnap.Core;
using UnityEngine;
using ZXing;
using ZXing.Common;

namespace CSnap.Client;

public class ShareManager : MonoSingleton<ShareManager>
{
	public const ulong SaveImgSucceedId = 2304uL;

	public const ulong SaveImgFailedId = 2305uL;

	public const ulong ShareSucceedId = 2306uL;

	public const ulong ShareCanceledId = 2307uL;

	public const ulong ShareFailedId = 2308uL;

	public const ulong ShareFailedAppNotInstalledId = 2309uL;

	private Texture2D _shareQRCodeTexture;

	private static string _shareDirectoryPath;

	private static string _shareTempImgPath;

	private Queue<bool> _iosSaveImgCallbackQueue = new Queue<bool>();

	public Texture2D ShareQRCodeTexture
	{
		get
		{
			if (_shareQRCodeTexture == null)
			{
				GenerateQRCodeTexture();
			}
			return _shareQRCodeTexture;
		}
	}

	private void GenerateQRCodeTexture()
	{
		if (!(_shareQRCodeTexture != null))
		{
			Color32[] pixels = new BarcodeWriter
			{
				Format = BarcodeFormat.QR_CODE,
				Options = new EncodingOptions
				{
					Width = 256,
					Height = 256,
					Margin = 0
				}
			}.Write("https://gffc.hecategames.com/sea/");
			_shareQRCodeTexture = new Texture2D(256, 256);
			_shareQRCodeTexture.SetPixels32(pixels);
			_shareQRCodeTexture.Apply();
		}
	}

	private void CleanUpQRCodeTexture()
	{
		if (!(_shareQRCodeTexture == null))
		{
			UnityEngine.Object.DestroyImmediate(_shareQRCodeTexture);
			_shareQRCodeTexture = null;
		}
	}

	protected override void Init()
	{
		MonoSingleton<OverseaShareSDKManager>.Instance.AddListener(OnOverseaShareDone);
		_shareDirectoryPath = Path.Combine(Application.persistentDataPath, "Share");
		_shareTempImgPath = Path.Combine(_shareDirectoryPath, "tempShareImgResult.png");
	}

	public static void OpenSharePanel(ShareDataAnalyticsType shareDataAnalyticsType, string contentId)
	{
		SharePanelData sharePanelData = GenericPool<SharePanelData>.Get();
		sharePanelData.ShareType = shareDataAnalyticsType;
		sharePanelData.ContentId = contentId;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SharePanelController", sharePanelData);
		GenericPool<SharePanelData>.Release(sharePanelData);
	}

	public static void OnSharePanelClosed(ShareDataAnalyticsType shareDataAnalyticsType, string contentId, bool saved, bool shareSucceed, int socialMediaId)
	{
	}

	public static void SavePNGToMediaStore(Texture2D texture)
	{
		byte[] bytes = texture.EncodeToPNG();
		string saveName = "Share_" + DateTime.Now.Ticks;
		MonoSingleton<PermissionManager>.Instance.RequestExternalWritePermission((bool e) =>
		{
			if (e)
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.blackt.share.Utils"))
				{
					using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					using AndroidJavaObject androidJavaObject = androidJavaClass2.GetStatic<AndroidJavaObject>("currentActivity");
					androidJavaClass.CallStatic<bool>("SavePNGToMediaStore", new object[3] { androidJavaObject, saveName, bytes });
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2304uL);
					return;
				}
			}
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2305uL);
		});
		if (0 != 0)
		{
			FallbackSavePng(saveName, bytes);
		}
	}

	private static void FallbackSavePng(string saveName, byte[] bytes)
	{
		bool flag = false;
		try
		{
			if (!Directory.Exists(_shareDirectoryPath))
			{
				Directory.CreateDirectory(_shareDirectoryPath);
			}
			string path = saveName + ".png";
			File.WriteAllBytes(Path.Combine(_shareDirectoryPath, path), bytes);
			flag = true;
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error(ex.ToString());
		}
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips((ulong)(flag ? 2304 : 2305));
	}

	private static string SaveTempImg(byte[] bytes)
	{
		if (!Directory.Exists(_shareDirectoryPath))
		{
			Directory.CreateDirectory(_shareDirectoryPath);
		}
		File.WriteAllBytes(_shareTempImgPath, bytes);
		return _shareTempImgPath;
	}

	private void OnSaveImgSucceed(string dummy)
	{
		_iosSaveImgCallbackQueue.Enqueue(true);
	}

	private void OnSaveImgFailed(string dummy)
	{
		_iosSaveImgCallbackQueue.Enqueue(false);
	}

	private void Update()
	{
		bool flag = default;
		while (_iosSaveImgCallbackQueue.TryDequeue(ref flag))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips((ulong)(flag ? 2304 : 2305));
			if (File.Exists(_shareTempImgPath))
			{
				File.Delete(_shareTempImgPath);
			}
		}
	}

	private void OnOverseaShareDone(string result)
	{
		if (result == "1")
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2306uL);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2308uL);
		}
	}

	private string SaveTempLocalTexture(Texture2D texture)
	{
		string text = Path.Combine(Application.persistentDataPath, "tempShareImg.jpg");
		byte[] bytes = texture.EncodeToJPG();
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		File.WriteAllBytes(text, bytes);
		return text;
	}

	public void Share(int socialMediaId, string path)
	{
		if (SocialMediaUtils.CheckPackageInstalled(socialMediaId))
		{
			SocialMediaUtils.OpenSkipOtherAppPopupWindow(socialMediaId, (bool skip, string s, string arg3) =>
			{
				if (!skip)
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2307uL);
				}
				else
				{
					switch (socialMediaId)
					{
					case 5:
						MonoSingleton<OverseaShareSDKManager>.Instance.ShareImgToFB(path);
						Signals.Get<ShareSucceedSignal>().Dispatch(socialMediaId);
						break;
					case 4:
						MonoSingleton<OverseaShareSDKManager>.Instance.ShareImgToIG(path);
						Signals.Get<ShareSucceedSignal>().Dispatch(socialMediaId);
						break;
					case 6:
						MonoSingleton<OverseaShareSDKManager>.Instance.ShareImgToLine(path);
						Signals.Get<ShareSucceedSignal>().Dispatch(socialMediaId);
						break;
					default:
						MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2308uL);
						break;
					}
				}
			});
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2309uL);
		}
	}

	public void Share(int socialMediaId, Texture2D texture)
	{
		string path = SaveTempLocalTexture(texture);
		Share(socialMediaId, path);
	}

	protected override void Dispose()
	{
		CleanUpQRCodeTexture();
	}

	public void OnExitLobby()
	{
		Dispose();
	}
}

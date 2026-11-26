using System;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Networking;

namespace Lens.Gameplay.UI.WebView;

public static class WebViewImageUtil
{
	public static void SaveImgFromUrlAsync(string url)
	{
		UniTask.Void(async () =>
		{
			await SaveImgFromUrlInternalAsync(url);
		});
	}

	public static string BuildPhotoTempSavePath()
	{
		string text = Path.Combine(Application.persistentDataPath, "PHOTO_TEMP");
		Directory.CreateDirectory(text);
		return Path.Combine(text, $"photo_{DateTime.Now:yyMMddHHmmss}.png");
	}

	private static byte[] ReencodeWithoutMetadata(byte[] sourceBytes)
	{
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("webViewSaveImgReencode", 0, 0, TextureFormat.RGBA32, mipChain: false, linear: true);
		try
		{
			if (!texture2D.LoadImage(sourceBytes))
			{
				return sourceBytes;
			}
			byte[] array = texture2D.EncodeToPNG();
			if (array == null || array.Length == 0)
			{
				return sourceBytes;
			}
			return array;
		}
		finally
		{
			AssetManager.Instance.DestroyNewAsset(texture2D);
		}
	}

	private static async UniTask SaveImgFromUrlInternalAsync(string url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return;
		}
		UnityWebRequest request = UnityWebRequest.Get(url);
		await request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			byte[] data = request.downloadHandler.data;
			if (data != null && data.Length != 0)
			{
				data = ReencodeWithoutMetadata(data);
				string filePath = BuildPhotoTempSavePath();
				PhotoManager.SaveTexture2DBytesToGallery(data, filePath, (bool success, string galleryPath) =>
				{
				});
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class PhotoManager : Singleton<PhotoManager>
{
	private static Dictionary<string, Texture2D> photoCache = new Dictionary<string, Texture2D>();

	private static Dictionary<string, int> photoRefCount = new Dictionary<string, int>();

	private static readonly Dictionary<string, string> _defaultTexturePaths = new Dictionary<string, string>
	{
		["head1"] = "UI/Texture/Mod/default_{0}head1.png",
		["head2"] = "UI/Texture/Mod/default_{0}head2.png",
		["head3"] = "UI/Texture/Mod/default_{0}head3.png",
		["head4"] = "UI/Texture/Mod/default_{0}head4.png",
		["head5"] = "UI/Texture/Mod/default_{0}head5.png",
		["head6"] = "UI/Texture/Mod/default_{0}head6.png",
		["head7"] = "UI/Texture/Mod/default_{0}head7.png"
	};

	private static int loadNum = 1;

	public void LoadHeadTex(string name, Action<Texture2D> callback = null, string customPath = null, string cdnPath = null, PlayerBasicInfo playerBaseInfo = null)
	{
		if (string.IsNullOrEmpty(name))
		{
			callback?.Invoke(null);
			return;
		}
		if (_defaultTexturePaths.ContainsKey(name))
		{
			LoadDefaultTextureByType(name, callback, playerBaseInfo);
			return;
		}
		string headTexFilePath = GetHeadTexFilePath(name, customPath);
		if (AppConfigManager.IsCloudGame)
		{
			if (TryGetCacheTexture(headTexFilePath, out var tex))
			{
				callback?.Invoke(tex);
				return;
			}
		}
		else if (File.Exists(headTexFilePath))
		{
			GetTexture2DByPath(headTexFilePath, callback);
			return;
		}
		DownloadHeadTexure(name, callback, cdnPath, headTexFilePath);
	}

	public void LoadDefaultTextureByType(string typeIdentifier, Action<Texture2D> callback = null, PlayerBasicInfo playerBaseInfo = null)
	{
		if (callback == null)
		{
			return;
		}
		string text = (_defaultTexturePaths.ContainsKey(typeIdentifier) ? _defaultTexturePaths.get_Item(typeIdentifier) : null);
		if (text != null)
		{
			uint sex = (uint)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
			if (playerBaseInfo != null)
			{
				sex = playerBaseInfo.sex;
			}
			string arg = ((sex == 1) ? "male" : "female");
			text = string.Format(text, arg);
			GetTexutre2DFromRes(text, callback);
		}
		else
		{
			MJLog.LogError("默认图片不存在,type = {0}", typeIdentifier);
			callback?.Invoke(null);
		}
	}

	public void LoadDefaultTextureBySex(string typeIdentifier, Action<Texture2D> callback = null, uint sex = 1u)
	{
		if (callback != null)
		{
			string text = (_defaultTexturePaths.ContainsKey(typeIdentifier) ? _defaultTexturePaths.get_Item(typeIdentifier) : null);
			if (text != null)
			{
				string arg = ((sex == 1) ? "male" : "female");
				text = string.Format(text, arg);
				GetTexutre2DFromRes(text, callback);
			}
			else
			{
				MJLog.LogError("默认图片不存在,type = {0}", typeIdentifier);
				callback?.Invoke(null);
			}
		}
	}

	public string GetHeadTexFilePath(string name, string customPath)
	{
		string arg = "";
		string[] array = name.Split('_');
		if (array.Length >= 2 && array[1] != null)
		{
			customPath = customPath ?? (Application.persistentDataPath + "/photo/head/");
			arg = customPath + array[1];
		}
		return string.Format("%s/%s.png", arg, name);
	}

	public void DownloadHeadTexure(string name, Action<Texture2D> callback = null, string cdnPath = null, string savePath = null)
	{
		if (_defaultTexturePaths.ContainsKey(name))
		{
			MJLog.LogError("尝试下载默认图片，这不应该发生, type = {0}", name);
			callback?.Invoke(null);
		}
		else
		{
			loadNum = 1;
			GetScreenShotHead(name, callback, cdnPath, savePath);
		}
	}

	private void DownloadSuccCallback(Texture2D tex, Action<Texture2D> callback = null, string savePath = null)
	{
		if (!string.IsNullOrEmpty(savePath))
		{
			SaveTexture2DByPath(savePath, tex);
		}
		callback?.Invoke(tex);
	}

	private void DownloadFailCallback(string errorKey, Action<Texture2D> callback = null, string url = null, string cdnPath = null, string savePath = null)
	{
		if (loadNum <= 3)
		{
			loadNum++;
			GetScreenShotHead(url, callback, cdnPath, savePath);
		}
		else
		{
			MJLog.LogError("{0} download fail: {1}", url, errorKey);
			callback?.Invoke(null);
		}
	}

	public void GetScreenShotHead(string url, Action<Texture2D> callback = null, string cdnPath = null, string savePath = null)
	{
		cdnPath = cdnPath ?? "project-3/playerdata/face/";
		url = url ?? "";
		if (url.IndexOf(cdnPath) < 0)
		{
			url = cdnPath + url;
		}
		CDNManager.DownloadToTex(url, (Texture2D tex) =>
		{
			DownloadSuccCallback(tex, callback, savePath);
		}, (string key) =>
		{
			DownloadFailCallback(key, callback, url, cdnPath, savePath);
		});
	}

	public static void GetTexture2DByPath(string imgPath, Action<Texture2D> callback = null, bool linear = true)
	{
		if (photoRefCount.ContainsKey(imgPath))
		{
			photoRefCount.get_Item(imgPath)++;
		}
		else
		{
			photoRefCount.set_Item(imgPath, 1);
		}
		if (photoCache.TryGetValue(imgPath, out var value))
		{
			callback(value);
			return;
		}
		if (!File.Exists(imgPath))
		{
			MJLog.LogError("[PhotoManager] photo path not found: {0}", imgPath);
			photoRefCount.get_Item(imgPath)--;
			callback?.Invoke(null);
		}
		byte[] array;
		using (FileStream fileStream = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
		{
			int num = (int)fileStream.Length;
			array = new byte[num];
			fileStream.Read(array, 0, num);
			fileStream.Close();
		}
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("photoMgrGetTexByPath" + imgPath, 0, 0, TextureFormat.RGBA32, mipChain: false, linear);
		texture2D.name = "PhotoManager_cs-GetByPath-" + imgPath;
		texture2D.LoadImage(array);
		photoCache.set_Item(imgPath, texture2D);
		callback?.Invoke(texture2D);
	}

	public static void GetTexutre2DFromRes(string imgPath, Action<Texture2D> callback = null)
	{
		if (photoRefCount.ContainsKey(imgPath))
		{
			photoRefCount.get_Item(imgPath)++;
		}
		else
		{
			photoRefCount.set_Item(imgPath, 1);
		}
		if (photoCache.TryGetValue(imgPath, out var value))
		{
			callback(value);
			return;
		}
		LoadPriority priority = AssetLoadPriority.GetPriority("UI_Page_NonConfig");
		AssetManager.Instance.LoadAssetAsync<Texture>(imgPath, EAssetOperationModule.UI, (AssetOperation obj) =>
		{
			if (obj.Success)
			{
				if (photoCache.TryGetValue(imgPath, out var value2))
				{
					callback?.Invoke(value2);
					obj.Dispose();
				}
				else
				{
					Texture2D asset = obj.GetAsset<Texture2D>();
					Texture2D texture2D = AssetManager.Instance.NewTexture2D("photoMgrGetTexByRes" + imgPath, asset.width, asset.height, asset.format, mipChain: false, linear: true);
					texture2D.name = "PhotoManager_cs-GetByRes-" + imgPath;
					Graphics.CopyTexture(asset, texture2D);
					photoCache.set_Item(imgPath, texture2D);
					callback?.Invoke(texture2D);
					obj.Dispose();
				}
			}
			else
			{
				if (photoRefCount.ContainsKey(imgPath))
				{
					photoRefCount.get_Item(imgPath)--;
				}
				if (photoRefCount.get_Item(imgPath) <= 0)
				{
					photoRefCount.Remove(imgPath);
				}
				obj.Dispose();
				callback?.Invoke(null);
			}
		}, priority);
	}

	public static void ReleaseTexture(Texture2D texture)
	{
		string text = null;
		foreach (KeyValuePair<string, Texture2D> item in photoCache)
		{
			if (item.Value == texture)
			{
				text = item.Key;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text) && photoRefCount.ContainsKey(text))
		{
			photoRefCount.get_Item(text)--;
			if (photoRefCount.get_Item(text) <= 0 && !AppConfigManager.IsCloudGame)
			{
				photoRefCount.Remove(text);
				photoCache.Remove(text);
				AssetManager.Instance.DestroyNewAsset(texture);
			}
		}
		else
		{
			AssetManager.Instance.DestroyNewAsset(texture);
		}
	}

	public static void SaveResTextureToFile(string imgPath, string filePath)
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<Texture2D>(imgPath, EAssetOperationModule.UI);
		Texture2D asset = assetOperation.GetAsset<Texture2D>();
		SaveTexture2DByPath(filePath, asset);
		assetOperation.Dispose();
	}

	private static Texture2D ReadableTexture(Texture2D source, bool linear = true)
	{
		RenderTexture rt = ((!linear) ? RTManager.GetBySize(source.width, source.height, "PhotoManager") : RTManager.GetBySize(source.width, source.height, "PhotoManager", temp: true, 0, RenderTextureFormat.Default, ColorSpace.Linear));
		Graphics.Blit(source, rt);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = rt;
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("photoMgrReadable", rt.width, rt.height, TextureFormat.RGBA32, mipChain: false, linear);
		texture2D.name = "PhotoManager_cs-Readable";
		texture2D.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		RTManager.Release(ref rt);
		return texture2D;
	}

	public static void SaveTexture2DByPath(string filePath, Texture2D t2d, bool linear = true)
	{
		if (AppConfigManager.IsCloudGame)
		{
			CaCheTexture2DByKey(filePath, t2d);
			return;
		}
		string directoryName = Path.GetDirectoryName(filePath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		Texture2D texture2D = null;
		if (!t2d.isReadable)
		{
			texture2D = ReadableTexture(t2d, linear);
			t2d = texture2D;
		}
		if (File.Exists(filePath))
		{
			File.Delete(filePath);
		}
		byte[] array = t2d.EncodeToPNG();
		using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
		{
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
		}
		if (texture2D != null)
		{
			AssetManager.Instance.DestroyNewAsset(texture2D);
		}
	}

	public static void SaveImageBytesByPath(string filePath, byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0 || string.IsNullOrEmpty(filePath))
		{
			return;
		}
		if (AppConfigManager.IsCloudGame)
		{
			if (!photoCache.ContainsKey(filePath))
			{
				Texture2D texture2D = AssetManager.Instance.NewTexture2D("photoMgrSaveBytesByPath" + filePath, 0, 0, TextureFormat.RGBA32, mipChain: false, linear: true);
				texture2D.name = "PhotoManager_cs-SaveBytesByPath-" + filePath;
				if (!texture2D.LoadImage(bytes))
				{
					AssetManager.Instance.DestroyNewAsset(texture2D);
				}
				else
				{
					CaCheTexture2DByKey(filePath, texture2D);
				}
			}
			return;
		}
		string directoryName = Path.GetDirectoryName(filePath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using FileStream fileStream = new FileStream(filePath, FileMode.Create);
		fileStream.Write(bytes, 0, bytes.Length);
	}

	public static void CaCheTexture2DByKey(string key, Texture2D tex)
	{
		if (!(tex == null) && !string.IsNullOrEmpty(key) && !photoCache.ContainsKey(key))
		{
			photoCache.set_Item(key, tex);
			photoRefCount.set_Item(key, 1);
		}
	}

	public static bool TryGetCacheTexture(string key, out Texture2D tex)
	{
		if (photoCache.TryGetValue(key, out tex) && tex != null)
		{
			photoRefCount.get_Item(key)++;
			return true;
		}
		tex = null;
		return false;
	}

	public static void DeleteFile(string imgPath)
	{
		if (File.Exists(imgPath))
		{
			File.Delete(imgPath);
		}
	}

	public static Texture2D CaptureScreenByRT()
	{
		Camera mainCamera = CameraManager.mainCamera;
		Rect source = new Rect(0f, 0f, Screen.width, Screen.height);
		RenderTexture rt = (mainCamera.targetTexture = RTManager.GetBySize((int)source.width, (int)source.height, "PhotoManager-CaptureScreenByRT", temp: true, 24));
		mainCamera.Render();
		RenderTexture.active = rt;
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("photoMgrScreenShot", (int)source.width, (int)source.height, TextureFormat.ARGB32, mipChain: false, linear: true);
		texture2D.name = "PhotoManager_cs-Capture";
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		RTManager.Release(ref rt);
		mainCamera.targetTexture = null;
		return texture2D;
	}

	public static void SaveTexture2DToGallery(Texture2D texture, string filePath, NativeGallery.MediaSaveCallback callback = null)
	{
		SaveTexture2DBytesToGallery(texture.EncodeToPNG(), filePath, callback);
	}

	public static void ClearPhotoTempDir(string dirPath)
	{
		try
		{
			if (!string.IsNullOrEmpty(dirPath))
			{
				if (Directory.Exists(dirPath))
				{
					Directory.Delete(dirPath, recursive: true);
				}
				Directory.CreateDirectory(dirPath);
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
	}

	public static bool SaveTexture2DToLocalJpg(Texture2D texture, string filePath, int quality = 90)
	{
		try
		{
			return SaveImageBytes2Local(texture.EncodeToJPG(Mathf.Clamp(quality, 1, 100)), filePath);
		}
		catch (Exception ex)
		{
			MJLog.LogError("SaveTexture2DToLocalJpg failed: {0}", ex.ToString());
			return false;
		}
	}

	public static bool SaveImageBytes2Local(byte[] bytes, string filePath)
	{
		try
		{
			ClearPhotoTempDir(Path.GetDirectoryName(filePath));
			File.WriteAllBytes(filePath, bytes);
			return true;
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
			return false;
		}
	}

	public static void SaveTexture2DBytesToGallery(byte[] bytes, string filePath, NativeGallery.MediaSaveCallback callback = null)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
		folderPath = Path.Combine(folderPath, "LSXY_PHOTO");
		string fileName = Path.GetFileName(filePath);
		string path = Path.Combine(folderPath, fileName);
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			File.WriteAllBytes(path, bytes);
			callback?.Invoke(success: true, path);
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
			callback?.Invoke(success: false, path);
		}
	}

	public static void SaveVideoToGallery(string existingMediaPath, string fileName, NativeGallery.MediaSaveCallback callback = null)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
		folderPath = Path.Combine(folderPath, "LSXY_VIDEOS");
		string extension = Path.GetExtension(existingMediaPath);
		string text = Path.Combine(folderPath, fileName + extension);
		try
		{
			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}
			File.Copy(existingMediaPath, text, overwrite: true);
			callback?.Invoke(success: true, text);
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
			callback?.Invoke(success: false, text);
		}
	}
}

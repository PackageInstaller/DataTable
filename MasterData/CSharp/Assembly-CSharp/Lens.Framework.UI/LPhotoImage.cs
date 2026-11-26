using System.IO;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Framework.UI;

public class LPhotoImage : LImage
{
	private string nameCache;

	private string pathCache;

	private string urlCache;

	private Texture2D photoCache;

	private Sprite photoSprite;

	private int tryLoadCount;

	public void LoadPhoto(string photoName, int sex = 0)
	{
		LoadPhoto(photoName, Application.persistentDataPath + "/photo/head/", "project-3/playerdata/face/", sex);
	}

	public void LoadPhoto(string photoName, string localPath, string urlPath, int sex = 0)
	{
		if (string.IsNullOrEmpty(photoName))
		{
			return;
		}
		if (photoName.StartsWith("head") && photoName.Length == 5)
		{
			if (sex == 0)
			{
				sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
			}
			string path = string.Format("UI/Texture/Mod/default_{0}{1}.png", (sex == 1) ? "male" : "female", photoName);
			LoadSprite(path, isAtlas: false);
		}
		else
		{
			if (string.IsNullOrEmpty(localPath) || string.IsNullOrEmpty(urlPath))
			{
				return;
			}
			string[] array = photoName.Split('_');
			nameCache = photoName;
			pathCache = ((array.Length > 1) ? $"{localPath}{array[1]}/{photoName}.png" : $"{localPath}/{photoName}.png");
			urlCache = urlPath + photoName;
			if (AppConfigManager.IsCloudGame)
			{
				if (PhotoManager.TryGetCacheTexture(pathCache, out var tex))
				{
					GetPhotoSuccess(tex);
					return;
				}
			}
			else if (File.Exists(pathCache))
			{
				PhotoManager.GetTexture2DByPath(pathCache, GetPhotoSuccess);
				return;
			}
			tryLoadCount = 3;
			CDNManager.DownloadToTex(urlPath, DownloadTexureSuccess, DownloadTexureFailed);
		}
	}

	public void LoadDefulatPhoto(string photoPath)
	{
		PhotoManager.GetTexutre2DFromRes(photoPath, GetPhotoSuccess);
	}

	public void UnLoadPhoto()
	{
		if (photoSprite != null)
		{
			Object.Destroy(photoSprite);
		}
		if (photoCache != null)
		{
			PhotoManager.ReleaseTexture(photoCache);
		}
		nameCache = null;
		pathCache = null;
		urlCache = null;
		photoSprite = null;
		photoCache = null;
		SetSprite(null);
	}

	public override void ClearBindings()
	{
		base.ClearBindings();
		UnLoadPhoto();
	}

	private new void OnDestroy()
	{
		UnLoadPhoto();
		base.OnDestroy();
	}

	private void DownloadTexureSuccess(Texture2D texture)
	{
		if (this == null)
		{
			PhotoManager.ReleaseTexture(texture);
			return;
		}
		if (!string.IsNullOrEmpty(pathCache))
		{
			PhotoManager.SaveTexture2DByPath(pathCache, texture);
		}
		GetPhotoSuccess(texture);
	}

	private void DownloadTexureFailed(string errorMsg)
	{
		tryLoadCount--;
		if (tryLoadCount <= 0)
		{
			MJLog.LogError("{0} download fail: {1}", urlCache, errorMsg);
		}
		else
		{
			CDNManager.DownloadToTex(nameCache, DownloadTexureSuccess, DownloadTexureFailed);
		}
	}

	private void GetPhotoSuccess(Texture2D photo)
	{
		if (!(photo == null))
		{
			if (photoCache != null)
			{
				UnLoadPhoto();
			}
			photoCache = photo;
			photoSprite = Sprite.Create(photoCache, new Rect(0f, 0f, photo.width, photo.width), new Vector2(0.5f, 0.5f));
			SetSprite(photoSprite);
		}
	}
}

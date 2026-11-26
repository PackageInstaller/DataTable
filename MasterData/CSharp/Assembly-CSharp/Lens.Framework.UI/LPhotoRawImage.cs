using System;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LPhotoRawImage", 13)]
public class LPhotoRawImage : LRawImage, IUnbindable
{
	private const int MaxLoadAttempts = 3;

	private static Material s_desaturateMaterial;

	[SerializeField]
	[Tooltip("去色")]
	private bool _desaturate;

	private Texture2D _photoTexture;

	private int _requestVersion;

	public bool Desaturate
	{
		get
		{
			return _desaturate;
		}
		set
		{
			if (_desaturate != value)
			{
				_desaturate = value;
				SetMaterialDirty();
			}
		}
	}

	public override Material GetModifiedMaterial(Material baseMaterial)
	{
		if (_desaturate)
		{
			if (s_desaturateMaterial == null)
			{
				s_desaturateMaterial = Resources.Load<Material>("UI-Desaturate");
			}
			if (s_desaturateMaterial != null)
			{
				baseMaterial = s_desaturateMaterial;
			}
		}
		return base.GetModifiedMaterial(baseMaterial);
	}

	public void LoadPhoto(string photoName, int sex = 0)
	{
		LoadPhoto(photoName, Path.Combine(Application.persistentDataPath, "photo", "head"), "project-3/playerdata/face/", sex);
	}

	public void LoadPhoto(string photoName, string localPath, string urlPath, int sex = 0)
	{
		UnLoadPhoto();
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
			LoadDefaultPhoto(string.Format("UI/Texture/Mod/default_{0}{1}.png", (sex == 1) ? "male" : "female", photoName));
		}
		else
		{
			if (string.IsNullOrEmpty(localPath) || string.IsNullOrEmpty(urlPath))
			{
				return;
			}
			string[] array = photoName.Split('_');
			string text = ((array.Length > 1) ? Path.Combine(localPath, array[1], photoName + ".png") : Path.Combine(localPath, photoName + ".png"));
			int requestVersion = _requestVersion;
			if (PhotoManager.TryGetCacheTexture(text, out var tex))
			{
				CompletePhotoLoad(tex, requestVersion);
			}
			else if (!AppConfigManager.IsCloudGame && File.Exists(text))
			{
				PhotoManager.GetTexture2DByPath(text, (Texture2D photo) =>
				{
					CompletePhotoLoad(photo, requestVersion);
				});
			}
			else
			{
				DownloadPhoto(text, urlPath + photoName, requestVersion, 3);
			}
		}
	}

	public override void LoadTexture(string texturePath)
	{
		UnLoadPhoto();
		base.LoadTexture(texturePath);
	}

	public override void LoadTextureAsync(string texturePath, Action<Texture> onComplete = null)
	{
		UnLoadPhoto();
		if (string.IsNullOrEmpty(texturePath))
		{
			onComplete?.Invoke(null);
			return;
		}
		int requestVersion = _requestVersion;
		assetOperation = AssetManager.Instance.LoadAssetAsync<Texture>(texturePath, EAssetOperationModule.UI, (AssetOperation operation) =>
		{
			if (this == null || requestVersion != _requestVersion)
			{
				operation.Dispose();
			}
			else if (!operation.Success)
			{
				operation.Dispose();
				onComplete?.Invoke(null);
			}
			else
			{
				texture = operation.GetAsset<Texture>();
				onComplete?.Invoke(texture);
			}
		}, AssetLoadPriority.GetPriority("UI_Page"));
	}

	public void LoadDefaultPhoto(string photoPath)
	{
		UnLoadPhoto();
		if (!string.IsNullOrEmpty(photoPath))
		{
			int requestVersion = _requestVersion;
			PhotoManager.GetTexutre2DFromRes(photoPath, (Texture2D photo) =>
			{
				CompletePhotoLoad(photo, requestVersion);
			});
		}
	}

	public void SetPhotoTexture(Texture2D photo)
	{
		UnLoadPhoto();
		_photoTexture = photo;
		texture = photo;
	}

	public void SetExternalTexture(Texture externalTexture)
	{
		if (_photoTexture == null && !assetOperation.IsValid && texture == externalTexture)
		{
			_requestVersion++;
			return;
		}
		UnLoadPhoto();
		texture = externalTexture;
	}

	public void UnLoadPhoto()
	{
		_requestVersion++;
		texture = null;
		assetOperation.Dispose();
		if (_photoTexture != null)
		{
			PhotoManager.ReleaseTexture(_photoTexture);
			_photoTexture = null;
		}
	}

	public new void ClearBindings()
	{
		UnLoadPhoto();
		base.ClearBindings();
	}

	void IUnbindable.ClearBindings()
	{
		ClearBindings();
	}

	protected override void OnDestroy()
	{
		UnLoadPhoto();
		base.OnDestroy();
	}

	private void CompletePhotoLoad(Texture2D photo, int requestVersion)
	{
		if (!(photo == null))
		{
			if (this == null || requestVersion != _requestVersion)
			{
				PhotoManager.ReleaseTexture(photo);
				return;
			}
			_photoTexture = photo;
			texture = photo;
		}
	}

	private void DownloadPhoto(string filePath, string url, int requestVersion, int attemptsLeft)
	{
		CDNManager.DownloadToTex(url, (Texture2D photo) =>
		{
			if (!(photo == null))
			{
				Texture2D tex;
				if (this == null || requestVersion != _requestVersion)
				{
					PhotoManager.ReleaseTexture(photo);
				}
				else if (PhotoManager.TryGetCacheTexture(filePath, out tex))
				{
					PhotoManager.ReleaseTexture(photo);
					CompletePhotoLoad(tex, requestVersion);
				}
				else
				{
					try
					{
						PhotoManager.SaveTexture2DByPath(filePath, photo);
						PhotoManager.CaCheTexture2DByKey(filePath, photo);
					}
					catch
					{
						PhotoManager.ReleaseTexture(photo);
						throw;
					}
					CompletePhotoLoad(photo, requestVersion);
				}
			}
		}, (string error) =>
		{
			if (!(this == null) && requestVersion == _requestVersion)
			{
				if (attemptsLeft > 1)
				{
					DownloadPhoto(filePath, url, requestVersion, attemptsLeft - 1);
				}
				else
				{
					MJLog.LogError("{0} download fail: {1}", url, error);
				}
			}
		});
	}
}

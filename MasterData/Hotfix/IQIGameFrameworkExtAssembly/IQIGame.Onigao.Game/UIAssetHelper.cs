using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class UIAssetHelper
{
	private ResLoader _resLoader;

	private UIBaseNode _baseNode;

	private Dictionary<int, string> dicUGobjID2AssetPath = new Dictionary<int, string>(8);

	public UIAssetHelper(ResLoader resLoader, UIBaseNode baseNode)
	{
		_resLoader = resLoader;
		_baseNode = baseNode;
	}

	private void RecordIdAssetPath(int instanceId, string path)
	{
		dicUGobjID2AssetPath.set_Item(instanceId, path);
	}

	private bool IsCurrAssetPath(int instanceId, string path)
	{
		if (!dicUGobjID2AssetPath.TryGetValue(instanceId, out var value))
		{
			return false;
		}
		return string.Equals(value, path);
	}

	public void SetImageSprite(Image img, string assetPath)
	{
		if (!(img == null))
		{
			if (string.IsNullOrEmpty(assetPath))
			{
				dicUGobjID2AssetPath.Remove(img.GetInstanceID());
				img.sprite = null;
			}
			else
			{
				SetImageSpriteAsync(img, assetPath).Forget();
			}
		}
	}

	public async UniTask SetImageSpriteAsync(Image img, string assetPath)
	{
		RecordIdAssetPath(img.GetInstanceID(), assetPath);
		Sprite sprite = await _resLoader.LoadABAssetAwait<Sprite>(assetPath);
		if (_baseNode != null && !(_baseNode.gameObject == null) && !(sprite == null) && !(img == null) && _resLoader != null && IsCurrAssetPath(img.GetInstanceID(), assetPath))
		{
			img.sprite = sprite;
		}
	}

	public void SetRawImageTexture(RawImage img, string assetPath)
	{
		if (!(img == null))
		{
			if (string.IsNullOrEmpty(assetPath))
			{
				dicUGobjID2AssetPath.Remove(img.GetInstanceID());
				img.texture = null;
			}
			else
			{
				SetRawImageTextureAsync(img, assetPath).Forget();
			}
		}
	}

	public async UniTask SetRawImageTextureAsync(RawImage img, string assetPath)
	{
		RecordIdAssetPath(img.GetInstanceID(), assetPath);
		Texture2D texture2D = await _resLoader.LoadABAssetAwait<Texture2D>(assetPath);
		if (_baseNode != null && !(_baseNode.gameObject == null) && !(texture2D == null) && !(img == null) && _resLoader != null && IsCurrAssetPath(img.GetInstanceID(), assetPath))
		{
			img.texture = texture2D;
		}
	}

	public void Dispose()
	{
		ClearRecord();
		_resLoader = null;
		_baseNode = null;
	}

	private void ClearRecord()
	{
		dicUGobjID2AssetPath.Clear();
	}
}

using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Framework.Managers;

public class DynamicAtlasTexture
{
	private IAtlasBinPacker algorithm;

	public DynamicAtlas atlas { get; private set; }

	public AtlasIdentifier identifier => atlas.identifier;

	public Texture2D texture { get; private set; }

	public Vector2Int size { get; private set; }

	public DynamicAtlasTexture(DynamicAtlas atlas)
	{
		this.atlas = atlas;
		size = identifier.GetSize();
		algorithm = DynamicAtlasManager.CreateBinPacker(identifier);
	}

	public void Clear()
	{
		ClearTexture(new RectInt(0, 0, size.x, size.y));
		algorithm.Reset();
	}

	public AtlasRegin AddTexture(Texture2D target)
	{
		int padding = identifier.padding;
		int num = target.width + padding * 2;
		int num2 = target.height + padding * 2;
		if (num > size.x || num2 > size.y)
		{
			MJLog.LogError("Texture too large for atlas: {0}x{1}, atlas size: {2}x{3}", num, num2, size.x, size.y);
			return new AtlasRegin
			{
				id = 0
			};
		}
		if (!CheckTexture(target))
		{
			return new AtlasRegin
			{
				id = 0
			};
		}
		AtlasRegin result = algorithm.Insert(num, num2);
		if (result.isValid)
		{
			ApplyCombineTexture(result.rect.x + padding, result.rect.y + padding, target);
			if (padding > 0)
			{
				result.rect.x += padding;
				result.rect.y += padding;
				result.rect.width -= padding * 2;
				result.rect.height -= padding * 2;
			}
		}
		return result;
	}

	public bool CheckTexture(Texture2D t2d)
	{
		if (texture == null)
		{
			Debug.LogFormat("New Dynamic Texture: {0}, {1}", t2d.format, t2d.name);
			texture = AssetManager.Instance.NewTexture2D("DynamicAtlas", size.x, size.y, t2d.format, mipChain: false, !t2d.isDataSRGB);
			texture.filterMode = identifier.filterMode;
			texture.name = $"DynamicAtlas_{identifier.logicType}_{size.x}x{size.y}";
			texture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			ClearTexture(new RectInt(0, 0, size.x, size.y));
			return true;
		}
		return t2d.format == texture.format;
	}

	public bool RemoveTexture(AtlasRegin regin)
	{
		bool flag = algorithm.Remove(regin);
		if (flag)
		{
			ClearTexture(regin.rect);
		}
		return flag;
	}

	private void ApplyCombineTexture(int posX, int posY, Texture2D srcTex)
	{
		if (srcTex.width % 12 != 0 || srcTex.height % 12 != 0)
		{
			MJLog.LogError("ApplyCombineTexture textureName = {0}, width = {1}, height = {2}, is not divisible by 12", srcTex.name, srcTex.width, srcTex.height);
		}
		try
		{
			Graphics.CopyTexture(srcTex, 0, 0, 0, 0, srcTex.width, srcTex.height, texture, 0, 0, posX, posY);
			if (AppConfigManager.Platform == EAppPlatform.Harmony)
			{
				GL.Flush();
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError("ApplyCombineTexture textureName = {0}, width = {1}, height = {2},    error: {3}", srcTex.name, srcTex.width, srcTex.height, ex.ToString());
		}
	}

	private void ClearTexture(RectInt rect)
	{
		DynamicAtlasManager.ClearTextureRegion(texture, rect);
	}

	public float GetOccupancy()
	{
		return algorithm.GetOccupancy();
	}

	public List<AtlasRegin> GetAllRegions()
	{
		return algorithm.GetAllRegions();
	}

	public PackNode GetBinPackerRootNode()
	{
		if (algorithm is BinaryBinPacker binaryBinPacker)
		{
			return binaryBinPacker.GetRootNode();
		}
		return null;
	}

	public FragmentationStats GetFragmentationStats()
	{
		if (algorithm is BinaryBinPacker binaryBinPacker)
		{
			return binaryBinPacker.GetFragmentationStats();
		}
		return null;
	}

	public RectInt GetMaxPlaceableArea()
	{
		if (algorithm is BinaryBinPacker binaryBinPacker)
		{
			return binaryBinPacker.MaxPlaceableArea;
		}
		return new RectInt(0, 0, 0, 0);
	}

	public bool CanPlace(int width, int height)
	{
		if (algorithm is BinaryBinPacker binaryBinPacker)
		{
			return binaryBinPacker.CanPlace(width, height);
		}
		return false;
	}

	public void Destroy()
	{
		if ((bool)texture)
		{
			AssetManager.Instance.DestroyNewAsset(texture);
		}
		texture = null;
		algorithm.Destroy();
	}
}

using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Framework.Extension;

public static class AssetExtension
{
	public static Sprite ToSprite(this Texture2D tex)
	{
		return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
	}

	public static Texture2D ToTexture2D(this RenderTexture rt)
	{
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("CSExt-lua", rt.width, rt.height);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = rt;
		texture2D.ReadPixels(new Rect(0f, 0f, texture2D.width, texture2D.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = active;
		return texture2D;
	}

	public static void ReleaseTexture(this Texture2D tex)
	{
		PhotoManager.ReleaseTexture(tex);
	}

	public static Texture2D ReScale(this Texture2D source, int newWidth, int newHeight)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(newWidth, newHeight);
		temporary.filterMode = FilterMode.Bilinear;
		RenderTexture.active = temporary;
		Graphics.Blit(source, temporary);
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("CSExt-rescale", newWidth, newHeight);
		texture2D.ReadPixels(new Rect(0f, 0f, newWidth, newHeight), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}
}

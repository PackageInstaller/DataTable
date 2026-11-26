using System;
using UnityEngine;
using UnityEngine.U2D;

namespace Lens.Gameplay.Utility;

public static class SpriteAtlasUtility
{
	public static Vector2Int[] GetPackedTextureSizes(SpriteAtlas atlas)
	{
		if (atlas == null)
		{
			return new Vector2Int[0];
		}
		return Array.Empty<Vector2Int>();
	}

	public static Texture2D GetPackedTexture(SpriteAtlas atlas, int index)
	{
		_ = atlas == null;
		return null;
	}
}

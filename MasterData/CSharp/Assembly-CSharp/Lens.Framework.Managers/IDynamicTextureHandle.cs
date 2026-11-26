using UnityEngine;

namespace Lens.Framework.Managers;

public interface IDynamicTextureHandle
{
	string path { get; }

	AtlasIdentifier identifier { get; }

	Texture2D mainTexture { get; }

	Rect atlasRect { get; }

	Sprite ToSprite(Vector2 pivot);

	Sprite ToSprite();

	bool IsValid();

	void Release();
}

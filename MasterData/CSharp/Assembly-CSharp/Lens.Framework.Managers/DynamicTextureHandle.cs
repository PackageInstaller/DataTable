using UnityEngine;

namespace Lens.Framework.Managers;

public class DynamicTextureHandle : IDynamicTextureHandle
{
	public string path { get; private set; }

	public AtlasIdentifier identifier { get; private set; }

	public Texture2D mainTexture { get; private set; }

	public Sprite mainSprite { get; private set; }

	public Rect atlasRect { get; private set; }

	public Vector4 border { get; private set; }

	public Vector2 deltaRect { get; private set; }

	public DynamicTextureReference reference { get; set; }

	public bool isDynamicTexture => mainSprite == null;

	public DynamicTextureHandle(DynamicTextureReference reference, Vector4 border = default(Vector4), Vector2 rect = default(Vector2))
		: this(reference.path, reference.atlas.identifier, reference.atlasTexture.texture, reference.regin.ToRect(), border, rect)
	{
		this.reference = reference;
	}

	public DynamicTextureHandle(string path, AtlasIdentifier identifier, Texture2D mainTexture, Rect atlasRect, Vector4 border = default(Vector4), Vector2 deltaRect = default(Vector2))
	{
		this.path = path;
		this.identifier = identifier;
		this.mainTexture = mainTexture;
		this.atlasRect = atlasRect;
		this.border = border;
		this.deltaRect = deltaRect;
	}

	public DynamicTextureHandle(string path, AtlasIdentifier identifier, Sprite mainSprite, Rect atlasRect, Vector4 border = default(Vector4), Vector2 deltaRect = default(Vector2))
	{
		this.path = path;
		this.identifier = identifier;
		this.mainSprite = mainSprite;
		this.atlasRect = atlasRect;
		this.border = border;
		this.deltaRect = deltaRect;
	}

	public Sprite ToSprite(Vector2 pivot)
	{
		Rect rect = new Rect(atlasRect.x, atlasRect.y, atlasRect.width - deltaRect.x, atlasRect.height - deltaRect.y);
		return Sprite.Create(mainTexture, rect, pivot, 100f, 0u, SpriteMeshType.FullRect, border);
	}

	public Sprite ToSprite()
	{
		if ((bool)mainSprite)
		{
			return mainSprite;
		}
		return ToSprite(new Vector2(0.5f, 0.5f));
	}

	public bool IsValid()
	{
		if (!mainSprite)
		{
			return mainTexture;
		}
		return true;
	}

	public void Release()
	{
		mainTexture = null;
		mainSprite = null;
	}
}

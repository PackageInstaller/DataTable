using UnityEngine;

namespace Lens.Framework.Managers;

public class DynamicTextureReference
{
	public Vector2 deltaRect;

	public string path { get; private set; }

	public AtlasRegin regin { get; private set; }

	public DynamicAtlasTexture atlasTexture { get; private set; }

	public DynamicAtlas atlas => atlasTexture.atlas;

	public Vector4 border { get; private set; }

	public int referenceCount { get; private set; }

	public bool isValid
	{
		get
		{
			if (atlasTexture != null)
			{
				return regin.isValid;
			}
			return false;
		}
	}

	public DynamicTextureReference(string path, DynamicAtlasTexture atlasTexture, AtlasRegin regin, Vector4 border, Vector2 deltaRect)
	{
		this.path = path;
		SetAtlastTexture(atlasTexture, regin, border, deltaRect);
		referenceCount = 0;
	}

	public void SetAtlastTexture(DynamicAtlasTexture atlasTexture, AtlasRegin regin, Vector4 border, Vector2 deltaRect)
	{
		this.atlasTexture = atlasTexture;
		this.regin = regin;
		this.border = border;
		this.deltaRect = deltaRect;
	}

	private int AddReference()
	{
		referenceCount++;
		return referenceCount;
	}

	public int DecreaseReference()
	{
		referenceCount = Mathf.Max(0, referenceCount - 1);
		return referenceCount;
	}

	public void RemoveFromAtlasTexture()
	{
		atlasTexture?.RemoveTexture(regin);
	}

	public DynamicTextureHandle CreateHandle()
	{
		AddReference();
		return new DynamicTextureHandle(this, border, deltaRect);
	}

	public void Invalidate()
	{
		regin = default;
	}
}

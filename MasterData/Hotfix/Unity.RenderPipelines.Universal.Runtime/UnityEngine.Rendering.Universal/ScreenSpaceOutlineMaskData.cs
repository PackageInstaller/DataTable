namespace UnityEngine.Rendering.Universal;

public readonly struct ScreenSpaceOutlineMaskData
{
	public readonly Camera camera;

	public readonly Texture atlas;

	public readonly Vector4 rect;

	public readonly Vector4 baseChannel;

	public readonly Vector4 expandedChannel;

	public readonly Vector4 atlasSize;

	public readonly Vector4 screenSize;

	public readonly Vector4 viewport;

	private static readonly int Atlas = Shader.PropertyToID("_ScreenSpaceOutlineAtlas");

	private static readonly int RectId = Shader.PropertyToID("_ScreenSpaceOutlineRect");

	private static readonly int Base = Shader.PropertyToID("_ScreenSpaceOutlineBaseChannel");

	private static readonly int Expanded = Shader.PropertyToID("_ScreenSpaceOutlineExpandedChannel");

	private static readonly int AtlasSize = Shader.PropertyToID("_ScreenSpaceOutlineAtlasSize");

	private static readonly int ScreenSize = Shader.PropertyToID("_ScreenSpaceOutlineScreenSize");

	private static readonly int Viewport = Shader.PropertyToID("_ScreenSpaceOutlineViewport");

	public bool isValid
	{
		get
		{
			if ((bool)camera)
			{
				return atlas;
			}
			return false;
		}
	}

	internal ScreenSpaceOutlineMaskData(Camera camera, RenderTexture atlas, Vector4 rect, Vector4 baseChannel, Vector4 expandedChannel, int width, int height, Rect viewport)
	{
		this.camera = camera;
		this.atlas = atlas;
		this.rect = rect;
		this.baseChannel = baseChannel;
		this.expandedChannel = expandedChannel;
		atlasSize = new Vector4(atlas.width, atlas.height, 1f / (float)atlas.width, 1f / (float)atlas.height);
		screenSize = new Vector4(width, height, 1f / (float)width, 1f / (float)height);
		this.viewport = new Vector4(viewport.x, viewport.y, viewport.width, viewport.height);
	}

	public void ApplyTo(Material material)
	{
		if ((bool)material)
		{
			material.SetTexture(Atlas, isValid ? atlas : Texture2D.blackTexture);
			material.SetVector(RectId, isValid ? rect : Vector4.zero);
			material.SetVector(Base, baseChannel);
			material.SetVector(Expanded, expandedChannel);
			material.SetVector(AtlasSize, atlasSize);
			material.SetVector(ScreenSize, screenSize);
			material.SetVector(Viewport, viewport);
		}
	}
}

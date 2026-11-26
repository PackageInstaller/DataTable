namespace UnityEngine.Rendering.Azur;

public class RenderVolume
{
	public const int MaxLayer = 10;

	public RenderTextureFormat texureFormat = RenderTextureFormat.ARGBHalf;

	public int textureWidth = 512;

	public int textureHeight = 512;

	public bool useRenderTextureArray = true;
}

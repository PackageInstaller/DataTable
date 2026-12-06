using UnityEngine;

namespace Utage;

[ExecuteInEditMode]
[AddComponentMenu("Utage/Lib/Image Effects/Other/ScreenOverlay")]
[RequireComponent(typeof(Camera))]
public class ScreenOverlay : ImageEffectSingelShaderBase
{
	public enum OverlayBlendMode
	{
		Additive,
		ScreenBlend,
		Multiply,
		Overlay,
		AlphaBlend
	}

	public OverlayBlendMode blendMode = OverlayBlendMode.Overlay;

	public float intensity = 1f;

	public Texture2D texture;

	protected override void RenderImage(RenderTexture source, RenderTexture destination)
	{
		Vector4 value = new Vector4(1f, 0f, 0f, 1f);
		Material.SetVector("_UV_Transform", value);
		Material.SetFloat("_Intensity", intensity);
		Material.SetTexture("_Overlay", texture);
		Graphics.Blit(source, destination, Material, (int)blendMode);
	}
}

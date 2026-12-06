using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Image Effects/Color Adjustments/NegaPosi")]
[ExecuteInEditMode]
public class NegaPosi : ImageEffectSingelShaderBase
{
	protected override void RenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, Material);
	}
}

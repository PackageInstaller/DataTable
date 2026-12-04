using UnityEngine;

namespace Flux;

public class FRendererTextureEvent : FRendererEvent
{
	[SerializeField]
	private Texture _texture;

	protected override void ApplyProperty(float t)
	{
		if (_texture != null)
		{
			_matPropertyBlock.SetTexture(PropertyName, _texture);
		}
	}
}

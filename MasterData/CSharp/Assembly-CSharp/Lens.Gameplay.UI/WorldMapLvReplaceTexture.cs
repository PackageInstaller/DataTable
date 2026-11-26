using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class WorldMapLvReplaceTexture : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer _meshRenderer;

	[SerializeField]
	private LImage _targetImage;

	public void SetReplaceTexture()
	{
		if (_meshRenderer != null && _targetImage != null && _targetImage.sprite != null)
		{
			Texture2D texture = _targetImage.sprite.texture;
			_meshRenderer.materials[0].SetTexture("_MainTex", texture);
		}
	}
}

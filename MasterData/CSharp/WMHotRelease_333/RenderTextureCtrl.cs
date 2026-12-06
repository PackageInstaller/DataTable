using UnityEngine;
using UnityEngine.UI;

public class RenderTextureCtrl : HotBehaviour
{
	public Camera ModelCamera;

	public RawImage TargetRenderTexture;

	private RenderTexture _renderTexture;

	private void Start()
	{
		if (!(null == TargetRenderTexture))
		{
			BeginRender();
		}
	}

	private void BeginRender()
	{
		_renderTexture = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
		ModelCamera.targetTexture = _renderTexture;
		TargetRenderTexture.texture = _renderTexture;
		TargetRenderTexture.gameObject.SetActive(value: true);
	}

	private void OnDestroy()
	{
		if (_renderTexture != null)
		{
			_renderTexture.Release();
			_renderTexture = null;
		}
	}
}

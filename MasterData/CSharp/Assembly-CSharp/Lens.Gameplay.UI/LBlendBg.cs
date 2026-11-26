using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

[RequireComponent(typeof(LImage))]
public class LBlendBg : MonoBehaviour
{
	public bool isCaptureImage;

	public bool isBlur;

	public Texture blendTex;

	private RenderTexture m_renderTexture;

	private Material m_material;

	private int BLURTEXID = Shader.PropertyToID("_BlurTex");

	private int BLURRADUS = Shader.PropertyToID("_BlurRadius");

	public void Awake()
	{
		m_material = GetComponent<LImage>().material;
		if (isCaptureImage)
		{
			UpdateStaticBlur();
		}
		else if ((bool)blendTex)
		{
			m_material.SetTexture(BLURTEXID, blendTex);
		}
		if (isBlur)
		{
			m_material.SetFloat(BLURRADUS, 6f);
		}
	}

	public void UpdateStaticBlur()
	{
		ClearRenderTexture();
		int width = Screen.width;
		int height = Screen.height;
		m_renderTexture = RenderTexture.GetTemporary(width, height);
		UniversalRenderPipeline.CaptureFrame(CameraManager.uiCamera, m_renderTexture, _capture3D: false, _linear: false, _CaptureFrame);
	}

	private void _CaptureFrame()
	{
		m_material.SetTexture(BLURTEXID, m_renderTexture);
	}

	public void ClearRenderTexture()
	{
		if ((bool)m_renderTexture)
		{
			RenderTexture.ReleaseTemporary(m_renderTexture);
		}
	}

	public void OnDestroy()
	{
		ClearRenderTexture();
	}
}

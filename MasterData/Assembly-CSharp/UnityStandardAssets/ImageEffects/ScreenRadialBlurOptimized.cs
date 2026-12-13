using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ScreenRadialBlurOptimized : PostEffectsBase
{
	[Header("模糊程度，不能过高")]
	[Range(0f, 0.02f)]
	public float m_blurFactor = 0.02f;

	[Header("清晰图像与原图插值")]
	[Range(0f, 2f)]
	public float m_lerpFactor = 0.5f;

	[Header("降低分辨率")]
	[Range(0f, 8f)]
	public int m_downSampleFactor = 2;

	[Header("模糊中心（0-1）屏幕空间，默认为中心点")]
	public Vector2 m_blurCenter = new Vector2(0.5f, 0.5f);

	public Shader m_blurShader;

	private Material m_blurMaterial;

	public override bool CheckResources()
	{
		CheckSupport(_1: false);
		m_blurMaterial = CheckShaderAndCreateMaterial(m_blurShader, m_blurMaterial);
		if (!m_isSupported)
		{
			ReportAutoDisable();
		}
		return m_isSupported;
	}

	public override void OnDisable()
	{
		base.OnDisable();
		if ((bool)m_blurMaterial)
		{
			Object.DestroyImmediate(m_blurMaterial);
		}
	}

	protected void OnRenderImage(RenderTexture _1, RenderTexture _1)
	{
		if (!CheckResources())
		{
			Graphics.Blit(_1, _1);
		}
		else if ((bool)m_blurMaterial)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(_1.width >> m_downSampleFactor, _1.height >> m_downSampleFactor, 0, _1.format);
			RenderTexture temporary2 = RenderTexture.GetTemporary(_1.width >> m_downSampleFactor, _1.height >> m_downSampleFactor, 0, _1.format);
			Graphics.Blit(_1, temporary);
			m_blurMaterial.SetFloat("_BlurFactor", m_blurFactor);
			m_blurMaterial.SetVector("_BlurCenter", m_blurCenter);
			Graphics.Blit(temporary, temporary2, m_blurMaterial, 0);
			m_blurMaterial.SetTexture("_BlurTex", temporary2);
			m_blurMaterial.SetFloat("_LerpFactor", m_lerpFactor);
			Graphics.Blit(_1, _1, m_blurMaterial, 1);
			RenderTexture.ReleaseTemporary(temporary);
			RenderTexture.ReleaseTemporary(temporary2);
		}
		else
		{
			Graphics.Blit(_1, _1);
		}
	}
}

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
		CheckSupport(p1: false);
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

	protected void OnRenderImage(RenderTexture p1, RenderTexture p2)
	{
		if (!CheckResources())
		{
			Graphics.Blit(p1, p2);
		}
		else if ((bool)m_blurMaterial)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(p1.width >> m_downSampleFactor, p1.height >> m_downSampleFactor, 0, p1.format);
			RenderTexture temporary2 = RenderTexture.GetTemporary(p1.width >> m_downSampleFactor, p1.height >> m_downSampleFactor, 0, p1.format);
			Graphics.Blit(p1, temporary);
			m_blurMaterial.SetFloat("_BlurFactor", m_blurFactor);
			m_blurMaterial.SetVector("_BlurCenter", m_blurCenter);
			Graphics.Blit(temporary, temporary2, m_blurMaterial, 0);
			m_blurMaterial.SetTexture("_BlurTex", temporary2);
			m_blurMaterial.SetFloat("_LerpFactor", m_lerpFactor);
			Graphics.Blit(p1, p2, m_blurMaterial, 1);
			RenderTexture.ReleaseTemporary(temporary);
			RenderTexture.ReleaseTemporary(temporary2);
		}
		else
		{
			Graphics.Blit(p1, p2);
		}
	}
}

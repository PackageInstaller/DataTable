using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class BlurOptimized : PostEffectsBase
{
	public enum BlurType
	{
		StandardGauss,
		SgxGauss
	}

	[Range(0f, 2f)]
	public int m_downsample = 1;

	[Range(0f, 10f)]
	public float m_blurSize = 3f;

	[Range(1f, 4f)]
	public int m_blurIterations = 2;

	public BlurType m_blurType;

	public Shader m_blurShader;

	private Material m_blurMaterial;

	protected void Awake()
	{
		m_blurShader = Shader.Find("Hidden/FastBlur");
		if (m_blurShader == null)
		{
			m_blurShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/ImageEffectShader/MobileBlur.shader") as Shader;
		}
	}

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

	public void OnRenderImage(RenderTexture _1, RenderTexture _1)
	{
		if (!CheckResources())
		{
			Graphics.Blit(_1, _1);
			return;
		}
		float num = 1f / (1f * (float)(1 << m_downsample));
		m_blurMaterial.SetVector("_Parameter", new Vector4(m_blurSize * num, (0f - m_blurSize) * num, 0f, 0f));
		_1.filterMode = FilterMode.Bilinear;
		int width = _1.width >> m_downsample;
		int height = _1.height >> m_downsample;
		RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 0, _1.format);
		if (renderTexture == null)
		{
			Debug.LogError("rt == null");
		}
		renderTexture.filterMode = FilterMode.Bilinear;
		Graphics.Blit(_1, renderTexture, m_blurMaterial, 0);
		int num2 = ((m_blurType != BlurType.StandardGauss) ? 2 : 0);
		for (int i = 0; i < m_blurIterations; i++)
		{
			float num3 = (float)i * 1f;
			m_blurMaterial.SetVector("_Parameter", new Vector4(m_blurSize * num + num3, (0f - m_blurSize) * num - num3, 0f, 0f));
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, _1.format);
			if (temporary == null)
			{
				Debug.LogError("rt2 == null  vertical");
			}
			temporary.filterMode = FilterMode.Bilinear;
			Graphics.Blit(renderTexture, temporary, m_blurMaterial, 1 + num2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
			temporary = RenderTexture.GetTemporary(width, height, 0, _1.format);
			if (temporary == null)
			{
				Debug.LogError("rt2 == null  horizontal");
			}
			temporary.filterMode = FilterMode.Bilinear;
			Graphics.Blit(renderTexture, temporary, m_blurMaterial, 2 + num2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		Graphics.Blit(renderTexture, _1);
		RenderTexture.ReleaseTemporary(renderTexture);
	}
}

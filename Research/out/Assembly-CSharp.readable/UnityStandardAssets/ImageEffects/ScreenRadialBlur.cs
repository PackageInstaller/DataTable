using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ScreenRadialBlur : PostEffectsBase
{
	private float m_duration;

	private bool m_isRunning;

	[Header("模糊程度，不能过高")]
	[Range(0f, 0.05f)]
	public float m_blurFactor = 0.015f;

	[Header("模糊中心（0-1）屏幕空间，默认为中心点")]
	public Vector2 m_blurCenter = new Vector2(0.5f, 0.5f);

	public Shader m_blurShader;

	private Material m_blurMaterial;

	protected void Awake()
	{
		if (m_blurShader == null)
		{
			m_blurShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/ImageEffectShader/RadialBlurShader.shader") as Shader;
		}
		if (m_blurShader == null)
		{
			Debug.LogError("ScreenRadialBlur.m_blurShader == null");
		}
	}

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

	protected void Update()
	{
		if (m_isRunning)
		{
			m_duration -= Time.unscaledDeltaTime;
			if (m_duration <= 0f)
			{
				enabled = false;
				m_isRunning = false;
			}
		}
	}

	public void StartScreenColorReverse(float p1, Vector2 p2, float p3)
	{
		m_duration = p1;
		m_blurCenter = p2;
		m_blurFactor = p3;
		m_isRunning = true;
		enabled = true;
	}

	protected void OnRenderImage(RenderTexture p1, RenderTexture p2)
	{
		if (!CheckResources())
		{
			Graphics.Blit(p1, p2);
		}
		else if ((bool)m_blurMaterial)
		{
			m_blurMaterial.SetFloat("_BlurFactor", m_blurFactor);
			m_blurMaterial.SetVector("_BlurCenter", m_blurCenter);
			Graphics.Blit(p1, p2, m_blurMaterial);
		}
		else
		{
			Graphics.Blit(p1, p2);
		}
	}
}

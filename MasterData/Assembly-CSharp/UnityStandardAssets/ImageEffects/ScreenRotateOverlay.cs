using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ScreenRotateOverlay : PostEffectsBase
{
	private float m_initFactor;

	private float m_currentRadian;

	private int m_currentDelayFrameCount;

	[Header("叠加间隔")]
	public int m_frameInterval = 1;

	[Header("弧度变化")]
	public float m_radianSpeed = 0.05f;

	public Shader m_shader;

	private Material m_material;

	private RenderTexture m_renderTexture;

	private readonly int ShaderId_CurrentRadian = Shader.PropertyToID("_CurrentRadian");

	private readonly int ShaderId_CurrentTexture = Shader.PropertyToID("_CurrentTexture");

	private readonly int ShaderId_InitFactor = Shader.PropertyToID("_InitFactor");

	private readonly int ShaderId_ScreenRatio = Shader.PropertyToID("_ScreenRatio");

	protected void Awake()
	{
		if (m_shader == null)
		{
			m_shader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/ImageEffectShader/ScreenRotateOverlayShader.shader") as Shader;
		}
		if (m_shader == null)
		{
			Debug.LogError("ScreenRotateOverlay.m_shader == null");
		}
	}

	public override bool CheckResources()
	{
		CheckSupport(_1: false);
		m_material = CheckShaderAndCreateMaterial(m_shader, m_material);
		if (!m_isSupported)
		{
			ReportAutoDisable();
		}
		return m_isSupported;
	}

	public override void OnDisable()
	{
		base.OnDisable();
		if ((bool)m_material)
		{
			Object.DestroyImmediate(m_material);
		}
		if ((bool)m_renderTexture)
		{
			RenderTexture.ReleaseTemporary(m_renderTexture);
			m_renderTexture = null;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if ((bool)m_renderTexture)
		{
			RenderTexture.ReleaseTemporary(m_renderTexture);
			m_renderTexture = null;
		}
	}

	protected void OnRenderImage(RenderTexture _1, RenderTexture _1)
	{
		if (!CheckResources() || m_material == null)
		{
			Graphics.Blit(_1, _1);
			return;
		}
		m_currentDelayFrameCount--;
		if (m_currentDelayFrameCount <= 0)
		{
			if (m_renderTexture == null)
			{
				m_renderTexture = RenderTexture.GetTemporary(_1.width, _1.height, 0, _1.format);
				Graphics.Blit(_1, m_renderTexture);
				Graphics.Blit(_1, _1);
				return;
			}
			m_currentRadian += m_radianSpeed;
			m_material.SetFloat(ShaderId_InitFactor, m_initFactor);
			m_material.SetFloat(ShaderId_CurrentRadian, m_currentRadian);
			m_material.SetTexture(ShaderId_CurrentTexture, m_renderTexture);
			m_material.SetFloat(ShaderId_ScreenRatio, (float)m_renderTexture.width / (float)m_renderTexture.height);
			RenderTexture temporary = RenderTexture.GetTemporary(_1.width, _1.height, 0, _1.format);
			Graphics.Blit(_1, temporary, m_material, 0);
			Graphics.Blit(temporary, _1, m_material, 1);
			Graphics.Blit(temporary, m_renderTexture, m_material, 1);
			RenderTexture.ReleaseTemporary(temporary);
			if (m_initFactor > 0f)
			{
				m_initFactor = -1f;
			}
			m_currentDelayFrameCount = m_frameInterval;
		}
		else
		{
			Graphics.Blit((m_renderTexture != null) ? m_renderTexture : _1, _1);
		}
	}

	public void StartRotateOverlay()
	{
		enabled = true;
		m_initFactor = 1f;
		m_currentRadian = 0f;
		m_currentDelayFrameCount = 0;
	}

	public void StopRotateOverlay()
	{
		enabled = false;
	}
}

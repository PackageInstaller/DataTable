using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ScreenColorReverse : PostEffectsBase
{
	[Header("是否置灰")]
	public bool m_isGray;

	public Shader m_reverseShader;

	private Material m_reverseMaterial;

	private float m_duration;

	private bool m_isRunning;

	protected void Awake()
	{
		if (m_reverseShader == null)
		{
			m_reverseShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/ImageEffectShader/ScreenColorReverseShader.shader") as Shader;
		}
		if (m_reverseShader == null)
		{
			Debug.LogError("ScreenColorReverse.m_reverseShader == null");
		}
	}

	public override bool CheckResources()
	{
		CheckSupport(p1: false);
		m_reverseMaterial = CheckShaderAndCreateMaterial(m_reverseShader, m_reverseMaterial);
		if (!m_isSupported)
		{
			ReportAutoDisable();
		}
		return m_isSupported;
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

	public void StartScreenColorReverse(float p1, bool p2)
	{
		m_isGray = p2;
		m_duration = p1;
		m_isRunning = true;
		enabled = true;
	}

	public override void OnDisable()
	{
		base.OnDisable();
		if ((bool)m_reverseMaterial)
		{
			Object.DestroyImmediate(m_reverseMaterial);
		}
	}

	protected void OnRenderImage(RenderTexture p1, RenderTexture p2)
	{
		if (!CheckResources())
		{
			Graphics.Blit(p1, p2);
		}
		else if ((bool)m_reverseMaterial)
		{
			Graphics.Blit(p1, p2, m_reverseMaterial);
			m_reverseMaterial.SetInt("_IsGray", m_isGray ? 1 : 0);
		}
		else
		{
			Graphics.Blit(p1, p2);
		}
	}
}

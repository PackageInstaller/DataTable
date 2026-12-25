using UnityEngine;

namespace BlackJack.ShaderLibrary;

[ExecuteAlways]
public class CustomRealtimeShadowColor : MonoBehaviour
{
	[SerializeField]
	public bool m_realTimeShadowOn;

	[SerializeField]
	public Color m_realtimeShadowColor = Color.black;

	[SerializeField]
	[Range(0f, 1.2f)]
	public float m_shadowAttenuation = 1f;

	private void OnEnable()
	{
		UpdateRealtimeShadowInfo();
	}

	private void Update()
	{
		UpdateRealtimeShadowInfo();
	}

	private void OnDisable()
	{
		Shader.SetGlobalVector("_BJ_ShadowAdjustment_PerFrameVector0", new Vector4(0f, 0f, 0f, 0f));
	}

	private void OnDestroy()
	{
		Shader.SetGlobalVector("_BJ_ShadowAdjustment_PerFrameVector0", new Vector4(0f, 0f, 0f, 0f));
	}

	private void UpdateRealtimeShadowInfo()
	{
		if (m_realTimeShadowOn)
		{
			Shader.SetGlobalVector("_BJRealtimeShadowColor", new Vector4(m_realtimeShadowColor.linear.r, m_realtimeShadowColor.linear.g, m_realtimeShadowColor.linear.b, 1f));
			Shader.SetGlobalVector("_BJ_ShadowAdjustment_PerFrameVector0", new Vector4(m_shadowAttenuation, 0f, 0f, 1f));
		}
		else
		{
			Shader.SetGlobalVector("_BJ_ShadowAdjustment_PerFrameVector0", new Vector4(0f, 0f, 0f, 0f));
		}
	}
}

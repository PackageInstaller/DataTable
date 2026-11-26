using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ColorNoiseSetter : MonoBehaviour
{
	public Texture2D colorNoise;

	[ColorUsage(true, true)]
	public Color color;

	[Range(0f, 1f)]
	public float intensity = 0.5f;

	[Range(0f, 1f)]
	public float nearFade = 0.5f;

	public float nearFadeDistance = 15f;

	public float noiseTilling = 50f;

	public float farFadeDistance = 150f;

	public float fadeSmoothness = 10f;

	public float farTilling = 5f;

	[Header("MipmapBias")]
	public float mipmapBiasDistance = 30f;

	public float mipmapBiasSmoothness = 10f;

	[Range(0f, 10f)]
	public float mipmapBiasIntensity = 5f;

	[ColorUsage(true, true)]
	public Color tintColor = Color.white;

	private int _ColorNoiseMap = Shader.PropertyToID("_ColorNoiseMap");

	private int _ColorNoiseColor = Shader.PropertyToID("_ColorNoiseColor");

	private int _ColorNoiseIntensity = Shader.PropertyToID("_ColorNoiseIntensity");

	private int _ColorNoiseNearFade = Shader.PropertyToID("_ColorNoiseNearFade");

	private int _ColorNoiseFadeDistance = Shader.PropertyToID("_ColorNoiseFadeDistance");

	private int _ColorNoiseFarTilling = Shader.PropertyToID("_ColorNoiseFarTilling");

	private int _ColorNoiseFarFadeDistance = Shader.PropertyToID("_ColorNoiseFarFadeDistance");

	private int _ColorNoiseFadeSmoothness = Shader.PropertyToID("_ColorNoiseFadeSmoothness");

	private int _NoiseTilling = Shader.PropertyToID("_NoiseTilling");

	private int _MipmapBiasDistance = Shader.PropertyToID("_MipmapBiasDistance");

	private int _MipmapBiasSmoothness = Shader.PropertyToID("_MipmapBiasSmoothness");

	private int _MipmapBiasIntensity = Shader.PropertyToID("_MipmapBiasIntensity");

	private int _DistanceTintColor = Shader.PropertyToID("_DistanceTintColor");

	private static List<ColorNoiseSetter> m_Setters = new List<ColorNoiseSetter>();

	private static void Refresh()
	{
		while (m_Setters.Count > 0)
		{
			ColorNoiseSetter colorNoiseSetter = m_Setters.get_Item(m_Setters.Count - 1);
			if (colorNoiseSetter == null)
			{
				m_Setters.RemoveAt(m_Setters.Count - 1);
				continue;
			}
			colorNoiseSetter.SetParam();
			break;
		}
	}

	private void OnEnable()
	{
		m_Setters.Add(this);
		SetParam();
	}

	private void OnDestroy()
	{
		m_Setters.Remove(this);
		SetParamOff();
		Refresh();
	}

	private void OnDisable()
	{
		m_Setters.Remove(this);
		SetParamOff();
		Refresh();
	}

	public void SetParam()
	{
		Shader.SetGlobalTexture(_ColorNoiseMap, colorNoise);
		Shader.SetGlobalColor(_ColorNoiseColor, color);
		Shader.SetGlobalFloat(_ColorNoiseIntensity, intensity);
		Shader.SetGlobalFloat(_NoiseTilling, noiseTilling);
		Shader.SetGlobalFloat(_ColorNoiseNearFade, nearFade);
		Shader.SetGlobalFloat(_ColorNoiseFadeDistance, nearFadeDistance);
		Shader.SetGlobalFloat(_ColorNoiseFarTilling, farTilling);
		Shader.SetGlobalFloat(_ColorNoiseFarFadeDistance, farFadeDistance);
		Shader.SetGlobalFloat(_ColorNoiseFadeSmoothness, fadeSmoothness);
		Shader.SetGlobalFloat(_MipmapBiasDistance, mipmapBiasDistance);
		Shader.SetGlobalFloat(_MipmapBiasSmoothness, mipmapBiasSmoothness);
		Shader.SetGlobalFloat(_MipmapBiasIntensity, mipmapBiasIntensity);
		Shader.SetGlobalColor(_DistanceTintColor, tintColor);
	}

	public void SetParamOff()
	{
		Shader.SetGlobalTexture(_ColorNoiseMap, Texture2D.blackTexture);
		Shader.SetGlobalColor(_ColorNoiseColor, Color.white);
		Shader.SetGlobalFloat(_ColorNoiseIntensity, 0f);
		Shader.SetGlobalFloat(_MipmapBiasIntensity, 0f);
		Shader.SetGlobalColor(_DistanceTintColor, Color.white);
	}
}

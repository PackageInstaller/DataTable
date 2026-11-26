using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class WeatherSeason
{
	private readonly int _SeasonOptions = Shader.PropertyToID("_SeasonOptions");

	private readonly int _SeasonLerp = Shader.PropertyToID("_SeasonLerp");

	private float m_animTime;

	private float m_seasonOfYear = 2f;

	public float seasonOfYear => m_seasonOfYear;

	public float animTime => m_animTime;

	public void Update(float tod)
	{
		m_seasonOfYear = tod;
		m_animTime = seasonOfYear / 4f;
		float t = 0f;
		if (m_seasonOfYear >= 0f && m_seasonOfYear < 1f)
		{
			t = m_seasonOfYear;
			Shader.SetGlobalVector(_SeasonOptions, new Vector4(1f, 0f, 0f, 0f));
		}
		else if (m_seasonOfYear >= 1f && m_seasonOfYear < 2f)
		{
			t = m_seasonOfYear - 1f;
			Shader.SetGlobalVector(_SeasonOptions, new Vector4(0f, 1f, 0f, 0f));
		}
		else if (m_seasonOfYear >= 2f && m_seasonOfYear < 3f)
		{
			t = m_seasonOfYear - 2f;
			Shader.SetGlobalVector(_SeasonOptions, new Vector4(0f, 0f, 1f, 0f));
		}
		else if (m_seasonOfYear >= 3f && m_seasonOfYear <= 4f)
		{
			t = m_seasonOfYear - 3f;
			Shader.SetGlobalVector(_SeasonOptions, new Vector4(0f, 0f, 0f, 1f));
		}
		float value = Mathf.SmoothStep(0f, 1f, t);
		Shader.SetGlobalFloat(_SeasonLerp, value);
	}
}

using UnityEngine;

namespace Lens.Gameplay.QTE;

internal sealed class RapidTapHandler : IQTEModeHandler
{
	private QTERuntimeConfig m_Config;

	private float m_Progress;

	public float InitialBarFill => 0f;

	public float CurrentBarFill => m_Progress / Mathf.Max(m_Config.targetProgress, 0.001f);

	public void OnStart(QTERuntimeConfig config)
	{
		m_Config = config;
		m_Progress = 0f;
	}

	public float OnTick(float realDelta, float timeNormalized)
	{
		m_Progress -= m_Config.autoDecreasePerSecond * realDelta;
		m_Progress = Mathf.Clamp(m_Progress, 0f, m_Config.targetProgress);
		return m_Progress / Mathf.Max(m_Config.targetProgress, 0.001f);
	}

	public bool OnInput()
	{
		m_Progress = Mathf.Clamp(m_Progress + m_Config.clickIncreaseValue, 0f, m_Config.targetProgress);
		return m_Progress >= m_Config.targetProgress;
	}
}

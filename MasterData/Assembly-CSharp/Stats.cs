using UnityEngine;

public class Stats : MonoBehaviour
{
	private int m_updateCount;

	private float m_fps;

	private float m_lastFpsResetTime;

	private int m_unit;

	private GUIStyle m_textStyle;

	public bool m_isShowStats = true;

	private void Update()
	{
		if (m_isShowStats)
		{
			ComputeFps();
		}
	}

	private void ComputeFps()
	{
		m_updateCount++;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - m_lastFpsResetTime;
		if (num > 0.25f)
		{
			m_fps = (float)m_updateCount / num;
			m_updateCount = 0;
			m_lastFpsResetTime = realtimeSinceStartup;
		}
	}

	private void OnGUI()
	{
		if (m_isShowStats)
		{
			int num = Screen.width / 50;
			if (num != m_unit)
			{
				m_unit = num;
				m_textStyle = new GUIStyle(GUI.skin.label);
				m_textStyle.normal.textColor = Color.white;
				m_textStyle.fontSize = m_unit * 7 / 8;
			}
			int unit = m_unit;
			int unit2 = m_unit;
			GUI.Label(new Rect(unit, unit2, m_unit * 20, m_unit * 4), $"FPS  {m_fps:F1} ({1000f / m_fps:F1})  Resolution:{Screen.currentResolution.width}X{Screen.currentResolution.height}", m_textStyle);
		}
	}
}

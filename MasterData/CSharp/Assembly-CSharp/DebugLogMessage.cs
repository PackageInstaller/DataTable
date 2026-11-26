using System;
using UnityEngine;

[Serializable]
public class DebugLogMessage
{
	public string m_LogMessageText;

	public Color m_Color;

	public float m_RemainingTime;

	public DebugLogMessage(string LogMessageText, Color Color, float LifeTime)
	{
		m_LogMessageText = LogMessageText;
		m_Color = Color;
		m_RemainingTime = LifeTime;
	}
}

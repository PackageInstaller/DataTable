using System;
using UnityEngine;

[Serializable]
public class DebugText
{
	public string m_TextString;

	public TextAnchor m_TextAnchor;

	public Vector3 m_TextPosition;

	public Quaternion m_TextRotation;

	public Color m_TextColor;

	public float m_Size;

	public float m_RemainLifeTime;

	public DebugText()
	{
	}

	public DebugText(string Text, TextAnchor TextAnchor, Vector3 TextPosition, Quaternion TextRotation, Color Color, float Size, float LifeTime)
	{
		m_TextString = Text;
		m_TextAnchor = TextAnchor;
		m_TextPosition = TextPosition;
		m_TextRotation = TextRotation;
		m_TextColor = Color;
		m_Size = Size;
		m_RemainLifeTime = LifeTime;
	}
}

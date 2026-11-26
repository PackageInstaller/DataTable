using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.EffectCheck;

[Serializable]
public class EffectCurve
{
	private static int FPS = 30;

	public AnimationCurve animationCurve = new AnimationCurve();

	private float m_ValueCount = 3 * FPS;

	private int m_CurrentCount;

	private List<float> m_Values = new List<float>();

	public void UpdateCurve(float value)
	{
		if ((float)m_CurrentCount < m_ValueCount)
		{
			m_CurrentCount++;
			animationCurve.AddKey(m_CurrentCount, value);
		}
	}
}

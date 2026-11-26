using System.Globalization;
using Cysharp.Text;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class LTMPNumberGraduallyChange : MonoBehaviour
{
	private enum EType
	{
		Number,
		Percentage_Int,
		Percentage_1,
		Percentage_2
	}

	[SerializeField]
	private LTextMeshProUGUI m_Text;

	[SerializeField]
	private AnimationCurve m_Curve;

	[SerializeField]
	private EType m_Type;

	private float m_StartTime;

	private float m_EndTime;

	private float m_OneOverDuration;

	private float m_Timer;

	private float m_From;

	private float m_Range;

	private string m_Format;

	private bool m_Completed;

	public void SetNumber(float from, float to, float startTime, float endTime)
	{
		if (startTime > endTime)
		{
			float num = endTime;
			float num2 = startTime;
			startTime = num;
			endTime = num2;
		}
		m_From = from;
		m_Range = to - from;
		m_StartTime = startTime;
		m_EndTime = endTime;
		m_OneOverDuration = 1f / (m_EndTime - m_StartTime);
		m_Timer = 0f;
		m_Completed = false;
	}

	public void UpdateView(float dt)
	{
		if (!m_Completed)
		{
			m_Timer += dt;
			if (m_Timer >= m_EndTime)
			{
				m_Completed = true;
			}
			RefreshText();
		}
	}

	private void RefreshText()
	{
		float value = (m_Timer - m_StartTime) * m_OneOverDuration;
		value = Mathf.Clamp01(value);
		float number = m_Curve.Evaluate(value) * m_Range + m_From;
		m_Text.text = GetString(number);
	}

	private string GetString(float number)
	{
		return m_Type switch
		{
			EType.Number => number.ToString(CultureInfo.InvariantCulture), 
			EType.Percentage_Int => ZString.Format("{0:P0}", number), 
			EType.Percentage_1 => ZString.Format("{0:P1}", number), 
			EType.Percentage_2 => ZString.Format("{0:P2}", number), 
			_ => string.Empty, 
		};
	}
}

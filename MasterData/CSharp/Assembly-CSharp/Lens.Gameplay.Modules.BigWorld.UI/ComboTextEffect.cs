using System.Text;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class ComboTextEffect : MonoBehaviour
{
	public LText numTxt;

	private int m_startNum;

	private int m_targetNum;

	private int m_currentNum;

	private float m_animStartTime;

	private float m_animDuration = 0.2f;

	private bool m_isAnimating;

	private StringBuilder m_stringBuilder;

	private void Awake()
	{
		m_stringBuilder = new StringBuilder(16);
	}

	public void SetNum(int targetNum)
	{
		if (string.IsNullOrEmpty(numTxt.text))
		{
			m_startNum = 0;
		}
		else if (!int.TryParse(numTxt.text, out m_startNum))
		{
			m_startNum = 0;
		}
		m_targetNum = targetNum;
		m_animStartTime = Time.time;
		m_isAnimating = true;
		if (m_startNum == m_targetNum)
		{
			m_isAnimating = false;
			UpdateDisplayText(m_targetNum);
		}
	}

	private void Update()
	{
		if (m_isAnimating)
		{
			float num = Time.time - m_animStartTime;
			if (num / m_animDuration >= 1f)
			{
				m_isAnimating = false;
			}
			float t = EaseManager.Evaluate(Ease.OutCubic, null, num, m_animDuration, 0f, 0f);
			int value = Mathf.RoundToInt(Mathf.Lerp(m_startNum, m_targetNum, t));
			UpdateDisplayText(value);
		}
	}

	private void UpdateDisplayText(int value)
	{
		if (m_currentNum != value)
		{
			m_currentNum = value;
			m_stringBuilder.Clear();
			m_stringBuilder.Append(value);
			numTxt.text = m_stringBuilder.ToString();
		}
	}
}

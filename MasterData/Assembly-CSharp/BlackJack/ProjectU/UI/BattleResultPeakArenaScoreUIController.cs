using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultPeakArenaScoreUIController : UIControllerBase
{
	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public Action actionOnEnd;

	private int m_curScore;

	private int m_tarScore;

	private bool m_isStart;

	private float m_curTime;

	private const float m_lerpTime = 0.5f;

	public void Ready(int p1)
	{
		m_curScore = p1;
		SetScoreText(p1);
	}

	public void Play(int p1)
	{
		m_tarScore = p1;
		if (m_tarScore != m_curScore)
		{
			m_isStart = true;
			m_curTime = 0f;
		}
		else
		{
			NotifyEnd();
		}
	}

	public void SetScoreText(int p1)
	{
		m_text.text = p1.ToString();
	}

	private void Update()
	{
		if (m_isStart)
		{
			m_curTime += Time.deltaTime;
			if (m_curTime > 0.5f)
			{
				SetScoreText(m_tarScore);
				m_isStart = false;
				NotifyEnd();
			}
			else
			{
				float t = m_curTime / 0.5f;
				SetScoreText((int)Mathf.Lerp(m_curScore, m_tarScore, t));
			}
		}
	}

	private void NotifyEnd()
	{
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}
}

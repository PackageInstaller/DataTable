using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FishGameProgressBar : UIControllerBase
{
	[SerializeField]
	public float m_speed = 2f;

	public float m_minusSpeed = 2f;

	public float m_curVal;

	public bool m_isAdd;

	private float m_maxVal = 100f;

	public bool m_isStart;

	public Action EventOnWin;

	public Action EventOnLose;

	[AutoBind("./Fill", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	public void Init(ConfigDataFishInfo p1)
	{
		m_curVal = 30f;
		m_speed = (float)p1.ProgessSpeed / 10f;
		m_minusSpeed = (float)p1.OriginMinus / 10f;
		m_isStart = false;
		UpdatePercent();
	}

	public void SetIsAdd(bool p1)
	{
		m_isAdd = p1;
	}

	public void StartGame()
	{
		m_isStart = true;
		UpdatePercent();
	}

	public void Stop()
	{
		m_isStart = false;
	}

	public void UpdatePercent()
	{
		float fillAmount = m_curVal / m_maxVal;
		m_progressBar.fillAmount = fillAmount;
	}

	public void Tick(float p1)
	{
		OnTick(p1);
	}

	protected void OnTick(float p1)
	{
		if (!m_isStart)
		{
			return;
		}
		float num = (m_isAdd ? (m_speed * p1) : ((0f - m_minusSpeed) * p1));
		m_curVal += num;
		if (m_curVal >= m_maxVal)
		{
			m_curVal = m_maxVal;
			UpdatePercent();
			if (EventOnWin != null)
			{
				EventOnWin();
			}
			m_isStart = false;
		}
		else if (m_curVal <= 0f)
		{
			m_curVal = 0f;
			UpdatePercent();
			if (EventOnLose != null)
			{
				EventOnLose();
			}
			m_isStart = false;
		}
		else
		{
			UpdatePercent();
		}
	}
}

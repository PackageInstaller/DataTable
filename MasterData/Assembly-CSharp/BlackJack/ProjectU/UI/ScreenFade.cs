using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScreenFade
{
	private float m_curTime;

	private float m_duration;

	private int m_delayFrame;

	private bool m_isFadeIn;

	private bool m_isEnd;

	private Color m_color = Color.black;

	private Action m_onEnd;

	private Image m_image;

	public void Setup(Image p1)
	{
		m_image = p1;
	}

	public void FadeIn(float p1, Color p2, Action p3 = null)
	{
		if (m_onEnd != null)
		{
			m_onEnd();
		}
		m_curTime = 0f;
		m_duration = p1;
		m_color = p2;
		m_isFadeIn = true;
		m_delayFrame = 1;
		m_isEnd = false;
		m_onEnd = p3;
		if (p1 > 0f)
		{
			m_image.gameObject.SetActiveSafely(p2: true);
			m_image.color = new Color(m_color.r, m_color.g, m_color.b, 1f);
			return;
		}
		m_image.gameObject.SetActiveSafely(p2: false);
		if (p3 != null)
		{
			m_onEnd = null;
			p3();
		}
	}

	public void FadeOut(float p1, Color p2, Action p3 = null)
	{
		if (m_onEnd != null)
		{
			m_onEnd();
		}
		m_curTime = 0f;
		m_duration = p1;
		m_delayFrame = 0;
		m_color = p2;
		m_isFadeIn = false;
		m_isEnd = false;
		m_onEnd = p3;
		m_image.gameObject.SetActiveSafely(p2: true);
		if (p1 > 0f)
		{
			m_image.color = new Color(m_color.r, m_color.g, m_color.b, 0f);
			return;
		}
		m_image.color = new Color(m_color.r, m_color.g, m_color.b, 1f);
		if (p3 != null)
		{
			m_onEnd = null;
			p3();
		}
	}

	public bool IsFading()
	{
		return m_image.gameObject.activeSelf;
	}

	public void Update(float p1)
	{
		if (m_isEnd && m_onEnd != null)
		{
			Action onEnd = m_onEnd;
			m_onEnd = null;
			m_isEnd = false;
			onEnd();
		}
		if (!(m_curTime < m_duration))
		{
			return;
		}
		float num = 0f;
		if (m_delayFrame > 0)
		{
			m_delayFrame--;
		}
		else
		{
			m_curTime += p1;
			num = Mathf.Clamp01(m_curTime / m_duration);
		}
		if (m_isFadeIn)
		{
			num = 1f - num;
		}
		m_image.color = new Color(m_color.r, m_color.g, m_color.b, num);
		if (m_curTime >= m_duration)
		{
			m_curTime = (m_duration = 0f);
			if (m_isFadeIn)
			{
				m_image.gameObject.SetActiveSafely(p2: false);
			}
			if (m_onEnd != null)
			{
				m_isEnd = true;
			}
		}
	}
}

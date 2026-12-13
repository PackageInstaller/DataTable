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

	public void Setup(Image _1)
	{
		m_image = _1;
	}

	public void FadeIn(float _1, Color _1, Action _1 = null)
	{
		if (m_onEnd != null)
		{
			m_onEnd();
		}
		m_curTime = 0f;
		m_duration = _1;
		m_color = _1;
		m_isFadeIn = true;
		m_delayFrame = 1;
		m_isEnd = false;
		m_onEnd = _1;
		if (_1 > 0f)
		{
			m_image.gameObject.SetActiveSafely(_1: true);
			m_image.color = new Color(m_color.r, m_color.g, m_color.b, 1f);
			return;
		}
		m_image.gameObject.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			m_onEnd = null;
			_1();
		}
	}

	public void FadeOut(float _1, Color _1, Action _1 = null)
	{
		if (m_onEnd != null)
		{
			m_onEnd();
		}
		m_curTime = 0f;
		m_duration = _1;
		m_delayFrame = 0;
		m_color = _1;
		m_isFadeIn = false;
		m_isEnd = false;
		m_onEnd = _1;
		m_image.gameObject.SetActiveSafely(_1: true);
		if (_1 > 0f)
		{
			m_image.color = new Color(m_color.r, m_color.g, m_color.b, 0f);
			return;
		}
		m_image.color = new Color(m_color.r, m_color.g, m_color.b, 1f);
		if (_1 != null)
		{
			m_onEnd = null;
			_1();
		}
	}

	public bool IsFading()
	{
		return m_image.gameObject.activeSelf;
	}

	public void Update(float _1)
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
			m_curTime += _1;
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
				m_image.gameObject.SetActiveSafely(_1: false);
			}
			if (m_onEnd != null)
			{
				m_isEnd = true;
			}
		}
	}
}

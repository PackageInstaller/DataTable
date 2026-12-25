using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SpringMusicGameKeyboardHandler : MonoBehaviour
{
	private Action m_onLeftKeyDown;

	private Action m_onLeftKeyUp;

	private Action m_onRightKeyDown;

	private Action m_onRightKeyUp;

	private Action m_onDevKeyUp;

	public KeyCode LeftKey = KeyCode.D;

	public KeyCode RightKey = KeyCode.K;

	public void Init(Action p1, Action p2, Action p3, Action p4, Action p5 = null)
	{
		m_onLeftKeyDown = p1;
		m_onLeftKeyUp = p2;
		m_onRightKeyDown = p3;
		m_onRightKeyUp = p4;
		m_onDevKeyUp = p5;
	}

	private void Update()
	{
		if (Input.GetKeyDown(LeftKey) && m_onLeftKeyDown != null)
		{
			m_onLeftKeyDown();
		}
		if (Input.GetKeyUp(LeftKey) && m_onLeftKeyUp != null)
		{
			m_onLeftKeyUp();
		}
		if (Input.GetKeyDown(RightKey) && m_onRightKeyDown != null)
		{
			m_onRightKeyDown();
		}
		if (Input.GetKeyUp(RightKey) && m_onRightKeyUp != null)
		{
			m_onRightKeyUp();
		}
		if (Input.GetKeyUp(KeyCode.Tab) && m_onDevKeyUp != null)
		{
			m_onDevKeyUp();
		}
	}
}

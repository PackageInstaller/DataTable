using System;

namespace BlackJack.BJFramework.Runtime.UI;

[Serializable]
public class UIStateGroup
{
	public CommonUIStateController m_uiStateController;

	public string m_stateName;

	public UIStateExecuteMode m_executeMode;

	public UIStateGroup[] m_childList;

	private int m_playCompletedCount;

	private Action<bool> m_onEndAction;

	public void Play(Action<bool> p1)
	{
		m_onEndAction = p1;
		switch (m_executeMode)
		{
		case UIStateExecuteMode.Single:
			if (m_uiStateController == null)
			{
				SinglePlayOnEnd(p1: true);
			}
			else
			{
				m_uiStateController.SetToUIStateExtra(m_stateName, p2: false, p3: true, SinglePlayOnEnd);
			}
			break;
		case UIStateExecuteMode.Serial:
			SerialPlayOnEnd(p1: true);
			break;
		case UIStateExecuteMode.Parallel:
		{
			UIStateGroup[] childList = m_childList;
			for (int i = 0; i < childList.Length; i++)
			{
				childList[i].Play(ParallelPlayOnEnd);
			}
			break;
		}
		}
		m_playCompletedCount = 0;
	}

	public void SinglePlayOnEnd(bool p1)
	{
		FireOnEndAction(p1);
	}

	public void SerialPlayOnEnd(bool p1)
	{
		if (m_playCompletedCount == m_childList.Length)
		{
			FireOnEndAction(p1);
			Debug.LogError("SerialPlayOnEnd");
		}
		else
		{
			m_childList[m_playCompletedCount].Play(SerialPlayOnEnd);
			m_playCompletedCount++;
		}
	}

	public void ParallelPlayOnEnd(bool p1)
	{
		if (m_playCompletedCount == m_childList.Length)
		{
			FireOnEndAction(p1);
			Debug.LogError("ParallelPlayOnEnd");
		}
		else
		{
			m_playCompletedCount++;
		}
	}

	private void FireOnEndAction(bool p1)
	{
		if (m_onEndAction != null)
		{
			Action<bool> onEndAction = m_onEndAction;
			m_onEndAction = null;
			onEndAction(p1);
		}
	}
}

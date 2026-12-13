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

	public void Play(Action<bool> _1)
	{
		m_onEndAction = _1;
		switch (m_executeMode)
		{
		case UIStateExecuteMode.Single:
			if (m_uiStateController == null)
			{
				SinglePlayOnEnd(_1: true);
			}
			else
			{
				m_uiStateController.SetToUIStateExtra(m_stateName, _1: false, _1: true, SinglePlayOnEnd);
			}
			break;
		case UIStateExecuteMode.Serial:
			SerialPlayOnEnd(_1: true);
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

	public void SinglePlayOnEnd(bool _1)
	{
		FireOnEndAction(_1);
	}

	public void SerialPlayOnEnd(bool _1)
	{
		if (m_playCompletedCount == m_childList.Length)
		{
			FireOnEndAction(_1);
			Debug.LogError("SerialPlayOnEnd");
		}
		else
		{
			m_childList[m_playCompletedCount].Play(SerialPlayOnEnd);
			m_playCompletedCount++;
		}
	}

	public void ParallelPlayOnEnd(bool _1)
	{
		if (m_playCompletedCount == m_childList.Length)
		{
			FireOnEndAction(_1);
			Debug.LogError("ParallelPlayOnEnd");
		}
		else
		{
			m_playCompletedCount++;
		}
	}

	private void FireOnEndAction(bool _1)
	{
		if (m_onEndAction != null)
		{
			Action<bool> onEndAction = m_onEndAction;
			m_onEndAction = null;
			onEndAction(_1);
		}
	}
}

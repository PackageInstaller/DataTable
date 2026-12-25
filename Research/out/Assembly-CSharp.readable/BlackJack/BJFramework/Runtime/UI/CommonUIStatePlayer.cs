using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

public class CommonUIStatePlayer : MonoBehaviour
{
	public UIStateExecuteMode m_executeMode = UIStateExecuteMode.Serial;

	public UIStateGroup[] m_stateGroup;

	private int m_playCompletedCount;

	public void Play()
	{
		m_playCompletedCount = 0;
		switch (m_executeMode)
		{
		case UIStateExecuteMode.Single:
			Debug.LogError("Cannot Play with Single mode.");
			break;
		case UIStateExecuteMode.Serial:
			SerialPlayOnEnd(p1: true);
			break;
		case UIStateExecuteMode.Parallel:
		{
			UIStateGroup[] stateGroup = m_stateGroup;
			for (int i = 0; i < stateGroup.Length; i++)
			{
				stateGroup[i].Play(ParallelPlayOnEnd);
			}
			break;
		}
		}
	}

	public void SerialPlayOnEnd(bool p1)
	{
		if (m_playCompletedCount == m_stateGroup.Length)
		{
			Debug.LogError("Serial Play End");
		}
		else
		{
			m_stateGroup[m_playCompletedCount++].Play(SerialPlayOnEnd);
		}
	}

	public void ParallelPlayOnEnd(bool p1)
	{
		m_playCompletedCount++;
		if (m_playCompletedCount == m_stateGroup.Length)
		{
			Debug.LogError("Parallel Play End");
		}
	}
}

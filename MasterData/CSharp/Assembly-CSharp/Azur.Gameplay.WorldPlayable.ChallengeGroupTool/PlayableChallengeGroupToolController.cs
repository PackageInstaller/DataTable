using System.Collections.Generic;

namespace Azur.Gameplay.WorldPlayable.ChallengeGroupTool;

public class PlayableChallengeGroupToolController
{
	private readonly List<EPlayableTargetState> m_TargetStates = new List<EPlayableTargetState>();

	private int m_WorkingIndex = -1;

	public int WorkingIndex => m_WorkingIndex;

	public void Init(int targetCount)
	{
		m_TargetStates.Clear();
		for (int i = 0; i < targetCount; i++)
		{
			m_TargetStates.Add(EPlayableTargetState.Ready);
		}
		m_WorkingIndex = -1;
	}

	public EPlayableTargetState GetState(int index)
	{
		if (index < 0 || index >= m_TargetStates.Count)
		{
			return EPlayableTargetState.Finished;
		}
		return m_TargetStates.get_Item(index);
	}

	public bool TryStartTarget(int index, List<int> needCloseTargets)
	{
		needCloseTargets?.Clear();
		if (index < 0 || index >= m_TargetStates.Count)
		{
			return false;
		}
		if (m_TargetStates.get_Item(index) == EPlayableTargetState.Finished)
		{
			return false;
		}
		if (m_TargetStates.get_Item(index) == EPlayableTargetState.Working)
		{
			return false;
		}
		for (int i = 0; i < index; i++)
		{
			if (m_TargetStates.get_Item(i) == EPlayableTargetState.Working)
			{
				AddNeedCloseTarget(needCloseTargets, i);
			}
			m_TargetStates.set_Item(i, EPlayableTargetState.Finished);
		}
		if (m_WorkingIndex >= 0 && m_WorkingIndex != index)
		{
			AddNeedCloseTarget(needCloseTargets, m_WorkingIndex);
			m_TargetStates.set_Item(m_WorkingIndex, EPlayableTargetState.Finished);
		}
		m_TargetStates.set_Item(index, EPlayableTargetState.Working);
		m_WorkingIndex = index;
		return true;
	}

	public bool CloseCurrent(out int closedIndex)
	{
		closedIndex = -1;
		if (m_WorkingIndex < 0 || m_WorkingIndex >= m_TargetStates.Count)
		{
			return false;
		}
		closedIndex = m_WorkingIndex;
		m_TargetStates.set_Item(m_WorkingIndex, EPlayableTargetState.Finished);
		m_WorkingIndex = -1;
		return true;
	}

	public bool CloseAll(out int closedIndex)
	{
		closedIndex = -1;
		if (m_WorkingIndex >= 0 && m_WorkingIndex < m_TargetStates.Count)
		{
			closedIndex = m_WorkingIndex;
		}
		for (int i = 0; i < m_TargetStates.Count; i++)
		{
			m_TargetStates.set_Item(i, EPlayableTargetState.Finished);
		}
		m_WorkingIndex = -1;
		return closedIndex >= 0;
	}

	private void AddNeedCloseTarget(List<int> needCloseTargets, int index)
	{
		if (needCloseTargets != null && !needCloseTargets.Contains(index))
		{
			needCloseTargets.Add(index);
		}
	}
}

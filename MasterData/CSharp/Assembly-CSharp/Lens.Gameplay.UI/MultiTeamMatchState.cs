using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.UI;

public class MultiTeamMatchState
{
	private bool m_isLeader;

	private bool m_isReader;

	private List<EMultiTeamMatchState> m_States = new List<EMultiTeamMatchState>(4) { EMultiTeamMatchState.Common };

	public void Init(bool isLeader)
	{
		m_isLeader = isLeader;
		GetCurrentUIState();
	}

	public void Clear()
	{
		m_isLeader = false;
		m_States.Clear();
		m_States.Add(EMultiTeamMatchState.Common);
	}

	public EMultiTeamMatchState GetCurrentState()
	{
		if (m_States.Count > 0)
		{
			List<EMultiTeamMatchState> states = m_States;
			return states.get_Item(states.Count - 1);
		}
		return EMultiTeamMatchState.None;
	}

	public EMultiTeamUIState GetCurrentUIState()
	{
		EMultiTeamMatchState currentState = GetCurrentState();
		return GetCurrentUIStateByState(currentState);
	}

	public void ChangeMatchState(bool isMatching)
	{
		StartMatching(isMatching);
		EventDispatch();
	}

	public void ChangeStartReaderState(bool isStartReader)
	{
		StartStartReady(isStartReader);
		EventDispatch();
	}

	public void SetReady(bool isReady)
	{
		m_isReader = isReady;
		if (m_isReader && m_States.Contains(EMultiTeamMatchState.StartReady))
		{
			m_States.Remove(EMultiTeamMatchState.StartReady);
		}
		EventDispatch();
	}

	private void EventDispatch()
	{
		EMultiTeamUIState currentUIState = GetCurrentUIState();
		VarList varList = VarList.Get();
		varList.AddInt((int)currentUIState);
		EventAdapter<EMultiTeamEvents>.instance.DispatchEvent(EMultiTeamEvents.MultiTeamTopUIState, varList);
	}

	private void StartMatching(bool isMatching)
	{
		if (isMatching)
		{
			if (!m_States.Contains(EMultiTeamMatchState.Matching))
			{
				m_States.Add(EMultiTeamMatchState.Matching);
			}
		}
		else if (m_States.Contains(EMultiTeamMatchState.Matching))
		{
			m_States.Remove(EMultiTeamMatchState.Matching);
		}
	}

	private void StartStartReady(bool isStartReady)
	{
		if (isStartReady)
		{
			if (!m_States.Contains(EMultiTeamMatchState.StartReady))
			{
				m_States.Add(EMultiTeamMatchState.StartReady);
			}
			else
			{
				MJLog.LogError("MultiTeamMatchState already started", ELogModule.MultiTeam);
			}
		}
		else if (m_States.Contains(EMultiTeamMatchState.StartReady))
		{
			m_States.Remove(EMultiTeamMatchState.StartReady);
		}
	}

	private EMultiTeamUIState GetCurrentUIStateByState(EMultiTeamMatchState state)
	{
		EMultiTeamUIState result = EMultiTeamUIState.None;
		if (state == EMultiTeamMatchState.Common)
		{
			result = EMultiTeamUIState.Common;
		}
		else if (state == EMultiTeamMatchState.Matching && !m_States.Contains(EMultiTeamMatchState.StartReady))
		{
			result = EMultiTeamUIState.Matching;
		}
		else if (state == EMultiTeamMatchState.StartReady && !m_States.Contains(EMultiTeamMatchState.Matching))
		{
			result = (m_isLeader ? EMultiTeamUIState.LeaderStartReady : EMultiTeamUIState.TeamAcceptReady);
		}
		else if (m_States.Contains(EMultiTeamMatchState.Matching) && m_States.Contains(EMultiTeamMatchState.StartReady))
		{
			result = (m_isLeader ? EMultiTeamUIState.LeaderMatchingAndStartReady : EMultiTeamUIState.TeamMatchingAndStartReady);
		}
		return result;
	}
}

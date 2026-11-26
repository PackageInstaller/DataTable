using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class StateMachine
{
	private Dictionary<EStateType, StateBase> m_states;

	private StateBase curState;

	public EStateType prevStateType { get; private set; }

	public EStateType curStateType { get; private set; }

	public StateMachine()
	{
		m_states = new Dictionary<EStateType, StateBase>();
	}

	public void AddState<T>(EStateType type) where T : StateBase, new()
	{
		m_states.Add(type, new T());
	}

	public void ChangeState(EStateType type, VarList varList = null)
	{
		if (type == curStateType)
		{
			return;
		}
		curState?.OnExit();
		curState = null;
		prevStateType = curStateType;
		curStateType = type;
		if (m_states.TryGetValue(type, out var value))
		{
			curState = value;
			if (varList != null)
			{
				curState.OnEnter(varList);
			}
			else
			{
				curState.OnEnter();
			}
		}
		AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.CVStateChanged);
	}

	public void EnterScenario()
	{
		foreach (KeyValuePair<EStateType, StateBase> state in m_states)
		{
			state.Value.OnEnterScenario();
		}
	}

	public void ExitScenario()
	{
		foreach (KeyValuePair<EStateType, StateBase> state in m_states)
		{
			state.Value.OnExitScenario();
		}
	}

	public void Destroy()
	{
		curState?.OnExit();
		curState = null;
		foreach (KeyValuePair<EStateType, StateBase> state in m_states)
		{
			state.Value.Destroy();
		}
		m_states.Clear();
	}
}

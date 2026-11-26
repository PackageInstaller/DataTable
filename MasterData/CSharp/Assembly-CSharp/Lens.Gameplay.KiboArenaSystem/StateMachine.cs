using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;

namespace Lens.Gameplay.KiboArenaSystem;

public class StateMachine<TState> where TState : Enum
{
	private readonly Dictionary<TState, IState<TState>> _states = new Dictionary<TState, IState<TState>>();

	public IState<TState> _currentState;

	public TState CurrentStateType
	{
		get
		{
			if (_currentState == null)
			{
				return default;
			}
			return _currentState.StateType;
		}
	}

	public void AddState(IState<TState> state)
	{
		if (!_states.ContainsKey(state.StateType))
		{
			_states.Add(state.StateType, state);
		}
	}

	public bool ChangeState(TState newStateType, VarList args = null)
	{
		if (!_states.TryGetValue(newStateType, out var value))
		{
			return false;
		}
		TState fromState = ((_currentState != null) ? _currentState.StateType : default(TState));
		if (_currentState != null && !_currentState.CanExit(newStateType, args))
		{
			return false;
		}
		if (!value.CanEnter(fromState, args))
		{
			return false;
		}
		_currentState?.OnExit(args);
		_currentState = value;
		_currentState.OnEnter(args);
		return true;
	}

	public bool ForceChangeState(TState newStateType, VarList args = null)
	{
		if (!_states.TryGetValue(newStateType, out var value))
		{
			return false;
		}
		_currentState?.OnExit(args);
		_currentState = value;
		_currentState.OnEnter(args);
		return true;
	}

	public void Update()
	{
		_currentState?.OnUpdate();
	}

	public void Dispose()
	{
		_currentState?.OnExit(null);
		foreach (IState<TState> value in _states.Values)
		{
			value.OnDispose();
		}
		_states.Clear();
		_currentState = null;
	}
}

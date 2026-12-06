using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.State;

public class StateManager : IDisposable
{
	private Dictionary<string, IState> _stateCache;

	private Stack<IState> _currentState;

	private string _currentStateName;

	private int _popAllStateCount = -1;

	public void Dispose()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<IState> enumerator = _currentState.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.OnExit();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		_currentState.Clear();
		_stateCache.Clear();
	}

	public void CacheState<T>() where T : IState, new()
	{
		_stateCache.set_Item(typeof(T).Name, (IState)new T());
	}

	public void UncacheState<T>() where T : IState, new()
	{
		_stateCache.Remove(typeof(T).Name);
	}

	public IState CurrentState()
	{
		if (_currentState.Count != 0)
		{
			return _currentState.Peek();
		}
		return null;
	}

	public bool ContainState<T>()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<IState> enumerator = _currentState.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetType() == typeof(T))
				{
					return true;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return false;
	}

	public void ChangeState<T>() where T : IState, new()
	{
		IState state = CurrentState();
		IState state2 = GetState<T>();
		if (state != null && state != state2)
		{
			state.OnExit();
			_currentState.Pop();
		}
		_currentState.Push(state2);
		_currentStateName = state2.GetType().Name;
		try
		{
			state2.OnEnter();
		}
		catch (Exception ex)
		{
			_currentState.Pop();
			if (state != null)
			{
				state.OnEnter();
				_currentState.Push(state);
			}
			Debug.LogError($"Change state {typeof(T)} error with {ex.StackTrace}");
		}
	}

	public void PushState<T>() where T : IState, new()
	{
		IState state = CurrentState();
		IState state2 = GetState<T>();
		if (state != null)
		{
			if (state.GetType() == state2.GetType())
			{
				return;
			}
			state.OnOverlap();
		}
		_currentStateName = state2.GetType().Name;
		_currentState.Push(state2);
		try
		{
			state2.OnEnter();
		}
		catch (Exception ex)
		{
			_currentState.Pop();
			state?.OnResume();
			Debug.LogError("Change State Error." + _currentStateName + " with: " + ex.Message);
		}
	}

	public void PopState()
	{
		IState state = CurrentState();
		if (state != null)
		{
			state.OnExit();
			_currentState.Pop();
		}
		CurrentState()?.OnResume();
	}

	public void PopToState<T>() where T : IState, new()
	{
		PopToState<T>(resume: true);
	}

	public void PopAllState()
	{
		if (_popAllStateCount != Time.frameCount)
		{
			_popAllStateCount = Time.frameCount;
			while (_currentState != null && _currentState.Count > 0)
			{
				_currentState.Peek().OnExit();
				_currentState.Pop();
			}
		}
	}

	public void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<IState> enumerator = _currentState.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Update();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private StateManager()
	{
		_stateCache = new Dictionary<string, IState>();
		_currentState = new Stack<IState>();
	}

	private IState GetState<T>() where T : IState, new()
	{
		string name = typeof(T).Name;
		if (_stateCache.TryGetValue(name, out var value))
		{
			_stateCache.Remove(name);
			return value;
		}
		return new T();
	}

	private void PopToState<T>(bool resume)
	{
		int count = _currentState.Count;
		while (_currentState.Count > 0)
		{
			IState state = _currentState.Peek();
			if (state.GetType() == typeof(T))
			{
				if ((count != _currentState.Count) & resume)
				{
					state.OnResume();
				}
				break;
			}
			state.OnExit();
			_currentState.Pop();
		}
	}
}

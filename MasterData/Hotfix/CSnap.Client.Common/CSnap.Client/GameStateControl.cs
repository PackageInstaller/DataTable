#define LOG_PUBLISH
using System;
using System.Collections;
using System.Reflection;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class GameStateControl
{
	private MonoBehaviour _host;

	private GameState _state;

	private GameState _newState;

	private int _eState;

	private int _ePrevState;

	private int _newEState;

	private int _stateInvalid;

	private Coroutine _startCoroutine;

	private Coroutine _endCoroutine;

	private GameStateAdditional enterGameStateAdditional;

	public Action<int, int> GameStateChangeEvent { get; set; }

	public int NewEstate => _newEState;

	public int EState
	{
		get
		{
			return _eState;
		}
		private set
		{
			int eState = _eState;
			if (eState != value)
			{
				_eState = value;
				GameStateChangeEvent?.Invoke(eState, value);
				CSnapLogInstance.Publish($"[GameState]:Set NewState = {_eState},oldState is {eState}");
			}
			else
			{
				CSnapLogInstance.Error($"[GameState]:Set SameState = {_eState}");
			}
		}
	}

	public void Init(MonoBehaviour host)
	{
		_host = host;
		_host.StartCoroutine(DoUpdate());
	}

	public void SetGameState<T>(GameStateAdditional additional) where T : GameState
	{
		SetGameState<T>();
		enterGameStateAdditional = additional;
	}

	public void SetGameState<T>() where T : GameState
	{
		enterGameStateAdditional.Reset();
		T newState = Activator.CreateInstance<T>();
		if (typeof(T).GetCustomAttributes(typeof(GameStateAttribute), inherit: false)[0] is GameStateAttribute { State: var state })
		{
			if (state == _eState)
			{
				Log.Error($"[GameStateControl]SetGameState: Trying set the same state {state}");
				return;
			}
			_newEState = state;
			_newState = newState;
			Log.Publish($"[GameStateControl] SetGameState: {state}");
		}
		else
		{
			Log.Error("[GameStateControl] SetGameState but attr null");
		}
	}

	public void SetGameState(string assemblyName, string className, GameStateAdditional additional)
	{
		SetGameState(assemblyName, className);
		enterGameStateAdditional = additional;
	}

	public void SetGameState(string assemblyName, string className)
	{
		enterGameStateAdditional.Reset();
		Assembly assembly = Assembly.Load(assemblyName);
		Type type = assembly.GetType(className);
		if (type == null)
		{
			Log.Error("[GameStateControl] SetGameState: Class " + className + " not found or not a GameState");
			return;
		}
		GameState newState = assembly.CreateInstance(className) as GameState;
		if (type.GetCustomAttributes(typeof(GameStateAttribute), inherit: false)[0] is GameStateAttribute { State: var state })
		{
			if (state == _eState)
			{
				Log.Error($"[GameStateControl]SetGameState: Trying set the same state {state}");
				return;
			}
			_newEState = state;
			_newState = newState;
			Log.Publish($"[GameStateControl] SetGameState: {state}");
		}
		else
		{
			Log.Error("[GameStateControl] SetGameState but attr null");
		}
	}

	private IEnumerator DoUpdate()
	{
		while (_host != null)
		{
			yield return null;
			_state?.OnUpdate(Time.deltaTime);
			if (_newEState != _stateInvalid)
			{
				if (EventSystem.current != null && EventSystem.current.currentInputModule != null)
				{
					EventSystem.current.currentInputModule.DeactivateModule();
				}
				GameState oldStateObj = _state;
				if (oldStateObj != null)
				{
					Debug.Log($"[GameStateControl]:oldState {oldStateObj} End");
					yield return SafeExecuteCoroutine(oldStateObj.End(_newState));
				}
				_ePrevState = _eState;
				EState = _newEState;
				_state = _newState;
				_newEState = _stateInvalid;
				_newState = null;
				if (EventSystem.current != null && EventSystem.current.currentInputModule != null)
				{
					EventSystem.current.currentInputModule.ActivateModule();
				}
				if (_state != null)
				{
					Debug.Log($"[GameStateControl]:newState {_state} Start");
					yield return SafeExecuteCoroutine(_state.Start(oldStateObj, enterGameStateAdditional));
				}
				else
				{
					Debug.LogError($"[GameStateControl]:newState NULL,old is {oldStateObj}");
				}
			}
		}
	}

	private IEnumerator SafeExecuteCoroutine(IEnumerator coroutine)
	{
		while (true)
		{
			try
			{
				if (!coroutine.MoveNext())
				{
					break;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("An error occurred in Coroutine: " + ex.ToString() + " !!!!");
				break;
			}
			yield return coroutine.Current;
		}
	}

	public void Clear()
	{
		_host?.StopAllCoroutines();
		_host = null;
	}
}

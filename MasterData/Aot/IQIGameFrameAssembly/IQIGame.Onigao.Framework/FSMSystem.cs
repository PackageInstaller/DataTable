using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class FSMSystem<TStateId, TEventId> : IDisposable where TStateId : IComparable where TEventId : IComparable
{
	private EqualityComparer<TStateId> _stateIdComparer;

	public TStateId currentStateId { get; protected set; }

	public virtual string currentStateName => currentStateId.ToString();

	public FSMState<TStateId, TEventId> currentState { get; protected set; }

	public bool isActive { get; protected set; }

	private Dictionary<TStateId, FSMState<TStateId, TEventId>> _states { get; } = new Dictionary<TStateId, FSMState<TStateId, TEventId>>();

	public int Count => _states.Count;

	public event Action<TStateId> onFsmStarted;

	public event Action<TStateId, TStateId> onStateChanged;

	public FSMSystem()
	{
		_stateIdComparer = EqualityComparer<TStateId>.Default;
	}

	public virtual void AddState(FSMState<TStateId, TEventId> state)
	{
		if (_states.ContainsKey(state.stateId))
		{
			LogGame.LogError("[FSMSystem|AddState] Can't add state: state is already present,stateId:" + state.stateId);
			return;
		}
		state.SetFSM(this);
		_states.Add(state.stateId, state);
		state.OnInit();
	}

	public void Start(TStateId initStateId)
	{
		if (!TryGetState(initStateId, out var value))
		{
			TStateId val = initStateId;
			LogGame.LogError("[FSMSystem|Start] start failed,not found state,stateId:" + val);
			return;
		}
		currentStateId = initStateId;
		currentState = value;
		Activate();
		currentState.active = true;
		currentState.OnEnter(default);
		onFsmStarted?.Invoke(currentStateId);
	}

	public void Stop()
	{
		if (currentState != null)
		{
			currentState.active = false;
			currentState.OnExit();
			currentStateId = default;
			currentState = null;
			DeActivate();
		}
	}

	public void ChangeState(TStateId stateId)
	{
		if (!isActive)
		{
			LogGame.LogError("[FSMSystem|ChangeState] fsm not start or not active");
		}
		else
		{
			if (_stateIdComparer.Equals(stateId, currentStateId) || !currentState.IsNextStateValid(stateId))
			{
				return;
			}
			if (!TryGetState(stateId, out var value))
			{
				TStateId val = stateId;
				LogGame.LogError("[FSMSystem|ChangeState] change state is not found,stateId:" + val);
				return;
			}
			FSMState<TStateId, TEventId> fSMState = currentState;
			TStateId stateId2 = fSMState.stateId;
			if (fSMState != null)
			{
				fSMState.active = false;
				fSMState.OnExit();
			}
			currentState = value;
			currentStateId = stateId;
			currentState.active = true;
			currentState.OnEnter(stateId2);
			onStateChanged?.Invoke(stateId2, stateId);
		}
	}

	public void Activate()
	{
		if (currentState == null)
		{
			LogGame.LogError("[FSMSystem|Activate] Can't activate FSMSystem: No starting state has been defined");
		}
		else
		{
			isActive = true;
		}
	}

	public void DeActivate()
	{
		isActive = false;
	}

	public virtual void UpdateFSM(float deltaTime)
	{
		if (isActive)
		{
			currentState?.OnUpdate(deltaTime);
		}
	}

	public virtual bool TryGetState(TStateId stateId, out FSMState<TStateId, TEventId> value)
	{
		return _states.TryGetValue(stateId, out value);
	}

	public virtual bool TryGetState<T>(TStateId stateId, out T result) where T : FSMState<TStateId, TEventId>
	{
		if (_states.TryGetValue(stateId, out var value))
		{
			result = value as T;
			return result != null;
		}
		result = null;
		return false;
	}

	public virtual void BroadcastEvent(TEventId eventId, params object[] args)
	{
		if (currentState != null)
		{
			currentState.OnEvent(eventId, args);
		}
	}

	public virtual void Dispose()
	{
		if (currentState != null)
		{
			currentState.active = false;
			currentState.OnExit();
		}
		foreach (KeyValuePair<TStateId, FSMState<TStateId, TEventId>> state in _states)
		{
			state.Value.Dispose();
		}
		_states.Clear();
	}
}

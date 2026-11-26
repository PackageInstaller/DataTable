using System.Collections.Generic;
using AK.Wwise;
using Lens.Gameplay.Struct;

namespace Azur.Gameplay;

public class MutexGroup : IMutexGroup
{
	private Dictionary<string, AudioState> _stateDict = new Dictionary<string, AudioState>();

	private PriorityCachedStateController<AudioState, object> _stateController;

	public AudioStateGroup data { get; private set; }

	public string groupName => data.groupName;

	public AudioState currentState => _stateController.currentState;

	public int cachedCount => _stateController.cachedCount;

	public void Initialize(AudioStateGroup groupData)
	{
		data = groupData;
		_stateController = new PriorityCachedStateController<AudioState, object>(highPriorityOverrideLow: false);
		_stateController.onSetState = OnTriggerAudio;
		if (data.list == null)
		{
			return;
		}
		foreach (AudioState item in data.list)
		{
			_stateDict.set_Item(item.state, item);
			_stateController.RegistState(item);
		}
	}

	private bool ValidateState(string stateName, out AudioState state)
	{
		if (!_stateDict.TryGetValue(stateName, out state))
		{
			return false;
		}
		return true;
	}

	public bool SetState(string stateName, object token)
	{
		if (token == null)
		{
			return false;
		}
		if (!ValidateState(stateName, out var state))
		{
			return false;
		}
		return _stateController.SetState(state, token);
	}

	private void OnTriggerAudio(AudioState newState, AudioState oldState, object token)
	{
		if (newState != null)
		{
			AudioManager.SetState(groupName, newState.state);
			_ = oldState?.state;
		}
	}

	public void ClearState()
	{
		_stateController.Clear();
	}

	public bool RemoveState(string stateName, object token)
	{
		if (token == null)
		{
			return false;
		}
		if (!ValidateState(stateName, out var state))
		{
			return false;
		}
		return _stateController.RemoveState(state, token);
	}

	public int GetStateReferenceCount(string stateName)
	{
		if (ValidateState(stateName, out var state))
		{
			return _stateController.GetStateTokenCount(state);
		}
		return 0;
	}
}

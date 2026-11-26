using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Timeline;

public class TimelineStateMachine
{
	private readonly TimelineStateMachineAssetSOData _asset;

	private const string _noneStateName = "None";

	private Dictionary<string, Dictionary<string, string>> _stateChangeMap;

	private Dictionary<string, string> _loopClipByState;

	private Dictionary<string, string> _autoNextStateByState;

	private HashSet<string> _excludedStateIds;

	private static readonly List<string> s_empty = new List<string>();

	private bool _lookupBuilt;

	public static TimelineStateMachine Empty { get; } = new TimelineStateMachine(null);

	public TimelineStateMachine(TimelineStateMachineAssetSOData asset)
	{
		_asset = asset;
	}

	public void ConfigureForLoading(string timelineName, string[] excludedStateIds = null)
	{
		_excludedStateIds = ((excludedStateIds != null) ? new HashSet<string>(excludedStateIds) : null);
		_lookupBuilt = false;
	}

	private StateNodeSOData GetStateNodeByGuid(TimelineStateMachineAssetSOData asset, string guid)
	{
		return asset.states.Find((StateNodeSOData s) => s.guid.value == guid);
	}

	private void EnsureLookupBuilt()
	{
		if (_lookupBuilt)
		{
			return;
		}
		_lookupBuilt = true;
		_stateChangeMap = new Dictionary<string, Dictionary<string, string>>();
		_loopClipByState = new Dictionary<string, string>();
		_autoNextStateByState = new Dictionary<string, string>();
		if (_asset == null)
		{
			return;
		}
		foreach (StateNodeSOData state in _asset.states)
		{
			if (!string.IsNullOrEmpty(state.loopClipName.value))
			{
				_loopClipByState.set_Item(state.stateName.value, state.loopClipName.value);
			}
		}
		foreach (StateNodeSOData state2 in _asset.states)
		{
			if (!string.IsNullOrEmpty(state2.autoNextStateGuid.value))
			{
				StateNodeSOData stateNodeByGuid = GetStateNodeByGuid(_asset, state2.autoNextStateGuid.value);
				if (stateNodeByGuid != null && !string.IsNullOrEmpty(stateNodeByGuid.stateName.value))
				{
					_autoNextStateByState.set_Item(state2.stateName.value, stateNodeByGuid.stateName.value);
				}
			}
		}
		foreach (StateTransitionSOData transition in _asset.transitions)
		{
			if (string.IsNullOrEmpty(transition.name.value))
			{
				continue;
			}
			StateNodeSOData stateNodeByGuid2 = GetStateNodeByGuid(_asset, transition.fromStateGuid.value);
			StateNodeSOData stateNodeByGuid3 = GetStateNodeByGuid(_asset, transition.toStateGuid.value);
			if (stateNodeByGuid2 != null && stateNodeByGuid3 != null)
			{
				if (!_stateChangeMap.TryGetValue(stateNodeByGuid2.stateName.value, out var value))
				{
					_stateChangeMap.set_Item(stateNodeByGuid2.stateName.value, value = new Dictionary<string, string>());
				}
				value.set_Item(stateNodeByGuid3.stateName.value, transition.name.value);
			}
		}
	}

	private bool IsExcluded(string stateName)
	{
		if (_excludedStateIds != null && !string.IsNullOrEmpty(stateName))
		{
			return _excludedStateIds.Contains(stateName);
		}
		return false;
	}

	public string GetNextStateTransitionAssetName(string currentState, string targetState)
	{
		EnsureLookupBuilt();
		if (string.IsNullOrEmpty(targetState))
		{
			return null;
		}
		string key = (string.IsNullOrEmpty(currentState) ? "None" : currentState);
		string value = null;
		if (_stateChangeMap.TryGetValue(key, out var value2))
		{
			value2.TryGetValue(targetState, out value);
		}
		if (!string.IsNullOrEmpty(value))
		{
			return value;
		}
		return _loopClipByState.GetValueOrDefault(targetState);
	}

	public bool GetIsTransition(string currentState, string clipName)
	{
		EnsureLookupBuilt();
		if (string.IsNullOrEmpty(currentState) || currentState == "None")
		{
			return false;
		}
		if (_loopClipByState.TryGetValue(currentState, out var value))
		{
			return value != clipName;
		}
		return false;
	}

	public string GetStableClipByState(string state)
	{
		EnsureLookupBuilt();
		if (string.IsNullOrEmpty(state) || IsExcluded(state))
		{
			return null;
		}
		return _loopClipByState.GetValueOrDefault(state);
	}

	public bool TryGetAutoNextState(string state, out string targetState)
	{
		targetState = null;
		EnsureLookupBuilt();
		if (string.IsNullOrEmpty(state) || IsExcluded(state))
		{
			return false;
		}
		if (!_autoNextStateByState.TryGetValue(state, out targetState))
		{
			return false;
		}
		if (IsExcluded(targetState))
		{
			targetState = null;
			return false;
		}
		return true;
	}

	public bool TryResolveRequestedPlay(string currentState, string currentClip, string targetState, bool forceStableClip, out TimelinePlayRequest request)
	{
		request = default;
		if (string.IsNullOrEmpty(targetState) || IsExcluded(targetState))
		{
			return false;
		}
		string text = (forceStableClip ? GetStableClipByState(targetState) : GetNextStateTransitionAssetName(currentState, targetState));
		if (string.IsNullOrEmpty(text) || text == "None")
		{
			return false;
		}
		request = new TimelinePlayRequest(targetState, text);
		return true;
	}

	public bool TryResolveNextPlay(string currentState, string currentClip, string requestedNextState, out TimelinePlayRequest request)
	{
		request = default;
		if (string.IsNullOrEmpty(currentState) || currentState == "None" || IsExcluded(currentState))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(requestedNextState))
		{
			return TryResolveRequestedPlay(currentState, currentClip, requestedNextState, forceStableClip: false, out request);
		}
		if (GetIsTransition(currentState, currentClip))
		{
			return TryResolveRequestedPlay(currentState, currentClip, currentState, forceStableClip: true, out request);
		}
		if (TryGetAutoNextState(currentState, out var targetState))
		{
			return TryResolveRequestedPlay(currentState, currentClip, targetState, forceStableClip: false, out request);
		}
		return TryResolveRequestedPlay(currentState, currentClip, currentState, forceStableClip: true, out request);
	}

	public List<string> GetOutgoingTransitionAssetKeys(string fromStateId)
	{
		EnsureLookupBuilt();
		if (string.IsNullOrEmpty(fromStateId) || IsExcluded(fromStateId))
		{
			return s_empty;
		}
		List<string> list = new List<string>();
		if (_stateChangeMap.TryGetValue(fromStateId, out var value))
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				if (!IsExcluded(item.Key) && !string.IsNullOrEmpty(item.Value))
				{
					list.Add(item.Value);
				}
			}
		}
		if (TryGetAutoNextState(fromStateId, out var targetState))
		{
			string nextStateTransitionAssetName = GetNextStateTransitionAssetName(fromStateId, targetState);
			if (!string.IsNullOrEmpty(nextStateTransitionAssetName) && !list.Contains(nextStateTransitionAssetName))
			{
				list.Add(nextStateTransitionAssetName);
			}
		}
		return list;
	}

	public List<string> BuildKeepLoadingKeysForFocus(string currentState, string focusKey)
	{
		if (string.IsNullOrEmpty(focusKey))
		{
			return new List<string>();
		}
		EnsureLookupBuilt();
		if (string.IsNullOrEmpty(currentState) || IsExcluded(currentState))
		{
			return new List<string> { focusKey };
		}
		HashSet<string> hashSet = new HashSet<string> { focusKey };
		if (_loopClipByState.TryGetValue(currentState, out var value))
		{
			hashSet.Add(value);
		}
		if (_stateChangeMap.TryGetValue(currentState, out var value2))
		{
			foreach (KeyValuePair<string, string> item in value2)
			{
				if (!IsExcluded(item.Key) && !string.IsNullOrEmpty(item.Value))
				{
					hashSet.Add(item.Value);
				}
			}
		}
		List<string> list = new List<string>(hashSet.Count);
		foreach (string item2 in hashSet)
		{
			list.Add(item2);
		}
		return list;
	}

	public static string BuildClipFilePath(string timelineName, string assetName)
	{
		if (string.IsNullOrEmpty(timelineName) || string.IsNullOrEmpty(assetName))
		{
			return null;
		}
		return timelineName + "/timeline_" + assetName + ".playable";
	}
}

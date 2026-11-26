using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Runtime;

public class FsmParameterChangeListeners
{
	private Dictionary<int, List<Action<bool>>> _boolListeners = new Dictionary<int, List<Action<bool>>>();

	private Dictionary<int, List<Action<float>>> _floatListeners = new Dictionary<int, List<Action<float>>>();

	private Dictionary<int, List<Action<int>>> _intListeners = new Dictionary<int, List<Action<int>>>();

	private Dictionary<int, List<Action<bool>>> _triggerListeners = new Dictionary<int, List<Action<bool>>>();

	private Dictionary<int, List<Action<string>>> _stringListeners = new Dictionary<int, List<Action<string>>>();

	public void RegisterBoolListener(int parameterIndex, Action<bool> callback)
	{
		if (!_boolListeners.TryGetValue(parameterIndex, out var value))
		{
			value = new List<Action<bool>>();
			_boolListeners.set_Item(parameterIndex, value);
		}
		if (!value.Contains(callback))
		{
			value.Add(callback);
		}
	}

	public void RegisterFloatListener(int parameterIndex, Action<float> callback)
	{
		if (!_floatListeners.TryGetValue(parameterIndex, out var value))
		{
			value = new List<Action<float>>();
			_floatListeners.set_Item(parameterIndex, value);
		}
		if (!value.Contains(callback))
		{
			value.Add(callback);
		}
	}

	public void RegisterIntListener(int parameterIndex, Action<int> callback)
	{
		if (!_intListeners.TryGetValue(parameterIndex, out var value))
		{
			value = new List<Action<int>>();
			_intListeners.set_Item(parameterIndex, value);
		}
		if (!value.Contains(callback))
		{
			value.Add(callback);
		}
	}

	public void RegisterTriggerListener(int parameterIndex, Action<bool> callback)
	{
		if (!_triggerListeners.TryGetValue(parameterIndex, out var value))
		{
			value = new List<Action<bool>>();
			_triggerListeners.set_Item(parameterIndex, value);
		}
		if (!value.Contains(callback))
		{
			value.Add(callback);
		}
	}

	public void registerStringListener(int parameterIndex, Action<string> callback)
	{
		if (!_stringListeners.TryGetValue(parameterIndex, out var value))
		{
			value = new List<Action<string>>();
			_stringListeners.set_Item(parameterIndex, value);
		}
		if (!value.Contains(callback))
		{
			value.Add(callback);
		}
	}

	public void UnregisterBoolListener(int parameterIndex, Action<bool> callback)
	{
		if (_boolListeners.TryGetValue(parameterIndex, out var value))
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				_boolListeners.Remove(parameterIndex);
			}
		}
	}

	public void UnregisterFloatListener(int parameterIndex, Action<float> callback)
	{
		if (_floatListeners.TryGetValue(parameterIndex, out var value))
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				_floatListeners.Remove(parameterIndex);
			}
		}
	}

	public void UnregisterIntListener(int parameterIndex, Action<int> callback)
	{
		if (_intListeners.TryGetValue(parameterIndex, out var value))
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				_intListeners.Remove(parameterIndex);
			}
		}
	}

	public void UnregisterTriggerListener(int parameterIndex, Action<bool> callback)
	{
		if (_triggerListeners.TryGetValue(parameterIndex, out var value))
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				_triggerListeners.Remove(parameterIndex);
			}
		}
	}

	public void unregisterStringListener(int parameterIndex, Action<string> callback)
	{
		if (_stringListeners.TryGetValue(parameterIndex, out var value))
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				_stringListeners.Remove(parameterIndex);
			}
		}
	}

	public void TriggerBoolChange(int parameterIndex, bool newValue)
	{
		if (_boolListeners.TryGetValue(parameterIndex, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i)?.Invoke(newValue);
			}
		}
	}

	public void TriggerFloatChange(int parameterIndex, float newValue)
	{
		if (_floatListeners.TryGetValue(parameterIndex, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i)?.Invoke(newValue);
			}
		}
	}

	public void TriggerIntChange(int parameterIndex, int newValue)
	{
		if (_intListeners.TryGetValue(parameterIndex, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i)?.Invoke(newValue);
			}
		}
	}

	public void TriggerTriggerChange(int parameterIndex, bool newValue)
	{
		if (_triggerListeners.TryGetValue(parameterIndex, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i)?.Invoke(newValue);
			}
		}
	}

	public void TriggerStringChange(int parameterIndex, string newValue)
	{
		if (_stringListeners.TryGetValue(parameterIndex, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i)?.Invoke(newValue);
			}
		}
	}

	public void ClearAll()
	{
		_boolListeners.Clear();
		_floatListeners.Clear();
		_intListeners.Clear();
		_triggerListeners.Clear();
		_stringListeners.Clear();
	}
}

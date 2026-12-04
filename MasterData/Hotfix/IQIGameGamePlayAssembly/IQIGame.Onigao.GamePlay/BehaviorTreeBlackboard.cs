using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class BehaviorTreeBlackboard
{
	private Dictionary<string, object> _data = new Dictionary<string, object>();

	public HomeLandNpcEntity npcEntity { get; set; }

	public void SetValue<T>(string key, T value)
	{
		_data.set_Item(key, (object)value);
	}

	public T GetValue<T>(string key, T defaultValue = default(T))
	{
		if (_data.TryGetValue(key, out var value))
		{
			return (T)value;
		}
		return defaultValue;
	}

	public bool HasValue(string key)
	{
		return _data.ContainsKey(key);
	}

	public void RemoveValue(string key)
	{
		_data.Remove(key);
	}

	public void Clear()
	{
		_data.Clear();
	}

	public void Reset()
	{
		_data.Clear();
		npcEntity = null;
	}
}

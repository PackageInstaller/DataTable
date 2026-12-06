using System.Collections.Generic;
using UnityEngine;

public class MapWeatherTrigger
{
	private WeatherData _weatherData;

	private bool _firstTime = true;

	private bool _active;

	private int _roundTick;

	private int _durationTick;

	private int _waitTick;

	private int _firstTriggerRound;

	private int _nextTriggerInterval;

	private List<Dictionary<string, object>> _record = new List<Dictionary<string, object>>();

	public MapWeatherTrigger(WeatherData weatherData)
	{
		_weatherData = weatherData;
		_active = false;
		_firstTriggerRound = Random.Range(_weatherData.minStartRound, _weatherData.maxStartRound + 1);
		_nextTriggerInterval = Random.Range(_weatherData.minInterval, _weatherData.maxInterval + 1);
	}

	public bool RoundBegin()
	{
		_roundTick++;
		if (_weatherData.startRounds.Count > 0)
		{
			if (_weatherData.startRounds.Contains(_roundTick))
			{
				_firstTime = false;
				_active = true;
				ResetTick();
				return true;
			}
		}
		else if (_firstTime)
		{
			if (_roundTick == _firstTriggerRound)
			{
				_firstTime = false;
				_active = true;
				ResetTick();
				return true;
			}
		}
		else if (!_active)
		{
			if (_waitTick == _nextTriggerInterval)
			{
				ResetTick();
				_active = true;
				_nextTriggerInterval = Random.Range(_weatherData.minInterval, _weatherData.maxInterval + 1);
				return true;
			}
			_waitTick++;
		}
		return false;
	}

	public bool RoundEnd()
	{
		if (_firstTime)
		{
			return false;
		}
		_durationTick++;
		if (_active && _durationTick == _weatherData.duration)
		{
			_active = false;
			ResetTick();
			return true;
		}
		return false;
	}

	private void ResetTick()
	{
		_waitTick = 0;
		_durationTick = 0;
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _record.Undo();
		if (dictionary != null)
		{
			_firstTime = dictionary.get_Item("firstTime").ToString() == "1";
			_active = dictionary.get_Item("active").ToString() == "1";
			_roundTick = int.Parse(dictionary.get_Item("roundTick").ToString());
			_durationTick = int.Parse(dictionary.get_Item("durationTick").ToString());
			_waitTick = int.Parse(dictionary.get_Item("waitTick").ToString());
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("firstTime", _firstTime ? 1 : 0);
		dictionary.Add("active", _active ? 1 : 0);
		dictionary.Add("roundTick", _roundTick);
		dictionary.Add("durationTick", _durationTick);
		dictionary.Add("waitTick", _waitTick);
		Dictionary<string, object> data = dictionary;
		_record.Record(data);
	}
}

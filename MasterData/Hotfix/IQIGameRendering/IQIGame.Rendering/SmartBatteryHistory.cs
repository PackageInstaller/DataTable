using System;

namespace IQIGame.Rendering;

internal sealed class SmartBatteryHistory
{
	private readonly double[] _time = new double[5];

	private readonly float[] _temperature = new float[5];

	private int _count;

	private int _plugged = -1;

	private float _peak;

	public void Add(double now, float temperature, int plugged)
	{
		if (double.IsNaN(now) || double.IsInfinity(now) || !SmartThermalPolicy.Finite(temperature) || temperature < 0f || temperature > 70f || plugged < 0)
		{
			_count = 0;
			_peak = 0f;
			return;
		}
		if (_count > 0 && (plugged != _plugged || now - _time[_count - 1] > 90.0 || now <= _time[_count - 1]))
		{
			_count = 0;
			_peak = 0f;
		}
		_plugged = plugged;
		if (_count == 5)
		{
			for (int i = 1; i < 5; i++)
			{
				_time[i - 1] = _time[i];
				_temperature[i - 1] = _temperature[i];
			}
			_count--;
		}
		_time[_count] = now;
		_temperature[_count++] = temperature;
		_peak = Math.Max(_peak, temperature);
	}

	public SmartBatterySignal Read(double now)
	{
		SmartBatterySignal result = new SmartBatterySignal
		{
			Temperature = float.NaN,
			Slope = float.NaN
		};
		if (_count < 3 || now < _time[_count - 1] || now - _time[_count - 1] > 90.0 || _time[_count - 1] - _time[0] < 110.0)
		{
			return result;
		}
		result.Valid = true;
		result.Temperature = _temperature[_count - 1];
		result.Slope = (float)((double)((result.Temperature - _temperature[0]) * 60f) / (_time[_count - 1] - _time[0]));
		result.Hot = result.Temperature >= 43f || (result.Temperature >= 42f && result.Slope >= 0.1f);
		result.Cool = !result.Hot && result.Slope <= 0f && (result.Temperature <= 40.5f || _peak - result.Temperature >= 1f);
		return result;
	}
}

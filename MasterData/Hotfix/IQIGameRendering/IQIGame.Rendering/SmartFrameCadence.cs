using System;

namespace IQIGame.Rendering;

internal sealed class SmartFrameCadence
{
	private int _count;

	private float _elapsed;

	private float _maximum;

	private bool _invalid;

	public float MeanMilliseconds { get; private set; }

	public void Add(float seconds)
	{
		if (!SmartThermalPolicy.Finite(seconds) || seconds <= 0f)
		{
			_invalid = true;
			return;
		}
		_count++;
		_elapsed += seconds;
		_maximum = Math.Max(_maximum, seconds);
	}

	public float Consume()
	{
		float result = ((!_invalid && (_maximum > 0.1f || (_count >= 8 && _elapsed >= 0.5f))) ? (_maximum * 1000f) : float.NaN);
		float meanMilliseconds = ((!_invalid && _count >= 8 && _elapsed >= 0.5f) ? (_elapsed * 1000f / (float)_count) : float.NaN);
		Reset();
		MeanMilliseconds = meanMilliseconds;
		return result;
	}

	public void Reset()
	{
		_count = 0;
		_elapsed = (_maximum = 0f);
		_invalid = false;
		MeanMilliseconds = float.NaN;
	}
}

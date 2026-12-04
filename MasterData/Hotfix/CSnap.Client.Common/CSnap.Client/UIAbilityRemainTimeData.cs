namespace CSnap.Client;

public struct UIAbilityRemainTimeData
{
	private float _remainTime;

	private float _remainTimeMax;

	public float RemainTime
	{
		get
		{
			return _remainTime;
		}
		set
		{
			_remainTime = value;
		}
	}

	public float RemainTimeMax
	{
		get
		{
			return _remainTimeMax;
		}
		set
		{
			_remainTimeMax = value;
		}
	}

	public float Fill
	{
		get
		{
			if (!(_remainTimeMax <= 0.001f))
			{
				return RemainTime / _remainTimeMax;
			}
			return 0f;
		}
	}

	public void DoUpdate(float deltaTime)
	{
		if (_remainTime > 0f)
		{
			_remainTime -= deltaTime;
		}
	}

	public void Reset()
	{
		_remainTime = 0f;
		_remainTimeMax = 0f;
	}
}

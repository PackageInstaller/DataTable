using System;

namespace IQIGame.Onigao.Game;

internal class FixTimeCounter : Counter
{
	public override void Init(uint id, float interval, Action handler, int loop)
	{
		base.Init(id, interval, handler, loop);
		if (interval == 0f)
		{
			throw new Exception("FixTimeCounter不支持interval == 0.");
		}
	}

	protected override void AddCount(float deltaTime, float unscaledDeltaTime)
	{
		_Counter += unscaledDeltaTime;
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (Expired)
		{
			return;
		}
		AddCount(deltaTime, unscaledDeltaTime);
		while (_Counter >= Interval)
		{
			if (Loop < 0)
			{
				_Counter -= Interval;
				CallComplete();
				if (Expired)
				{
					break;
				}
				continue;
			}
			Loop--;
			if (Loop <= 0)
			{
				Expired = true;
				CallComplete();
				break;
			}
			_Counter -= Interval;
			CallComplete();
			if (Expired)
			{
				break;
			}
		}
	}
}

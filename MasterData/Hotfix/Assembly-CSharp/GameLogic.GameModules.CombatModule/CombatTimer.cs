using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;

namespace GameLogic.GameModules.CombatModule;

public class CombatTimer
{
	private List<Clock> _clocks;

	public CombatTimer()
	{
		_clocks = new List<Clock>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__KillCombatTimer>(killTimer);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__StartCombatTimer>(startTimer);
	}

	public void Term()
	{
		_clocks.Clear();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__KillCombatTimer>(killTimer);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__StartCombatTimer>(startTimer);
	}

	public void Tick(float deltaTime)
	{
		if (_clocks.Count <= 0)
		{
			return;
		}
		for (int num = _clocks.Count - 1; num >= 0; num--)
		{
			if (_clocks.get_Item(num).Tick(deltaTime))
			{
				_clocks.Remove(_clocks.get_Item(num));
			}
		}
	}

	private void startTimer(int id, float time, Clock.ClockType type)
	{
		if (time < 0f)
		{
			return;
		}
		if (contansTimer(id, type))
		{
			Clock clock = findClock(id, type);
			if (clock != null)
			{
				_clocks.Remove(clock);
			}
		}
		switch (type)
		{
		case Clock.ClockType.Death:
		{
			DeathClock item2 = new DeathClock(id, time, type);
			_clocks.Add(item2);
			break;
		}
		case Clock.ClockType.Level:
		{
			LevelClock item = new LevelClock(id, time, type);
			_clocks.Add(item);
			break;
		}
		}
	}

	private void killTimer(int id, Clock.ClockType type)
	{
		for (int i = 0; i < _clocks.Count; i++)
		{
			if (type == _clocks.get_Item(i).type && id == _clocks.get_Item(i).id)
			{
				_clocks.Remove(_clocks.get_Item(i));
				break;
			}
		}
	}

	private bool contansTimer(int id, Clock.ClockType type)
	{
		for (int i = 0; i < _clocks.Count; i++)
		{
			if (type == _clocks.get_Item(i).type && id == _clocks.get_Item(i).id)
			{
				return true;
			}
		}
		return false;
	}

	private Clock findClock(int id, Clock.ClockType type)
	{
		for (int i = 0; i < _clocks.Count; i++)
		{
			if (type == _clocks.get_Item(i).type && id == _clocks.get_Item(i).id)
			{
				return _clocks.get_Item(i);
			}
		}
		return null;
	}
}

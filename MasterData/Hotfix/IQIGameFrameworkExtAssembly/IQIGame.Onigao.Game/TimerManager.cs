using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class TimerManager : Singleton<TimerManager>
{
	protected uint _idGenerator;

	private BetterLinearMap<Counter> _timers;

	private BetterList<uint, Counter> _timersToAdd;

	private ulong _frame;

	public ulong CurrentFrame => _frame;

	private TimerManager()
	{
		if (FrameworkEntry.Instance == null)
		{
			LogGame.LogError("TimerManager的初始化（调用）时机应该在FrameworkEntry.Instance.Init()之后");
			return;
		}
		_timers = new BetterLinearMap<Counter>();
		_timersToAdd = new BetterList<uint, Counter>();
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
		FrameworkEntry.MonoDriver.lateUpdateEvent += OnLateUpdate;
	}

	protected virtual uint GenTimerId()
	{
		do
		{
			_idGenerator++;
		}
		while (_idGenerator == 0 || _timers.ContainId(_idGenerator));
		return _idGenerator;
	}

	public uint StartTimer(Action handler, float interval, int loop = 1, TimerType timerType = TimerType.Time)
	{
		if (loop == 0)
		{
			LogGame.LogWarning("loop == 0，该计时器不会被执行。");
		}
		Counter counter = null;
		switch (timerType)
		{
		case TimerType.Frame:
			counter = ClassPool.Get<FrameCounter>();
			break;
		case TimerType.Time:
			counter = ClassPool.Get<TimeCounter>();
			break;
		case TimerType.UnscaledTime:
			counter = ClassPool.Get<UnscaledTimeCounter>();
			break;
		case TimerType.FixTime:
			counter = ClassPool.Get<FixTimeCounter>();
			break;
		}
		uint num = GenTimerId();
		_timersToAdd.Add(num, counter);
		counter.Init(num, interval, handler, loop);
		return num;
	}

	public uint StartOneTimer(float interval, TimerType timerType = TimerType.Time)
	{
		return StartTimer(null, interval, 1, timerType);
	}

	public UniTask AwaitTimer(uint id)
	{
		if (!_timersToAdd.TryGetValue(id, out var value))
		{
			value = _timers.GetValue(id);
		}
		return value?.AwaitCount() ?? UniTask.CompletedTask;
	}

	public void StopTimer(uint id, bool invokeComplete = false)
	{
		Counter value = _timers.GetValue(id);
		if (value != null)
		{
			if (!value.Expired)
			{
				value.Stop(invokeComplete);
			}
		}
		else if (_timersToAdd.TryGetValue(id, out value))
		{
			_timersToAdd.Remove(id);
			value.Stop(invokeComplete);
			PutBack(value);
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		for (int i = 0; i < _timers.IndexCount; i++)
		{
			_timers.GetValueByIndex(i)?.OnUpdate(deltaTime, unscaledDeltaTime);
		}
		for (int j = 0; j < _timers.IndexCount; j++)
		{
			Counter valueByIndex = _timers.GetValueByIndex(j);
			if (valueByIndex != null && valueByIndex.Expired)
			{
				_timers.Remove(valueByIndex.id);
				PutBack(valueByIndex);
			}
		}
		_frame++;
	}

	private void OnLateUpdate()
	{
		if (_timersToAdd.Count <= 0)
		{
			return;
		}
		foreach (Counter item in _timersToAdd)
		{
			_timers.Add(item.id, item);
		}
		_timersToAdd.Clear();
	}

	private void PutBack(Counter timer)
	{
		if (!(timer is FrameCounter data))
		{
			if (!(timer is TimeCounter data2))
			{
				if (!(timer is UnscaledTimeCounter data3))
				{
					if (timer is FixTimeCounter data4)
					{
						ClassPool.Put(data4);
					}
				}
				else
				{
					ClassPool.Put(data3);
				}
			}
			else
			{
				ClassPool.Put(data2);
			}
		}
		else
		{
			ClassPool.Put(data);
		}
	}
}

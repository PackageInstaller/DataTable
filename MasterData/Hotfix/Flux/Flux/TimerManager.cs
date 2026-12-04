using System.Collections.Generic;

namespace Flux;

public class TimerManager : MonoSingleton<TimerManager>
{
	private List<Timer> listTimer = new List<Timer>();

	private List<Timer> listLocalPasueTimer = new List<Timer>();

	private float globalPauseOffsetTime;

	private bool isGlobalPause;

	public bool IsGlobalPause
	{
		get
		{
			return isGlobalPause;
		}
		private set
		{
			isGlobalPause = value;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		for (int i = 0; i < listTimer.Count; i++)
		{
			listTimer.get_Item(i).Update();
		}
	}

	public void PauseAll()
	{
		if (IsGlobalPause)
		{
			return;
		}
		IsGlobalPause = true;
		listLocalPasueTimer = new List<Timer>();
		for (int i = 0; i < listTimer.Count; i++)
		{
			if (listTimer.get_Item(i).State == EnumTimerState.Pause && !listLocalPasueTimer.Contains(listTimer.get_Item(i)))
			{
				listLocalPasueTimer.Add(listTimer.get_Item(i));
			}
			listTimer.get_Item(i).Pause();
		}
	}

	public void ResumeAll()
	{
		if (!IsGlobalPause)
		{
			return;
		}
		IsGlobalPause = false;
		for (int i = 0; i < listTimer.Count; i++)
		{
			if (!listLocalPasueTimer.Contains(listTimer.get_Item(i)))
			{
				listTimer.get_Item(i).Resume();
			}
		}
	}

	public Timer Register(float _duration, TimerCompleteHandler onCompelte = null, TimerUpdateHandler onUpdate = null, bool _isIgnoreTimeScale = true, bool _isRepeate = false, TimerCheckInterruptHandler _onCheckInterrupt = null, TimerInterruptHandler _onInterrupt = null, bool _isAutoDestroy = true)
	{
		Timer timer = new Timer(_duration, onCompelte, onUpdate, _isIgnoreTimeScale, _isRepeate, _onCheckInterrupt, _onInterrupt, _isAutoDestroy);
		Register(timer);
		return timer;
	}

	public void Register(Timer _timer)
	{
		if (listTimer.Contains(_timer) || _timer.State == EnumTimerState.Destroy)
		{
			return;
		}
		listTimer.Add(_timer);
		_timer.onPause += () =>
		{
			if (MonoSingleton<TimerManager>.Instance.IsGlobalPause && _timer.State == EnumTimerState.Pause && !listLocalPasueTimer.Contains(_timer))
			{
				listLocalPasueTimer.Add(_timer);
			}
		};
		_timer.onResume += () =>
		{
			if (listLocalPasueTimer.Contains(_timer))
			{
				listLocalPasueTimer.Remove(_timer);
			}
		};
		_timer.onDestroy += () =>
		{
			UnRegister(_timer);
		};
	}

	public void UnRegister(Timer _timer)
	{
		if (listTimer.Contains(_timer))
		{
			listTimer.Remove(_timer);
		}
	}

	private void OnApplicationPause(bool _isPause)
	{
		if (_isPause)
		{
			PauseAll();
		}
		else
		{
			ResumeAll();
		}
	}
}

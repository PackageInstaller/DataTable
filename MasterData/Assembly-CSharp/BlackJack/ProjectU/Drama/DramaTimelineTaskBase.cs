using System;

namespace BlackJack.ProjectU.Drama;

public class DramaTimelineTaskBase
{
	public UnitState State;

	private float m_timeRatio = 1f;

	public ulong Id { get; private set; }

	protected DramaTimelineTaskBase(ulong p1)
	{
		State = UnitState.Init;
		Id = p1;
	}

	public bool Start(Action p1 = null)
	{
		if (State != UnitState.Init)
		{
			return false;
		}
		if (!Register())
		{
			return false;
		}
		State = UnitState.Running;
		if (!OnStart(p1))
		{
			Stop();
			return false;
		}
		return true;
	}

	public bool ReStart(Action p1 = null)
	{
		if (State != UnitState.Stopped)
		{
			return false;
		}
		State = UnitState.Init;
		if (!OnReStart())
		{
			Stop();
			return false;
		}
		return Start(p1);
	}

	public void Stop()
	{
		if (State != UnitState.Stopped)
		{
			State = UnitState.Stopped;
			OnStop();
		}
	}

	public void Pause()
	{
		if (State == UnitState.Running)
		{
			OnPause();
			State = UnitState.Paused;
		}
	}

	public bool Resume()
	{
		if (State != UnitState.Paused)
		{
			return false;
		}
		State = UnitState.Running;
		if (!OnResume())
		{
			State = UnitState.Paused;
			return false;
		}
		return true;
	}

	public void Tick(float p1)
	{
		if (State == UnitState.Running)
		{
			OnTick(p1 * m_timeRatio);
		}
	}

	protected virtual bool Register()
	{
		return true;
	}

	protected virtual bool OnStart(Action p1)
	{
		return true;
	}

	protected virtual bool OnReStart()
	{
		return true;
	}

	protected virtual void OnPause()
	{
	}

	protected virtual bool OnResume()
	{
		return true;
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnTick(float p1)
	{
	}
}

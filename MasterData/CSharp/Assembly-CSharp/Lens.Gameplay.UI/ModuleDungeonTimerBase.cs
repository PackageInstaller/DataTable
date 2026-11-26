using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public abstract class ModuleDungeonTimerBase : UIModule
{
	protected bool m_HasStopped;

	protected long m_CurTime;

	public abstract EPlayTimerMode timerMode { get; }

	public bool isActive { get; set; }

	public override void Created()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCommonDungeonTimerUpdate, OnTimerUpdate);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCommonDungeonTimerStop, OnTimerStop);
		InitDataFromOption();
	}

	public override void Destroy()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerUpdate, OnTimerUpdate);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerStop, OnTimerStop);
		ResetData();
		base.Destroy();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshUIDisplay();
	}

	public override void SetOptions(UIModuleOptions newOptions)
	{
		if (newOptions is DungeonTimerUIOptions dungeonTimerUIOptions && dungeonTimerUIOptions.timerMode == timerMode)
		{
			if (options != null)
			{
				ClassManager.Free(options);
				options = null;
			}
			base.SetOptions(newOptions);
			InitDataFromOption();
		}
	}

	protected virtual void ResetData()
	{
		m_CurTime = 0L;
		m_HasStopped = false;
	}

	protected virtual void RefreshUIDisplay()
	{
		RefreshTimerNumber();
	}

	protected abstract void SetCurTime(long curTime);

	protected abstract void RefreshTimerNumber();

	protected abstract void InitDataFromOption();

	private void OnTimerUpdate(EWorldEvent eventId, VarList args)
	{
		if (eventId == EWorldEvent.OnCommonDungeonTimerUpdate && !m_HasStopped && isActive)
		{
			long num = args.GetLong(0);
			if (num != m_CurTime)
			{
				SetCurTime(num);
				RefreshTimerNumber();
			}
		}
	}

	private void OnTimerStop(EWorldEvent eventId, VarList args)
	{
		if (eventId == EWorldEvent.OnCommonDungeonTimerStop && args.GetInt(0) == (int)timerMode)
		{
			long curTime = args.GetLong(1);
			SetCurTime(curTime);
			RefreshTimerNumber();
			m_HasStopped = true;
		}
	}
}

using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class ClientCheckTimePeriodCond : WorldCondBase
{
	private ETimePeriod m_TimePeriod;

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ClientCheckTimePeriodCond的参数错误！");
			return;
		}
		m_TimePeriod = (ETimePeriod)cond.get_Item(1);
		AddListener();
	}

	protected override bool OnCheckCond()
	{
		return (GameTime.GetCurPeriod() & m_TimePeriod) > ETimePeriod.None;
	}

	protected override void OnClear()
	{
		RemoveListener();
	}

	protected override ECondType OnGetCondType()
	{
		return ECondType.ClientCheckTimePeriod;
	}

	private void AddListener()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimePeriodChange, OnTimePeriodChange);
	}

	private void RemoveListener()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimePeriodChange, OnTimePeriodChange);
	}

	private void OnTimePeriodChange(EWorldEvent id, VarList args)
	{
		NotifyConditionChange();
	}
}

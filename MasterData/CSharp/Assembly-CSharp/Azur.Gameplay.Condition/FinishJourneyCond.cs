using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class FinishJourneyCond : WorldCondBase
{
	private int m_JourneyTaskId;

	private bool m_Listened;

	protected override ECondType OnGetCondType()
	{
		return ECondType.FinishJourney;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 1)
		{
			m_JourneyTaskId = cond.SafeGetDataSlient(1, 0);
			if (!CheckCond())
			{
				AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyTaskDataChanged);
				m_Listened = true;
			}
		}
	}

	protected override bool OnCheckCond()
	{
		if (m_JourneyTaskId <= 0)
		{
			return false;
		}
		JourneyTaskState journeyTaskState = StoreManager.GetStore<JourneyStore>().GetJourneyTaskState(m_JourneyTaskId);
		if (journeyTaskState != JourneyTaskState.CANREWARD)
		{
			return journeyTaskState == JourneyTaskState.GAINED;
		}
		return true;
	}

	protected override void OnClear()
	{
		m_JourneyTaskId = 0;
		if (m_Listened)
		{
			AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyTaskDataChanged);
			m_Listened = false;
		}
	}

	private void OnJourneyTaskDataChanged(EJourneyEvent id, VarList args)
	{
		if (CheckCond())
		{
			NotifyConditionChange();
		}
	}
}

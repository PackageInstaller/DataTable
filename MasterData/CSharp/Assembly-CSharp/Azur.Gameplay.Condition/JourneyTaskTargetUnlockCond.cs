using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class JourneyTaskTargetUnlockCond : WorldCondBase
{
	private int m_JourneyTargetId;

	private bool m_Listened;

	private bool m_LastCheckResult;

	protected override ECondType OnGetCondType()
	{
		return ECondType.JourneyTaskTargetUnlock;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("JourneyTaskTargetUnlockCond args not enough, need 12099#journeyTaskTargetId", ELogModule.Condition);
			return;
		}
		m_JourneyTargetId = cond.get_Item(1);
		m_LastCheckResult = CheckCond();
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyTaskDataChanged);
		m_Listened = true;
	}

	protected override bool OnCheckCond()
	{
		if (m_JourneyTargetId <= 0)
		{
			return false;
		}
		JourneyStore store = StoreManager.GetStore<JourneyStore>();
		if (store.isJourneyTargetUnlock(m_JourneyTargetId))
		{
			return store.GetJourneyTaskTargetState(m_JourneyTargetId) == JourneyTargetState.PROGRESS;
		}
		return false;
	}

	protected override void OnClear()
	{
		m_JourneyTargetId = 0;
		m_LastCheckResult = false;
		if (m_Listened)
		{
			AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyTaskDataChanged);
			m_Listened = false;
		}
	}

	private void OnJourneyTaskDataChanged(EJourneyEvent id, VarList args)
	{
		bool flag = CheckCond();
		if (flag != m_LastCheckResult)
		{
			m_LastCheckResult = flag;
			NotifyConditionChange();
		}
	}
}

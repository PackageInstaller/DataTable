using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class FinishJourneyRewardCond : WorldCondBase
{
	private int m_JourneyTaskId;

	private bool m_Listened;

	protected override ECondType OnGetCondType()
	{
		return ECondType.FinishJourneyReward;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("FinishJourneyRewardCond args not enough, need 12098#journeyTaskId", ELogModule.Condition);
			return;
		}
		m_JourneyTaskId = cond.get_Item(1);
		if (!CheckCond())
		{
			AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyTaskDataChanged);
			m_Listened = true;
		}
	}

	protected override bool OnCheckCond()
	{
		if (m_JourneyTaskId <= 0)
		{
			return false;
		}
		JourneyData joureyDataByJourneyId = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(m_JourneyTaskId);
		if (joureyDataByJourneyId != null)
		{
			return joureyDataByJourneyId.state == JourneyTaskState.GAINED;
		}
		return false;
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
		if (data == null)
		{
			return string.Empty;
		}
		return data.descShow.value;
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

using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class JourneyAccumulatedPointCond : WorldCondBase
{
	private int m_TargetPoint;

	private bool m_Listened;

	protected override ECondType OnGetCondType()
	{
		return ECondType.JourneyAccumulatedPoint;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("JourneyAccumulatedPointCond args not enough, need 15059#point", ELogModule.Condition);
			return;
		}
		m_TargetPoint = cond.get_Item(1);
		if (!CheckCond())
		{
			AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyDataChanged);
			m_Listened = true;
		}
	}

	protected override bool OnCheckCond()
	{
		if (m_TargetPoint <= 0)
		{
			return false;
		}
		return StoreManager.GetStore<JourneyStore>().GetCurPointReward() >= m_TargetPoint;
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
		if (data == null)
		{
			return string.Empty;
		}
		return data.descShow.value.Replace("{value}", m_TargetPoint.ToString());
	}

	protected override void OnClear()
	{
		m_TargetPoint = 0;
		if (m_Listened)
		{
			AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyConditionData, OnJourneyDataChanged);
			m_Listened = false;
		}
	}

	private void OnJourneyDataChanged(EJourneyEvent id, VarList args)
	{
		if (CheckCond())
		{
			NotifyConditionChange();
		}
	}
}

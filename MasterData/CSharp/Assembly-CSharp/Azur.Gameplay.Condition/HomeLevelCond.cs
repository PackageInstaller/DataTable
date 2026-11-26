using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class HomeLevelCond : WorldCondBase
{
	private int m_HomeLevel;

	private bool m_IsAddListener;

	protected override ECondType OnGetCondType()
	{
		return ECondType.HomeLevel;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ConditionManager.CheckPlayerLevel failed, args.count != 2");
			return;
		}
		m_HomeLevel = cond.SafeGetDataSlient(1, 0);
		if (!OnCheckCond() && !m_IsAddListener)
		{
			AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.HomeLevelChange, OnEventMessageHomeLevelChange);
			m_IsAddListener = true;
		}
	}

	private void OnEventMessageHomeLevelChange(EHomeEvents id, VarList args = null)
	{
		if (OnCheckCond())
		{
			NotifyConditionChange();
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.HomeMgr.OnGetHomeLevel() >= m_HomeLevel;
	}

	protected override void OnClear()
	{
		m_HomeLevel = 0;
		if (m_IsAddListener)
		{
			AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.HomeLevelChange, OnEventMessageHomeLevelChange);
		}
		m_IsAddListener = false;
	}

	protected override string OnShowMsg()
	{
		return TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType()).descShow.value.Replace("{value}", m_HomeLevel.ToString());
	}
}

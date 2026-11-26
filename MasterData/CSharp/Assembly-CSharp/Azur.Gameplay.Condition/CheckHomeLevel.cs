using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.Condition;

public class CheckHomeLevel : WorldCondBase
{
	private int m_HomeLevel;

	protected override ECondType OnGetCondType()
	{
		return ECondType.CheckHomeLevel;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ConditionManager.CheckHomeLevel failed, args.count != 2");
			return;
		}
		m_HomeLevel = cond.SafeGetDataSlient(1, 0);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeLevelBaseSync, OnEventHomeLevelChange);
	}

	private void OnEventHomeLevelChange(EHomeStoreEvent id, VarList args = null)
	{
		if (OnCheckCond())
		{
			NotifyConditionChange();
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevel() >= m_HomeLevel;
	}

	protected override void OnClear()
	{
		m_HomeLevel = 0;
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeLevelBaseSync, OnEventHomeLevelChange);
	}

	protected override string OnShowMsg()
	{
		return TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType()).descShow.value.Replace("{homelevel}", m_HomeLevel.ToString());
	}
}

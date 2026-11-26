using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class ActivityOpenCond : WorldCondBase
{
	private int m_actId;

	protected override ECondType OnGetCondType()
	{
		return ECondType.ActivityOpen;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 2)
		{
			MJLog.LogError("ActivityOpenCond 参数不足，需要 condType|actId", ELogModule.Condition);
		}
		else
		{
			m_actId = cond.get_Item(1);
		}
	}

	protected override bool OnCheckCond()
	{
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		if (store == null)
		{
			return false;
		}
		if (!store.TryGetGameEventData(m_actId, out var gameEventData))
		{
			return false;
		}
		return gameEventData.IsValid();
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
		if (data == null)
		{
			return string.Empty;
		}
		TDGameEvents data2 = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		string arg = ((data2 != null) ? data2.name.value : string.Empty);
		return StringTool.Format(data.descShow.value, arg);
	}

	protected override void OnClear()
	{
		m_actId = 0;
	}
}

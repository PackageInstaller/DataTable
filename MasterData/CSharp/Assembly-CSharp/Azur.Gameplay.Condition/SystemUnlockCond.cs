using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Condition;

public class SystemUnlockCond : WorldCondBase
{
	private int m_systemId;

	protected override ECondType OnGetCondType()
	{
		return ECondType.SystemUnlock;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 2)
		{
			MJLog.LogError("SystemUnlockCond 参数不足，需要 condType|systemId", ELogModule.Condition);
		}
		else
		{
			m_systemId = cond.get_Item(1);
		}
	}

	protected override bool OnCheckCond()
	{
		return StoreManager.GetStore<SystemUnlockStore>()?.GetSystemIsOpen(m_systemId) ?? false;
	}

	protected override string OnShowMsg()
	{
		TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
		if (data == null)
		{
			return string.Empty;
		}
		TDSystemUnlock data2 = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(m_systemId);
		string arg = ((data2 != null) ? data2.name.value : string.Empty);
		return StringTool.Format(data.descShow.value, arg);
	}

	protected override void OnClear()
	{
		m_systemId = 0;
	}
}

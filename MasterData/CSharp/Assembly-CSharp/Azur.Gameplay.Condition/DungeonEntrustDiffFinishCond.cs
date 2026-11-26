using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class DungeonEntrustDiffFinishCond : WorldCondBase
{
	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonEntrustDiffFinish;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		foreach (KeyValuePair<int, TDDungeonEntrustGroup> item in TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance())
		{
			TDDungeonEntrustGroup value = item.Value;
			if (!(value != null))
			{
				continue;
			}
			foreach (int item2 in TDDungeonEntrustTable.GetDungeonListByGroupId(value.id))
			{
				if (AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(item2) <= 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	protected override void OnClear()
	{
		m_msgCache = string.Empty;
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(m_msgCache))
		{
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)OnGetCondType());
			if (data == null)
			{
				return string.Empty;
			}
			m_msgCache = data.descShow.value;
		}
		return m_msgCache;
	}
}

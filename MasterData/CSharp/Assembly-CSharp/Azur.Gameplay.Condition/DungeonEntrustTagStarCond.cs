using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class DungeonEntrustTagStarCond : WorldCondBase
{
	private int m_targetStarNum;

	private int m_targetNum;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonEntrustTagStar;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count >= 3)
		{
			m_targetStarNum = cond.get_Item(1);
			m_targetNum = cond.get_Item(2);
		}
	}

	protected override bool OnCheckCond()
	{
		int num = 0;
		foreach (KeyValuePair<int, TDDungeonEntrustGroup> item in TDBaseTable<TDDungeonEntrustGroupTable, TDDungeonEntrustGroup, int>.GetInstance())
		{
			TDDungeonEntrustGroup value = item.Value;
			if (!(value != null))
			{
				continue;
			}
			foreach (int item2 in TDDungeonEntrustTable.GetDungeonListByGroupId(value.id))
			{
				if (AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(item2) >= m_targetNum)
				{
					num++;
				}
			}
		}
		return num >= m_targetNum;
	}

	protected override void OnClear()
	{
		m_targetStarNum = 0;
		m_targetNum = 0;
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
			m_msgCache = StringTool.Format(data.descShow.value, m_targetStarNum, m_targetNum);
		}
		return m_msgCache;
	}
}

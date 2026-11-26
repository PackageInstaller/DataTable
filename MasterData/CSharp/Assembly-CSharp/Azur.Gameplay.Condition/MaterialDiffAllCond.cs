using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class MaterialDiffAllCond : WorldCondBase
{
	private int m_diff;

	private List<int> m_dungeonMaterialIds;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.MaterialDiffAll;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 1)
		{
			m_diff = cond.get_Item(1);
			if (m_diff > 0)
			{
				m_dungeonMaterialIds = TDDungeonMaterialTable.GetDungeonMaterialIdsByDiff(m_diff);
				AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, _OnDungeonMaterialInfoUpdate);
			}
		}
	}

	protected override void OnClear()
	{
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, _OnDungeonMaterialInfoUpdate);
		m_dungeonMaterialIds = null;
		m_msgCache = string.Empty;
	}

	protected override bool OnCheckCond()
	{
		for (int i = 0; i < m_dungeonMaterialIds.Count; i++)
		{
			if (AzurWorld.DungeonEntrustManager.GetDungeonMaterialStarNum(m_dungeonMaterialIds.get_Item(i)) < 0)
			{
				return false;
			}
		}
		return true;
	}

	private void _OnDungeonMaterialInfoUpdate(EDungeonEntrustEvents type, VarList args)
	{
		int num = args.GetInt(0);
		if (AzurWorld.DungeonEntrustManager.GetDungeonMaterialStarNum(num) >= 0 && m_dungeonMaterialIds.Contains(num) && CheckCond())
		{
			NotifyConditionChange();
		}
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(m_msgCache))
		{
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType());
			if (data == null)
			{
				return string.Empty;
			}
			TDDungeonMaterialDiff data2 = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(m_diff);
			if (data2 == null)
			{
				return string.Empty;
			}
			m_msgCache = StringTool.Format(data.descShow.value, data2.name);
		}
		return m_msgCache;
	}
}

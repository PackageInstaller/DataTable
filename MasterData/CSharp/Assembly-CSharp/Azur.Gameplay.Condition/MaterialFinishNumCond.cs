using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class MaterialFinishNumCond : WorldCondBase
{
	private int m_dungeonMaterialId;

	private int m_targetNum;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.MaterialFinishNum;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 2)
		{
			m_dungeonMaterialId = cond.get_Item(1);
			m_targetNum = cond.get_Item(2);
			AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, _OnDungeonMaterialInfoUpdate);
		}
	}

	protected override void OnClear()
	{
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, _OnDungeonMaterialInfoUpdate);
		m_dungeonMaterialId = 0;
		m_targetNum = 0;
		m_msgCache = string.Empty;
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.DungeonEntrustManager.GetDungeonMaterialPassTimes(m_dungeonMaterialId) >= m_targetNum;
	}

	private void _OnDungeonMaterialInfoUpdate(EDungeonEntrustEvents type, VarList args)
	{
		int num = args.GetInt(0);
		if (m_dungeonMaterialId == num && CheckCond())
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
			TDDungeonMaterial data2 = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(m_dungeonMaterialId);
			if (data2 == null)
			{
				return string.Empty;
			}
			TDDungeonMaterialDiff data3 = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(data2.diff);
			if (data3 == null)
			{
				return string.Empty;
			}
			m_msgCache = StringTool.Format(data.descShow.value, data2.name.value, data3.name, m_targetNum.ToString());
		}
		return m_msgCache;
	}
}

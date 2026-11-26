using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class MaterialTypeFinishNumCond : WorldCondBase
{
	private int m_dungeonMaterialTypeId;

	private List<int> m_dungeonMaterialIds;

	private int m_targetNum;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.MaterialTypeFinishNum;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 2)
		{
			return;
		}
		m_dungeonMaterialTypeId = cond.get_Item(1);
		m_targetNum = cond.get_Item(2);
		if (m_dungeonMaterialTypeId == 0)
		{
			m_dungeonMaterialIds = new List<int>();
			foreach (KeyValuePair<int, TDDungeonMaterial> item in TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance())
			{
				m_dungeonMaterialIds.Add(item.Key);
			}
		}
		else
		{
			TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(m_dungeonMaterialTypeId);
			m_dungeonMaterialIds = AzurWorld.DungeonEntrustManager.GetDungeonMaterialList(data.tagId, m_dungeonMaterialTypeId);
		}
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, _OnDungeonMaterialInfoUpdate);
	}

	protected override void OnClear()
	{
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialInfoUpdate, _OnDungeonMaterialInfoUpdate);
		m_dungeonMaterialTypeId = 0;
		m_dungeonMaterialIds = null;
		m_targetNum = 0;
		m_msgCache = string.Empty;
	}

	protected override bool OnCheckCond()
	{
		List<int> dungeonMaterialIds = m_dungeonMaterialIds;
		if (dungeonMaterialIds == null || dungeonMaterialIds.Count <= 0)
		{
			return true;
		}
		int num = 0;
		for (int i = 0; i < m_dungeonMaterialIds.Count; i++)
		{
			int dungeonMaterialPassTimes = AzurWorld.DungeonEntrustManager.GetDungeonMaterialPassTimes(m_dungeonMaterialIds.get_Item(i));
			num += dungeonMaterialPassTimes;
			if (num >= m_targetNum)
			{
				return true;
			}
		}
		return false;
	}

	private void _OnDungeonMaterialInfoUpdate(EDungeonEntrustEvents type, VarList args)
	{
		int num = args.GetInt(0);
		if (AzurWorld.DungeonEntrustManager.GetDungeonMaterialPassTimes(num) > 0 && m_dungeonMaterialIds.Contains(num) && CheckCond())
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
			m_msgCache = StringTool.Format(data.descShow.value, m_targetNum.ToString());
		}
		return m_msgCache;
	}
}

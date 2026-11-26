using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class DungeonEntrustFinishCond : WorldCondBase
{
	private int m_dungeonId;

	private int m_targetStar;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonEntrustFinish;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null)
		{
			m_dungeonId = cond.get_Item(1);
			m_targetStar = cond.get_Item(2);
			AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.MainEntrustInfoUpdate, _OnMainEntrustInfoUpdate);
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.DungeonEntrustManager.GetDungeonEntrustStarNum(m_dungeonId) >= m_targetStar;
	}

	protected override void OnClear()
	{
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.MainEntrustInfoUpdate, _OnMainEntrustInfoUpdate);
		m_dungeonId = 0;
		m_targetStar = 0;
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(m_msgCache))
		{
			TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(m_dungeonId);
			if (data == null)
			{
				return string.Empty;
			}
			TDCommonCondition data2 = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)OnGetCondType());
			if (data2 == null)
			{
				return string.Empty;
			}
			m_msgCache = StringTool.Format(data2.descShow.value, data.subName, data.name);
		}
		return m_msgCache;
	}

	private void _OnMainEntrustInfoUpdate(EDungeonEntrustEvents eType, VarList args)
	{
		if (CheckCond())
		{
			NotifyConditionChange();
		}
	}
}

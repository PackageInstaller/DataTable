using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class DungeonWeeklyStarFinish : WorldCondBase
{
	private int m_dungeonWeeklyId;

	private int m_targetStar;

	private string m_msgCache;

	protected override ECondType OnGetCondType()
	{
		return ECondType.DungeonWeeklyStarFinish;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond != null && cond.Count > 2)
		{
			m_dungeonWeeklyId = cond.get_Item(1);
			m_targetStar = cond.get_Item(2);
			AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMultiCampagionUpdate, _OnDungeonWeeklyInfoUpdate);
		}
	}

	protected override bool OnCheckCond()
	{
		TDDungeonWeekly data = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_dungeonWeeklyId);
		int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(data.dungeonId);
		return AzurWorld.DungeonEntrustManager.PharseStarCount(multiCampaignStarInfo) >= m_targetStar;
	}

	protected override void OnClear()
	{
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMultiCampagionUpdate, _OnDungeonWeeklyInfoUpdate);
		m_dungeonWeeklyId = 0;
		m_targetStar = 0;
		m_msgCache = string.Empty;
	}

	private void _OnDungeonWeeklyInfoUpdate(EDungeonEntrustEvents type, VarList args)
	{
		if (CheckCond())
		{
			NotifyConditionChange();
		}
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
			TDDungeonWeekly data2 = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(m_dungeonWeeklyId);
			if (data2 == null)
			{
				return string.Empty;
			}
			m_msgCache = StringTool.Format(data.descShow.value, m_targetStar.ToString(), data2.name.value, AzurWorld.DungeonEntrustManager.IntToRoman(data2.difficulty));
		}
		return m_msgCache;
	}
}

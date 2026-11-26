using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class RewardsGuideAllLockedCond : WorldCondBase
{
	private List<int> m_cardIds = new List<int>(10);

	protected override ECondType OnGetCondType()
	{
		return ECondType.RewardsGuideAllLocked;
	}

	protected override void OnInit(List<int> cond)
	{
		m_cardIds.Clear();
		if (cond != null)
		{
			for (int i = 1; i < cond.Count; i++)
			{
				m_cardIds.Add(cond.get_Item(i));
			}
		}
	}

	protected override bool OnCheckCond()
	{
		if (m_cardIds.Count == 0)
		{
			return false;
		}
		if (TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetInstance() == null)
		{
			return false;
		}
		for (int i = 0; i < m_cardIds.Count; i++)
		{
			TDGameEventsRewardsGuide data = TDBaseTable<TDGameEventsRewardsGuideTable, TDGameEventsRewardsGuide, int>.GetData(m_cardIds.get_Item(i));
			if (data == null)
			{
				return false;
			}
			bool flag = IsConditionMet(data.modulelock);
			bool flag2 = IsConditionMet(data.moduleShow) || data.buttonGray;
			if (!flag & flag2)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsConditionMet(string conditionStr)
	{
		if (string.IsNullOrEmpty(conditionStr))
		{
			return false;
		}
		List<List<int>> list = AzurWorld.ConditionMgr.ParseConditionStrGroup(conditionStr);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(list.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnClear()
	{
		m_cardIds.Clear();
	}
}

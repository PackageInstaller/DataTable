using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonCondition;

public class DayOfTimeConditionData : CommonConditionDataBase
{
	public ETimePeriod dayOfTime;

	public const ECondType period = ECondType.ClientCheckTimePeriod;

	private static List<int> m_dataLists = new List<int>();

	public override int GetCondBase(Action<int> changeCallback)
	{
		m_dataLists.Clear();
		m_dataLists.Add(2011);
		m_dataLists.Add((int)dayOfTime);
		return AzurWorld.ConditionMgr.CreateCond(m_dataLists, changeCallback);
	}
}

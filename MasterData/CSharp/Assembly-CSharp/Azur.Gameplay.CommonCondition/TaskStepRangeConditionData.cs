using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonCondition;

public class TaskStepRangeConditionData : CommonConditionDataBase
{
	public int taskID;

	public int startNodeID;

	public int endNodeID;

	public const ECondType period = ECondType.TaskStepInRange;

	private static List<int> m_dataLists = new List<int>();

	public override int GetCondBase(Action<int> changeCallback)
	{
		m_dataLists.Clear();
		m_dataLists.Add(2012);
		m_dataLists.Add(taskID);
		m_dataLists.Add(startNodeID);
		m_dataLists.Add(endNodeID);
		return AzurWorld.ConditionMgr.CreateCond(m_dataLists, changeCallback);
	}
}

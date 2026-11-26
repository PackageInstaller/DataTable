using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.SimpleFSM;

public class SimpleTransition : IClass
{
	private int m_StartStateID;

	private int m_TargetStateID;

	private List<SimpleBaseCondition> m_ConditionList = new List<SimpleBaseCondition>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int StartStateID => m_StartStateID;

	public int TargetStateID => m_TargetStateID;

	public static SimpleTransition CreateTransition(int startStateID, int targetStateID)
	{
		SimpleTransition simpleTransition = ClassManager.Get<SimpleTransition>();
		simpleTransition.m_StartStateID = startStateID;
		simpleTransition.m_TargetStateID = targetStateID;
		return simpleTransition;
	}

	public static SimpleTransition CreateTransition(int startStateID, int targetStateID, SimpleBaseCondition condition)
	{
		SimpleTransition simpleTransition = CreateTransition(startStateID, targetStateID);
		simpleTransition.AddCondition(condition);
		return simpleTransition;
	}

	public static SimpleTransition CreateTransition(int startStateID, int targetStateID, SimpleBaseCondition condition1, SimpleBaseCondition condition2)
	{
		SimpleTransition simpleTransition = CreateTransition(startStateID, targetStateID, condition1);
		simpleTransition.AddCondition(condition2);
		return simpleTransition;
	}

	public static SimpleTransition CreateTransition(int startStateID, int targetStateID, SimpleBaseCondition condition1, SimpleBaseCondition condition2, params SimpleBaseCondition[] conditions)
	{
		SimpleTransition simpleTransition = CreateTransition(startStateID, targetStateID, condition1, condition2);
		foreach (SimpleBaseCondition condition3 in conditions)
		{
			simpleTransition.AddCondition(condition3);
		}
		return simpleTransition;
	}

	public virtual void OnReset()
	{
		foreach (SimpleBaseCondition condition in m_ConditionList)
		{
			ClassManager.Free(condition);
		}
		m_ConditionList.Clear();
	}

	public void AddCondition(SimpleBaseCondition condition)
	{
		m_ConditionList.Add(condition);
	}

	public bool CheckCondition(SimpleBlackBoard blackBoard)
	{
		foreach (SimpleBaseCondition condition in m_ConditionList)
		{
			if (!condition.Check(blackBoard))
			{
				return false;
			}
		}
		return true;
	}
}

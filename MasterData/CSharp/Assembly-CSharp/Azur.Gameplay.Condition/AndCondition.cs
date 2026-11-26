namespace Azur.Gameplay.Condition;

public class AndCondition : LogicConditionBase
{
	protected override void OnInit()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override bool OnCheckEnd()
	{
		foreach (IBaseCond subCondition in m_SubConditionList)
		{
			if (!subCondition.CheckCond())
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnClear()
	{
	}
}

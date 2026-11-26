namespace Azur.Gameplay.Condition;

public class OrCondition : LogicConditionBase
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
			if (subCondition.CheckCond())
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnClear()
	{
	}
}

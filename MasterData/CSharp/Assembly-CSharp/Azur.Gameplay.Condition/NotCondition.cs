namespace Azur.Gameplay.Condition;

public class NotCondition : LogicConditionBase
{
	protected override void OnInit()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override bool OnCheckEnd()
	{
		if (m_SubConditionList.Count == 0)
		{
			return true;
		}
		return !m_SubConditionList.get_Item(0).CheckCond();
	}

	protected override void OnClear()
	{
	}
}

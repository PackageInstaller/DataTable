using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur.SimpleFSM;

public class SimpleIntCondition : SimpleBaseCondition
{
	private string m_Name;

	private int m_Value;

	private ESimpleConditionCompareMode m_CompareMode;

	public static SimpleIntCondition CreateCondition(string name, int value, ESimpleConditionCompareMode compareMode)
	{
		SimpleIntCondition simpleIntCondition = ClassManager.Get<SimpleIntCondition>();
		simpleIntCondition.m_Name = name;
		simpleIntCondition.m_Value = value;
		simpleIntCondition.m_CompareMode = compareMode;
		return simpleIntCondition;
	}

	public override bool Check(SimpleBlackBoard blackBoard)
	{
		int valueOrDefault = blackBoard.GetValueOrDefault(m_Name, 0);
		return m_CompareMode switch
		{
			ESimpleConditionCompareMode.Equals => valueOrDefault == m_Value, 
			ESimpleConditionCompareMode.NotEqual => valueOrDefault != m_Value, 
			ESimpleConditionCompareMode.Greater => valueOrDefault > m_Value, 
			ESimpleConditionCompareMode.Less => valueOrDefault < m_Value, 
			_ => base.Check(blackBoard), 
		};
	}
}

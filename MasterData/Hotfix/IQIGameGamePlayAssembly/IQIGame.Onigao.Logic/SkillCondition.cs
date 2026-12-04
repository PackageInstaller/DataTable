using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class SkillCondition : IReusableClass
{
	public int CheckFormula;

	public long truePart;

	public long falsePart;

	public Skill skill { get; set; }

	public uint MaxStore => 5u;

	public void Initialize(Skill rParent, SkillConditionConfig rConfig)
	{
		skill = rParent;
		truePart = rConfig.truePart;
		falsePart = rConfig.falsePart;
	}

	private bool Check(SelectParam input)
	{
		IUnit rTarget = null;
		if (input != null)
		{
			rTarget = input.unit;
		}
		return Formula.Calculate<bool>(CheckFormula, skill.executor, rTarget, skill);
	}

	public SkillPart GetExecute(SelectParam input)
	{
		if (skill != null)
		{
			long key = (Check(input) ? truePart : falsePart);
			skill.partsDict.TryGetValue(key, out var value);
			return value;
		}
		return null;
	}

	public void OnReset()
	{
		CheckFormula = 0;
		truePart = 0L;
		falsePart = 0L;
		skill = null;
	}
}

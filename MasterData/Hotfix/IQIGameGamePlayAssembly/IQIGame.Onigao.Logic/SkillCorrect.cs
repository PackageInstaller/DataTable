using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillCorrect
{
	public TargetSelect select;

	public Unit attacker;

	public LFloat tempDamageModify;

	public LFloat tempDamageReduction;

	public SkillEffectiveContext context { get; private set; }

	public SkillCorrect(SkillEffectiveContext context)
	{
		this.context = context;
	}

	public void Reset()
	{
		attacker = null;
		select = null;
		tempDamageModify = LFloat.zero;
		tempDamageReduction = LFloat.zero;
	}

	public void ResetTempValue()
	{
		tempDamageModify = LFloat.zero;
		tempDamageReduction = LFloat.zero;
	}
}

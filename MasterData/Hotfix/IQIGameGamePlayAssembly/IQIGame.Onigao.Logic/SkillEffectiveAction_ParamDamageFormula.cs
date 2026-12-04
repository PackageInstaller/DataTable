using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_ParamDamageFormula : SkillEffectiveAction_ParamBase
{
	public int formula;

	public List<SkillEffectiveAction_ParamNum> nums = new List<SkillEffectiveAction_ParamNum>();

	public List<SkillEffectiveAction_ParamBool> bools = new List<SkillEffectiveAction_ParamBool>();

	private LFloat[] numParams = new LFloat[4];

	private bool[] boolParams = new bool[4];

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(formula);
		_buf.SerializeList(nums);
		_buf.SerializeList(bools);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		formula = _buf.ReadInt();
		nums = _buf.DeSerializeList<SkillEffectiveAction_ParamNum>();
		bools = _buf.DeSerializeList<SkillEffectiveAction_ParamBool>();
	}

	public override LFloat GetValueNum(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		return Calculate<LFloat>(attacker, target, context);
	}

	public override bool GetValueBool(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		return Calculate<bool>(attacker, target, context);
	}

	private T Calculate<T>(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		for (int i = 0; i < numParams.Length; i++)
		{
			if (nums.Count > i)
			{
				numParams[i] = nums.get_Item(i).GetValue(attacker, target, context);
			}
			else
			{
				numParams[i] = LFloat.zero;
			}
		}
		for (int j = 0; j < boolParams.Length; j++)
		{
			if (bools.Count > j)
			{
				boolParams[j] = bools.get_Item(j).GetValue(attacker, target, context);
			}
			else
			{
				boolParams[j] = false;
			}
		}
		DamageDynamicInfo damageAdditionInfo = DamageController.GetDamageAdditionInfo(attacker, target, EDamageFrom.Skill, context.damageType, context.correct.tempDamageModify, context.correct.tempDamageReduction);
		return nums.Count switch
		{
			0 => Formula.CalculateDamage<T, bool, bool, bool, bool>(formula, attacker, target, context.skill, damageAdditionInfo, boolParams[0], boolParams[1], boolParams[2], boolParams[3]), 
			1 => Formula.CalculateDamage<T, LFloat, bool, bool, bool>(formula, attacker, target, context.skill, damageAdditionInfo, numParams[0], boolParams[0], boolParams[1], boolParams[2]), 
			2 => Formula.CalculateDamage<T, LFloat, LFloat, bool, bool>(formula, attacker, target, context.skill, damageAdditionInfo, numParams[0], numParams[1], boolParams[0], boolParams[1]), 
			3 => Formula.CalculateDamage<T, LFloat, LFloat, LFloat, bool>(formula, attacker, target, context.skill, damageAdditionInfo, numParams[0], numParams[1], numParams[2], boolParams[0]), 
			4 => Formula.CalculateDamage<T, LFloat, LFloat, LFloat, LFloat>(formula, attacker, target, context.skill, damageAdditionInfo, numParams[0], numParams[1], numParams[2], numParams[3]), 
			_ => default, 
		};
	}
}

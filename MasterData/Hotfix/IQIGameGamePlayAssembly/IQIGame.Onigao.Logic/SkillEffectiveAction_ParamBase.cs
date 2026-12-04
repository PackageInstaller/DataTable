using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_ParamBase : ISerializeByteBuf
{
	public enum EActionParamType
	{
		Value,
		Formula,
		SkillCorrect,
		BuffHandler,
		DamageResponse,
		CureResponse,
		DamageFormula,
		CustomInt
	}

	public static SkillEffectiveAction_ParamBase Create(int nType)
	{
		return ((EActionParamType)nType) switch
		{
			EActionParamType.Formula => (SkillEffectiveAction_ParamBase)new SkillEffectiveAction_ParamFormula(), 
			EActionParamType.SkillCorrect => new SkillEffectiveAction_ParamCorrect(), 
			EActionParamType.DamageFormula => new SkillEffectiveAction_ParamDamageFormula(), 
			EActionParamType.DamageResponse => new SkillEffectiveAction_DamageResponse(), 
			EActionParamType.CustomInt => new SkillEffectiveAction_CustomInt(), 
			_ => null, 
		};
	}

	public virtual LFloat GetValueNum(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		return LFloat.zero;
	}

	public virtual bool GetValueBool(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		return false;
	}

	public virtual void Serialize(ByteBuf _buf)
	{
	}

	public virtual void DeSerialize(ByteBuf _buf)
	{
	}
}

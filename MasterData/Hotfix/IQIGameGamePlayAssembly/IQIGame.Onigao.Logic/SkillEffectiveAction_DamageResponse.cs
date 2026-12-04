using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_DamageResponse : SkillEffectiveAction_ParamBase
{
	public enum EParamType
	{
		FinalDamage,
		BaseDamage,
		Dodge,
		Cirt
	}

	public int type;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(type);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		type = _buf.ReadInt();
	}

	public override LFloat GetValueNum(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		LFloat result = LFloat.zero;
		if (context.param is DamageResponse damageResponse)
		{
			switch ((EParamType)type)
			{
			case EParamType.FinalDamage:
				result = damageResponse.finalDamage;
				break;
			case EParamType.BaseDamage:
				result = damageResponse.baseDamage;
				break;
			case EParamType.Dodge:
				result = (damageResponse.dodge ? 1 : 0).ToLFloat();
				break;
			case EParamType.Cirt:
				result = (damageResponse.crit ? 1 : 0).ToLFloat();
				break;
			}
		}
		return result;
	}

	public override bool GetValueBool(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		bool result = false;
		if (context.param is DamageResponse damageResponse)
		{
			switch ((EParamType)type)
			{
			case EParamType.Dodge:
				result = damageResponse.dodge;
				break;
			case EParamType.Cirt:
				result = damageResponse.crit;
				break;
			}
		}
		return result;
	}
}

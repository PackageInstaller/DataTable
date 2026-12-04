using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_ParamCorrect : SkillEffectiveAction_ParamBase
{
	public enum EParamCorrectType
	{
		TempDamageModify,
		TempHurtModify,
		TargetNum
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
		if (context.param is SkillCorrect skillCorrect)
		{
			switch ((EParamCorrectType)type)
			{
			case EParamCorrectType.TempDamageModify:
				result = skillCorrect.tempDamageModify;
				break;
			case EParamCorrectType.TempHurtModify:
				result = skillCorrect.tempDamageReduction;
				break;
			case EParamCorrectType.TargetNum:
				result = (skillCorrect.select?.targets.Count ?? 0).ToLFloat();
				break;
			}
		}
		return result;
	}
}

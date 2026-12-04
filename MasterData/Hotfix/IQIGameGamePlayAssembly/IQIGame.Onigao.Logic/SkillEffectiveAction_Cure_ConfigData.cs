using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_Cure_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum cure;

	public SkillEffectiveAction_ParamBool crit;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(cure);
		_buf.SerializeObject(crit);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		cure = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		crit = _buf.DeSerializeObject<SkillEffectiveAction_ParamBool>();
		OnDeSerialize(_buf);
	}
}

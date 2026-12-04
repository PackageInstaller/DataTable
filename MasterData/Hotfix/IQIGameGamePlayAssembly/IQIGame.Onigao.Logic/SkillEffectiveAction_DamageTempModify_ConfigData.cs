using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_DamageTempModify_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum damageModify;

	public SkillEffectiveAction_ParamNum hurtModify;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(damageModify);
		_buf.SerializeObject(hurtModify);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		damageModify = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		hurtModify = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		OnDeSerialize(_buf);
	}
}

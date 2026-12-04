using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_RecoverWeakness_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum recover;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(recover);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		recover = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		OnDeSerialize(_buf);
	}
}

using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_RecoverSp_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum sp;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(sp);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		sp = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		OnDeSerialize(_buf);
	}
}

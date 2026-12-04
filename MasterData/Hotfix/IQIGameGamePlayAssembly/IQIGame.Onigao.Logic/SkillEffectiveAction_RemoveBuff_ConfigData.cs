using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_RemoveBuff_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum buffID;

	public SkillEffectiveAction_ParamNum stack;

	public SkillEffectiveAction_ParamNum tag;

	public SkillEffectiveAction_ParamNum group;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(buffID);
		_buf.SerializeObject(stack);
		_buf.SerializeObject(tag);
		_buf.SerializeObject(group);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		stack = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		tag = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		group = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		OnDeSerialize(_buf);
	}
}

using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_Buff_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum buffID;

	public SkillEffectiveAction_ParamNum stack;

	public SkillEffectiveAction_ParamNum param;

	public bool remove;

	public bool activeToExecutor;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(buffID);
		_buf.SerializeObject(stack);
		_buf.SerializeObject(param);
		_buf.WriteBool(remove);
		_buf.WriteBool(activeToExecutor);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		stack = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		param = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		remove = _buf.ReadBool();
		activeToExecutor = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

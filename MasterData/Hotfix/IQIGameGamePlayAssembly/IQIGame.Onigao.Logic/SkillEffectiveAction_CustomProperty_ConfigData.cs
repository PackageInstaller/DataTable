using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_CustomProperty_ConfigData : SkillCustomConfig
{
	public int propertyKey;

	public string customKey;

	public SkillEffectiveAction_ParamNum value;

	public int type;

	public bool activeToExecutor;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(propertyKey);
		_buf.WriteString(customKey);
		_buf.SerializeObject(value);
		_buf.WriteInt(type);
		_buf.WriteBool(activeToExecutor);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		propertyKey = _buf.ReadInt();
		customKey = _buf.ReadString();
		value = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		type = _buf.ReadInt();
		activeToExecutor = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

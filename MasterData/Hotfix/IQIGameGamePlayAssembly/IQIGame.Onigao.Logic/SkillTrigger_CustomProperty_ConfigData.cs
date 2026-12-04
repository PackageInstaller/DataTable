using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_CustomProperty_ConfigData : SkillCustomConfig
{
	public int propertyType;

	public string customKey;

	public int value;

	public bool onlySelf;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(propertyType);
		_buf.WriteString(customKey);
		_buf.WriteInt(value);
		_buf.WriteBool(onlySelf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		propertyType = _buf.ReadInt();
		customKey = _buf.ReadString();
		value = _buf.ReadInt();
		onlySelf = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

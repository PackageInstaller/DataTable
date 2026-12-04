using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfCustomProperty_ConfigData : SkillCustomConfig
{
	public int propertyType;

	public int value;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(propertyType);
		_buf.WriteInt(value);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		propertyType = _buf.ReadInt();
		value = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

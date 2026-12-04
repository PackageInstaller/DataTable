using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class TriggerConfig : ISerializeByteBuf
{
	public SkillConditionConfig condition;

	public SkillCustomConfig customConfig;

	public int priority;

	public long triggerPart;

	public int type;

	public virtual void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(type);
		_buf.WriteInt(priority);
		_buf.WriteLong(triggerPart);
		_buf.SerializeObject(customConfig);
		_buf.SerializeObject(condition);
	}

	public virtual void DeSerialize(ByteBuf _buf)
	{
		type = _buf.ReadInt();
		priority = _buf.ReadInt();
		triggerPart = _buf.ReadLong();
		customConfig = SkillFactory.CreateTriggerConfig(type, _buf);
		_buf.DeSerializeObject(ref condition);
	}
}

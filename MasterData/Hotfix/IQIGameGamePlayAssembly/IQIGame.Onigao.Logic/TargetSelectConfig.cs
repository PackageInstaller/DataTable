using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelectConfig : ISerializeByteBuf
{
	public SkillCustomConfig customConfig;

	public bool forceInput;

	public long guid;

	public string indicator;

	public int targetRelation;

	public int type;

	public virtual void Serialize(ByteBuf _buf)
	{
		_buf.WriteLong(guid);
		_buf.WriteInt(type);
		_buf.WriteInt(targetRelation);
		_buf.WriteBool(forceInput);
		_buf.WriteString(indicator);
		_buf.SerializeObject(customConfig);
	}

	public virtual void DeSerialize(ByteBuf _buf)
	{
		guid = _buf.ReadLong();
		type = _buf.ReadInt();
		targetRelation = _buf.ReadInt();
		forceInput = _buf.ReadBool();
		indicator = _buf.ReadString();
		customConfig = TargetSelectFactory.CreateTargetSelectConfig(type);
		_buf.DeSerializeObject(ref customConfig);
	}
}

using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class TargetSelect_PackageNode_ConfigData : ISerializeByteBuf
{
	public ETargetSelectType type;

	public SkillCustomConfig config;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt((int)type);
		_buf.SerializeObject(config);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		type = (ETargetSelectType)_buf.ReadInt();
		config = TargetSelectFactory.CreateTargetSelectConfig((int)type);
		_buf.DeSerializeObject(ref config);
	}
}

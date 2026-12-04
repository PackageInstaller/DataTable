using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamCheckPoint : BaseEntityDynamicParam, ISerializeByteBuf
{
	public bool isActive;

	public override EntityDynamicParamType type => EntityDynamicParamType.CheckPoint;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isActive);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isActive = _buf.ReadBool();
	}
}

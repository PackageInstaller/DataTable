using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamMapRoom : BaseEntityDynamicParam, ISerializeByteBuf
{
	public int roomId;

	public override EntityDynamicParamType type => EntityDynamicParamType.MapRoom;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(roomId);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		roomId = _buf.ReadInt();
	}
}

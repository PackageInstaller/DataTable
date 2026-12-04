using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class NpcExistConditionConfig : NodeCustomConfig, ISerializeByteBuf
{
	public int npcId;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(npcId);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		npcId = _buf.ReadInt();
	}
}

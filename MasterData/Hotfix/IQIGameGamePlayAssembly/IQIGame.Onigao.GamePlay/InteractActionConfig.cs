using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class InteractActionConfig : NodeCustomConfig, ISerializeByteBuf
{
	public int targetEntityId;

	public int interactType;

	public float interactDuration;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(targetEntityId);
		_buf.WriteInt(interactType);
		_buf.WriteFloat(interactDuration);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		targetEntityId = _buf.ReadInt();
		interactType = _buf.ReadInt();
		interactDuration = _buf.ReadFloat();
	}
}

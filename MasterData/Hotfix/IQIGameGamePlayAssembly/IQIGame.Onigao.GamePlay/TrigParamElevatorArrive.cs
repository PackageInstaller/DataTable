using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamElevatorArrive : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public int floor;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(floor);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		floor = _buf.ReadInt();
	}
}

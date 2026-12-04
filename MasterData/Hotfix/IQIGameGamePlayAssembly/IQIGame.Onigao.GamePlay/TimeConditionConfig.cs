using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class TimeConditionConfig : NodeCustomConfig, ISerializeByteBuf
{
	public bool useTimeRange;

	public int startHour;

	public int endHour;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(useTimeRange);
		_buf.WriteInt(startHour);
		_buf.WriteInt(endHour);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		useTimeRange = _buf.ReadBool();
		startHour = _buf.ReadInt();
		endHour = _buf.ReadInt();
	}
}

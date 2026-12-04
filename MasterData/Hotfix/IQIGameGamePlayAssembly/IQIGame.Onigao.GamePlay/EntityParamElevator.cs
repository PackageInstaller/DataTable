using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamElevator : BaseEntityDynamicParam, ISerializeByteBuf
{
	public byte initStayFloor;

	public IReadOnlyList<ElevatorFloorData> floors;

	public override EntityDynamicParamType type => EntityDynamicParamType.Elevator;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteByte(initStayFloor);
		_buf.SerializeList(floors);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		initStayFloor = _buf.ReadByte();
		floors = _buf.DeSerializeList<ElevatorFloorData>();
	}
}

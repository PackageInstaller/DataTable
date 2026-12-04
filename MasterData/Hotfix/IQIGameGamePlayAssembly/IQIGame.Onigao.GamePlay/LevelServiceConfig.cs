using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class LevelServiceConfig : ISerializeByteBuf
{
	public int id;

	public ServiceTriggerType triggerType;

	public BaseServiceTriggerConfig triggerParam;

	public IReadOnlyList<LevelServiceUnitConfig> serviceUnits;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.WriteInt((int)triggerType);
		_buf.WriteInt(BaseServiceTriggerConfigSubMap.GetEnumValue(triggerParam));
		(triggerParam as ISerializeByteBuf)?.Serialize(_buf);
		_buf.SerializeList(serviceUnits);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		triggerType = (ServiceTriggerType)_buf.ReadInt();
		ISerializeByteBuf serializeByteBuf = BaseServiceTriggerConfigSubMap.CreateObj(_buf.ReadInt());
		serializeByteBuf?.DeSerialize(_buf);
		triggerParam = serializeByteBuf as BaseServiceTriggerConfig;
		serviceUnits = _buf.DeSerializeList<LevelServiceUnitConfig>();
	}
}

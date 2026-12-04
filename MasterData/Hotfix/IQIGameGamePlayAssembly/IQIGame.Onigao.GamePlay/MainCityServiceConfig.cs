using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityServiceConfig : ISerializeByteBuf
{
	public MainCityTriggerType triggerType;

	public IReadOnlyList<int> triggerParams;

	public IReadOnlyList<int> serviceUnits;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt((int)triggerType);
		_buf.SerializeListInt(triggerParams);
		_buf.SerializeListInt(serviceUnits);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		triggerType = (MainCityTriggerType)_buf.ReadInt();
		triggerParams = _buf.DeSerializeListInt();
		serviceUnits = _buf.DeSerializeListInt();
	}
}

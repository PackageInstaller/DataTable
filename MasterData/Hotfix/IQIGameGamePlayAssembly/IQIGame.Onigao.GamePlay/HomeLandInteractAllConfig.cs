using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandInteractConfig)]
public class HomeLandInteractAllConfig : ISerializeByteBuf
{
	public Dictionary<string, HomeLandInteractConfig> InteractConfigs;

	public void Serialize(ByteBuf _buf)
	{
		SerializeByteBufUtilExt.SerializeDictStringHomeLandInteractConfig(_buf, InteractConfigs);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		InteractConfigs = SerializeByteBufUtilExt.DeserializeDictStringHomeLandInteractConfig(_buf);
	}
}

using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class WeightedRandomSelectorConfig : NodeCustomConfig, ISerializeByteBuf
{
	public List<float> childWeights = new List<float>();

	public new void Serialize(ByteBuf _buf)
	{
		_buf.SerializeListFloat(childWeights);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		childWeights = _buf.DeSerializeListFloat();
	}
}

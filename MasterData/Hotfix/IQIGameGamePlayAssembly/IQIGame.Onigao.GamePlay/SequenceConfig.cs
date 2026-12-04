using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class SequenceConfig : NodeCustomConfig, ISerializeByteBuf
{
	public List<int> childPriorities = new List<int>();

	public new void Serialize(ByteBuf _buf)
	{
		_buf.SerializeListInt(childPriorities);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		childPriorities = _buf.DeSerializeListInt();
	}
}

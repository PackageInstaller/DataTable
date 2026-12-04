using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BehavScript)]
public class ConfigBSNodeNavigation : ConfigBehavScriptNode, ISerializeByteBuf
{
	public bool isRelativePos;

	public IReadOnlyList<Vector3Int> targetPosList;

	public IReadOnlyList<float> speedRatios;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isRelativePos);
		targetPosList.SerializeList(_buf);
		_buf.SerializeListFloat(speedRatios);
		_buf.WriteShort(id);
		_buf.WriteShort(prevId);
		_buf.WriteShort(nextId);
		_buf.WriteInt(switchDelay);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isRelativePos = _buf.ReadBool();
		targetPosList = null;
		targetPosList = targetPosList.DeserializeList(_buf);
		speedRatios = _buf.DeSerializeListFloat();
		id = _buf.ReadShort();
		prevId = _buf.ReadShort();
		nextId = _buf.ReadShort();
		switchDelay = _buf.ReadInt();
	}
}

using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class MoveToMapPointConfig : NodeCustomConfig, ISerializeByteBuf
{
	public Vector2Int targetPosition;

	public bool randomPosition;

	public new void Serialize(ByteBuf _buf)
	{
		targetPosition.Serialize(_buf);
		_buf.WriteBool(randomPosition);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		targetPosition = default;
		targetPosition = targetPosition.Deserialize(_buf);
		randomPosition = _buf.ReadBool();
	}
}

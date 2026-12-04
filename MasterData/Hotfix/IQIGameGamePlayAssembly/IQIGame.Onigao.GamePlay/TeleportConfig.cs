using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class TeleportConfig : NodeCustomConfig, ISerializeByteBuf
{
	public Vector2Int targetPosition;

	public new void Serialize(ByteBuf _buf)
	{
		targetPosition.Serialize(_buf);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		targetPosition = default;
		targetPosition = targetPosition.Deserialize(_buf);
	}
}

using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BehavScript)]
public class ConfigBSNodeTeleport : ConfigBehavScriptNode, ISerializeByteBuf
{
	public Vector3Int targetPosition;

	public void Serialize(ByteBuf _buf)
	{
		targetPosition.Serialize(_buf);
		_buf.WriteShort(id);
		_buf.WriteShort(prevId);
		_buf.WriteShort(nextId);
		_buf.WriteInt(switchDelay);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		targetPosition = default;
		targetPosition = targetPosition.Deserialize(_buf);
		id = _buf.ReadShort();
		prevId = _buf.ReadShort();
		nextId = _buf.ReadShort();
		switchDelay = _buf.ReadInt();
	}
}

using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BehavScript)]
public class ConfigBSNodeAnimation : ConfigBehavScriptNode, ISerializeByteBuf
{
	public int actionCid;

	public int duration;

	public IReadOnlyList<int> extraActionCids;

	public IReadOnlyList<int> extraDurations;

	public Vector3 targetPosition;

	public float targetRotationY;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(actionCid);
		_buf.WriteInt(duration);
		_buf.SerializeListInt(extraActionCids);
		_buf.SerializeListInt(extraDurations);
		targetPosition.Serialize(_buf);
		_buf.WriteFloat(targetRotationY);
		_buf.WriteShort(id);
		_buf.WriteShort(prevId);
		_buf.WriteShort(nextId);
		_buf.WriteInt(switchDelay);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		actionCid = _buf.ReadInt();
		duration = _buf.ReadInt();
		extraActionCids = _buf.DeSerializeListInt();
		extraDurations = _buf.DeSerializeListInt();
		targetPosition = default;
		targetPosition = targetPosition.Deserialize(_buf);
		targetRotationY = _buf.ReadFloat();
		id = _buf.ReadShort();
		prevId = _buf.ReadShort();
		nextId = _buf.ReadShort();
		switchDelay = _buf.ReadInt();
	}
}

using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamPatrolPath : BaseEntityDynamicParam, ISerializeByteBuf
{
	public IReadOnlyList<Vector3Int> patrolPath;

	public IReadOnlyList<int> patrolWaitTime;

	public bool randomPatrol;

	public override EntityDynamicParamType type => EntityDynamicParamType.PatrolPath;

	public void Serialize(ByteBuf _buf)
	{
		patrolPath.SerializeList(_buf);
		_buf.SerializeListInt(patrolWaitTime);
		_buf.WriteBool(randomPatrol);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		patrolPath = null;
		patrolPath = patrolPath.DeserializeList(_buf);
		patrolWaitTime = _buf.DeSerializeListInt();
		randomPatrol = _buf.ReadBool();
	}
}

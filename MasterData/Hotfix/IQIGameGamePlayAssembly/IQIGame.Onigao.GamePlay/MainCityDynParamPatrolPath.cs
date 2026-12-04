using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamPatrolPath : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public List<Vector3Int> patrolPath;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.PatrolPath;

	public void Serialize(ByteBuf _buf)
	{
		patrolPath.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		patrolPath = null;
		patrolPath = patrolPath.DeserializeList(_buf);
	}
}

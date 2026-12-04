using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamShowCondition : BaseEntityDynamicParam, ISerializeByteBuf
{
	public IReadOnlyList<EntityShowConditionData> showConditions;

	public override EntityDynamicParamType type => EntityDynamicParamType.ShowCondition;

	public void Serialize(ByteBuf _buf)
	{
		showConditions.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		showConditions = null;
		showConditions = showConditions.DeserializeList(_buf);
	}
}

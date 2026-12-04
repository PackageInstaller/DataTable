using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCostItem : BaseServiceExecConfig, ISerializeByteBuf
{
	public List<ItemCidNumPair> items;

	public override ServiceExecutionType execType => ServiceExecutionType.CostItem;

	public void Serialize(ByteBuf _buf)
	{
		items.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		items = null;
		items = items.DeserializeList(_buf);
	}
}

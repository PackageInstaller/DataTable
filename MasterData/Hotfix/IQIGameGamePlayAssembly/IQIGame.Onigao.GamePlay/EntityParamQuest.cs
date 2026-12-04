using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamQuest : BaseEntityDynamicParam, ISerializeByteBuf
{
	public IReadOnlyList<int> offerQuests;

	public override EntityDynamicParamType type => EntityDynamicParamType.QuestList;

	public void Serialize(ByteBuf _buf)
	{
		_buf.SerializeListInt(offerQuests);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		offerQuests = _buf.DeSerializeListInt();
	}
}

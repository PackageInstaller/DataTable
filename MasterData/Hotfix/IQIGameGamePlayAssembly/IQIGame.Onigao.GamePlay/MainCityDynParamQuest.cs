using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamQuest : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public IReadOnlyList<int> offerQuests;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.QuestList;

	public void Serialize(ByteBuf _buf)
	{
		_buf.SerializeListInt(offerQuests);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		offerQuests = _buf.DeSerializeListInt();
	}
}

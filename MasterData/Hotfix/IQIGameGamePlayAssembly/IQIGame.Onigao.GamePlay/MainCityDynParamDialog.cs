using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamDialog : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public IReadOnlyList<DialogReference> dialogs;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.StoryDialog;

	public void Serialize(ByteBuf _buf)
	{
		dialogs.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		dialogs = null;
		dialogs = dialogs.DeserializeList(_buf);
	}
}

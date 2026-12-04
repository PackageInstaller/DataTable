using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class EntityParamStoryDialog : BaseEntityDynamicParam, ISerializeByteBuf
{
	public IReadOnlyList<DialogReference> dialogs;

	public override EntityDynamicParamType type => EntityDynamicParamType.StoryDialog;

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

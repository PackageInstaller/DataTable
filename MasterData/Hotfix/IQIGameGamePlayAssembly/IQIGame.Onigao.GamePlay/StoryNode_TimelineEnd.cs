using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_TimelineEnd : SerializeCustomConfig
{
	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		OnDeSerialize(_buf);
	}
}

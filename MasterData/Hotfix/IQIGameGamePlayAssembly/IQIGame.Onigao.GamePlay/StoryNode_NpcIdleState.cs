using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_NpcIdleState : SerializeCustomConfig
{
	public List<StoryNpcIdleStateConfig> states = new List<StoryNpcIdleStateConfig>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(states);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		states = _buf.DeSerializeList<StoryNpcIdleStateConfig>();
		OnDeSerialize(_buf);
	}
}

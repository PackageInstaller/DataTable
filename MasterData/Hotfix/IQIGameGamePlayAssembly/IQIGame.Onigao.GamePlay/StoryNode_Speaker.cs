using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Speaker : SerializeCustomConfig
{
	public List<StorySpeakerConfig> speaker = new List<StorySpeakerConfig>(5);

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(speaker);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		speaker = _buf.DeSerializeList<StorySpeakerConfig>();
		OnDeSerialize(_buf);
	}
}

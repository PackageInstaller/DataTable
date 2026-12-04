using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_TimelineContents : SerializeCustomConfig
{
	public List<string> contents;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeListString(contents);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		contents = _buf.DeSerializeListString();
		OnDeSerialize(_buf);
	}
}

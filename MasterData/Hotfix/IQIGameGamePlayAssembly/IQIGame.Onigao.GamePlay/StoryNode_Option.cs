using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Option : SerializeCustomConfig
{
	public List<StoryChooseConfig> choose = new List<StoryChooseConfig>();

	public bool stopSkip;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeList(choose);
		_buf.WriteBool(stopSkip);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		choose = _buf.DeSerializeList<StoryChooseConfig>();
		stopSkip = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

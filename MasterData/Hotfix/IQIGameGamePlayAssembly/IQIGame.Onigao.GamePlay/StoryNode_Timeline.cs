using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_Timeline : SerializeCustomConfig
{
	public string timeline;

	public bool stopSkip;

	public bool stopClickToNext;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(timeline);
		_buf.WriteBool(stopSkip);
		_buf.WriteBool(stopClickToNext);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		timeline = _buf.ReadString();
		stopSkip = _buf.ReadBool();
		stopClickToNext = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

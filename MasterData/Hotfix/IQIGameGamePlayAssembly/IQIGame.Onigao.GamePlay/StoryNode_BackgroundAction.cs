using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StoryNode_BackgroundAction : SerializeCustomConfig
{
	public int action;

	public bool deleteAfterAction;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(action);
		_buf.WriteBool(deleteAfterAction);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		action = _buf.ReadInt();
		deleteAfterAction = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

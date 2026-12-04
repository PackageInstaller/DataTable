using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryModuleConfig)]
public class StorySpeakerConfig : SerializeCustomConfig
{
	public enum EStorySpeakerType
	{
		Image,
		Live2D,
		Spine
	}

	public int npc;

	public EStorySpeakerType speakerType;

	public int action;

	public bool active;

	public int orderPriority;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(npc);
		_buf.WriteInt((int)speakerType);
		_buf.WriteInt(action);
		_buf.WriteBool(active);
		_buf.WriteInt(orderPriority);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		npc = _buf.ReadInt();
		speakerType = (EStorySpeakerType)_buf.ReadInt();
		action = _buf.ReadInt();
		active = _buf.ReadBool();
		orderPriority = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

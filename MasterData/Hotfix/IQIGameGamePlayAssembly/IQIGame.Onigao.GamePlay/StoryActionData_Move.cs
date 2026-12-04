using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Move : StoryActionData
{
	[VisualElementField(true, "移入移出")]
	public EStoryActionInOut type;

	[VisualElementField(true, "持续时间")]
	public float duration;

	[VisualElementField(true, "点位")]
	public int point;

	[VisualElementField(true, "偏移")]
	public Vector2 shifting;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)type);
		_buf.WriteFloat(duration);
		_buf.WriteInt(point);
		shifting.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		type = (EStoryActionInOut)_buf.ReadInt();
		duration = _buf.ReadFloat();
		point = _buf.ReadInt();
		shifting = default;
		shifting = shifting.Deserialize(_buf);
		OnDeSerialize(_buf);
	}
}

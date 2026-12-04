using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_MoveFree : StoryActionData
{
	[VisualElementField(true, "移入移出")]
	public EStoryActionInOut type;

	[VisualElementField(true, "持续时间")]
	public float duration;

	[VisualElementField(true, "开始点位")]
	public int startPoint;

	[VisualElementField(true, "开始偏移")]
	public Vector2 startShifting;

	[VisualElementField(true, "结束点位")]
	public int endPoint;

	[VisualElementField(true, "结束偏移")]
	public Vector2 endShifting;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)type);
		_buf.WriteFloat(duration);
		_buf.WriteInt(startPoint);
		startShifting.Serialize(_buf);
		_buf.WriteInt(endPoint);
		endShifting.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		type = (EStoryActionInOut)_buf.ReadInt();
		duration = _buf.ReadFloat();
		startPoint = _buf.ReadInt();
		startShifting = default;
		startShifting = startShifting.Deserialize(_buf);
		endPoint = _buf.ReadInt();
		endShifting = default;
		endShifting = endShifting.Deserialize(_buf);
		OnDeSerialize(_buf);
	}
}

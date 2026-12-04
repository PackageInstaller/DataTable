using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Shake : StoryActionData
{
	[VisualElementField(true, "持续时间")]
	public float duration;

	[VisualElementField(true, "范围")]
	public Vector2 range;

	[VisualElementField(true, "震动速度（次/秒）")]
	public int speed;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteFloat(duration);
		range.Serialize(_buf);
		_buf.WriteInt(speed);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		duration = _buf.ReadFloat();
		range = default;
		range = range.Deserialize(_buf);
		speed = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

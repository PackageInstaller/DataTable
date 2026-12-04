using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_ScaleXYAnim : StoryActionData
{
	[VisualElementField(true, "缩放前")]
	public Vector2 start = Vector2.one;

	[VisualElementField(true, "缩放后")]
	public Vector2 end = Vector2.one;

	[VisualElementField(true, "缩放时间")]
	public float duration;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		start.Serialize(_buf);
		end.Serialize(_buf);
		_buf.WriteFloat(duration);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		start = default;
		start = start.Deserialize(_buf);
		end = default;
		end = end.Deserialize(_buf);
		duration = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}

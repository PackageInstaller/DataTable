using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_ScaleAnim : StoryActionData
{
	[VisualElementField(true, "开始")]
	public float start;

	[VisualElementField(true, "结束")]
	public float end;

	[VisualElementField(true, "持续时间")]
	public float duration;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteFloat(start);
		_buf.WriteFloat(end);
		_buf.WriteFloat(duration);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		start = _buf.ReadFloat();
		end = _buf.ReadFloat();
		duration = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}

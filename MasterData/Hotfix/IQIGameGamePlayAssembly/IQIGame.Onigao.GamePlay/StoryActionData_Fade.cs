using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Fade : StoryActionData
{
	[VisualElementField(true, "淡入淡出")]
	public EStoryActionInOut type;

	[VisualElementField(true, "持续时间")]
	public float duration;

	[VisualElementField(true, "透明度1")]
	public float alpha;

	[VisualElementField(true, "透明度2")]
	public float otherAlpha = 1f;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)type);
		_buf.WriteFloat(duration);
		_buf.WriteFloat(alpha);
		_buf.WriteFloat(otherAlpha);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		type = (EStoryActionInOut)_buf.ReadInt();
		duration = _buf.ReadFloat();
		alpha = _buf.ReadFloat();
		otherAlpha = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}

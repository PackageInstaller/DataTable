using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_L2DAnimation : StoryActionData
{
	[VisualElementField(true, "动作")]
	public string animation;

	[VisualElementField(true, "表情")]
	public string expression;

	[VisualElementField(true, "特效")]
	public string effect;

	[VisualElementField(true, "持续时间")]
	public float duration;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(animation);
		_buf.WriteString(expression);
		_buf.WriteString(effect);
		_buf.WriteFloat(duration);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		animation = _buf.ReadString();
		expression = _buf.ReadString();
		effect = _buf.ReadString();
		duration = _buf.ReadFloat();
		OnDeSerialize(_buf);
	}
}

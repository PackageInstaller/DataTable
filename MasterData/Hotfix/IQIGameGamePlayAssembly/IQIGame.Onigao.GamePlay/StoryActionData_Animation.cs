using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Animation : StoryActionData
{
	[VisualElementField(true, "动作名")]
	public string animation;

	[VisualElementField(true, "循环")]
	public bool loop;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(animation);
		_buf.WriteBool(loop);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		animation = _buf.ReadString();
		loop = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}

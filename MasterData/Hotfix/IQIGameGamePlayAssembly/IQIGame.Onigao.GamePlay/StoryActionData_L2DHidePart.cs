using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_L2DHidePart : StoryActionData
{
	[VisualElementField(true, "隐藏类型")]
	public ELive2DModelPart partType;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)partType);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		partType = (ELive2DModelPart)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

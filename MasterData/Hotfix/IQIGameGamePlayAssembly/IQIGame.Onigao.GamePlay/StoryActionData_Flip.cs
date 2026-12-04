using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Flip : StoryActionData
{
	[VisualElementField(true, "翻转目标（1，0，-1）")]
	public int flipValue;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(flipValue);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		flipValue = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

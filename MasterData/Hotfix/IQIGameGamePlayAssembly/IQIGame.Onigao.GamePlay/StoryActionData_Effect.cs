using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Effect : StoryActionData
{
	[VisualElementField(true, "特效")]
	[UIEffectSelector]
	public string effect;

	[VisualElementField(true, "骨骼点")]
	[CfgIdSelector("EntityBindPoint", null)]
	public int bindPoint;

	[VisualElementField(true, "移除")]
	public bool remove;

	[VisualElementField(true, "层级修正")]
	public int sortingOrder;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteString(effect);
		_buf.WriteInt(bindPoint);
		_buf.WriteBool(remove);
		_buf.WriteInt(sortingOrder);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		effect = _buf.ReadString();
		bindPoint = _buf.ReadInt();
		remove = _buf.ReadBool();
		sortingOrder = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

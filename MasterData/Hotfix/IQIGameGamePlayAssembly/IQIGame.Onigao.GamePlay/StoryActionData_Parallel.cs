using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Parallel : StoryActionData
{
	[VisualElementField(true, "行为")]
	public List<int> actions = new List<int>();

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeListInt(actions);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		actions = _buf.DeSerializeListInt();
		OnDeSerialize(_buf);
	}
}

using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_Rotate : StoryActionData
{
	[VisualElementField(true, "旋转角度")]
	public Vector3 angle;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		angle.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		angle = default;
		angle = angle.Deserialize(_buf);
		OnDeSerialize(_buf);
	}
}

using DG.Tweening;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.StoryActionConfig)]
public class StoryActionData_RotateAnim : StoryActionData
{
	[VisualElementField(true, "起始")]
	public Vector3 start;

	[VisualElementField(true, "结束")]
	public Vector3 end;

	[VisualElementField(true, "持续时间")]
	public float duration;

	[VisualElementField(true, "循环次数")]
	public int loop;

	[VisualElementField(true, "曲线")]
	public Ease ease;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		start.Serialize(_buf);
		end.Serialize(_buf);
		_buf.WriteFloat(duration);
		_buf.WriteInt(loop);
		_buf.WriteInt((int)ease);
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
		loop = _buf.ReadInt();
		ease = (Ease)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}

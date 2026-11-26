using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("向量1到向量2的角度判断", 0)]
[Description("向量1到向量2的角度是否超出角度，isClockwise为true代表判断顺时针")]
[Category("Entity/角度检测")]
public class CheckTwoVectorAngle : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> vector1StartEntity;

	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> vector1EndEntity;

	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> vector2StartEntity;

	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> vector2EndEntity;

	public BBParameter<float> angle = 10f;

	[RequiredField]
	public BBParameter<bool> isClockwise;

	private float _angle;

	protected override string info => "向量之间夹角大于" + (isClockwise.value ? "顺时针" : "逆时针") + angle.value + "度";

	protected override bool OnCheck()
	{
		EntityHandle entityHandle = vector1StartEntity.value.entity;
		EntityHandle entityHandle2 = vector1EndEntity.value.entity;
		EntityHandle entityHandle3 = vector2StartEntity.value.entity;
		EntityHandle entityHandle4 = vector2EndEntity.value.entity;
		if (entityHandle == null || entityHandle2 == null)
		{
			return false;
		}
		Vector3 vector = entityHandle2.entity.transform.position - entityHandle.entity.transform.position;
		Vector3 to = entityHandle4.entity.transform.position - entityHandle3.entity.transform.position;
		_angle = Vector3.SignedAngle(vector, to, Vector3.up);
		if ((isClockwise.value && _angle >= 0f) || (!isClockwise.value && _angle < 0f))
		{
			bool flag = OperationTools.Compare(Mathf.Abs(_angle), angle.value, CompareMethod.GreaterThan, 0f);
			bool flag2 = OperationTools.Compare(Mathf.Abs(_angle), 180f, CompareMethod.LessThan, 0f);
			return flag & flag2;
		}
		return false;
	}
}

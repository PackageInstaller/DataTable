using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("和目标Entity的角度", 0)]
[Category("Entity/角度检测")]
public class CheckAngleToEntity : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> checkTarget;

	public CompareMethod checkType = CompareMethod.LessThan;

	public BBParameter<float> angle = 10f;

	[Name("额外角度", 0)]
	public float extraAngle;

	[SliderField(0f, 0.1f)]
	public float floatingPoint = 0.05f;

	protected override string info => "和 " + checkTarget?.ToString() + "的角度" + OperationTools.GetCompareString(checkType) + angle?.ToString() + ((extraAngle != 0f) ? $"+{extraAngle}" : "") + "度";

	protected override bool OnCheck()
	{
		AliveEntity aliveEntity = checkTarget.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		return OperationTools.Compare(Vector3.Angle(entity.GetEntity<AliveEntity>().transform.forward, aliveEntity.transform.position - entity.GetEntity<AliveEntity>().transform.position), angle.value + extraAngle, checkType, floatingPoint);
	}

	public override void OnDrawGizmosSelected()
	{
		if (entity?.GetEntity<AliveEntity>() != null)
		{
			Gizmos.DrawWireSphere(entity.GetEntity<AliveEntity>().transform.position, angle.value);
		}
	}
}

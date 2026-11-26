using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("和目标坐标的距离", 0)]
[Category("Entity/距离检测")]
public class CheckDistanceToPosition : ConditionTask
{
	[RequiredField]
	public BBParameter<Vector3> checkTarget;

	public EDistanceType distanceType;

	public CompareMethod checkType = CompareMethod.LessThan;

	public BBParameter<float> distance = 10f;

	[SliderField(0f, 0.1f)]
	public float floatingPoint = 0.05f;

	protected override string info => "和 " + checkTarget?.ToString() + "的距离" + OperationTools.GetCompareString(checkType) + distance;

	protected override bool OnCheck()
	{
		Vector3 vector = ((unitId == 0) ? entity.GetEntity<AliveEntity>().transform.position : AzurWorld.worldUnitMgr.GetWorldUnit(unitId).GetCurrentPos());
		float b = distance.value * distance.value;
		return OperationTools.Compare(Vector3.SqrMagnitude(vector - checkTarget.value), b, checkType, floatingPoint);
	}

	public override void OnDrawGizmosSelected()
	{
		if (entity != null && entity.GetEntity<AliveEntity>() != null)
		{
			Gizmos.DrawWireSphere(entity.GetEntity<AliveEntity>().transform.position, distance.value);
		}
	}
}

using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Entity/距离检测")]
[Name("和宠物解谜初始点的目标距离", 0)]
[Description("宠物解谜提供的初始点的范围检测，如果检测是在这个范围之内，就当作已经到达了预定点位 之后便是转向目标方向")]
public class CheckPetToStartPosition : BaseConditionTask
{
	[RequiredField]
	public BBParameter<Vector3> checkTarget;

	public EDistanceType distanceType;

	public CompareMethod checkType = CompareMethod.LessOrEqualTo;

	public BBParameter<float> distance = 0.5f;

	[SliderField(0f, 0.1f)]
	public float floatingPoint = 0.05f;

	protected override string info => "和 " + checkTarget?.ToString() + "的距离" + OperationTools.GetCompareString(checkType) + distance;

	protected override bool OnCondition()
	{
		return OperationTools.Compare(Vector3.Distance(entity.GetEntity<AliveEntity>().transform.position, checkTarget.value), distance.value, checkType, floatingPoint);
	}

	public override void OnDrawGizmosSelected()
	{
		if (entity != null)
		{
			Gizmos.DrawWireSphere(entity.GetEntity<AliveEntity>().transform.position, distance.value);
		}
	}
}

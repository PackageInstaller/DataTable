using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("Aoi计算与Entity坐标中心的绝对距离", 0)]
[Category("Entity/距离检测")]
public class CheckSimpleDistance : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> checkTarget;

	public CompareMethod checkType = CompareMethod.LessThan;

	public BBParameter<float> distance = 10f;

	[Name("额外距离", 0)]
	public float extraDistance;

	[SliderField(0f, 0.5f)]
	public float floatingPoint = 0.05f;

	private float lastDistanceResult;

	protected override string info => "和 " + checkTarget?.ToString() + "的坐标中心的绝对距离" + OperationTools.GetCompareString(checkType) + distance?.ToString() + ((extraDistance != 0f) ? $"+{extraDistance}" : "") + "米";

	protected override bool OnCheck()
	{
		if (!(checkTarget.value.entity?.entity is AliveEntity other))
		{
			return false;
		}
		float num = distance.value + extraDistance;
		if (entity.entity is WorldItemEntity && entity.GetEntity<WorldItemEntity>().AOIDist3D >= 0f)
		{
			lastDistanceResult = entity.GetEntity<WorldItemEntity>().AOIDist3D;
			return OperationTools.Compare(lastDistanceResult, num, checkType, floatingPoint);
		}
		lastDistanceResult = entity.GetEntity<WorldItemEntity>().AbsDistanceWith(other, squared: true);
		float b = num * num;
		return OperationTools.Compare(lastDistanceResult, b, checkType, floatingPoint);
	}

	public override void OnDrawGizmosSelected()
	{
		if (entity != null)
		{
			Gizmos.DrawWireSphere(entity.entity.transform.position, distance.value);
		}
	}
}

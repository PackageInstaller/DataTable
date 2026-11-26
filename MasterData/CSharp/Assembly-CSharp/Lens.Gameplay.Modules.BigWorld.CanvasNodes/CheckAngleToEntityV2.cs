using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("和目标Entity的角度V2", 0)]
[Category("Entity/角度检测V2")]
public class CheckAngleToEntityV2 : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<EntityWrap> checkTarget;

	[Description("左边角度")]
	public BBParameter<float> angleLeft = -10f;

	[Description("右边角度")]
	public BBParameter<float> angleRight = 10f;

	private float angle;

	protected override string info => $"检测{checkTarget}是否处于{angleLeft}和{angleRight}之前，当前角度为{angle}度";

	protected override bool OnCheck()
	{
		AliveEntity aliveEntity = checkTarget.value.entity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		if (angleLeft.value >= angleRight.value)
		{
			angle = Vector3.SignedAngle(entity.GetEntity<AliveEntity>().transform.forward, aliveEntity.transform.position - entity.GetEntity<AliveEntity>().transform.position, Vector3.up);
			if (!(angle >= angleLeft.value))
			{
				return angle <= angleRight.value;
			}
			return true;
		}
		angle = Vector3.SignedAngle(entity.GetEntity<AliveEntity>().transform.forward, aliveEntity.transform.position - entity.GetEntity<AliveEntity>().transform.position, Vector3.up);
		if (angle >= angleLeft.value)
		{
			return angle <= angleRight.value;
		}
		return false;
	}
}

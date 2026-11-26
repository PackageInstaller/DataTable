using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("高度差检测", 0)]
[Category("Entity/LSA/Move")]
public class CheckSelfTargetHeight : ConditionTask
{
	public enum DownUp
	{
		[InspectorName("向下")]
		Down,
		[InspectorName("向上")]
		UP
	}

	[BlackboardOnly]
	public BBParameter<EntityWrap> target;

	[Name("向上向下", 0)]
	public DownUp downUp;

	[Name("高度范围", 0)]
	public BBParameter<float> height;

	protected override bool OnCheck()
	{
		if (target.value.entity.GetEntity<AliveEntity>() == null)
		{
			return false;
		}
		float y = entity.GetEntity<AliveEntity>().transform.position.y;
		float y2 = target.value.entity.GetEntity<AliveEntity>().transform.position.y;
		if (downUp == DownUp.Down)
		{
			if (y >= y2 && y - y2 <= height.value)
			{
				return true;
			}
		}
		else if (y <= y2 && y2 - y <= height.value)
		{
			return true;
		}
		return false;
	}
}

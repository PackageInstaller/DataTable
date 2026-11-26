using Azur.Gameplay.Graph.BevTree;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位立刻出现在指定坐标并偏转")]
[Name("向指定坐标闪现并偏转", 0)]
[Icon("WheelchairMove", false, "")]
public class TowardPositionAndRotation : EntityOneBaseAction
{
	[Name("闪现到:", 0)]
	public BBParameter<Vector3> targetPosition;

	[Name("朝向", 0)]
	public BBParameter<Vector3> followPosition;

	[Name("Master", 0)]
	public BBParameter<EntityWrap> masterEntity;

	[Name("坐标来源", 0)]
	protected override bool OnPlay()
	{
		entity.GetEntity<AliveEntity>().SafeSetPosition(targetPosition.value);
		Vector3 value = targetPosition.value;
		Vector3 value2 = followPosition.value;
		value2.y = value.y;
		Vector3 forward = masterEntity.value.entity.entity.transform.forward;
		entity.GetEntity<AliveEntity>().LogicRotation = Quaternion.LookRotation(forward);
		return true;
	}
}

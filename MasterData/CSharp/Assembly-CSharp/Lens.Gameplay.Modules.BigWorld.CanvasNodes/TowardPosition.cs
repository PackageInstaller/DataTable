using Azur.Gameplay.Graph.BevTree;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("命令该单位向指定坐标偏转")]
[Name("向指定目标闪现并偏转", 0)]
[Icon("WheelchairMove", false, "")]
public class TowardPosition : EntityOneBaseAction
{
	public enum TowardType
	{
		[InspectorName("宠物前方")]
		Pet,
		[InspectorName("玩家前方")]
		Player
	}

	public enum PositionType
	{
		[InspectorName("位置")]
		Vector3,
		[InspectorName("Entity")]
		Entity
	}

	[Name("Entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("TargetPosition", 0)]
	public BBParameter<Vector3> targetPosition;

	[Name("Master", 0)]
	public BBParameter<EntityWrap> masterEntity;

	[Name("朝向", 0)]
	public TowardType toward;

	[Name("坐标来源", 0)]
	public PositionType positionType;

	protected override bool OnPlay()
	{
		if (positionType == PositionType.Entity && (targetEntity.value.entity == null || targetEntity.value.entity.entity.data == null || !targetEntity.value.entity.IsValid()))
		{
			return false;
		}
		entity.GetEntity<AliveEntity>().SafeSetPosition(targetPosition.value);
		Vector3 vector = positionType switch
		{
			PositionType.Entity => targetEntity.value.entity.entity.transform.position, 
			PositionType.Vector3 => targetPosition.value, 
			_ => Vector3.zero, 
		};
		Vector3 vector2 = toward switch
		{
			TowardType.Pet => entity.GetEntity<AliveEntity>().LogicPosition, 
			TowardType.Player => masterEntity.value.entity.entity.transform.position, 
			_ => Vector3.zero, 
		};
		vector2.y = vector.y;
		Vector3 forward = vector - vector2;
		entity.GetEntity<AliveEntity>().LogicRotation = Quaternion.LookRotation(forward);
		return true;
	}
}

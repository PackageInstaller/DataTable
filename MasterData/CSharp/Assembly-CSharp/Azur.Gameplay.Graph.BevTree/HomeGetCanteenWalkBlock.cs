using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取餐桌周围的寻路位置", 0)]
[Description("获取餐桌周围的寻路位置")]
public class HomeGetCanteenWalkBlock : HomeOneBaseAction
{
	[Name("目标坐标", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> targetPosition;

	[Name("目标宠物旋转值", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> targetPetRotate;

	protected override string info => "获取餐桌周围的寻路位置";

	protected override bool OnPlay()
	{
		if (!(entity.entity is HomePetEntity homePetEntity))
		{
			return false;
		}
		if (homePetEntity == null)
		{
			return false;
		}
		Vector3 canteenWalkBlock = homePetEntity.homePetData.GetCanteenWalkBlock(out var resultPetRotation, out var findPosition);
		if (!findPosition)
		{
			return false;
		}
		targetPosition.value = canteenWalkBlock;
		targetPetRotate.value = resultPetRotation;
		return true;
	}
}

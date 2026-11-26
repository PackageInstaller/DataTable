using System.Collections.Generic;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取下一步目标点的坐标", 0)]
[Description("获取下一步目标点的坐标")]
public class HomeGetNextTarget : HomeOneBaseAction
{
	public enum ETargetKind
	{
		None,
		[InspectorName("工作点")]
		WorkPoint,
		[InspectorName("牧场随机点")]
		RanchRandomPos,
		[InspectorName("闲逛随机点")]
		RestRandom,
		[InspectorName("种植目标田")]
		PlantTargetBuild,
		[InspectorName("玩家位置点")]
		PlayerPoint,
		WareHousePoint
	}

	[Name("目标地类型", 0)]
	public ETargetKind targetKind;

	[Name("目标坐标", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> targetPosition;

	[Name("目标宠物旋转", 0)]
	[BlackboardOnly]
	public BBParameter<Vector3> targetPetRotation;

	protected override string info => "[获取] [" + targetKind.ToName() + "] 坐标";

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
		if (targetKind == ETargetKind.PlayerPoint)
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity == null)
			{
				return false;
			}
			Vector3 vector = (controllingEntity.entity.transform.position - entity.entity.transform.position).toXZ();
			float num = homePetEntity.characterMovement.radius + 1f;
			targetPosition.value = entity.entity.transform.position + vector.normalized * (vector.magnitude - num);
			return true;
		}
		if (targetKind == ETargetKind.WareHousePoint)
		{
			List<BaseHomeBuild> homeBuildsByType = AzurWorld.HomeMgr.GetHomeBuildsByType(WorldMapBuildType.WmbtStorehouse);
			BaseHomeBuild baseHomeBuild = null;
			float num2 = 100000000f;
			foreach (BaseHomeBuild item in homeBuildsByType)
			{
				float sqrMagnitude = (item.root.position - entity.GetEntity<AliveEntity>().transform.position).sqrMagnitude;
				if (sqrMagnitude < num2)
				{
					num2 = sqrMagnitude;
					baseHomeBuild = item;
				}
			}
			if (baseHomeBuild != null)
			{
				Vector3 vector2 = baseHomeBuild.buildNode.transform.position - entity.GetEntity<AliveEntity>().transform.position;
				targetPosition.value = vector2.normalized * (vector2.magnitude - 3.5f) + entity.GetEntity<AliveEntity>().transform.position;
				return true;
			}
			return false;
		}
		Vector3 nextTarget = homePetEntity.homePetData.GetNextTarget(targetKind, out var resultPetRotation, out var hasError);
		if (hasError)
		{
			return false;
		}
		targetPosition.value = nextTarget;
		targetPetRotation.value = resultPetRotation;
		return true;
	}
}

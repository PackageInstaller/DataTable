using System;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取范围内的随机点", 0)]
[Description("获取的坐标点存在Blackboard属性中")]
public class FindNearbyPos : CommonOneBaseAction
{
	[Name("选取最小半径", 0)]
	public BBParameter<float> range_min = 0f;

	[Name("选取最大半径", 0)]
	public BBParameter<float> range;

	[Name("选取最大高度", 0)]
	public BBParameter<float> range_height = 0f;

	[Name("坐标参照点", 0)]
	public EPosRefer posRefer;

	[Name("指定点", 0)]
	[ShowIf("posRefer", 2, false)]
	public BBParameter<Vector3> referPos;

	[Name("目标entity", 0)]
	public BBParameter<EntityWrap> targetEntity;

	[Name("限陆地", 0)]
	public BBParameter<bool> isGroundOnly = false;

	[Name("限水域", 0)]
	public BBParameter<bool> isWaterSurfaceOnly = false;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	protected override bool OnPlay()
	{
		Entity entity = targetEntity?.value.entity?.entity;
		Vector3 vector = Vector3.zero;
		if (entity == null)
		{
			bool flag = false;
			if (targetEntity != null && targetEntity.value.unitId != 0)
			{
				flag = FindNearbyUnitPos(targetEntity.value.unitId);
			}
			return flag;
		}
		switch (posRefer)
		{
		case EPosRefer.Born:
			vector = entity.data.bornPos;
			break;
		case EPosRefer.Current:
			vector = entity.transform.position;
			break;
		case EPosRefer.CustomPos:
			vector = referPos.value;
			break;
		}
		float value = range_min.value;
		float value2 = range.value;
		float value3 = range_height.value;
		vector.y = UnityEngine.Random.Range(vector.y - value3, vector.y + value3);
		double num = UnityEngine.Random.Range(0f, 360f);
		num = num * Math.PI / 180.0;
		float num2 = UnityEngine.Random.Range(value, value2);
		vector.x += (float)Math.Cos(num) * num2;
		vector.z += (float)Math.Sin(num) * num2;
		Vector3 nearestPos2;
		if (isGroundOnly.value && !isWaterSurfaceOnly.value)
		{
			if (WorldSceneManager.FindNearestNavGroundPoint(vector, out var nearestPos, 2f, GetEntityWadeDepth(entity)))
			{
				vector = nearestPos;
			}
		}
		else if (!isGroundOnly.value && isWaterSurfaceOnly.value && WorldSceneManager.FindNearestNavWaterSurfacePoint(vector, out nearestPos2, 2f, GetEntityWadeDepth(entity)))
		{
			vector = nearestPos2;
		}
		result.value = vector;
		return true;
	}

	private float GetEntityWadeDepth(Entity entity)
	{
		if (!(entity is AliveEntity aliveEntity))
		{
			return 1f;
		}
		return aliveEntity.data.characterControlProperty.MinSwimmingDepth();
	}

	private bool FindNearbyUnitPos(ulong worldUnitId)
	{
		Vector3 value = Vector3.zero;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit == null)
		{
			return false;
		}
		switch (posRefer)
		{
		case EPosRefer.Born:
			value = worldUnit.BornPos;
			break;
		case EPosRefer.Current:
			value = worldUnit.GetCurrentPos();
			break;
		case EPosRefer.CustomPos:
			value = referPos.value;
			break;
		}
		float value2 = range_min.value;
		float value3 = range.value;
		float value4 = range_height.value;
		value.y = UnityEngine.Random.Range(value.y - value4, value.y + value4);
		double num = UnityEngine.Random.Range(0f, 360f);
		num = num * Math.PI / 180.0;
		float num2 = UnityEngine.Random.Range(value2, value3);
		value.x += (float)Math.Cos(num) * num2;
		value.z += (float)Math.Sin(num) * num2;
		result.value = value;
		return true;
	}
}

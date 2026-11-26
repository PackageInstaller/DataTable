using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取范围内的随机点", 0)]
[Description("获取的坐标点存在Blackboard属性中")]
public class UnitFindNearbyPos : CommonOneBaseAction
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

	[Name("目标unitId", 0)]
	public BBParameter<ulong> targetUnitId;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	protected override bool OnPlay()
	{
		WorldUnit worldUnit = null;
		if (targetUnitId != null)
		{
			worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(targetUnitId.value);
		}
		if (worldUnit == null)
		{
			return false;
		}
		Vector3 value = Vector3.zero;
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
		value.x = Random.Range(value.x + value2, value.x + value3);
		value.z = Random.Range(value.z + value2, value.z + value3);
		value.y = Random.Range(value.y - value4, value.y + value4);
		result.value = value;
		return true;
	}
}

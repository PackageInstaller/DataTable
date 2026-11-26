using System;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("WorldUnit获取范围内的随机点", 0)]
[Description("获取范围内的随机点")]
public class UnitFindNearbyPosAction : CommonOneBaseAction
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

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<Vector3> result;

	protected override bool OnPlay()
	{
		WorldNpc worldNpc = null;
		if (!(AzurWorld.worldUnitMgr.GetWorldUnit(unitId) is WorldNpc worldNpc2))
		{
			return false;
		}
		Vector3 value = Vector3.zero;
		switch (posRefer)
		{
		case EPosRefer.Born:
			value = worldNpc2.BornPos;
			break;
		case EPosRefer.Current:
			value = worldNpc2.GetCurrentPos();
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

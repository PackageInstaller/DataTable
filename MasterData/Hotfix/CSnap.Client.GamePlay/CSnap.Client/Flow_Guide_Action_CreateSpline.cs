using System.Collections.Generic;
using CSnap.Client.Flows;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using ParadoxNotion.Design;

namespace CSnap.Client;

[Name("引导AI导航线", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_CreateSpline : Flow_Guide_Action_UIBase
{
	[Header("导航线ID")]
	public int PatrolLineID;

	[Header("导航线路径点")]
	public List<Seliz_float3> PosList;

	[Header("是否是封闭导航线")]
	public bool IsClose;

	[Header("是否激活导航线")]
	public bool IsActive;

	public override string name
	{
		get
		{
			if (!IsActive)
			{
				return $"引导AI移动路径导航线<color=red>【注销】</color>！\n ID:{PatrolLineID}";
			}
			return $"引导AI移动路径导航线<color=cyan>【注册】</color>！\n ID:{PatrolLineID}";
		}
	}

	public override void Invoke()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (IsActive)
		{
			if (world.GetService<IService>("NewPoolService") is PoolService poolService)
			{
				SceneSplineDataConfig data = CreateSplineData();
				LevelUtilityCommon.SplinePrefabSpawnSingle(world, poolService, data);
			}
		}
		else
		{
			IDispatchSpline spline = AIDispatchUtility.GetSpline(world, PatrolLineID);
			AIDispatchUtility.UnregisterSpline(world, spline);
		}
	}

	private SceneSplineDataConfig CreateSplineData()
	{
		SceneSplineDataConfig sceneSplineDataConfig = new SceneSplineDataConfig();
		sceneSplineDataConfig._PatrolLineID = PatrolLineID;
		sceneSplineDataConfig._SplineComputer = new SplineLineExport[PosList.Count];
		for (int i = 0; i < PosList.Count; i++)
		{
			SplineLineExport splineLineExport = new SplineLineExport();
			splineLineExport.position = PosList.get_Item(i);
			sceneSplineDataConfig._SplineComputer[i] = splineLineExport;
		}
		sceneSplineDataConfig.isClosed = IsClose;
		return sceneSplineDataConfig;
	}
}

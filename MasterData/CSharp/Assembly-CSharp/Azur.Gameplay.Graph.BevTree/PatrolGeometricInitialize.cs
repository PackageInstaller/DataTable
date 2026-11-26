using System.Collections.Generic;
using Azur.Gameplay.GeometricPathFramework;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("几何巡逻初始化数据", 0)]
[Description("读取固定三维几何路线，仅首次初始化时衔接到第 0 点，不支持跳跃点。")]
public class PatrolGeometricInitialize : PatrolOneBaseAction
{
	[Name("路径ID", 0)]
	public BBParameter<int> pathId;

	[BlackboardOnly]
	[Name("路径点列表 (Out)", 0)]
	public BBParameter<List<Vector3>> pathPosList;

	[BlackboardOnly]
	[Name("路径朝向列表 (Out)", 0)]
	public BBParameter<List<Vector3>> pathForwardList;

	[BlackboardOnly]
	[Name("进入段类型列表 (Out)", 0)]
	public BBParameter<List<PathSegmentType>> pathSegmentTypeList;

	[BlackboardOnly]
	[Name("路径累计进度 (Out)", 0)]
	public BBParameter<float> pathCoverage;

	[BlackboardOnly]
	[Name("巡逻是否结束 (Out)", 0)]
	public BBParameter<bool> isPatrolEnd;

	protected override bool OnPlay()
	{
		isPatrolEnd.value = true;
		TDWorldPathNode data = TDBaseTable<TDWorldPathNodeTable, TDWorldPathNode, int>.GetData(pathId.value);
		if (data == null)
		{
			return Fail("未找到路径配置");
		}
		if (!string.IsNullOrWhiteSpace(data.pathJumpNode))
		{
			return Fail("本节点要求纯几何路线，不能包含跳跃点");
		}
		if (entity == null || !entity.IsValid() || entity.GetEntity<AliveEntity>() == null)
		{
			return Fail("NPC 实体无效");
		}
		IReadOnlyList<Vector3> pathNodeVector = data.GetPathNodeVector();
		List<GeometricPathPointSetting> settings = new List<GeometricPathPointSetting>(pathNodeVector.Count);
		if (!ConfiguredGeometricPathBuilder.TryParseSettings(TDGameTable.GetStringByDefaultStr(ConfiguredGeometricPathBuilder.GetGameConfigKey(pathId.value), string.Empty), pathNodeVector.Count, settings, out var error))
		{
			return Fail(error);
		}
		List<Vector3> list = new List<Vector3>(pathNodeVector.Count + 1);
		List<Vector3> list2 = new List<Vector3>(pathNodeVector.Count + 1);
		List<PathSegmentType> list3 = new List<PathSegmentType>(pathNodeVector.Count + 1);
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (!ConfiguredGeometricPathBuilder.TryBuildRoute(pathNodeVector, settings, list, list2, list3, out error, aliveEntity.data.GetPosition(), aliveEntity.transform.forward))
		{
			return Fail(error);
		}
		pathPosList.value = list;
		pathForwardList.value = list2;
		pathSegmentTypeList.value = list3;
		pathCoverage.value = 0f;
		isPatrolEnd.value = false;
		return true;
	}

	private bool Fail(string error)
	{
		return false;
	}
}

using System.Collections.Generic;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using Dreamteck.Splines;
using Entitas;
using Unity.AI.Navigation;
using UnityEngine;

namespace CSnap.Core;

public static class LevelUtilityCommon
{
	public const int GuideLineOpen = 1;

	public static void SplinePrefabSpawn(World world, PoolService poolService, List<SceneSplineDataConfig> splineSpawnConfig)
	{
		if (splineSpawnConfig == null)
		{
			return;
		}
		foreach (SceneSplineDataConfig item in splineSpawnConfig)
		{
			if (item != null)
			{
				SplinePrefabSpawnSingle(world, poolService, item);
			}
		}
	}

	public static void NavMeshLinkSpawn(PoolService poolService, NavMeshLinkConfig NavMeshLinkConfig)
	{
		if (NavMeshLinkConfig == null || NavMeshLinkConfig.m_NavMeshLinkConfig == null)
		{
			return;
		}
		foreach (NavMeshLinkSingalConfig item in NavMeshLinkConfig.m_NavMeshLinkConfig)
		{
			NavMeshLinkPrefabSpawnSingle(poolService, item);
		}
	}

	public static void SplinePrefabSpawnSingle(World world, PoolService poolService, SceneSplineDataConfig data)
	{
		TeckDispatchSpline teckDispatchSpline = null;
		if (world.IsRunningDedicatedServer())
		{
			teckDispatchSpline = poolService.GetDefault().Spawn("Level/SplinePrefab", null).GetGameObject()
				.GetComponent<TeckDispatchSpline>();
		}
		else
		{
			if (!world.IsStandalone)
			{
				return;
			}
			GameObject gameObject = poolService.GetDefault().Spawn("SplinePrefab", null).GetGameObject();
			if (gameObject != null)
			{
				teckDispatchSpline = gameObject.GetComponent<TeckDispatchSpline>();
			}
		}
		if (!(teckDispatchSpline == null))
		{
			teckDispatchSpline._Type = data._Type;
			teckDispatchSpline.Index = data._PatrolLineID;
			teckDispatchSpline.MinRole = data._minRoleNum;
			teckDispatchSpline.MaxRole = data._maxRoleNum;
			teckDispatchSpline._IntParam = data._IntParam;
			teckDispatchSpline._BoolParam = data._BoolParam;
			teckDispatchSpline._BoolParam2 = data._BoolParam2;
			SplinePoint[] array = new SplinePoint[data._SplineComputer.Length];
			for (int i = 0; i < data._SplineComputer.Length; i++)
			{
				SplineLineExport splineLineExport = data._SplineComputer[i];
				array[i] = PointCreate(splineLineExport.type, splineLineExport.position, splineLineExport.normal, splineLineExport.size, splineLineExport.tangent, splineLineExport.tangent2);
			}
			SplineComputer splineComputer = teckDispatchSpline.transform.GetComponent<SplineComputer>();
			if (splineComputer == null)
			{
				splineComputer = teckDispatchSpline.transform.gameObject.AddComponent<SplineComputer>();
			}
			splineComputer.SetPoints(array);
			if (!data.isClosed)
			{
				teckDispatchSpline.GetComponent<SplineComputer>().Break();
			}
			else
			{
				teckDispatchSpline.GetComponent<SplineComputer>().Close();
			}
			teckDispatchSpline.Register(world);
		}
	}

	private static SplinePoint PointCreate(int typeIndex, Seliz_float3 position, Seliz_float3 normal, float size, Seliz_float3 tangen, Seliz_float3 tangen2)
	{
		return new SplinePoint
		{
			type = (SplinePoint.Type)typeIndex,
			position = new Vector3(position.x, position.y, position.z),
			normal = new Vector3(normal.x, normal.y, normal.z),
			size = size,
			tangent = new Vector3(tangen.x, tangen.y, tangen.z),
			tangent2 = new Vector3(tangen2.x, tangen2.y, tangen2.z)
		};
	}

	public static void NavMeshLinkPrefabSpawnSingle(PoolService poolService, NavMeshLinkSingalConfig data)
	{
		NavMeshLink component = poolService.GetDefault().Spawn("Level/NavMeshLinkPrefab", null).GetGameObject()
			.GetComponent<NavMeshLink>();
		component.transform.position = data.Position.ToFloat3().ToVector3();
		component.transform.rotation = Quaternion.Euler(data.Rotation.ToFloat3().ToVector3());
		component.transform.localScale = data.Scale.ToFloat3().ToVector3();
		component.agentTypeID = data.AgentTypeID;
		component.startPoint = data.StartPoint.ToFloat3().ToVector3();
		component.endPoint = data.EndPoint.ToFloat3().ToVector3();
		component.width = data.Width;
		component.costModifier = data.CostModifier;
		component.bidirectional = data.Bidirectional;
		component.autoUpdate = data.AutoUpdate;
		component.area = data.Area;
	}

	public static void GuideLineActionSet(Entity entity, bool needChange)
	{
		if (entity == null)
		{
			return;
		}
		if (!needChange)
		{
			if (entity.HasTag(62))
			{
				entity.RemoveTag(62);
			}
		}
		else if (!entity.HasTag(62))
		{
			entity.AddTag(62);
		}
	}
}

#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

public static class NavMeshUtilityCommon
{
	private static Dictionary<World, List<GameObject>> NavMeshNameListDic = new Dictionary<World, List<GameObject>>();

	public const string CoverTagName = "Cover";

	public static void InitializeNavMesh(World world)
	{
		ServerNavMeshDataComponent navMeshDataComponent = GetNavMeshDataComponent(world);
		Bounds levelBound = new Bounds(Vector3.zero, Vector3.zero);
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(Collider));
		for (int i = 0; i < array.Length; i++)
		{
			Collider collider = (Collider)array[i];
			levelBound.Encapsulate(collider.bounds);
		}
		navMeshDataComponent.LevelBound = levelBound;
		if (!(navMeshDataComponent.LevelBound == default(Bounds)) && world.IsRunningDedicatedServer())
		{
			ServerCoverUtility.InitializeCover(world);
		}
	}

	public static void ClearNavMesh(World world, PoolService poolService = null)
	{
		GetNavMeshDataComponent(world).LevelBound = default;
		if (NavMeshNameListDic.TryGetValue(world, out var value))
		{
			foreach (GameObject item in value)
			{
				if (poolService != null)
				{
					poolService.GetDefault().Release(item);
				}
				else
				{
					UnityEngine.Object.Destroy(item);
				}
			}
			CollectionPool<List<GameObject>, GameObject>.Release(value);
			NavMeshNameListDic.Remove(world);
		}
		if (world.IsRunningDedicatedServer())
		{
			ServerCoverUtility.ClearCover(world);
		}
	}

	public static void LoadNavMeshSurfaces(World world, int mapSceneID, PoolService poolService = null)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		string sceneName = GameConfigUtil.GetSceneName(service, mapSceneID);
		if (world.IsRunningDedicatedServer())
		{
			list.Add(0);
			list.Add(1);
		}
		else if (world.IsRunningClient())
		{
			List<int> navMeshs = service.GetTables().TbBaseSceneConfig.Get(mapSceneID).NavMeshs;
			if (navMeshs != null && navMeshs.Count > 0)
			{
				list.AddRange(navMeshs);
			}
		}
		foreach (int item in list)
		{
			string settingsNameFromID = NavMesh.GetSettingsNameFromID(NavMesh.GetSettingsByIndex(item).agentTypeID);
			string text = "NavMesh_N_" + settingsNameFromID + "_" + item;
			GameObject gameObject = null;
			if (world.IsRunningDedicatedServer())
			{
				gameObject = GameObject.Find(text);
				if (!(gameObject == null))
				{
				}
			}
			else if (world.IsRunningClient())
			{
				string path = sceneName + "_" + text;
				gameObject = poolService?.GetDefault().Spawn(path, null).GetGameObject();
				_ = gameObject == null;
			}
			if (gameObject != null)
			{
				if (!NavMeshNameListDic.TryGetValue(world, out var value))
				{
					value = CollectionPool<List<GameObject>, GameObject>.Get();
					NavMeshNameListDic.Add(world, value);
				}
				value.Add(gameObject);
				NavMeshSurface component = gameObject.GetComponent<NavMeshSurface>();
				if ((bool)component)
				{
					PrepareNavMeshSurface(world, component, text);
				}
			}
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public static void ClearNavMeshSurfaces(World world)
	{
		ServerNavMeshDataComponent navMeshDataComponent = GetNavMeshDataComponent(world);
		if (navMeshDataComponent.HumanoidNavMeshSurface != null)
		{
			navMeshDataComponent.HumanoidNavMeshSurface.RemoveData();
			navMeshDataComponent.HumanoidNavMeshSurface = null;
		}
		foreach (NavMeshSurface navMeshSurface in navMeshDataComponent.NavMeshSurfaces)
		{
			navMeshSurface.RemoveData();
		}
		navMeshDataComponent.NavMeshSurfaces.Clear();
	}

	public static void PrepareNavMeshSurface(World world, NavMeshSurface navMeshSurface, string navmeshName)
	{
		ServerNavMeshDataComponent navMeshDataComponent = GetNavMeshDataComponent(world);
		if (navMeshSurface.agentTypeID == 0)
		{
			navMeshDataComponent.HumanoidNavMeshSurface = navMeshSurface;
		}
		navMeshDataComponent.NavMeshSurfaces.Add(navMeshSurface);
		navMeshDataComponent.Prepared = true;
	}

	public static ServerNavMeshDataComponent GetNavMeshDataComponent(World world)
	{
		return world.GetSingletonComponent<ServerNavMeshDataComponent>();
	}

	public static int GetAreaMask(World world, int count)
	{
		int result = -1;
		ServerNavMeshDataComponent navMeshDataComponent = GetNavMeshDataComponent(world);
		for (int i = 0; i < navMeshDataComponent.NavMeshSurfaces.Count; i++)
		{
			if (i == count)
			{
				result = 1 << (int)navMeshDataComponent.NavMeshSurfaces.get_Item(i).layerMask;
				break;
			}
		}
		return result;
	}

	public static void MarkAsDynamicObstacle(World world, uint entityId)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
			return;
		}
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			EntityActor entityActor = entity.GetEntityActor<IEntityActor>() as EntityActor;
			if (!(entityActor == null))
			{
				TransformsRecursively(entityActor.transform, AddNavMeshObstacle);
			}
		}
	}

	public static void UnMarkDynamicObstacle(World world, uint entityId)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
			return;
		}
		Entity entity = world.GetEntity(entityId);
		if (entity != null)
		{
			EntityActor entityActor = entity.GetEntityActor<IEntityActor>() as EntityActor;
			if (!(entityActor == null))
			{
				TransformsRecursively(entityActor.transform, RemoveNavMeshObstacle);
			}
		}
	}

	[Obsolete]
	public static void MarkAsDynamicObstacle(World world, GameObject rootGameObject)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
		}
		else if (!(rootGameObject == null))
		{
			TransformsRecursively(rootGameObject.transform, AddNavMeshObstacle);
		}
	}

	[Obsolete]
	public static void UnMarkDynamicObstacle(World world, GameObject rootGameObject)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
		}
		else if (!(rootGameObject == null))
		{
			TransformsRecursively(rootGameObject.transform, RemoveNavMeshObstacle);
		}
	}

	private static void RemoveNavMeshObstacle(Transform transform)
	{
		NavMeshObstacle component = transform.gameObject.GetComponent<NavMeshObstacle>();
		if ((bool)component)
		{
			component.carving = false;
			component.enabled = false;
		}
	}

	public static Vector3 MapVector3(Vector3 origin)
	{
		return new Vector3(MapFloat(origin.x), MapFloat(origin.y), MapFloat(origin.z));
	}

	public static float MapFloat(float origin)
	{
		return Mathf.Floor(origin * 100f);
	}

	private static void AddNavMeshObstacle(Transform transform)
	{
		Collider component = transform.GetComponent<Collider>();
		if (component != null)
		{
			component.tag = "Cover";
			NavMeshObstacle navMeshObstacle = transform.GetComponent<NavMeshObstacle>();
			if (navMeshObstacle == null)
			{
				navMeshObstacle = transform.gameObject.AddComponent<NavMeshObstacle>();
			}
			navMeshObstacle.enabled = true;
			navMeshObstacle.carving = true;
			navMeshObstacle.carveOnlyStationary = true;
			navMeshObstacle.carvingMoveThreshold = 0.1f;
			navMeshObstacle.carvingTimeToStationary = 1f;
			if (component is BoxCollider boxCollider)
			{
				navMeshObstacle.center = boxCollider.center;
				navMeshObstacle.size = boxCollider.size;
				navMeshObstacle.shape = NavMeshObstacleShape.Box;
			}
			else if (component is CapsuleCollider capsuleCollider)
			{
				navMeshObstacle.center = capsuleCollider.center;
				navMeshObstacle.height = capsuleCollider.height;
				navMeshObstacle.radius = capsuleCollider.radius;
				navMeshObstacle.shape = NavMeshObstacleShape.Capsule;
			}
		}
	}

	private static void TransformsRecursively(Transform current, Action<Transform> action)
	{
		action?.Invoke(current);
		foreach (Transform item in current)
		{
			TransformsRecursively(item, action);
		}
	}
}

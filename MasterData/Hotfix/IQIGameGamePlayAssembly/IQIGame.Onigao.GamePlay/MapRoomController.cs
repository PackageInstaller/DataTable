using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MapRoomController : TModuleController
{
	private const int MaxRoomNum = 10;

	private Dictionary<BoxCollider, MapRoomCollider> _colliders = new Dictionary<BoxCollider, MapRoomCollider>();

	private float _timer;

	private int _checkLayerMask;

	private Collider[] _collidersPlayerIn = new Collider[10];

	public int playerRoomId { get; private set; }

	protected override void OnDispose()
	{
		_colliders.Clear();
	}

	protected override void OnModuleGameplayInit()
	{
		_checkLayerMask = 1 << LayerMask.NameToLayer("MapRoom");
	}

	protected override void OnSceneLoaded()
	{
		UpdatePlayerRoom(0.5f);
	}

	public void OnSceneBlockChanged(bool isToRemoved, GameObject blockGameObject)
	{
		if (blockGameObject == null)
		{
			return;
		}
		MapRoomCollider[] componentsInChildren = blockGameObject.GetComponentsInChildren<MapRoomCollider>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			return;
		}
		if (!isToRemoved)
		{
			MapRoomCollider[] array = componentsInChildren;
			foreach (MapRoomCollider component in array)
			{
				AddRoom(component);
			}
		}
		else
		{
			MapRoomCollider[] array = componentsInChildren;
			foreach (MapRoomCollider component2 in array)
			{
				RemoveRoom(component2);
			}
		}
	}

	private void AddRoom(MapRoomCollider component)
	{
		_colliders.set_Item(component.boxCollider, component);
	}

	private void RemoveRoom(MapRoomCollider component)
	{
		_colliders.Remove(component.boxCollider);
	}

	public void OnAddEntity(LevelPlayRealityEntity entity)
	{
		if (entity == null)
		{
			return;
		}
		IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = entity.GetDynLevelEntity()?.levelEntityConfig?.paramMap;
		if (readOnlyDictionary != null && readOnlyDictionary.TryGetValue(EntityDynamicParamType.MapRoom, out var value) && (value as EntityParamMapRoom).roomId == -1)
		{
			MapRoomCollider component = entity.gameObject.GetComponent<MapRoomCollider>();
			if (component == null)
			{
				LogGame.LogError($"实体[{entity.GetDynLevelEntity().levelEntityConfig.id}]配置了房间id-1，却没有绑定MapRoomCollider");
			}
			else
			{
				AddRoom(component);
			}
		}
	}

	public void OnRemoveEntity(LevelPlayRealityEntity entity)
	{
		if (entity != null)
		{
			IReadOnlyDictionary<EntityDynamicParamType, BaseEntityDynamicParam> readOnlyDictionary = entity.GetDynLevelEntity()?.levelEntityConfig?.paramMap;
			if (readOnlyDictionary != null && readOnlyDictionary.TryGetValue(EntityDynamicParamType.MapRoom, out var value) && (value as EntityParamMapRoom).roomId == -1)
			{
				MapRoomCollider component = entity.gameObject.GetComponent<MapRoomCollider>();
				RemoveRoom(component);
			}
		}
	}

	public void UpdatePlayerRoom(float deltaTime)
	{
		_timer += deltaTime;
		if (_timer < 0.5f)
		{
			return;
		}
		_timer = 0f;
		playerRoomId = 0;
		TViewEntity tViewEntity = Singleton<GameplayAreaManager>.Instance.curSceneArea?.GetPlayerAvatarEntity();
		if (tViewEntity == null)
		{
			return;
		}
		int num = Physics.OverlapSphereNonAlloc(tViewEntity.transform.position + new Vector3(0f, 0.5f, 0f), 0.01f, _collidersPlayerIn, _checkLayerMask);
		for (int i = 0; i < num; i++)
		{
			Collider collider = _collidersPlayerIn[i];
			if (collider is BoxCollider key && collider.isTrigger && _colliders.TryGetValue(key, out var value))
			{
				playerRoomId = value.roomId;
				break;
			}
		}
	}
}

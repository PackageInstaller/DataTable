using System;
using System.Collections.Generic;
using Azur.Gameplay.Config;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public static class PlayableObjectHelper
{
	public static void DestroyInstance(int playableId, int playableObjectId)
	{
		if (playableObjectId != 0 && playableId != 0)
		{
			AzurWorld.PlayableUnitMgr.GetUnit(playableId)?.DestroyInstance(playableObjectId);
		}
	}

	public static void DestroyInstance(this PlayableUnit playableUnit, int playableObjectId)
	{
		if (playableUnit != null)
		{
			PlayableObjectBase target;
			if (!playableUnit.useNewPlayableFramework)
			{
				playableUnit.FindPlayableObject(playableObjectId)?.DestroyEntity();
			}
			else if (playableUnit.TryGetPlayableObject(playableObjectId, out target) && target is PlayableObjectSpawner { sealedUnit: { } sealedUnit })
			{
				sealedUnit.GetComponent<AzurUnitInstanceComponentBase>()?.DestroyInstance();
			}
		}
	}

	public static void DestroyInstance(this IPlayableObject playableObject)
	{
		if (playableObject is PlayableObject playableObject2)
		{
			playableObject2.DestroyEntity();
		}
		else if (playableObject is PlayableObjectSpawner { sealedUnit: { } sealedUnit })
		{
			sealedUnit.GetComponent<AzurUnitInstanceComponentBase>()?.DestroyInstance();
		}
	}

	public static void CreateInstance(int playableId, int playableObjectId)
	{
		if (playableObjectId != 0 && playableId != 0)
		{
			AzurWorld.PlayableUnitMgr.GetUnit(playableId)?.CreateInstance(playableObjectId);
		}
	}

	public static void CreateInstance(this PlayableUnit playableUnit, int playableObjectId)
	{
		if (playableUnit != null)
		{
			PlayableObjectBase target;
			if (!playableUnit.useNewPlayableFramework)
			{
				playableUnit.FindPlayableObject(playableObjectId)?.CreateEntity();
			}
			else if (playableUnit.TryGetPlayableObject(playableObjectId, out target) && target is PlayableObjectSpawner { sealedUnit: var sealedUnit })
			{
				(sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>())?.CreateInstance();
			}
		}
	}

	public static void CreateInstance(this IPlayableObject playableObject)
	{
		if (playableObject is PlayableObject playableObject2)
		{
			playableObject2.CreateEntity();
		}
		else if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			(sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>())?.CreateInstance();
		}
	}

	public static void AddInstanceCreatedCallback(this IPlayableObject playableObject, Action<AzurUnitInstanceComponentBase> callback)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				MJLog.LogError("AzurUnitInstanceComponentBase is null");
			}
			else
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated += callback;
			}
		}
	}

	public static IPlayableObject FindIPlayableObject(this PlayableUnit playableUnit, int id)
	{
		if (playableUnit == null)
		{
			return null;
		}
		if (playableUnit.useNewPlayableFramework)
		{
			if (playableUnit.TryGetPlayableObject(id, out var target))
			{
				return target;
			}
			return null;
		}
		return playableUnit.FindPlayableObject(id);
	}

	public static IPlayableObject FindFirstIPlayableObjectByTag(this PlayableUnit playableUnit, string tag)
	{
		if (playableUnit == null || string.IsNullOrEmpty(tag))
		{
			return null;
		}
		if (playableUnit.useNewPlayableFramework)
		{
			if (playableUnit.TryGetFirstPlayableObject(tag, out var target))
			{
				return target;
			}
			return null;
		}
		return playableUnit.FindFirstPlayableObjectWithTag(tag);
	}

	public static void FindIPlayableObjects(this PlayableUnit playableUnit, string tag, ref List<IPlayableObject> resultList)
	{
		if (resultList == null || playableUnit == null || string.IsNullOrEmpty(tag))
		{
			return;
		}
		resultList.Clear();
		if (playableUnit.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList2 = CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
			resultList2.Clear();
			if (playableUnit.TryGetPlayableObjects(tag, ref resultList2))
			{
				resultList.AddRange(resultList2);
			}
			CollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList2);
		}
		else
		{
			List<PlayableObject> collection = playableUnit.FindPlayableObjects(tag);
			resultList.AddRange(collection);
		}
	}

	public static bool TryGetWorldEntity(this IPlayableObject playableObject, out EntityHandle entityHandle)
	{
		entityHandle = null;
		if (playableObject is PlayableObject playableObject2)
		{
			entityHandle = playableObject2.entityHandle;
		}
		else if (playableObject is PlayableObjectSpawner playableObjectSpawner)
		{
			entityHandle = playableObjectSpawner.sealedUnit?.GetComponent<WorldUnitInstanceComponent>()?.entityHandle;
		}
		if (entityHandle != null)
		{
			return entityHandle.IsValid();
		}
		return false;
	}

	public static bool TryGetEnemyGroupUnit(this IPlayableObject playableObject, out EnemyGroupUnit enemyGroupUnit)
	{
		enemyGroupUnit = null;
		if (playableObject is PlayableObject playableObject2)
		{
			enemyGroupUnit = playableObject2.enemyGroup;
		}
		else if (playableObject is PlayableObjectSpawner playableObjectSpawner)
		{
			enemyGroupUnit = playableObjectSpawner.sealedUnit?.GetComponent<EnemyGroupInstanceComponent>()?.enemyGroup;
		}
		return enemyGroupUnit != null;
	}

	public static bool TryGetWorldInstance(this PlayableObjectBase playableObject, out WorldInstance worldInstance)
	{
		worldInstance = null;
		if (playableObject is PlayableObjectSpawner playableObjectSpawner)
		{
			worldInstance = playableObjectSpawner.sealedUnit?.GetComponent<WorldUnitInstanceComponent>()?.worldInstance;
		}
		return worldInstance != null;
	}

	public static int GetAoiItemSid(this IPlayableObject playableObject)
	{
		if (playableObject is PlayableObject playableObject2)
		{
			return playableObject2.worldEntityAoiSid;
		}
		if (playableObject is PlayableObjectSpawner playableObjectSpawner)
		{
			return (playableObjectSpawner.sealedUnit as WorldUnit)?.DefaultAOIContainerId ?? 0;
		}
		return 0;
	}

	public static Vector3 GetWorldPosition(this IPlayableObject playableObject)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase != null && azurUnitInstanceComponentBase.TryGetWorldPosition(out var pos))
			{
				return pos;
			}
			return playableObject.Pos;
		}
		if (playableObject is PlayableObject { entity: var entity } playableObject2)
		{
			if (entity != null)
			{
				return entity.transform.worldPosition;
			}
			if (playableObject2.enemyGroup != null)
			{
				return playableObject2.enemyGroup.GroupCenter;
			}
		}
		return playableObject?.Pos ?? Vector3.zero;
	}

	public static bool RegisterInstanceCreateCallback(this PlayableObjectBase playableObject, Action<AzurUnitInstanceComponentBase> callback, bool invokeCallbackIfCreated = false)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit } playableObjectSpawner)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				playableObjectSpawner.GetSealedUnitEventRegister().RegisterInstanceCreateCallback(callback);
			}
			else
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= callback;
				azurUnitInstanceComponentBase.EventOnInstanceCreated += callback;
				if (invokeCallbackIfCreated && azurUnitInstanceComponentBase.createState == EPlayableObjInstanceCreateState.Created)
				{
					callback?.Invoke(azurUnitInstanceComponentBase);
				}
			}
			return true;
		}
		return false;
	}

	public static bool UnregisterInstanceCreateCallback(this PlayableObjectBase playableObject, Action<AzurUnitInstanceComponentBase> callback)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit } playableObjectSpawner)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				PlayableObjectSpawner.SealedUnitEventRegister sealedUnitEventRegister = null;
				foreach (PlayableObjectSpawner.SealedUnitEventRegister sealedUnitEventRegister2 in playableObjectSpawner.sealedUnitEventRegisters)
				{
					if (sealedUnitEventRegister2.registerType == PlayableObjectSpawner.SealedUnitEventRegister.EEventRegisterType.InstanceCreate && sealedUnitEventRegister2.unitInstanceCompCallback == callback)
					{
						sealedUnitEventRegister = sealedUnitEventRegister2;
						break;
					}
				}
				if (sealedUnitEventRegister != null)
				{
					playableObjectSpawner.RemoveSealedUnitEventRegister(sealedUnitEventRegister);
				}
			}
			else
			{
				azurUnitInstanceComponentBase.EventOnInstanceCreated -= callback;
			}
			return true;
		}
		return false;
	}

	public static bool RegisterInstanceDestroyCallback(this PlayableObjectBase playableObject, Action<AzurUnitInstanceComponentBase> callback, bool invokeCallbackIfDestroyed = false)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit } playableObjectSpawner)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				playableObjectSpawner.GetSealedUnitEventRegister().RegisterInstanceDestroyCallback(callback);
			}
			else
			{
				azurUnitInstanceComponentBase.EventOnInstanceDestroy -= callback;
				azurUnitInstanceComponentBase.EventOnInstanceDestroy += callback;
				if (invokeCallbackIfDestroyed)
				{
					EPlayableObjInstanceCreateState createState = azurUnitInstanceComponentBase.createState;
					if (createState == EPlayableObjInstanceCreateState.Destroy || createState == EPlayableObjInstanceCreateState.Idle)
					{
						callback?.Invoke(azurUnitInstanceComponentBase);
					}
				}
			}
			return true;
		}
		return false;
	}

	public static bool UnregisterInstanceDestroyCallback(this PlayableObjectBase playableObject, Action<AzurUnitInstanceComponentBase> callback)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit } playableObjectSpawner)
		{
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				PlayableObjectSpawner.SealedUnitEventRegister sealedUnitEventRegister = null;
				foreach (PlayableObjectSpawner.SealedUnitEventRegister sealedUnitEventRegister2 in playableObjectSpawner.sealedUnitEventRegisters)
				{
					if (sealedUnitEventRegister2.registerType == PlayableObjectSpawner.SealedUnitEventRegister.EEventRegisterType.InstanceDestroy && sealedUnitEventRegister2.unitInstanceCompCallback == callback)
					{
						sealedUnitEventRegister = sealedUnitEventRegister2;
						break;
					}
				}
				if (sealedUnitEventRegister != null)
				{
					playableObjectSpawner.RemoveSealedUnitEventRegister(sealedUnitEventRegister);
				}
			}
			else
			{
				azurUnitInstanceComponentBase.EventOnInstanceDestroy -= callback;
			}
			return true;
		}
		return false;
	}

	public static bool RegisterUnitCreateCallback(this PlayableObjectSpawner playableObject, Action<PlayableObjectSpawner> callback)
	{
		if (playableObject == null)
		{
			return false;
		}
		playableObject.OnAzurUnitCreated -= callback;
		playableObject.OnAzurUnitCreated += callback;
		return true;
	}

	public static bool UnregisterUnitCreateCallback(this PlayableObjectSpawner playableObject, Action<PlayableObjectSpawner> callback)
	{
		if (playableObject == null)
		{
			return false;
		}
		playableObject.OnAzurUnitCreated -= callback;
		return true;
	}

	public static bool RegisterUnitRemoveCallback(this PlayableObjectSpawner playableObject, Action<PlayableObjectSpawner> callback)
	{
		if (playableObject == null)
		{
			return false;
		}
		playableObject.OnAzurUnitRemove -= callback;
		playableObject.OnAzurUnitRemove += callback;
		return true;
	}

	public static bool UnregisterUnitRemoveCallback(this PlayableObjectSpawner playableObject, Action<PlayableObjectSpawner> callback)
	{
		if (playableObject == null)
		{
			return false;
		}
		playableObject.OnAzurUnitRemove -= callback;
		return true;
	}

	public static bool SetVisible(this PlayableObjectBase playableObject, bool visible, EEntityHideSource reason)
	{
		if (playableObject is PlayableObjectSpawner { sealedUnit: var sealedUnit })
		{
			(sealedUnit?.GetComponent<AzurUnitVisibleComponent>())?.SetVisible(visible, reason);
			return true;
		}
		return false;
	}

	public static bool TryGetEntityPlayableObject(WorldEntity entity, out IPlayableObject iPlayableObject)
	{
		iPlayableObject = null;
		if (entity == null)
		{
			return false;
		}
		IPropertyVariable propertyVariable = entity.worldData.PropertyVariable;
		if (!propertyVariable.GetRuntimeValue<int>("PlayableUnitId", out var value))
		{
			return false;
		}
		if (!propertyVariable.GetRuntimeValue<int>("PlayableObjectId", out var value2))
		{
			return false;
		}
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(value);
		if (unit == null)
		{
			return false;
		}
		if (unit.useNewPlayableFramework)
		{
			if (!unit.TryGetPlayableObject(value2, out var target))
			{
				return false;
			}
			if (target.TryGetWorldEntity(out var entityHandle) && entityHandle.entity == entity)
			{
				iPlayableObject = target;
				return true;
			}
			if (target.TryGetEnemyGroupUnit(out var enemyGroupUnit))
			{
				foreach (EnemyUnit enemyUnit in enemyGroupUnit.GetEnemyUnitList())
				{
					if (enemyUnit.EntityID == entity.data.entityId)
					{
						iPlayableObject = target;
						return true;
					}
				}
			}
		}
		else
		{
			PlayableObject playableObject = unit.FindPlayableObject(value2);
			if (playableObject != null && playableObject.entity == entity)
			{
				iPlayableObject = playableObject;
				return true;
			}
			if (playableObject != null && playableObject.enemyGroup != null)
			{
				foreach (EnemyUnit enemyUnit2 in playableObject.enemyGroup.GetEnemyUnitList())
				{
					if (enemyUnit2.EntityID == entity.data.entityId)
					{
						iPlayableObject = playableObject;
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool TryGetEntityPlayableObject(WorldInstance worldInstance, out PlayableObjectBase playableObject)
	{
		playableObject = null;
		if (worldInstance == null || worldInstance.worldUnitID == 0L)
		{
			return false;
		}
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldInstance.worldUnitID);
		if (worldUnit == null)
		{
			return false;
		}
		if (!worldUnit.PropertyVariable.GetRuntimeValue<int>("PlayableUnitId", out var value))
		{
			return false;
		}
		if (!worldUnit.PropertyVariable.GetRuntimeValue<int>("PlayableObjectId", out var value2))
		{
			return false;
		}
		return AzurWorld.PlayableUnitMgr.GetUnit(value)?.TryGetPlayableObject(value2, out playableObject) ?? false;
	}

	public static bool TryGetAzurUnitPlayableObject(AzurUnit azurUnit, out IPlayableObject iPlayableObject)
	{
		iPlayableObject = null;
		if (azurUnit == null)
		{
			return false;
		}
		AzurUnitComponentBase component = azurUnit.GetComponent<AzurUnitComponentBase>();
		if (component != null)
		{
			iPlayableObject = component.belongObject;
			return iPlayableObject != null;
		}
		IPropertyVariable propertyVariable = null;
		if (azurUnit is EnemyGroupUnit enemyGroupUnit)
		{
			propertyVariable = enemyGroupUnit.PropertyVariable;
		}
		if (azurUnit is WorldUnit worldUnit)
		{
			propertyVariable = worldUnit.PropertyVariable;
		}
		if (propertyVariable == null)
		{
			return false;
		}
		if (!propertyVariable.GetRuntimeValue<int>("PlayableUnitId", out var value))
		{
			return false;
		}
		if (!propertyVariable.GetRuntimeValue<int>("PlayableObjectId", out var value2))
		{
			return false;
		}
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(value);
		if (unit == null)
		{
			return false;
		}
		if (unit.useNewPlayableFramework)
		{
			if (!unit.TryGetPlayableObject(value2, out var target))
			{
				return false;
			}
			if (target is PlayableObjectSpawner playableObjectSpawner && playableObjectSpawner.sealedUnit == unit)
			{
				iPlayableObject = target;
				return true;
			}
		}
		else
		{
			PlayableObject playableObject = unit.FindPlayableObject(value2);
			if (playableObject == null)
			{
				return false;
			}
			if (playableObject.IsEnemyGroup() && playableObject.enemyGroup == azurUnit)
			{
				iPlayableObject = playableObject;
				return true;
			}
		}
		return false;
	}
}

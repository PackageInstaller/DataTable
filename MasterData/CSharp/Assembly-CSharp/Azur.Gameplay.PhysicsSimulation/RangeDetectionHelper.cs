using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

[Obsolete("使用CollisionDispatch代替")]
public static class RangeDetectionHelper
{
	public const float DEFAULT_RANGE_ITEM_RADIUS = 0.5f;

	public static int CheckColliderAndRegisterRangeItem(GameObject gameObject, Collider collider, EDetectorType availableDetectors, bool isStatic = true, Action<RangeDetectorBase> onDetectorEnter = null, Action<RangeDetectorBase> onDetectorExit = null, Action<RangeDetectorBase> onDetectorStay = null)
	{
		if (gameObject == null || collider == null || availableDetectors == EDetectorType.None)
		{
			return 0;
		}
		RangeItemInitDataBase rangeItemInitDataBase = null;
		if (collider is CapsuleCollider capsuleCollider)
		{
			CapsuleRangeInitData capsuleRangeInitData = ClassManager.Get<CapsuleRangeInitData>();
			capsuleRangeInitData.center = capsuleCollider.center;
			capsuleRangeInitData.height = capsuleCollider.height;
			capsuleRangeInitData.radius = capsuleCollider.radius;
			rangeItemInitDataBase = capsuleRangeInitData;
		}
		else if (collider is BoxCollider boxCollider)
		{
			BoxRangeInitData boxRangeInitData = ClassManager.Get<BoxRangeInitData>();
			boxRangeInitData.center = boxCollider.center;
			boxRangeInitData.size = boxCollider.size;
			rangeItemInitDataBase = boxRangeInitData;
		}
		else
		{
			SphereRangeInitData sphereRangeInitData = ClassManager.Get<SphereRangeInitData>();
			if (collider is SphereCollider sphereCollider)
			{
				sphereRangeInitData.center = sphereCollider.center;
				sphereRangeInitData.radius = sphereCollider.radius;
			}
			else if (collider is MeshCollider meshCollider && meshCollider.sharedMesh != null)
			{
				Bounds bounds = meshCollider.sharedMesh.bounds;
				sphereRangeInitData.center = bounds.center;
				sphereRangeInitData.radius = Mathf.Max(bounds.size.magnitude * 0.5f, 0.5f);
			}
			else
			{
				sphereRangeInitData.center = Vector3.zero;
				sphereRangeInitData.radius = 0.5f;
			}
			rangeItemInitDataBase = sphereRangeInitData;
		}
		rangeItemInitDataBase.availableDetectors = availableDetectors;
		rangeItemInitDataBase.isStatic = isStatic;
		int result = Singleton<PhysicsSimulationManager>.Instance.RegisterRangeItemContainer(gameObject, rangeItemInitDataBase, onDetectorEnter, onDetectorExit, onDetectorStay);
		ClassManager.Free(rangeItemInitDataBase);
		return result;
	}

	public static int CheckColliderAndRegisterRangeItemWithParam(GameObject gameObject, RangeItemInitDataBase initData, Action<RangeDetectorBase> onDetectorEnter = null, Action<RangeDetectorBase> onDetectorExit = null, Action<RangeDetectorBase> onDetectorStay = null)
	{
		if (gameObject == null)
		{
			return 0;
		}
		int result = Singleton<PhysicsSimulationManager>.Instance.RegisterRangeItemContainer(gameObject, initData, onDetectorEnter, onDetectorExit, onDetectorStay);
		ClassManager.Free(initData);
		return result;
	}

	public static EDetectorType GetDetectorTypeFromEntityType(EEntityType entityType, bool logErrorWhenCantGet = false)
	{
		switch (entityType)
		{
		case EEntityType.Hero:
		case EEntityType.ControllableEntity:
			return EDetectorType.Hero;
		case EEntityType.NPC:
			return EDetectorType.Npc;
		case EEntityType.Monster:
			return EDetectorType.Monster;
		case EEntityType.PuzzleItem:
			return EDetectorType.PuzzleItem;
		case EEntityType.Pet:
		case EEntityType.BigWorldPet:
		case EEntityType.HomePet:
			return EDetectorType.Pet;
		case EEntityType.MoveVehicleItem:
			return EDetectorType.MoveVehicleItem;
		default:
			if (logErrorWhenCantGet)
			{
				MJLog.LogError("范围检测尚不支持目标entityType:{0}", entityType, ELogModule.PhysicsSimulation);
			}
			return EDetectorType.None;
		}
	}
}

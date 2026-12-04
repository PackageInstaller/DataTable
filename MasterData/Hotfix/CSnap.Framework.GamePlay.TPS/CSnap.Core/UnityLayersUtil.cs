using CustomGamePlay;
using UnityEngine;

namespace CSnap.Core;

public class UnityLayersUtil
{
	public static int LayerMask_UI { get; } = LayerMask.NameToLayer("UI");

	public static int LayerMask_World { get; } = LayerMask.NameToLayer("GamePlay/Layer_World");

	public static int LayerMask_Pawn { get; } = LayerMask.NameToLayer("GamePlay/Layer_Pawn");

	public static int LayerMask_FirstPerson { get; } = LayerMask.NameToLayer("GamePlay/Layer_FirstPerson");

	public static int LayerMask_RagDoll { get; } = LayerMask.NameToLayer("GamePlay/Layer_RagDoll");

	public static int LayerMask_Monster { get; } = LayerMask.NameToLayer("GamePlay/Layer_Monster");

	public static int LayerMask_Projectile { get; } = LayerMask.NameToLayer("GamePlay/Layer_Projectile");

	public static int LayerMask_StaticActor { get; } = LayerMask.NameToLayer("GamePlay/Layer_StaticActor");

	public static int LayerMask_StaticActor_ProjectileBreak { get; } = LayerMask.NameToLayer("GamePlay/Layer_StaticActor_Breakable");

	public static int LayerMask_Fire { get; } = LayerMask.NameToLayer("GamePlay/Layer_Fire");

	public static int LayerMask_AimAssistance { get; } = LayerMask.NameToLayer("GamePlay/Layer_AimAssistance");

	public static int LayerMask_Vehicle { get; } = LayerMask.NameToLayer("GamePlay/Layer_Vechicle");

	public static int LayerMask_ObstacleItem { get; } = LayerMask.NameToLayer("GamePlay/Layer_ObstacleItem");

	public static int LayerMask_ObstacleItemB { get; } = LayerMask.NameToLayer("GamePlay/Layer_ObstacleItemB");

	public static int LayerMask_AirBox { get; } = LayerMask.NameToLayer("GamePlay/Layer_AirBox");

	public static int LayerMask_Flying { get; } = LayerMask.NameToLayer("GamePlay/Layer_Flying");

	public static int LayerMask_AutoFire { get; } = LayerMask.NameToLayer("GamePlay/Layer_AutoFire");

	public static int GetLayerMask(params int[] layerIndices)
	{
		int num = 0;
		foreach (int num2 in layerIndices)
		{
			num |= 1 << num2;
		}
		return num;
	}

	public static bool IsStaticActor(int layer)
	{
		return LayerMask_StaticActor == layer;
	}

	public static bool IsFireActor(int layer)
	{
		return LayerMask_Fire == layer;
	}

	public static bool IsObstacleItem(int layer)
	{
		if (LayerMask_ObstacleItem != layer)
		{
			return LayerMask_ObstacleItemB == layer;
		}
		return true;
	}

	public static LayerType LayerNameToLayerType(int unitylayer)
	{
		if (unitylayer == LayerMask_Pawn || unitylayer == LayerMask_FirstPerson)
		{
			return LayerType.kTypePawn;
		}
		if (unitylayer == LayerMask_Monster)
		{
			return LayerType.kTypeMonster;
		}
		if (unitylayer == LayerMask_World || unitylayer == LayerMask_StaticActor)
		{
			return LayerType.kTypeStaticActor;
		}
		if (unitylayer == LayerMask_StaticActor_ProjectileBreak)
		{
			return LayerType.kTypeBreakable;
		}
		if (unitylayer == LayerMask_Projectile)
		{
			return LayerType.kTypeProjectile;
		}
		if (unitylayer == LayerMask_Vehicle)
		{
			return LayerType.kTypeVehicle;
		}
		if (unitylayer == LayerMask_AimAssistance)
		{
			return LayerType.kTypeAimAssist;
		}
		if (unitylayer == LayerMask_AutoFire)
		{
			return LayerType.kTypeAutoFire;
		}
		if (unitylayer == LayerMask_Flying)
		{
			return LayerType.kTypeFlying;
		}
		if (unitylayer == LayerMask_AirBox)
		{
			return LayerType.kTypeAirBox;
		}
		if (unitylayer == LayerMask_ObstacleItem || unitylayer == LayerMask_ObstacleItemB)
		{
			return LayerType.kTypeObstacleItem;
		}
		return LayerType.kDefault;
	}

	public static int GetLayerMask(int traceFlag)
	{
		int num = 0;
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.World)) != 0)
		{
			num |= 1 << LayerMask_World;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.Pawn)) != 0)
		{
			num |= 1 << LayerMask_Pawn;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.FirstPerson)) != 0)
		{
			num |= 1 << LayerMask_FirstPerson;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.Fire)) != 0)
		{
			num |= 1 << LayerMask_Fire;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.StaticActor)) != 0)
		{
			num |= 1 << LayerMask_StaticActor;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.StaticActor_ProjectileBreak)) != 0)
		{
			num |= 1 << LayerMask_StaticActor_ProjectileBreak;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.AimAssistance)) != 0)
		{
			num |= 1 << LayerMask_AimAssistance;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.Projectile)) != 0)
		{
			num |= 1 << LayerMask_Projectile;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.Monster)) != 0)
		{
			num |= 1 << LayerMask_Monster;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.FirstPerson)) != 0)
		{
			num |= 1 << LayerMask_FirstPerson;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.Flying)) != 0)
		{
			num |= 1 << LayerMask_Flying;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.AutoFire)) != 0)
		{
			num |= 1 << LayerMask_AutoFire;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.Vehicle)) != 0)
		{
			num |= 1 << LayerMask_Vehicle;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.ObstacleItem)) != 0)
		{
			num |= 1 << LayerMask_ObstacleItem;
		}
		if ((traceFlag & PhysicsLayerDefine.GetFlag(PhysicTraceType.ObstacleItemB)) != 0)
		{
			num |= 1 << LayerMask_ObstacleItemB;
		}
		return num;
	}

	public static EObstacleItemOcclusionType GetObstacleItemOcclusionType(GameObject _gameObject)
	{
		if (_gameObject.CompareTag(ObstacleItemHitTag.ObstacleItemBulletTransparentTag))
		{
			return EObstacleItemOcclusionType.BulletTransparent;
		}
		if (_gameObject.CompareTag(ObstacleItemHitTag.ObstacleItemTransparentTag))
		{
			return EObstacleItemOcclusionType.Transparent;
		}
		return EObstacleItemOcclusionType.Opaque;
	}
}

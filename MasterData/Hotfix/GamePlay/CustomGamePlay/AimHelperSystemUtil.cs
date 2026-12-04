#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AimHelperSystemUtil
{
	private const string AimHelperRootName = "AimCenter";

	private const string AimHelperPointAName = "AutoAimA";

	private const string AimHelperPointBName = "AutoAimB";

	private const string AimHelperPointCName = "AutoAimC";

	private const string AimHelperPointDName = "AutoAimD";

	private const string AimHelperPointEName = "AutoAimE";

	private const string AimHelperPointFName = "AutoAimF";

	private const string AimHelperPointGName = "AutoAimG";

	private const string AimHelperPointHName = "AutoAimH";

	public static void InitializeAimHelperData(World world, int aimingMode, int autoAimLockType, int autoAimNonPlayer, int smartAimNonPlayer, int assistAimNonPlayer)
	{
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		SetAimingMode(singletonComponent, aimingMode);
		SetAutoAimLockType(singletonComponent, autoAimLockType);
		SetAutoAimNonPlayer(singletonComponent, autoAimNonPlayer);
		SetSmartAimNonPlayer(singletonComponent, smartAimNonPlayer);
		SetAssistAimNonPlayer(singletonComponent, assistAimNonPlayer);
	}

	public static void SetAutoAimLockType(AimHelperDataComponent aimHelperDataComponent, int autoAimLockType)
	{
		if (autoAimLockType > 0)
		{
			aimHelperDataComponent.AutoAimConfigData.AutoAimLockType = EAutoAimLockType.FocusOneTarget;
		}
		else
		{
			aimHelperDataComponent.AutoAimConfigData.AutoAimLockType = EAutoAimLockType.BestTarget;
		}
	}

	public static void SetAutoFireType_SmartAim(AimHelperDataComponent aimHelperDataComponent, int autoFireType)
	{
		if (autoFireType > 0)
		{
			aimHelperDataComponent.AutoFireType_SmartAim_Internal = EAutoFireType.Enable;
		}
		else
		{
			aimHelperDataComponent.AutoFireType_SmartAim_Internal = EAutoFireType.Disable;
		}
	}

	public static void SetAutoFireType_AssistAim(AimHelperDataComponent aimHelperDataComponent, int autoFireType)
	{
		if (autoFireType > 0)
		{
			aimHelperDataComponent.AutoFireType_AssistAim_Internal = EAutoFireType.Enable;
		}
		else
		{
			aimHelperDataComponent.AutoFireType_AssistAim_Internal = EAutoFireType.Disable;
		}
	}

	public static void SetAutoAimNonPlayer(AimHelperDataComponent aimHelperDataComponent, int autoAimType)
	{
		bool autoAimNonPlayer_Internal = autoAimType > 0;
		aimHelperDataComponent.AutoAimNonPlayer_Internal = autoAimNonPlayer_Internal;
	}

	public static void SetSmartAimNonPlayer(AimHelperDataComponent aimHelperDataComponent, int smartAimType)
	{
		bool smartAimNonPlayer_Internal = smartAimType > 0;
		aimHelperDataComponent.SmartAimNonPlayer_Internal = smartAimNonPlayer_Internal;
	}

	public static void SetAssistAimNonPlayer(AimHelperDataComponent aimHelperDataComponent, int assistAimType)
	{
		bool assistAimNonPlayer_Internal = assistAimType > 0;
		aimHelperDataComponent.AssistAimNonPlayer_Internal = assistAimNonPlayer_Internal;
	}

	public static bool AimForbiddenFiring(World world)
	{
		if (world == null)
		{
			return false;
		}
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		if (singletonComponent.GetAutoAimActiveFinal())
		{
			return singletonComponent.AutoAimForbiddenFiring;
		}
		return false;
	}

	public static bool TryUseAimTriggerFiring(World world)
	{
		if (world == null)
		{
			return false;
		}
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		if (singletonComponent == null)
		{
			return false;
		}
		if (singletonComponent.AutoAimTriggerFiring)
		{
			singletonComponent.AutoAimTriggerFiring = false;
			return true;
		}
		return false;
	}

	public static float3 ClientGetAimHelperPoint(Entity entity, EAutoAimPoint aimPoint, ref bool success, bool debugError = true)
	{
		if (!(((entity != null) ? entity.GetEntityActor<IEntityActor>() : null) is ISocketActor socketActor))
		{
			return float3.zero;
		}
		string socketName = "AimCenter";
		switch (aimPoint)
		{
		case EAutoAimPoint.DefaultCenter:
			socketName = "AimCenter";
			break;
		case EAutoAimPoint.PointA:
			socketName = "AutoAimA";
			break;
		case EAutoAimPoint.PointB:
			socketName = "AutoAimB";
			break;
		case EAutoAimPoint.PointC:
			socketName = "AutoAimC";
			break;
		case EAutoAimPoint.PointD:
			socketName = "AutoAimD";
			break;
		case EAutoAimPoint.PointE:
			socketName = "AutoAimE";
			break;
		case EAutoAimPoint.PointF:
			socketName = "AutoAimF";
			break;
		case EAutoAimPoint.PointG:
			socketName = "AutoAimG";
			break;
		case EAutoAimPoint.PointH:
			socketName = "AutoAimH";
			break;
		}
		if (socketActor.TryGetSocketPosition(socketName, out var position, debugError))
		{
			success = true;
			return position;
		}
		success = false;
		return float3.zero;
	}

	public static void FreeSettingAimingMode(AimHelperDataComponent aimHelperDataComponent, int aimingMode)
	{
		switch (aimingMode)
		{
		case 0:
			aimHelperDataComponent.AimAssistActive_Internal = false;
			aimHelperDataComponent.AutoAimActive_Internal = false;
			aimHelperDataComponent.SmartAimActive_Internal = false;
			break;
		case 1:
			aimHelperDataComponent.AimAssistActive_Internal = true;
			aimHelperDataComponent.AutoAimActive_Internal = false;
			aimHelperDataComponent.SmartAimActive_Internal = false;
			break;
		case 2:
			aimHelperDataComponent.AimAssistActive_Internal = false;
			aimHelperDataComponent.AutoAimActive_Internal = true;
			aimHelperDataComponent.SmartAimActive_Internal = false;
			break;
		case 3:
			aimHelperDataComponent.AimAssistActive_Internal = false;
			aimHelperDataComponent.AutoAimActive_Internal = false;
			aimHelperDataComponent.SmartAimActive_Internal = true;
			break;
		}
		Log.Publish($"[辅助瞄准][开关][FreeSettingAimingMode]开关被修改。吸附瞄准{aimHelperDataComponent.AimAssistActive_Internal}，" + $"自动瞄准{aimHelperDataComponent.AutoAimActive_Internal}， 智能瞄准{aimHelperDataComponent.SmartAimActive_Internal}");
	}

	public static void SetAimingMode(AimHelperDataComponent aimHelperDataComponent, int aimingMode)
	{
		FreeSettingAimingMode(aimHelperDataComponent, aimingMode);
	}

	public static void OnWeaponChanged(World world, uint newWeaponId)
	{
		_ = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, newWeaponId, FireMode.First).EnableSmartAim;
		world.GetSingletonComponent<AimHelperDataComponent>();
	}

	public static void ChangeAutoAim(World world, bool newValue)
	{
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		singletonComponent.AutoAimActive_Internal = newValue;
		Log.Publish($"[辅助瞄准][开关][ChangeAutoAim]开关被修改。吸附瞄准{singletonComponent.AimAssistActive_Internal}，" + $"自动瞄准{singletonComponent.AutoAimActive_Internal}， 智能瞄准{singletonComponent.SmartAimActive_Internal}");
	}

	public static void ChangeAimAssist(World world, bool newValue)
	{
		AimHelperDataComponent singletonComponent = world.GetSingletonComponent<AimHelperDataComponent>();
		singletonComponent.AimAssistActive_Internal = newValue;
		Log.Publish($"[辅助瞄准][开关][ChangeAimAssist]开关被修改。吸附瞄准{singletonComponent.AimAssistActive_Internal}，" + $"自动瞄准{singletonComponent.AutoAimActive_Internal}， 智能瞄准{singletonComponent.SmartAimActive_Internal}");
	}

	public static void AddAimHelperMask(World world, EAimHelperMask newMask)
	{
		world.GetSingletonComponent<AimHelperDataComponent>().AimHelperMask_Internal |= newMask;
	}

	public static void SubtractAimHelperMask(World world, EAimHelperMask newMask)
	{
		world.GetSingletonComponent<AimHelperDataComponent>().AimHelperMask_Internal &= ~newMask;
	}

	public static void SetPvpAutoAimTargetStrategy(World world, EPvpAimHelperTargetStrategyType_V2 type)
	{
		world.GetSingletonComponent<AimHelperDataComponent>().PvpAutoAimTargetStrategy_Internal = type;
	}

	public static void SetPvpSmartAimTargetStrategy(World world, EPvpAimHelperTargetStrategyType_V2 type)
	{
		world.GetSingletonComponent<AimHelperDataComponent>().PvpSmartAimTargetStrategy_Internal = type;
	}

	public static float3 ClientGetAimHelperCenter(Entity entity)
	{
		if (entity.GetEntityActor<IEntityActor>() is ISocketActor socketActor && socketActor.TryGetSocketPosition("AimCenter", out var position))
		{
			return position;
		}
		return float3.zero;
	}

	public static int SelectIndexFromTargetEntityList(AimHelperDataComponent aimHelperDataComponent, int bulletIndexFrom0)
	{
		int count = aimHelperDataComponent.TargetEntityList.Count;
		if (count == 0)
		{
			return 0;
		}
		if (bulletIndexFrom0 < count)
		{
			return bulletIndexFrom0;
		}
		int num = (bulletIndexFrom0 + 1) % count;
		if (num == 0)
		{
			return count - 1;
		}
		return num - 1;
	}

	public static float GetMaxSpeed(Entity entity)
	{
		if (entity.HasTag(1003))
		{
			return entity.GetComponent<MonsterInfoComponent>().BaseProperty.Movement.SprintSpeed;
		}
		if (entity.HasTag(1004))
		{
			return entity.GetComponent<SummonedInfoComponent>().BaseProperty.Movement.SprintSpeed;
		}
		return 5f;
	}
}

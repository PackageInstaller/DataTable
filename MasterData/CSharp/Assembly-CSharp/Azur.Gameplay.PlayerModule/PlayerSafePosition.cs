using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public static class PlayerSafePosition
{
	public static bool TryGetSafePosition(Vector3 position, EPlayerTeleportPolicy policy, out Vector3 target)
	{
		target = position;
		return policy switch
		{
			EPlayerTeleportPolicy.Birth => ResolveBirth(position, out target), 
			EPlayerTeleportPolicy.LoginOrReconnect => ResolveLoginOrReconnect(position, out target), 
			_ => false, 
		};
	}

	public static void SetSafePosition(this AliveEntity entity, Vector3 position, EPlayerTeleportPolicy policy, bool forceMovement = false)
	{
		if (entity == null)
		{
			return;
		}
		if (policy == EPlayerTeleportPolicy.Birth)
		{
			CharacterMovement characterMovement = entity.characterMovement;
			if (characterMovement != null)
			{
				if (characterMovement.ValidateInitialPoint(position, out var result))
				{
					entity.SetPosition(result.validPosition, forceMovement);
					return;
				}
				TryReportReasonFailure(result.reason, policy, position);
			}
		}
		TryGetSafePosition(position, policy, out var target);
		entity.SetPosition(target, forceMovement);
	}

	private static void TryReportReasonFailure(string reason, EPlayerTeleportPolicy policy, Vector3 position)
	{
		if (!string.IsNullOrEmpty(reason))
		{
			MJLog.LogError("[SafePosition:{0}] {1} pos:({2},{3},{4})", policy, reason, position.x, position.y, position.z, ELogModule.PlayerUnit);
		}
	}

	private static bool ResolveBirth(Vector3 position, out Vector3 target)
	{
		target = position;
		if (PositionManager_Config.BirthTeleportMode == EPlayerBirthTeleportMode.NavMeshOnly)
		{
			if (PhysicalUtility.TryGetClosestWalkableGround(position, out target))
			{
				return true;
			}
			target = position;
			return false;
		}
		if (PhysicalUtility.CheckPosBySteps(position, out target))
		{
			return true;
		}
		if (PhysicalUtility.TryGetClosestWalkableGround(position, out target))
		{
			return true;
		}
		target = position;
		return false;
	}

	private static bool ResolveLoginOrReconnect(Vector3 position, out Vector3 target)
	{
		if (PhysicalUtility.CheckPosBySteps(position, out target))
		{
			return true;
		}
		target = position;
		return false;
	}
}

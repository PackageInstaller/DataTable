using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AntiCheatServerUtil
{
	public static bool AntiCheat_IsFireHit(World world, Entity roleEntity, ApplyDamageInfo damageInfo)
	{
		if (damageInfo == null || roleEntity == null)
		{
			return false;
		}
		if (!world.IsRunningDedicatedServer())
		{
			return false;
		}
		if (roleEntity.HasTag(35))
		{
			return false;
		}
		Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, roleEntity);
		if (playerEntityByRole == null || !playerEntityByRole.HasComponent<ServerPlayerAntiCheatStateComponent>())
		{
			return false;
		}
		ServerPlayerAntiCheatStateComponent component = playerEntityByRole.GetComponent<ServerPlayerAntiCheatStateComponent>();
		if (damageInfo.DamageWay != EDamageWay.RayBullet || !(damageInfo is ApplyPointDamageInfo applyPointDamageInfo))
		{
			return false;
		}
		FireToken item = new FireToken
		{
			PlayerEntityID = playerEntityByRole.ID,
			FireIndex = damageInfo.FireTokenIndex,
			WeaponEntityId = applyPointDamageInfo.WeaponEntityId
		};
		if (component.BlacklistedFireTokens.Contains(item))
		{
			return true;
		}
		return false;
	}

	public static bool AntiCheat_IsFireHit(World world, Entity roleEntity, FireToken fireToken)
	{
		if (roleEntity.HasTag(35))
		{
			return false;
		}
		Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, roleEntity);
		if (playerEntityByRole == null || !playerEntityByRole.HasComponent<ServerPlayerAntiCheatStateComponent>())
		{
			return false;
		}
		if (playerEntityByRole.GetComponent<ServerPlayerAntiCheatStateComponent>().BlacklistedFireTokens.Contains(fireToken))
		{
			return true;
		}
		return false;
	}

	public static bool AntiCheat_IsFireHit(World world, FireToken fireToken)
	{
		AllAntiCheatStateComponent singletonComponent = world.GetSingletonComponent<AllAntiCheatStateComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		if (singletonComponent.AllBlacklistedFireTokens.Contains(fireToken))
		{
			return true;
		}
		return false;
	}

	public static void AddAntiCheatRecord(World world, ClientBaseAntiCheatStateReliable requestMsg)
	{
		world.GetSingletonComponent<AllAntiCheatStateComponent>()?.AddRecord(requestMsg);
	}
}

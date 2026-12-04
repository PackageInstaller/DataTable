#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

internal class WeaponOperationUtil
{
	public static uint GetCurWeaponEntityID(Entity pawnEntity)
	{
		if (pawnEntity == null || pawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>() == null)
		{
			return 0u;
		}
		return pawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
	}

	public static void ModifyPlayerCurrentWeaponComponent(World world, Entity pawnEntity, uint weaponID, uint weaponEntityID)
	{
		if (pawnEntity != null)
		{
			pawnEntity.ModifyComponent<PlayerCurrentWeaponComponent, Game>(1);
			PlayerCurrentWeaponComponent component = pawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>();
			if (weaponEntityID == component.CurrentWeaponEntityId)
			{
				component.ChangeFrame = world.CommandFrame;
				return;
			}
			component.LastWeaponEntityId = component.CurrentWeaponEntityId;
			component.CurrentWeaponEntityId = weaponEntityID;
			component.ChangeFrame = world.CommandFrame;
		}
	}

	public static List<uint> GetWeaponIDs(World world, Entity pawnEntity)
	{
		List<uint> list = new List<uint>();
		List<uint> weaponEntityIdsFromComponent = GetWeaponEntityIdsFromComponent(pawnEntity);
		if (weaponEntityIdsFromComponent != null)
		{
			for (int i = 0; i < weaponEntityIdsFromComponent.Count; i++)
			{
				Entity entity = world.GetEntity(weaponEntityIdsFromComponent[i]);
				if (entity != null)
				{
					list.Add(entity.GetComponent<WeaponTagComponent, Game>().WeaponId);
				}
			}
		}
		return list;
	}

	public static List<uint> GetWeaponEntityIdsFromComponent(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			Log.Error("[Weapon][SwitchWeapon_Log]:GetWeaponInfos failed, pawnEntity == null");
			return null;
		}
		PlayerWeaponComponent component = pawnEntity.GetComponent<PlayerWeaponComponent, Game>();
		if (component == null)
		{
			Log.Error($"[Weapon][SwitchWeapon_Log]:GetWeaponInfos failed, {pawnEntity.ID} playerWeaponComponent == null");
			return null;
		}
		for (int i = 0; i < component.WeaponEntityIds.Count; i++)
		{
		}
		return component.WeaponEntityIds;
	}

	public static bool HasWeapon(World world, Entity pawnEntity, uint weaponID)
	{
		List<uint> weaponEntityIdsFromComponent = GetWeaponEntityIdsFromComponent(pawnEntity);
		if (weaponEntityIdsFromComponent == null)
		{
			return false;
		}
		for (int i = 0; i < weaponEntityIdsFromComponent.Count; i++)
		{
			Entity entity = world.GetEntity(weaponEntityIdsFromComponent[i]);
			if (entity != null && entity.GetComponent<WeaponTagComponent, Game>().WeaponId == weaponID)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasWeapon(World world, Entity pawnEntity, uint weaponID, ref uint weaponEntityID)
	{
		List<uint> weaponEntityIdsFromComponent = GetWeaponEntityIdsFromComponent(pawnEntity);
		if (weaponEntityIdsFromComponent == null)
		{
			return false;
		}
		for (int i = 0; i < weaponEntityIdsFromComponent.Count; i++)
		{
			uint num = weaponEntityIdsFromComponent[i];
			Entity entity = world.GetEntity(weaponEntityIdsFromComponent[i]);
			if (entity != null && entity.GetComponent<WeaponTagComponent, Game>().WeaponId == weaponID)
			{
				weaponEntityID = num;
				return true;
			}
		}
		return false;
	}

	public static bool HasWeaponByEntityID(Entity pawnEntity, uint weaponEntityID)
	{
		List<uint> weaponEntityIdsFromComponent = GetWeaponEntityIdsFromComponent(pawnEntity);
		if (weaponEntityIdsFromComponent == null)
		{
			return false;
		}
		for (int i = 0; i < weaponEntityIdsFromComponent.Count; i++)
		{
			if (weaponEntityIdsFromComponent[i] == weaponEntityID)
			{
				return true;
			}
		}
		return false;
	}

	public static uint GetWeaponIDToWeaponByOrder(World world, Entity pawnEntity, GameModeInitWeaponData m_weaponDatas)
	{
		List<uint> weaponIDs = GetWeaponIDs(world, pawnEntity);
		if (weaponIDs == null || weaponIDs.Count == 0)
		{
			return 0u;
		}
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint firstWeaponID = m_weaponDatas.m_firstWeaponID;
		if (firstWeaponID != 0)
		{
			return firstWeaponID;
		}
		for (int i = 0; i < weaponIDs.Count; i++)
		{
			uint num4 = weaponIDs[i];
			switch (WeaponTypeUtil.GetWeaponType(num4))
			{
			case WeaponType.MainWeapon:
				num = num4;
				break;
			case WeaponType.SubWeapon:
				num2 = num4;
				break;
			case WeaponType.Melee:
				num3 = num4;
				break;
			}
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		if (num3 != 0)
		{
			return num3;
		}
		return firstWeaponID;
	}
}

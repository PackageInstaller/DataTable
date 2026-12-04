#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameModeBaseWeaponSystem : ReactiveSystemBase<Game>
{
	protected List<uint> m_weaponEntityIdCaches;

	protected List<uint> m_keepWeaponInfos;

	protected List<uint> m_keepedWeaponIDs;

	protected List<uint> m_newWeaponIDs;

	protected List<uint> m_newWeaponEntityIDs;

	protected List<uint> m_removeWeaponEntityIDs;

	protected List<RemoveWeaponInfo> m_removeWeaponInfos;

	public GameModeBaseWeaponSystem()
	{
		m_weaponEntityIdCaches = new List<uint>(8);
		m_keepWeaponInfos = new List<uint>(8);
		m_removeWeaponInfos = new List<RemoveWeaponInfo>(8);
		m_keepedWeaponIDs = new List<uint>(8);
		m_newWeaponIDs = new List<uint>(8);
		m_newWeaponEntityIDs = new List<uint>(8);
		m_removeWeaponEntityIDs = new List<uint>(8);
	}

	protected virtual void Process(List<Entity> entities)
	{
	}

	protected void ProcessLifeCycle(Entity pawnEntity, World world)
	{
		ClearAllLists();
		CleanupPawnAllDirtyWeapons(pawnEntity);
		HandleKeepWeapons(pawnEntity, ref m_keepWeaponInfos, ref m_weaponEntityIdCaches);
		AddInitWeapon(pawnEntity, ref m_newWeaponEntityIDs, ref m_newWeaponIDs, m_keepWeaponInfos);
		GameModeInitWeaponData initWeaponDatas = GetInitWeaponDatas(pawnEntity);
		ModifyWeaponDataAndSwitch(world, pawnEntity, initWeaponDatas, m_removeWeaponInfos, m_newWeaponEntityIDs);
	}

	protected virtual GameModeInitWeaponData GetInitWeaponDatas(Entity pawnEntity)
	{
		return GetAllWeaponDatas(pawnEntity);
	}

	public static GameModeInitWeaponData GetAllWeaponDatas(Entity pawnEntity)
	{
		PlayerInitWeaponComponent component = pawnEntity.GetComponent<PlayerInitWeaponComponent, Game>();
		if (component == null)
		{
			Log.Error($"[Weapon][SWITCHWEAPON_LOG]:{pawnEntity.ID}, GameModeBaseWeaponSystem GetAllWeaponDatas  PlayerInitWeaponComponent is null");
		}
		return component.InitWeaponData;
	}

	public void ClearAllLists()
	{
		m_weaponEntityIdCaches.Clear();
		m_keepWeaponInfos.Clear();
		m_removeWeaponInfos.Clear();
		m_keepedWeaponIDs.Clear();
		m_newWeaponEntityIDs.Clear();
		m_removeWeaponEntityIDs.Clear();
	}

	protected virtual void CleanupPawnAllDirtyWeapons(Entity pawnEntity)
	{
		if (pawnEntity == null)
		{
			return;
		}
		World world = GetWorld();
		PlayerWeaponComponent component = pawnEntity.GetComponent<PlayerWeaponComponent, Game>();
		if (component == null)
		{
			return;
		}
		for (int num = component.WeaponEntityIds.Count - 1; num >= 0; num--)
		{
			if (world.GetEntity(component.WeaponEntityIds.get_Item(num)) == null)
			{
				component.WeaponEntityIds.RemoveAt(num);
			}
		}
		pawnEntity.ModifyComponent<PlayerWeaponComponent, Game>(1);
	}

	protected virtual void HandleKeepWeapons(Entity pawnEntity, ref List<uint> keepWeaponInfos, ref List<uint> weaponEntityIdCaches)
	{
		World world = GetWorld();
		keepWeaponInfos.Clear();
		GameModeInitWeaponData initWeaponDatas = GetInitWeaponDatas(pawnEntity);
		weaponEntityIdCaches.Clear();
		weaponEntityIdCaches.AddRange(WeaponOperationUtil.GetWeaponEntityIdsFromComponent(pawnEntity));
		for (int i = 0; i < weaponEntityIdCaches.Count; i++)
		{
			uint num = weaponEntityIdCaches[i];
			uint weaponId = world.GetEntity(num).GetComponent<WeaponTagComponent, Game>().WeaponId;
			if (initWeaponDatas.CanRetainWeaponsID.Contains(weaponId) || initWeaponDatas.CanRetainSpecialWeaponsID.Contains(weaponId))
			{
				keepWeaponInfos.Add(num);
				m_keepedWeaponIDs.Add(weaponId);
			}
		}
		ResetKeepWeaponsClipAmount(world, pawnEntity, keepWeaponInfos);
		ResetKeepWeaponsState(world, pawnEntity, keepWeaponInfos);
	}

	protected virtual void ResetKeepWeaponsClipAmount(World world, Entity pawnEntity, List<uint> keepWeaponEntityIDs)
	{
		for (int i = 0; i < keepWeaponEntityIDs.Count; i++)
		{
			uint id = keepWeaponEntityIDs[i];
			Entity entity = world.GetEntity(id);
			if (entity != null && entity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID == pawnEntity.ID)
			{
				BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(entity);
				WeaponManagerUtil.ResetWeaponClipAmountData(world, entity, pawnEntity, weaponCurrentFireLogic);
			}
		}
	}

	protected virtual void ResetKeepWeaponsState(World world, Entity pawnEntity, List<uint> keepWeaponEntityIDs)
	{
		uint currentWeaponEntityId = pawnEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		for (int i = 0; i < keepWeaponEntityIDs.Count; i++)
		{
			uint num = keepWeaponEntityIDs[i];
			Entity entity = world.GetEntity(num);
			if (entity == null || entity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID != pawnEntity.ID)
			{
				continue;
			}
			if (currentWeaponEntityId == num)
			{
				WeaponManagerUtil.SwitchWeaponState(world, entity, EWeaponMainStateType.WS_Active);
			}
			else
			{
				WeaponManagerUtil.SwitchWeaponState(world, entity, EWeaponMainStateType.WS_Inactive);
			}
			WeaponManagerUtil.SwitchWeaponState(world, entity, EWeaponUpperAdditiveStateType.None);
			WeaponFireStateComponent component = entity.GetComponent<WeaponFireStateComponent, Game>();
			if (component != null)
			{
				component.m_IsAiming = false;
				component.m_IsSkillDominateWeapon = false;
				entity.ModifyComponent<WeaponFireStateComponent, Game>(1);
			}
			WeaponParamLocalComponent component2 = entity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component2 != null)
			{
				List<WeaponAdditionFireLogicComponent> allAdditionFireLogics = component2.AllAdditionFireLogics;
				if (allAdditionFireLogics != null)
				{
					for (int j = 0; j < allAdditionFireLogics.Count; j++)
					{
						allAdditionFireLogics[i].Reset();
					}
				}
			}
			WeaponFireUtil.SetFireCountPersistValue(entity, 0);
		}
	}

	protected virtual void AddInitWeapon(Entity pawnEntity, ref List<uint> newWeaponEntityIDs, ref List<uint> newWeaponIDs, List<uint> keepWeaponInfos)
	{
		newWeaponIDs.Clear();
		newWeaponEntityIDs.Clear();
		GameModeInitWeaponData initWeaponDatas = GetInitWeaponDatas(pawnEntity);
		newWeaponIDs.AddRange(initWeaponDatas.CanRetainWeaponsID);
		World world = GetWorld();
		if (!world.IsRunningDedicatedServer() && !world.IsStandalone)
		{
			return;
		}
		for (int i = 0; i < newWeaponIDs.Count; i++)
		{
			uint num = newWeaponIDs[i];
			if (num != 0)
			{
				Entity entity = WeaponManagerUtil.CreateWeaponEntityToOwner(world, pawnEntity, num, EWeaponChangeSource.GameModeReset);
				if (entity != null && entity.ID != 0)
				{
					newWeaponEntityIDs.Add(entity.ID);
					continue;
				}
				uint gameMode = GameConfigManager.GetCurModeConfigData(world).GameMode;
				Log.Warning($"[SWITCHWEAPON_LOG]:{pawnEntity.ID},{gameMode},GameModeReset: AddInitWeapon Error,WeaponEntityId:{entity?.ID} ,WeaponID:{num}");
			}
		}
	}

	protected virtual void ModifyWeaponDataAndSwitch(World world, Entity pawnEntity, GameModeInitWeaponData initWeaponDatas, List<RemoveWeaponInfo> removeWeaponInfos, List<uint> newWeaponEntityIDs, EWeaponChangeSource source = EWeaponChangeSource.GameModeReset)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			uint needSwitchWeaponID = GetNeedSwitchWeaponID(world, pawnEntity, initWeaponDatas);
			Log.Publish($"[SWITCHWEAPON_LOG]:{pawnEntity.ID}, ModifyWeaponDataAndSwitch, " + $"gameMode={initWeaponDatas.m_gameMode}, ServerSwitchWeapon: {needSwitchWeaponID}");
			if (!WeaponManagerUtil.ServerSwitchWeapon(pawnEntity, needSwitchWeaponID, world))
			{
				Log.Warning($"[SWITCHWEAPON_LOG]:{pawnEntity.ID},NotBotTag,{initWeaponDatas.m_gameMode},ServerSwitchWeapon SwitchSameWeapon: {needSwitchWeaponID}");
			}
		}
	}

	protected virtual bool NeedResetAllAmount()
	{
		return true;
	}

	public static uint GetNeedSwitchWeaponID(World world, Entity pawnEntity, GameModeInitWeaponData initWeaponDatas)
	{
		uint needSwitchWeaponIDWithoutHasWeapon = GetNeedSwitchWeaponIDWithoutHasWeapon(world, pawnEntity, initWeaponDatas);
		if (!WeaponOperationUtil.HasWeapon(world, pawnEntity, needSwitchWeaponIDWithoutHasWeapon))
		{
			Log.Error($"[SWITCHWEAPON_LOG]:{pawnEntity.ID},{initWeaponDatas.m_gameMode},GameModeBaseWeaponSystem GetNeedSwitchWeaponID ResetWeapons without HasWeapon, {needSwitchWeaponIDWithoutHasWeapon} Error----------------------------");
		}
		return needSwitchWeaponIDWithoutHasWeapon;
	}

	public static uint GetNeedSwitchWeaponIDWithoutHasWeapon(World world, Entity pawnEntity, GameModeInitWeaponData initWeaponDatas)
	{
		uint weaponIDToWeaponByOrder = WeaponOperationUtil.GetWeaponIDToWeaponByOrder(world, pawnEntity, initWeaponDatas);
		uint num = 0u;
		if (weaponIDToWeaponByOrder != 0)
		{
			num = ((weaponIDToWeaponByOrder != 0) ? weaponIDToWeaponByOrder : initWeaponDatas.m_KeepWeaponID);
		}
		else
		{
			num = initWeaponDatas.m_KeepWeaponID;
		}
		if (num == 0)
		{
			Log.Error($"[SWITCHWEAPON_LOG]:{pawnEntity.ID},{initWeaponDatas.m_gameMode},GameModeBaseWeaponSystem GetNeedSwitchWeaponIDWithoutHasWeapon ResetWeapons  {num} == 0 Error----------------------------");
		}
		return num;
	}

	protected static void RemoveInitWeaponByExceedMaxOwnNum(Entity pawnEntity, ref List<uint> newWeaponIDs, World world, uint retainWeaponID, uint keepedWeaponId)
	{
		if (newWeaponIDs.Contains(keepedWeaponId))
		{
			newWeaponIDs.Remove(keepedWeaponId);
			_ = GameConfigManager.GetCurModeConfigData(world)?.GameMode;
		}
	}
}

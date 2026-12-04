using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class UTCAWeaponBaseDataCollection : IUTCADataCollection, IResetable
{
	public Entity weapon;

	public World world;

	public BaseFireLogicComponent fireLogic;

	public UTCAController Controller { get; set; }

	public Action OnValueUpdated { get; set; }

	public void Init()
	{
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_ = world;
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		SetCurrentWeapon(currentWeaponEntity);
	}

	public void OnUTCAStart()
	{
	}

	public void OnUTCAPause()
	{
	}

	public void Dispose()
	{
		weapon = null;
		world = null;
		fireLogic = null;
	}

	public void TickValue()
	{
		world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
			}
		}
		SetCurrentWeapon(currentWeaponEntity);
	}

	private bool WeaponReliable(Entity checkweapon)
	{
		if (checkweapon != null && checkweapon.HasComponent<WeaponFSMComponent>())
		{
			return true;
		}
		return false;
	}

	private void SetCurrentWeapon(Entity newWeapon)
	{
		if (WeaponReliable(newWeapon))
		{
			weapon = newWeapon;
		}
		else
		{
			weapon = null;
		}
		if (weapon != null)
		{
			fireLogic = ExportUtil.GetWeaponCurrentFireLogic(weapon);
		}
		else
		{
			fireLogic = null;
		}
		Controller.SendDataCallBack(OnValueUpdated);
	}

	public void Reset()
	{
	}
}

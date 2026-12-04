using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponInstantSpreadBase
{
	protected int GetInaccuracySegmentsIndex(WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		int num = 0;
		List<int> inaccuracySegmentsAmmo = fireLogicData.InaccuracySegmentsAmmo;
		if (inaccuracySegmentsAmmo.Count == 0)
		{
			return num;
		}
		int num2 = fireLogic.m_currRealShotFireAmount;
		for (int i = 0; i < inaccuracySegmentsAmmo.Count && inaccuracySegmentsAmmo[i] < num2; i++)
		{
			num++;
		}
		if (num >= inaccuracySegmentsAmmo.Count)
		{
			num = inaccuracySegmentsAmmo.Count - 1;
		}
		return num;
	}

	protected bool CheckInaccuracySegmentsValid(WeaponFireLogicInstantConfigData fireLogicData, int index)
	{
		if (index >= fireLogicData.InaccuracyFire.Count)
		{
			return false;
		}
		if (index >= fireLogicData.InaccuracyFireMax.Count)
		{
			return false;
		}
		if (index >= fireLogicData.InaccuracyFireMin.Count)
		{
			return false;
		}
		return true;
	}

	public virtual void CalculateFireSpread(World world, Entity ownerEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
	}

	public virtual void Tick(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime, WeaponFireLogicInstantConfigData fireLogicData)
	{
		uint ownerEntityID = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID;
		EWeaponMainStateType weaponBaseState = WeaponStateUtil.GetWeaponBaseState(wpEntity);
		Entity entity = world.GetEntity(ownerEntityID);
		WeaponShotFiredSpreadUtil.CalculateWeaponSpreadByVelocityAndState(world, wpEntity, entity, fireLogic);
		WeaponShotFiredSpreadUtil.DecayWeaponFireSpread(world, wpEntity, fireLogic, deltaTime, weaponBaseState);
		WeaponShotFiredSpreadUtil.DecaySpreadLandValue(world, wpEntity, fireLogic, deltaTime);
		WeaponShotFiredSpreadUtil.DecayWeaponMirrorOpenSpread(world, wpEntity, entity, fireLogic, deltaTime);
	}
}

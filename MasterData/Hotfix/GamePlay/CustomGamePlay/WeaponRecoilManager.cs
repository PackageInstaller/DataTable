using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponRecoilManager
{
	private static bool IsOpenRecoil = true;

	private static bool IsOpenSpread = true;

	private static Dictionary<uint, WeaponRecoilAndSpreadBase> RecoilAndSpreadDic;

	private static Dictionary<uint, WeaponInstantSpreadBase> SpreadDic;

	private static void InitRecoilAndSpreadDic()
	{
		RecoilAndSpreadDic = new Dictionary<uint, WeaponRecoilAndSpreadBase>();
		SpreadDic = new Dictionary<uint, WeaponInstantSpreadBase>();
		RecoilAndSpreadDic.Add(1u, new WeaponFireInstantRecoil_FixedTrack());
		SpreadDic.Add(1u, new WeaponInstantSpread_Normal());
	}

	protected static WeaponRecoilAndSpreadBase GetRecoilAndSpread(uint recoilType)
	{
		if (RecoilAndSpreadDic == null)
		{
			InitRecoilAndSpreadDic();
		}
		WeaponRecoilAndSpreadBase value = null;
		RecoilAndSpreadDic.TryGetValue(recoilType, out value);
		return value;
	}

	protected static WeaponInstantSpreadBase GetSpread(uint spreadType)
	{
		if (SpreadDic == null)
		{
			InitRecoilAndSpreadDic();
		}
		WeaponInstantSpreadBase value = null;
		SpreadDic.TryGetValue(spreadType, out value);
		return value;
	}

	public static void ShotFiredBegin_Client(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		GetRecoilAndSpread((uint)fireLogicData.RecoilType).OnShotFiredBegin(world, wpEntity, ownerEntity, fireLogic, fireLogicData);
		GetSpread((uint)fireLogicData.SpreadType).CalculateFireSpread(world, wpEntity, ownerEntity, fireLogic, fireLogicData);
	}

	public static void ShotFiredEnd(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		GetRecoilAndSpread((uint)fireLogicData.RecoilType).OnShotFiredEnd(world, wpEntity, ownerEntity, fireLogic, fireLogicData);
	}

	public static void ShotFiredTick(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		if (fireLogic != null)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, fireLogic.m_FireMode);
			if (weaponFireLogicValue != null)
			{
				GetRecoilAndSpread((uint)weaponFireLogicValue.RecoilType).OnShotFiredTick(world, wpEntity, fireLogic, deltaTime);
				GetSpread((uint)weaponFireLogicValue.SpreadType).Tick(world, wpEntity, fireLogic, deltaTime, weaponFireLogicValue);
				WeaponShotFiredRecoilUtil.CalculateContinueFireCounts(world, wpEntity, weaponFireLogicValue, fireLogic);
			}
		}
	}

	public static void InstantEndFire(Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData, World world)
	{
		if (wpEntity != null)
		{
			uint ownerEntityID = wpEntity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID;
			if (ownerEntityID != 0 && world.GetEntity(ownerEntityID) != null)
			{
				GetRecoilAndSpread((uint)fireLogicData.RecoilType).OnInstantEndFire(wpEntity, fireLogic, fireLogicData, world);
			}
		}
	}

	public static bool GetOpenRecoilValue()
	{
		return IsOpenRecoil;
	}

	public static bool GetOpenSpreadValue()
	{
		return IsOpenSpread;
	}
}

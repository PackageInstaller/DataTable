using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponFireInstantRecoil_FixedTrack : WeaponRecoilAndSpreadBase
{
	public override void OnShotFiredBegin(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		base.OnShotFiredBegin(world, wpEntity, ownerEntity, fireLogic, fireLogicData);
		if (wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCounts == 1)
		{
			WeaponShareFireLogicComponent component = ownerEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
			WeaponShotFiredRecoilUtil.CalLastShotFiredAmount(world, ownerEntity, wpEntity, fireLogic, component);
		}
		WeaponShotFiredRecoilUtil.KickView(world, wpEntity, ownerEntity, fireLogic);
	}

	public override void OnShotFiredEnd(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
		base.OnShotFiredEnd(world, wpEntity, ownerEntity, fireLogic, fireLogicData);
	}

	public override void OnShotFiredTick(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
		base.OnShotFiredTick(world, wpEntity, fireLogic, deltaTime);
		WeaponShotFiredRecoilUtil.DecayPunchAngle(world, wpEntity, fireLogic, deltaTime);
	}

	public override void OnInstantEndFire(Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData, World world)
	{
		base.OnInstantEndFire(wpEntity, fireLogic, fireLogicData, world);
		Entity ownerEntity = WeaponFireUtil.GetOwnerEntity(world, wpEntity);
		if (ownerEntity != null)
		{
			WeaponShareFireLogicComponent component = ownerEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
			WeaponShotFiredRecoilUtil.RecordShotFiredAmount(world, wpEntity, fireLogic, component);
		}
	}
}

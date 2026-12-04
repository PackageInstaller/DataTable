using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponRecoilAndSpreadBase
{
	public ERecoilType RecoilType => ERecoilType.Random;

	public virtual void OnShotFiredBegin(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
	}

	public virtual void OnShotFiredEnd(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData)
	{
	}

	public virtual void OnShotFiredTick(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
	}

	public virtual void OnInstantEndFire(Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponFireLogicInstantConfigData fireLogicData, World world)
	{
	}
}

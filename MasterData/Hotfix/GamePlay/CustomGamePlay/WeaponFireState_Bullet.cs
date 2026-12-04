using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

[Obsolete]
internal class WeaponFireState_Bullet : WeaponFireState_Base
{
	public WeaponFireState_Bullet(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	protected override bool NeedBulletTrackEffect()
	{
		return false;
	}

	protected override bool NeedDecalAndHitEffect()
	{
		return false;
	}

	protected override bool GetIsFromMuzzleSocket_Internal()
	{
		return true;
	}

	protected override void OnShotProcess_Autonomous_HitCommon_Internal(List<ImpactInfo> impactList, uint weaponEntityID = 0u, int fireIndex = 0)
	{
	}

	protected override void OnShotProcess_Autonomous_HitNothing_Internal(int oneShotBulletCount, float3 aimDirOriginal, List<float3> bulletDirList, float3 startPosSocket)
	{
		int num = (PawnUtil.defaultBulletId = GetEntityBulletID(WeaponId));
		if (PawnUtil.gmSetBulletId != 0)
		{
			num = PawnUtil.gmSetBulletId;
		}
		attachedEntity.GetComponent<WeaponCurrentStateComponent, Game>().ShotBulletId = num;
		PassiveSkillUtils.DoCommand<PassiveSkillRPCReliable_WeaponFireBefore>(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EWeaponFireBefore);
		for (int i = 0; i < oneShotBulletCount; i++)
		{
			SpawnOneBulletEntity(bulletDirList[i], startPosSocket, num);
		}
	}

	protected override void OnShotProcess_Autonomous_HitSomething_Internal(List<ImpactInfo> impactList, float3 startPosSocket)
	{
		PlayMuzzleFlashEffect();
		SpawnBulletsEntity_OneShot(impactList, startPosSocket);
	}

	private int GetMainBulletID(WeaponFireLogicInstantConfigData fireLogicInstantConfigData)
	{
		if (weaponCurrentStateComp.CurrentMainBulletId == 0 && fireLogicInstantConfigData != null)
		{
			weaponCurrentStateComp.CurrentMainBulletId = fireLogicInstantConfigData.BulletID;
		}
		return weaponCurrentStateComp.CurrentMainBulletId;
	}

	protected override int GetEntityBulletID(uint weaponId)
	{
		if (PawnUtil.gmSetBulletId != 0)
		{
			return PawnUtil.gmSetBulletId;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
		if (weaponFireLogicValue.AdditionShootSpecialBulletConfigID == 0)
		{
			return GetMainBulletID(weaponFireLogicValue);
		}
		WeaponAdditionShootSpecialBulletConfigData additionShootSpecialBulletConfigData = WeaponConfigManager.Manager.GetAdditionShootSpecialBulletConfigData(attachedWorld, weaponId, FireMode.First);
		if ((float)(int)attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCountPersist % (additionShootSpecialBulletConfigData.SpecialShootInterval + 1f) == 0f)
		{
			return additionShootSpecialBulletConfigData.SpecialShootBulletId;
		}
		return GetMainBulletID(weaponFireLogicValue);
	}

	protected void SpawnBulletsEntity_OneShot(List<ImpactInfo> inImpactList, float3 startPosSocket)
	{
		int num = (PawnUtil.defaultBulletId = GetEntityBulletID(WeaponId));
		if (PawnUtil.gmSetBulletId != 0)
		{
			num = PawnUtil.gmSetBulletId;
		}
		attachedEntity.GetComponent<WeaponCurrentStateComponent, Game>().ShotBulletId = num;
		PassiveSkillUtils.DoCommand<PassiveSkillRPCReliable_WeaponFireBefore>(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EWeaponFireBefore);
		for (int i = 0; i < inImpactList.Count; i++)
		{
			float3 rayDir = inImpactList[i].RayDir;
			SpawnOneBulletEntity(rayDir, startPosSocket, num);
		}
	}

	protected void SpawnOneBulletEntity(float3 forwardDir, float3 startPosSocket, int bulletID)
	{
		float3 spawnRotation = math.degrees(quaternion.LookRotation(forwardDir, float3.up).ToEular());
		FBulletDynamicParam dynamicParam = default;
		if (OwnerPlayerEntity != null)
		{
			dynamicParam.FireIndex = OwnerPlayerEntity.GetComponent<PlayerCombatComponent, Game>().m_FireCountNeverReset;
		}
		dynamicParam.RankFactorThousand = 1000;
		BulletFromParams bulletFromParams = new BulletFromParams
		{
			spawnPosition = startPosSocket,
			spawnRotation = spawnRotation,
			forwardVector = forwardDir,
			casterId = attachedEntity.ID,
			ownerId = OwnerPlayerEntity.ID,
			bulletId = bulletID,
			bIsClientEntity = true,
			dynamicParam = dynamicParam
		};
		Entity bulletEntity = EntitySpawnUtil.SpawnBulletEntity(attachedWorld, bulletFromParams);
		PostSpawnBulletEntity(bulletEntity);
	}

	protected void PostSpawnBulletEntity(Entity bulletEntity)
	{
		if (bulletEntity != null)
		{
			WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = attachedCombatActorWeapon?.GetWeaponAdditionOverheatComponent();
			if (weaponAdditionOverheatComponent != null && weaponAdditionOverheatComponent.OverheatState == EOverheatState.Normal)
			{
				float num = weaponAdditionOverheatComponent.CalculateOverheatDamageCoeff();
				BulletModelDataComponent component = bulletEntity.GetComponent<BulletModelDataComponent, Game>();
				component.Model.BaseDamage = (float)component.Model.BaseDamage * num;
			}
			WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = attachedCombatActorWeapon?.GetWeaponAdditionEnergyBuffComponent();
			if (weaponAdditionEnergyBuffComponent != null)
			{
				float num2 = weaponAdditionEnergyBuffComponent.CalculateEnergyDamageCoeff(attachedWorld, OwnerRoleEntity, attachedEntity);
				BulletModelDataComponent component2 = bulletEntity.GetComponent<BulletModelDataComponent, Game>();
				component2.Model.BaseDamage = (float)component2.Model.BaseDamage * num2;
			}
		}
	}
}

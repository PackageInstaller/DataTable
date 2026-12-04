#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class WeaponFireState_Instant : WeaponFireState_Base
{
	public WeaponFireState_Instant(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	protected override bool NeedBulletTrackEffect()
	{
		return true;
	}

	protected override bool NeedDecalAndHitEffect()
	{
		return true;
	}

	protected override void OnShotProcess_Autonomous_HitCommon_Internal(List<ImpactInfo> impactList, uint weaponEntityID = 0u, int fireTokenIndex = 0)
	{
		base.OnShotProcess_Autonomous_HitCommon_Internal(impactList, weaponEntityID, fireTokenIndex);
		ApplyDamageToImpactList(impactList, fireTokenIndex);
	}

	protected override void OnShotProcess_Autonomous_HitSomething_Internal(List<ImpactInfo> impactList, float3 startPosSocket)
	{
		attachedEntity.GetComponent<WeaponParamLocalComponent, Game>().fireTraceCount += (uint)impactList.Count;
		PlayMuzzleFlashEffect();
		attachedCombatActorWeapon.GetWeaponEffectCue().ProcessImpactInfo_DecalAndHitEffect(attachedWorld, WeaponId, OwnerRoleEntity.ID, impactList, GetIsLeftWeaponFire());
	}

	protected void ApplyDamageToImpactList(List<ImpactInfo> inImpactList, int fireTokenIndex = 0)
	{
		float num = WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, WeaponId, FireMode.First).Damage;
		float num2 = 1f;
		float num3 = 1f;
		float num4 = 1f;
		WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = attachedCombatActorWeapon?.GetWeaponAdditionOverheatComponent();
		if (weaponAdditionOverheatComponent != null)
		{
			num2 = weaponAdditionOverheatComponent.CalculateOverheatDamageCoeff();
		}
		WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = attachedCombatActorWeapon?.GetWeaponAdditionEnergyBuffComponent();
		if (weaponAdditionEnergyBuffComponent != null)
		{
			num4 = weaponAdditionEnergyBuffComponent.CalculateEnergyDamageCoeff(attachedWorld, OwnerRoleEntity, attachedEntity);
		}
		if (attachedWorld != null && attachedEntity != null && WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity))
		{
			WeaponAdditionChargeComponent weaponAdditionChargeComponent = attachedCombatActorWeapon?.GetWeaponAdditionChargeComponent();
			if (weaponAdditionChargeComponent != null && weaponAdditionChargeComponent.IsChargeValueValid)
			{
				if (weaponAdditionChargeComponent != null)
				{
					num3 = weaponAdditionChargeComponent.CurrentChargeDamageMultiplierPoint;
				}
				weaponAdditionChargeComponent.IsChargeValueValid = false;
				weaponAdditionChargeComponent.ResetValue();
			}
		}
		for (int i = 0; i < inImpactList.Count; i++)
		{
			ImpactInfo impactInfo = inImpactList[i];
			if ((uint)impactInfo.HitEntityId != 0)
			{
				int num5 = -1;
				if (OwnerPlayerEntity != null)
				{
					num5 = OwnerPlayerEntity.GetComponent<PlayerCombatComponent, Game>().m_FireCountNeverReset;
				}
				Entity entity = attachedWorld?.GetEntity(impactInfo.HitEntityId);
				if (entity != null && entity.HasTag(36))
				{
					float damageDistance = impactInfo.Distance;
					BaseCombatActorComponent component = OwnerRoleEntity.GetComponent<BaseCombatActorComponent, Game>();
					BaseCombatActorComponent component2 = entity.GetComponent<BaseCombatActorComponent, Game>();
					if (component != null && component.BaseCombatActor != null && component2 != null && component2.BaseCombatActor != null)
					{
						float3 logicPos = component2.BaseCombatActor.GetLogicPos();
						float3 logicPos2 = component.BaseCombatActor.GetLogicPos();
						damageDistance = math.distance(logicPos, logicPos2);
					}
					float damageNum = WeaponFireUtil.CalculateDistanceDamage(attachedWorld, WeaponId, num * num2 * num3 * num4, damageDistance, FireMode.First, out var distanceAttenuationCoeff);
					ImpactInfo impactInfo2 = impactInfo;
					uint targetEntityID = impactInfo.HitEntityId;
					uint iD = OwnerRoleEntity.ID;
					uint iD2 = attachedEntity.ID;
					uint teamGroupId = TeamUtils.GetTeamGroupId(attachedWorld, OwnerRoleEntity.ID);
					uint iD3 = attachedEntity.ID;
					List<int> rAY_BULLET_DAMAGE_TAG_LIST = ConstantDefine.RAY_BULLET_DAMAGE_TAG_LIST;
					int fireIndex = num5;
					float distanceAttenuationCoeff2 = distanceAttenuationCoeff;
					int bulletId = impactInfo.BulletId;
					float multiOverheat = num2;
					float multiCharge = num3;
					float multiEnergy = num4;
					float weaponInitDamage = num;
					ApplyPointDamageInfo takeDamageInfo = ApplyPointDamageInfo.SpawnNew_ApplyPointDamageInfo(impactInfo2, targetEntityID, iD, damageNum, EDamageWay.RayBullet, iD2, fireTokenIndex, (int)teamGroupId, iD3, EDamageAttributeMarkers.Normal, EDamageType.Direct, rAY_BULLET_DAMAGE_TAG_LIST, fireIndex, default, 0, distanceAttenuationCoeff2, bulletId, default, multiOverheat, multiCharge, multiEnergy, weaponInitDamage);
					GamePlayStaticUtils.ApplyDamageTo(attachedWorld, takeDamageInfo);
				}
				else if ((entity == null || !entity.HasTag(1023)) && (entity == null || !entity.HasTag(1009)) && (entity == null || !entity.HasTag(1025)) && entity != null && !entity.HasTag(36))
				{
					Log.Error($"[BeforeApplyDamageTo] entity={entity?.ID} no AttackAbleTag");
				}
			}
			PassiveSkillUtils.DoCommand(attachedWorld, impactInfo.HitEntityId, OwnerRoleEntity.ID, CommandID.EOnBulletHit);
		}
	}
}

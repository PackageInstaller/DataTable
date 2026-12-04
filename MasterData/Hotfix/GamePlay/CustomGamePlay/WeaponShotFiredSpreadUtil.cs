using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponShotFiredSpreadUtil
{
	public static void CalculateWeaponSpreadByVelocityAndState(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic)
	{
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, fireLogic.m_FireMode);
		if (weaponFireLogicValue == null || ownerEntity == null)
		{
			return;
		}
		float num = 0f;
		float3 pawnDesiredVelocity = PawnUtil.GetPawnDesiredVelocity(ownerEntity);
		float slowSpeed = weaponFireLogicValue.SlowSpeed;
		float normalSpeed = weaponFireLogicValue.NormalSpeed;
		float num2 = 0f;
		float3 moveVelocityHorizontal = new float3(pawnDesiredVelocity.x, 0f, pawnDesiredVelocity.z);
		_ = ownerEntity.GetComponent<PlayerCurrentWeaponComponent, Game>().CurrentWeaponEntityId;
		if (ownerEntity != null)
		{
			num2 = CalcuPawnStateSpread(world, ownerEntity, weaponFireLogicValue, fireLogic, moveVelocityHorizontal, pawnDesiredVelocity.y, slowSpeed, normalSpeed);
			if (fireLogic.m_mirrorOpenSpread > 0f)
			{
				FireMode fireMode = ((fireLogic.m_FireMode == FireMode.First) ? FireMode.Second : FireMode.First);
				_ = WeaponFireUtil.GetWeaponSpecifiedFireLogic(wpEntity, fireMode) is WeaponFireLogicInstantComponent;
			}
			num = CalcuPawnMoveSpread(world, ownerEntity, weaponFireLogicValue, fireLogic, moveVelocityHorizontal, pawnDesiredVelocity.y, slowSpeed, normalSpeed);
		}
		int num3 = 1;
		float num4 = 1f;
		if (!WeaponStateUtil.GetWeaponIsAimState(wpEntity))
		{
			num4 = weaponFireLogicValue.SpreadHipFire;
		}
		fireLogic.m_TotalSpread = (float)num3 * (weaponFireLogicValue.SpreadBase + fireLogic.m_AimSpreadValue + fireLogic.m_FireSpreadValue * num4 + num + num2);
		fireLogic.m_TotalSpread = math.max(0f, fireLogic.m_TotalSpread);
		fireLogic.m_FireSpreadValue *= num3;
		CheckOpenSpreadSetting(fireLogic);
		CrossHairUtil.SetCrossHairValueChange(world, wpEntity, ownerEntity, fireLogic, new CrossHairFireLogicConfigData
		{
			CrosshairBaseSpreadCoeff = weaponFireLogicValue.CrosshairBaseSpreadCoeff,
			CrosshairBaseInterval = weaponFireLogicValue.CrossHairBaseIntervel,
			CrossHairCenterPointFollowHitLocation = weaponFireLogicValue.CrossHairCenterPointFollowHitLocation
		});
	}

	protected static float CalcuPawnStateSpread(World world, Entity ownerEntity, WeaponFireLogicInstantConfigData data, WeaponFireLogicInstantComponent fireLogic, float3 moveVelocityHorizontal, float jumpSpeed, float slowSpeed, float normalSpeed)
	{
		return 0f;
	}

	protected static float CalcuPawnMoveSpread(World world, Entity ownerEntity, WeaponFireLogicInstantConfigData data, WeaponFireLogicInstantComponent fireLogic, float3 moveVelocityHorizontal, float jumpSpeed, float slowSpeed, float normalSpeed)
	{
		float num = 0f;
		if (0.01f < math.length(moveVelocityHorizontal) && math.length(moveVelocityHorizontal) <= slowSpeed)
		{
			num = data.InaccuracyVelocityMoveMin;
		}
		else if (math.length(moveVelocityHorizontal) > slowSpeed)
		{
			float inaccuracyMoveInitValue = data.InaccuracyMoveInitValue;
			float inaccuracyVelocityMoveMax = data.InaccuracyVelocityMoveMax;
			float num2 = (math.length(moveVelocityHorizontal) - slowSpeed) / slowSpeed;
			num = inaccuracyMoveInitValue + data.InaccuracyVelocityMove * num2;
			num = ((num > inaccuracyVelocityMoveMax) ? inaccuracyVelocityMoveMax : num);
		}
		if (math.abs(jumpSpeed) > 0.1f || PawnUtil.GetEntityIsInAir(ownerEntity))
		{
			float num3 = data.InaccuracyJumpInitValue + math.abs(jumpSpeed) * data.InaccuracyVelocityJump;
			num3 = ((num3 > data.InaccuracyVelocityJumpMax) ? data.InaccuracyVelocityJumpMax : num3);
			num += num3;
		}
		return num + fireLogic.m_LandSpreadValue;
	}

	private static void CheckOpenSpreadSetting(WeaponFireLogicInstantComponent fireLogic)
	{
		if (!WeaponRecoilManager.GetOpenSpreadValue())
		{
			fireLogic.m_FireSpreadValue = 0f;
			fireLogic.m_TotalSpread = 0f;
		}
	}

	public static void DecayWeaponFireSpread(World world, Entity entity, WeaponFireLogicInstantComponent fireLogic, float deltaTime, EWeaponMainStateType curstate)
	{
		float num = math.sign(fireLogic.m_FireSpreadValue);
		fireLogic.m_FireSpreadValue = math.abs(fireLogic.m_FireSpreadValue);
		if (fireLogic.m_FireSpreadValue > 0.0001f)
		{
			WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, entity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode) as WeaponFireLogicInstantConfigData;
			float num2 = weaponFireLogicInstantConfigData.NotFiringDecaySpreadSpeed;
			if (num2 <= 0.0001f || curstate == EWeaponMainStateType.WS_Fire)
			{
				num2 = weaponFireLogicInstantConfigData.DecaySpreadSpeed;
			}
			fireLogic.m_FireSpreadValue -= num * num2 * deltaTime;
			fireLogic.m_FireSpreadValue = math.max(0f, fireLogic.m_FireSpreadValue);
		}
		fireLogic.m_FireSpreadValue *= num;
	}

	public static void DecaySpreadLandValue(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode) as WeaponFireLogicInstantConfigData;
		if (fireLogic.m_LandSpreadValue > 0f)
		{
			fireLogic.m_LandSpreadValue -= weaponFireLogicInstantConfigData.DecaySpreadLandValueSpeed * deltaTime;
			if (fireLogic.m_LandSpreadValue < 0f)
			{
				fireLogic.m_LandSpreadValue = 0f;
			}
		}
	}

	public static void DecayWeaponMirrorOpenSpread(World world, Entity entity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, entity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode) as WeaponFireLogicInstantConfigData;
		if (fireLogic.m_mirrorOpenSpread > 0f)
		{
			fireLogic.m_mirrorOpenSpread += weaponFireLogicInstantConfigData.DecayMirrorOpenSpreadSpeed * deltaTime;
		}
	}
}

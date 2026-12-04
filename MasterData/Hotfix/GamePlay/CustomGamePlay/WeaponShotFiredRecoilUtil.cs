using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponShotFiredRecoilUtil
{
	public static void CalLastShotFiredAmount(World world, Entity ownerEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponShareFireLogicComponent shareFireLogicComp)
	{
		if (shareFireLogicComp != null)
		{
			if (math.sqrt(shareFireLogicComp.m_PunchAngle.x) < 0.001f)
			{
				fireLogic.m_remainShotFireAmount = 0f;
				fireLogic.m_lastPunchAngle = float3.zero;
				fireLogic.m_punchAngleOffset = float2.zero;
			}
			fireLogic.m_remainShotFireAmount = GetRemainFireCount(world, ownerEntity, wpEntity, fireLogic);
			float2 float5 = ((fireLogic.m_remainShotFireAmount == 0f) ? float2.zero : GetPunchAngleByIndex(world, wpEntity, fireLogic, (int)fireLogic.m_remainShotFireAmount));
			fireLogic.m_punchAngleOffset.x = shareFireLogicComp.m_PunchAngle.x - (0f - float5.x);
			fireLogic.m_punchAngleOffset.y = shareFireLogicComp.m_PunchAngle.y - float5.y;
		}
	}

	public static void KickView(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantComponent fireLogic, bool IsDecay = false)
	{
		Entity ownerEntity2 = WeaponFireUtil.GetOwnerEntity(world, wpEntity);
		if (ownerEntity2 == null)
		{
			return;
		}
		WeaponShareFireLogicComponent component = ownerEntity2.GetComponent<WeaponShareFireLogicComponent, Game>();
		if (component != null && fireLogic != null && wpEntity != null)
		{
			float3 zero = float3.zero;
			WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity, fireLogic.m_FireMode);
			List<float2> shotPunchAngleList = WeaponConfigManager.Manager.GetShotPunchAngleList(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode);
			if (shotPunchAngleList == null)
			{
				float x = RandomUtil.worldRandomFloat(-1f, 1f);
				float y = RandomUtil.worldRandomFloat(-1f, 1f);
				zero += new float3(x, y, 0f);
				SetPunchAngle(zero, float3.zero, fireLogic, component);
			}
			else
			{
				int shotCount = CalculateCurrRealShotFireIndex(wpEntity, fireLogic, shotPunchAngleList, weaponFireLogicValue);
				int nextShotCount = QueryNextRecoilIndex(wpEntity, fireLogic, shotPunchAngleList, weaponFireLogicValue);
				SetPunchAngleByShotPoint(world, wpEntity, ownerEntity, weaponFireLogicValue, shotPunchAngleList, IsDecay, fireLogic, component, zero, shotCount, nextShotCount);
			}
		}
	}

	public static void SetPunchAngle(float3 angle, float3 nextAngle, WeaponFireLogicInstantComponent fireLogic, WeaponShareFireLogicComponent shareFireLogicComp)
	{
		if (shareFireLogicComp != null)
		{
			shareFireLogicComp.m_PunchAngle.x = angle.x;
			shareFireLogicComp.m_PunchAngle.y = angle.y;
			shareFireLogicComp.m_nextPunchAngle.x = nextAngle.x;
			shareFireLogicComp.m_nextPunchAngle.y = nextAngle.y;
			fireLogic.m_lastPunchAngle = angle;
		}
	}

	public static float2 GetPunchAngleByIndex(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, int index)
	{
		List<float2> shotPunchAngleList = WeaponConfigManager.Manager.GetShotPunchAngleList(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode);
		if (shotPunchAngleList == null)
		{
			return float2.zero;
		}
		int count = shotPunchAngleList.Count;
		if (index > count - 1 || index < 0)
		{
			return float2.zero;
		}
		return shotPunchAngleList[index];
	}

	public static int GetRemainFireCount(World world, Entity ownerEntity, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic)
	{
		WeaponShareFireLogicComponent component = ownerEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
		return GetShotPointIndex(WeaponConfigManager.Manager.GetShotPunchAngleList(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode), component);
	}

	public static int GetShotPointIndex(List<float2> shotPunchAngleList, WeaponShareFireLogicComponent shareFireLogicCom)
	{
		if (shotPunchAngleList == null)
		{
			return 0;
		}
		float3 punchAngle = shareFireLogicCom.m_PunchAngle;
		int count = shotPunchAngleList.Count;
		for (int i = 0; i < count; i++)
		{
			if (punchAngle.x > 0f - shotPunchAngleList[i].x)
			{
				if (i > 0)
				{
					return i - 1;
				}
				return 0;
			}
		}
		return 0;
	}

	public static int CalculateCurrRealShotFireIndex(Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, List<float2> shotPunchAngleList, WeaponFireLogicInstantConfigData fireLogicData)
	{
		int shotCount = wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCounts + (int)fireLogic.m_remainShotFireAmount;
		fireLogic.m_currRealShotFireAmount = CalculateNextRecoilIndex(shotPunchAngleList, fireLogicData.RecycleRecoilIndex, shotCount, fireLogic.m_currRealShotFireAmount);
		return fireLogic.m_currRealShotFireAmount;
	}

	public static int CalculateNextRecoilIndex(List<float2> shotPunchAngleList, int recycleIndex, int shotCount, int realShotFireAmount)
	{
		realShotFireAmount = ((shotCount < shotPunchAngleList.Count) ? shotCount : WeaponShotFiredUtil.GetNextRealIndexByCurrentRealIndex(shotPunchAngleList.Count, recycleIndex, realShotFireAmount));
		return realShotFireAmount;
	}

	public static int QueryNextRecoilIndex(Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, List<float2> shotPointLst, WeaponFireLogicInstantConfigData fireLogicData)
	{
		int shotCount = wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCounts + (int)fireLogic.m_remainShotFireAmount + 1;
		return CalculateNextRecoilIndex(shotPointLst, fireLogicData.RecycleRecoilIndex, shotCount, fireLogic.m_currRealShotFireAmount);
	}

	public static void SetPunchAngleByShotPoint(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantConfigData fireLogicData, List<float2> shotPunchAngleList, bool IsDecay, WeaponFireLogicInstantComponent fireLogic, WeaponShareFireLogicComponent shareFireLogicCom, float3 angle, int shotCount, int nextShotCount)
	{
		float3 angle2 = CalculatePunchAngle(world, wpEntity, ownerEntity, fireLogicData, shotPunchAngleList, IsDecay, fireLogic, shareFireLogicCom, angle, shotCount);
		float3 nextAngle = CalculatePunchAngle(world, wpEntity, ownerEntity, fireLogicData, shotPunchAngleList, IsDecay, fireLogic, shareFireLogicCom, angle, nextShotCount);
		SetPunchAngle(angle2, nextAngle, fireLogic, shareFireLogicCom);
	}

	public static float3 CalculatePunchAngle(World world, Entity wpEntity, Entity ownerEntity, WeaponFireLogicInstantConfigData fireLogicData, List<float2> shotPunchAngleList, bool isDecay, WeaponFireLogicInstantComponent fireLogic, WeaponShareFireLogicComponent shareFireLogicCom, float3 originalAngle, int shotCount)
	{
		if (shotPunchAngleList != null && shotPunchAngleList.Count > shotCount - 1 && shotCount >= 1)
		{
			float num = 1f;
			if (WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(wpEntity))
			{
				num = fireLogicData.PunchAngleAimAdsFactor;
			}
			float baseValue = fireLogicData.PunchAngleZoomFactor * GetRecoilZoomOut(world, wpEntity);
			baseValue = WeaponUtil.GetFinalPunchAngleZoomFactor(world, ownerEntity, baseValue);
			float punchAngleZoomFactorX = WeaponUtil.GetPunchAngleZoomFactorX(world, wpEntity, fireLogicData.PunchAngleZoomFactorX);
			float punchAngleZoomFactorY = fireLogicData.PunchAngleZoomFactorY;
			float num2 = CalculateRecoilFactorBySpeed(world, wpEntity);
			float num3 = fireLogic.m_punchAngleOffset.x;
			float num4 = fireLogic.m_punchAngleOffset.y;
			if (isDecay && shotCount - 1 > 0)
			{
				num3 = math.abs(fireLogic.m_lastPunchAngle.x) + ((shareFireLogicCom.m_PunchAngle.x < 0f) ? shareFireLogicCom.m_PunchAngle.x : 0f);
				num4 = math.sign(shotPunchAngleList[shotCount - 2].y) * math.abs(fireLogic.m_lastPunchAngle.y - shareFireLogicCom.m_PunchAngle.y);
			}
			if (shotCount > shotPunchAngleList.Count)
			{
				shotCount = shotPunchAngleList.Count;
			}
			originalAngle.x += (0f - shotPunchAngleList[shotCount - 1].x + num3) * baseValue * punchAngleZoomFactorX * num2 * num;
			originalAngle.y += (shotPunchAngleList[shotCount - 1].y + num4) * baseValue * punchAngleZoomFactorY * num2 * num;
		}
		return originalAngle;
	}

	public static float GetRecoilZoomOut(World world, Entity wpEntity)
	{
		float result = 1f;
		WeaponFireUtil.GetOwnerEntity(world, wpEntity);
		return result;
	}

	public static float CalculateRecoilFactorBySpeed(World world, Entity wpEntity)
	{
		if (WeaponFireUtil.GetOwnerEntity(world, wpEntity) == null)
		{
			return 1f;
		}
		BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(wpEntity);
		if (weaponCurrentFireLogic == null)
		{
			return 1f;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity, weaponCurrentFireLogic.m_FireMode);
		if (weaponFireLogicValue == null)
		{
			return 1f;
		}
		float num = 0f;
		num = weaponFireLogicValue.PunchAngleZoomFactorCrouch;
		if (math.abs(num) < 0.01f)
		{
			num = 1f;
		}
		return num;
	}

	public static void CalculateContinueFireCounts(World world, Entity wpEntity, WeaponFireLogicInstantConfigData fireLogicData, WeaponFireLogicInstantComponent fireLogic)
	{
		if (WeaponFireUtil.IsWeaponInState(wpEntity, EWeaponMainStateType.WS_Inactive) || WeaponFireUtil.IsWeaponInState(wpEntity, EWeaponMainStateType.WS_None))
		{
			fireLogic.m_ShotFired = 0;
			fireLogic.m_FireContinueTime = 0f;
		}
		else if (fireLogicData != null && !(fireLogicData.FireContinueInternel < 0.0001f) && (int)fireLogic.m_ShotFired > 0 && world.CommandFrameTime > fireLogic.m_FireContinueTime)
		{
			--fireLogic.m_ShotFired;
			fireLogic.m_FireContinueTime = world.CommandFrameTime + fireLogicData.FireContinueInternel;
		}
	}

	public static void DecayPunchAngle(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float deltaTime)
	{
		if (!IsDecayRecoilOnFireState(world, wpEntity))
		{
			CalculatePunchAngleVelocity(world, wpEntity, fireLogic, deltaTime);
			return;
		}
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode);
		if (weaponFireLogicValue != null)
		{
			float num = (((int)wpEntity.GetComponent<WeaponFireStateComponent, Game>().m_FireCounts > 0) ? weaponFireLogicValue.PunchAngleFireDecayRatio : 1f);
			num = ((math.abs(num) < 0.01f) ? 1f : num);
			RealDecayPunchAngleCommon(world, wpEntity, deltaTime, num, weaponFireLogicValue.PunchAngleDumping, weaponFireLogicValue.PunchAngleRecoverySpeed, 20f);
		}
	}

	private static bool PunchAngleAndVelocityNotZeroNeedToDecay(WeaponShareFireLogicComponent shareFireLogicCom)
	{
		if (shareFireLogicCom == null)
		{
			return false;
		}
		if (!(math.sqrt(math.length(shareFireLogicCom.m_punchAngleVel)) > 0.001f))
		{
			return math.sqrt(math.length(shareFireLogicCom.m_PunchAngle)) > 0.001f;
		}
		return true;
	}

	private static bool PunchAngleNotZeroNeedToDecay(WeaponShareFireLogicComponent shareFireLogicCom)
	{
		if (shareFireLogicCom == null)
		{
			return false;
		}
		return math.sqrt(math.length(shareFireLogicCom.m_PunchAngle)) > 0.001f;
	}

	public static void RealDecayPunchAngleCommon(World world, Entity wpEntity, float deltaTime, float fireRatio = 1f, float punchAngleDumping = 9f, float punchAngleRecoverySpeed = 65f, float springForceMax = 2f)
	{
		Entity ownerEntity = WeaponFireUtil.GetOwnerEntity(world, wpEntity);
		WeaponShareFireLogicComponent weaponShareFireLogicComponent = ownerEntity?.GetComponent<WeaponShareFireLogicComponent, Game>();
		if (ownerEntity != null && weaponShareFireLogicComponent != null && PunchAngleAndVelocityNotZeroNeedToDecay(weaponShareFireLogicComponent))
		{
			weaponShareFireLogicComponent.m_PunchAngle.x += weaponShareFireLogicComponent.m_punchAngleVel.x * fireRatio * deltaTime;
			weaponShareFireLogicComponent.m_PunchAngle.y += weaponShareFireLogicComponent.m_punchAngleVel.y * fireRatio * deltaTime;
			float num = 1f - punchAngleDumping * deltaTime;
			if (num < 0f)
			{
				num = 0f;
			}
			weaponShareFireLogicComponent.m_punchAngleVel *= num;
			float x = punchAngleRecoverySpeed * deltaTime;
			x = math.clamp(x, 0f, springForceMax);
			weaponShareFireLogicComponent.m_punchAngleVel.x -= weaponShareFireLogicComponent.m_PunchAngle.x * x;
			weaponShareFireLogicComponent.m_punchAngleVel.y -= weaponShareFireLogicComponent.m_PunchAngle.y * x;
			weaponShareFireLogicComponent.m_PunchAngle.x = math.clamp(weaponShareFireLogicComponent.m_PunchAngle.x, -89f, 89f);
			weaponShareFireLogicComponent.m_PunchAngle.y = math.clamp(weaponShareFireLogicComponent.m_PunchAngle.y, -179f, 179f);
		}
	}

	public static bool IsDecayRecoil(World world, Entity wpEntity)
	{
		if (!IsDecayRecoilOnFireState(world, wpEntity))
		{
			return false;
		}
		if (PunchAngleAndVelocityNotZeroNeedToDecay(WeaponFireUtil.GetOwnerEntity(world, wpEntity)?.GetComponent<WeaponShareFireLogicComponent, Game>()))
		{
			return true;
		}
		return false;
	}

	public static bool IsDecayRecoilOnFireState(World world, Entity wpEntity)
	{
		BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(wpEntity);
		if (weaponCurrentFireLogic == null)
		{
			return false;
		}
		bool flag = WeaponFireUtil.IsWeaponInState(wpEntity, EWeaponMainStateType.WS_Fire);
		bool flag2 = WeaponFireTypeUtil.IsSingleFireWeapon(world, wpEntity);
		if (!flag | flag2)
		{
			return true;
		}
		return WeaponFireUtil.IsDecayRecoilDuringFireState(world, wpEntity, weaponCurrentFireLogic);
	}

	private static void CalculatePunchAngleVelocity(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, float DeltaTime)
	{
		Entity ownerEntity = WeaponFireUtil.GetOwnerEntity(world, wpEntity);
		if (ownerEntity != null)
		{
			WeaponShareFireLogicComponent component = ownerEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
			WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId, fireLogic.m_FireMode);
			float num = 1f - weaponFireLogicValue.PunchAngleDumping * DeltaTime;
			if (num < 0f)
			{
				num = 0f;
			}
			if (PunchAngleNotZeroNeedToDecay(component))
			{
				component.m_punchAngleVel *= num;
				float x = weaponFireLogicValue.PunchAngleRecoverySpeed * DeltaTime;
				x = math.clamp(x, 0f, 2f);
				component.m_punchAngleVel.x -= component.m_PunchAngle.x * x;
				component.m_punchAngleVel.y -= component.m_PunchAngle.y * x;
			}
		}
	}

	public static void RecordShotFiredAmount(World world, Entity wpEntity, WeaponFireLogicInstantComponent fireLogic, WeaponShareFireLogicComponent shareFireLogicCom)
	{
		if (fireLogic != null && shareFireLogicCom != null)
		{
			WeaponFireStateComponent component = wpEntity.GetComponent<WeaponFireStateComponent, Game>();
			fireLogic.m_remainShotFireAmount += (int)component.m_FireCounts;
			WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, wpEntity, fireLogic.m_FireMode);
			uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			List<float2> shotPunchAngleList = WeaponConfigManager.Manager.GetShotPunchAngleList(world, weaponId, fireLogic.m_FireMode);
			fireLogic.m_remainShotFireAmount = WeaponShotFiredUtil.GetNextRealIndexByCurrentRealIndex(shotPunchAngleList.Count, weaponFireLogicValue.RecycleRecoilIndex, (int)fireLogic.m_remainShotFireAmount);
			fireLogic.m_lastPunchAngle.x = shareFireLogicCom.m_PunchAngle.x;
			fireLogic.m_lastPunchAngle.y = shareFireLogicCom.m_PunchAngle.y;
		}
	}
}

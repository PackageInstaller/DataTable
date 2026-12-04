#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using GamePlay;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponFireState_Laser : WeaponFireState_Base
{
	private uint currentLaserEntityID;

	public Entity? CurrentLaserEntity
	{
		get
		{
			return attachedWorld?.GetEntity(currentLaserEntityID);
		}
		set
		{
			if (value == null)
			{
				currentLaserEntityID = 0u;
			}
			else
			{
				currentLaserEntityID = value.ID;
			}
		}
	}

	public WeaponFireState_Laser(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
		if (!IsAutonomousEntity() || !attachedWorld.IsRunningClient())
		{
			return;
		}
		if (CurrentLaserEntity == null)
		{
			Log.Error("[Weapon] [Laser] OnExit, currentLaserEntity == null");
			return;
		}
		LaserDataComponent component = CurrentLaserEntity.GetComponent<LaserDataComponent, Game>();
		if (component != null)
		{
			component.bIsNeedRemove = true;
		}
		else
		{
			Log.Error($"[Weapon] [Laser] OnExit, currentLaserEntity={currentLaserEntityID} No LaserDataComponent");
		}
		CurrentLaserEntity = null;
	}

	protected override bool NeedBulletTrackEffect()
	{
		return false;
	}

	protected override bool NeedDecalAndHitEffect()
	{
		return false;
	}

	protected override void OnShotProcess_Autonomous_HitNothing_Internal(int oneShotBulletCount, float3 aimDirOriginal, List<float3> bulletDirList, float3 startPosSocket)
	{
		uint weaponId = WeaponId;
		int laserID = GetLaserID(WeaponId);
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, weaponId);
		float3 endPoint = startPosSocket + bulletDirList[0] * weaponPersistenceConfigData.WeaponRange;
		SpawnOneLaserEntity(attachedWorld, startPosSocket, endPoint, attachedEntity.ID, OwnerRoleEntity.ID, laserID, bIsClientEntity: true);
	}

	protected override void OnShotProcess_Autonomous_HitSomething_Internal(List<ImpactInfo> impactList, float3 startPosSocket)
	{
		SpawnLaserEntity_OneShot(impactList, startPosSocket);
	}

	protected override void InstantSimulateBeginFire(WeaponFireLogicInstantComponent fireLogic)
	{
	}

	private int GetMainLaserID(WeaponFireLogicInstantConfigData fireLogicInstantConfigData)
	{
		if (weaponCurrentStateComp.CurrentMainLaserId == 0 && fireLogicInstantConfigData != null)
		{
			weaponCurrentStateComp.CurrentMainLaserId = fireLogicInstantConfigData.LaserID;
		}
		return weaponCurrentStateComp.CurrentMainLaserId;
	}

	protected int GetLaserID(uint weaponId)
	{
		WeaponFireLogicInstantConfigData weaponFireLogicValue = GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>();
		return GetMainLaserID(weaponFireLogicValue);
	}

	protected void SpawnLaserEntity_OneShot(List<ImpactInfo> inImpactList, float3 startPosSocket)
	{
		int laserID = GetLaserID(WeaponId);
		float3 hitLocation = inImpactList[0].HitLocation;
		attachedWorld?.GetService<IDebugToolService>("DebugToolService")?.DrawSphereGizmos(hitLocation, 0.5f, DebugColor.kColorRed);
		SpawnOneLaserEntity(attachedWorld, startPosSocket, hitLocation, attachedEntity.ID, OwnerRoleEntity.ID, laserID, bIsClientEntity: true);
	}

	protected void SpawnOneLaserEntity(World world, float3 startPoint, float3 endPoint, uint casterID, uint ownerID, int laserID, bool bIsClientEntity)
	{
		CurrentLaserEntity = LaserUtils.SpawnLaser(world, startPoint, endPoint, casterID, ownerID, laserID, bIsClientEntity);
	}

	protected override bool GetIsFromMuzzleSocket_Internal()
	{
		return true;
	}

	public override void OnLogic(float dt)
	{
		UpdateHasRotationMoveDuringFireState();
		WeaponFireLogicInstantComponent weaponFireLogicInstantComponent = currentFireLogicComp as WeaponFireLogicInstantComponent;
		if (IsAutonomousEntity() && attachedWorld.IsRunningClient() && weaponFireLogicInstantComponent != null)
		{
			float3 aimEuler = ClearOnShotProcess();
			List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
			List<float3> bulletDirList = CollectionPool<List<float3>, float3>.Get();
			bool isFromMuzzleSocket = GetIsFromMuzzleSocket();
			GetFireImpactInfo_OneShot(weaponFireLogicInstantComponent, isFromMuzzleSocket, ref impactList, ref aimEuler, isSimulate: false, out var _, out var _, ref bulletDirList);
			float3 startPositionForFiringTrace = GetStartPositionForFiringTrace(isFromMuzzleSocket: true, isSimulate: false);
			if (impactList.Count == 0)
			{
				float3 float5 = math.mul(GetAdjustedAim(aimEuler, float3.zero), float3.forward);
				WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId);
				float3 endPos = startPositionForFiringTrace + float5 * weaponPersistenceConfigData.WeaponRange;
				SetCurrentLaserEntitiesData(startPositionForFiringTrace, endPos);
			}
			else
			{
				float3 hitLocation = impactList[0].HitLocation;
				SetCurrentLaserEntitiesData(startPositionForFiringTrace, hitLocation);
			}
			CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
			CollectionPool<List<float3>, float3>.Release(bulletDirList);
		}
		if (!IsAutonomousEntity())
		{
			return;
		}
		float fireInterval = GetFireInterval(attachedWorld);
		if (fireInterval > 0f && GetStateElapseTime() >= fireInterval && AmmoCanFire())
		{
			bool flag = true;
			float num = dt;
			do
			{
				WeaponFireUtil.AddFireCountValue(attachedEntity);
				WeaponFireUtil.AddFireCountPersistValue(attachedEntity);
				WeaponFireUtil.AddFireCountNeverResetValue(attachedWorld, attachedEntity);
				WeaponFireUtil.FireConsumeAmmo_InstantAndBullet(attachedWorld, attachedEntity, OwnerRoleEntity, weaponFireLogicInstantComponent);
				ElapseMainState(0f - fireInterval);
				num -= fireInterval;
			}
			while (num >= fireInterval && (flag = AmmoCanFire()));
			if ((num < fireInterval) & flag)
			{
				flag = AmmoCanFire();
			}
			if (!flag)
			{
				NoAmmoCantFireTryReload();
				WeaponEndFire_Autonomous();
			}
		}
		ElapseMainState(dt);
	}

	private void SetCurrentLaserEntitiesData(float3 startPos, float3 endPos)
	{
		if (CurrentLaserEntity == null)
		{
			Log.Error("[Weapon] [Laser] SetCurrentLaserEntitiesData | currentLaserEntity == null");
			return;
		}
		LaserDataComponent component = CurrentLaserEntity.GetComponent<LaserDataComponent, Game>();
		if (component != null)
		{
			component.StartPosition = startPos;
			component.EndPosition = endPos;
		}
		else
		{
			Log.Error($"[Weapon] [Laser] SetCurrentLaserEntitiesData | currentLaserEntity = {currentLaserEntityID} No LaserDataComponent");
		}
	}
}

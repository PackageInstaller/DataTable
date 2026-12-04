using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponEffectCue
{
	private WeaponDecalAndHitEffect weaponDecalEffect;

	public WeaponEffectCue()
	{
		weaponDecalEffect = new WeaponDecalAndHitEffect();
	}

	public void ProcessImpactInfo_DecalAndHitEffect(World world, uint weaponId, uint shooterEntityId, List<ImpactInfo> impactList, LRWeaponType lrWeaponType)
	{
		if (!world.IsRunningDedicatedServer())
		{
			for (int i = 0; i < impactList.Count; i++)
			{
				weaponDecalEffect.ProcessWeaponFireDecalAndHitEffect(world, weaponId, shooterEntityId, impactList[i], lrWeaponType);
			}
		}
	}

	public void PlayOneBulletTrackEffectByImpactInfo(World world, InstantHitEvent hitEvent, List<ImpactInfo> impactList)
	{
		if (!world.IsRunningDedicatedServer())
		{
			ImpactInfo impactInfo = impactList[impactList.Count - 1];
			float3 endPos = impactInfo.HitLocation;
			if (impactInfo.bPeneOut)
			{
				endPos = impactInfo.HitLocation - impactInfo.RayDir * 20f;
			}
			PlayOneBulletTrackEffectByStartEndPos(world, hitEvent, endPos);
		}
	}

	public void PlayOneBulletTrackEffectByDir(World world, InstantHitEvent hitEvent, bool dirIsFromCamera = false, bool is1P = true)
	{
		if (!world.IsRunningDedicatedServer())
		{
			float num = 100f;
			float3 endPos = hitEvent.EmissionPoint + hitEvent.TraceDirection * num;
			if (is1P & dirIsFromCamera)
			{
				endPos = CameraUtil.GetWorldCameraPosition(world) + hitEvent.TraceDirection * num;
			}
			PlayOneBulletTrackEffectByStartEndPos(world, hitEvent, endPos);
		}
	}

	public void PlayOneBulletTrackEffectByStartEndPos(World world, InstantHitEvent hitEvent, float3 endPos)
	{
		if (world.IsRunningDedicatedServer())
		{
			return;
		}
		float num = math.distance(hitEvent.EmissionPoint, endPos);
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, hitEvent.WeaponAssetId);
		if (hitEvent.LrWeaponType == LRWeaponType.LeftWeapon)
		{
			if (num < weaponPersistenceConfigData.TrackMinDistanceL)
			{
				return;
			}
		}
		else if (num < weaponPersistenceConfigData.TrackMinDistance)
		{
			return;
		}
		PlayBulletTrackEffect(world, hitEvent.WeaponAssetId, hitEvent.ShooterEntityId, hitEvent.EmissionPoint, endPos, hitEvent.AdditiveType, hitEvent.LrWeaponType);
	}

	private void PlayBulletTrackEffect(World world, uint weaponId, uint shooterEntityId, float3 startPos, float3 endPos, EWeaponUpperAdditiveStateType additiveStateType, LRWeaponType lrWeaponType)
	{
		float3 rotationEuler = quaternion.LookRotationSafe(endPos - startPos, float3.up).ToEular();
		SpawnBulletRayTrackEffect(world, startPos, rotationEuler, endPos, weaponId, shooterEntityId, additiveStateType, lrWeaponType);
	}

	private static void SpawnBulletRayTrackEffect(World world, float3 startPos, float3 rotationEuler, float3 endPos, uint weaponId, uint shooterEntityId, EWeaponUpperAdditiveStateType additiveStateType, LRWeaponType lrWeaponType)
	{
		int randomWeaponFireTrackAssetId = ExportUtil.GetRandomWeaponFireTrackAssetId(world, additiveStateType, weaponId, isTp: true, isSmoke: false, lrWeaponType);
		if (randomWeaponFireTrackAssetId == 0)
		{
			return;
		}
		VFXBallisticSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBallisticSpawnParam>();
		oneObject.VFXIndexId = randomWeaponFireTrackAssetId;
		oneObject.VFXTypeId = 5u;
		oneObject.Position = startPos;
		oneObject.EndPosition = endPos;
		oneObject.SpawnerEntityId = shooterEntityId;
		oneObject.Rotation = quaternion.Euler(rotationEuler);
		oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
		{
			Source = EVFXSpawnSource.Weapon,
			HintID = (int)weaponId
		};
		VFXUtils.SpawnAsyncVFX(world, oneObject);
		if (GameExportDefine.CurrentQuality > QualityForDevice.Low)
		{
			randomWeaponFireTrackAssetId = ExportUtil.GetRandomWeaponFireTrackAssetId(world, additiveStateType, weaponId, isTp: true, isSmoke: true, lrWeaponType);
			if (randomWeaponFireTrackAssetId != 0)
			{
				VFXBallisticSpawnParam oneObject2 = CommonObjectPool.Instance().GetOneObject<VFXBallisticSpawnParam>();
				oneObject2.VFXTypeId = 5u;
				oneObject2.VFXIndexId = randomWeaponFireTrackAssetId;
				oneObject2.SpawnerEntityId = shooterEntityId;
				oneObject2.Position = startPos;
				oneObject2.EndPosition = endPos;
				oneObject2.Rotation = quaternion.Euler(rotationEuler);
				oneObject2.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.Weapon,
					HintID = (int)weaponId
				};
				VFXUtils.SpawnAsyncVFX(world, oneObject2);
			}
		}
	}
}

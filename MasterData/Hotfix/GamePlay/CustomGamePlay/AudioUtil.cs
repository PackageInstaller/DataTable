using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.XGameplay;
using cfg.common;

namespace CustomGamePlay;

public class AudioUtil
{
	public struct LoopAudioInfo
	{
		public bool Active;

		public bool Indoor;

		public bool IsEmptyReload;

		public bool CameraOwner;
	}

	public static IAudioService GetAudioService(World world)
	{
		return world.GetService<IAudioService>(EServiceType.AudioService);
	}

	public static uint PostEvent_u(World world, uint entityId, string eventName)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return 0u;
		}
		Entity entity = world.GetEntity(entityId);
		if (string.IsNullOrEmpty(eventName) || entity == null)
		{
			return 0u;
		}
		return world.GetService<IAudioService>(EServiceType.AudioService)?.PostEvent_u(world, entity, eventName) ?? 0;
	}

	public static uint PostEvent_u(World world, string eventName, float3 position)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return 0u;
		}
		return GetAudioService(world)?.PostEvent_u(world, eventName, position) ?? 0;
	}

	public static void StopPlayingID(World world, uint playingId)
	{
		GetAudioService(world)?.StopPlayingID(playingId);
	}

	public static void PostEvent(World world, uint entityId, string eventName)
	{
		if (world.IsRunningClient() || world.IsRunningSimlateDedicatedServer())
		{
			Entity entity = world.GetEntity(entityId);
			if (!string.IsNullOrEmpty(eventName) && entity != null)
			{
				world.GetService<IAudioService>(EServiceType.AudioService)?.PostEvent(world, entity, eventName);
			}
		}
	}

	public static void PostEvent(World world, string eventName, float3 position)
	{
		if (world.IsRunningClient() || world.IsRunningSimlateDedicatedServer())
		{
			GetAudioService(world)?.PostEvent(world, eventName, position);
		}
	}

	public static void PostGlobalVFXEvent(World world, string eventName)
	{
		if ((world.IsRunningClient() || world.IsRunningSimlateDedicatedServer()) && !string.IsNullOrEmpty(eventName))
		{
			world.GetService<IAudioService>(EServiceType.AudioService)?.PostGlobalVFXEvent(world, eventName);
		}
	}

	public static void PostWeaponNormalEvent(World world, uint entityId, string eventName)
	{
		PostEvent(world, entityId, eventName);
	}

	public static void PostFireSingleEvent(World world, Entity wpEntity, Entity ownerEntity, LRWeaponType lrWeaponType)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null)
		{
			return;
		}
		bool flag = lrWeaponType == LRWeaponType.LeftWeapon;
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		bool flag2 = CameraUtil.IsCameraOwnerEntity(world, ownerEntity.ID);
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData != null && ownerEntity != null)
		{
			string text = string.Empty;
			bool flag3 = service.CheckInAudioTagSpace(world, EAudioTag.InRoom, ownerEntity);
			if (flag3)
			{
				if (flag)
				{
					text = (flag2 ? weaponPersistenceConfigData.FireCloseSoundFpInDoorL : weaponPersistenceConfigData.FireCloseSoundTpInDoorL);
				}
				else
				{
					text = (flag2 ? weaponPersistenceConfigData.FireCloseSoundFpInDoor : weaponPersistenceConfigData.FireCloseSoundTpInDoor);
				}
			}
			if (!flag3 || string.IsNullOrEmpty(text))
			{
				if (flag)
				{
					text = (flag2 ? weaponPersistenceConfigData.FireCloseSoundFpL : weaponPersistenceConfigData.FireCloseSoundTpL);
				}
				else
				{
					text = (flag2 ? weaponPersistenceConfigData.FireCloseSoundFp : weaponPersistenceConfigData.FireCloseSoundTp);
				}
			}
			service.PostFireEvent(world, ownerEntity, text);
			WeaponParamLocalComponent component = wpEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && component.EnergyBuffShot)
			{
				string text2 = null;
				if (flag)
				{
					text2 = (flag2 ? weaponPersistenceConfigData.EnergyBuffFireCloseSoundFpL : weaponPersistenceConfigData.EnergyBuffFireCloseSoundTpL);
				}
				else
				{
					text2 = (flag2 ? weaponPersistenceConfigData.EnergyBuffFireCloseSoundFp : weaponPersistenceConfigData.EnergyBuffFireCloseSoundTp);
				}
				service.PostFireEvent(world, ownerEntity, text2);
			}
		}
		if (flag2)
		{
			PlayFireAmmoExtraAudio(world, ownerEntity, wpEntity);
		}
	}

	public static void PostEnergyFireLoopStartEvent(World world, Entity wpEntity, Entity ownerEntity, ref LoopAudioInfo loopAudioInfo)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service != null)
		{
			uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
			if (weaponPersistenceConfigData != null && ownerEntity != null)
			{
				string empty = string.Empty;
				bool flag = CameraUtil.IsCameraOwnerEntity(world, ownerEntity.ID);
				empty = (flag ? weaponPersistenceConfigData.EnergyBuffFireLoopSoundStartFp : weaponPersistenceConfigData.EnergyBuffFireLoopSoundStartTp);
				FAudioParam audioParam = new FAudioParam(EAudioType.FireLoop, EAudioAction.LoopStart);
				service.PostFireEvent(world, ownerEntity, empty, audioParam);
				loopAudioInfo.CameraOwner = flag;
				loopAudioInfo.Active = true;
			}
		}
	}

	public static void PostEnergyFireLoopStopEvent(World world, Entity wpEntity, Entity ownerEntity, ref LoopAudioInfo loopAudioInfo)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null || wpEntity == null)
		{
			return;
		}
		WeaponTagComponent component = wpEntity.GetComponent<WeaponTagComponent, Game>();
		if (component != null)
		{
			uint weaponId = component.WeaponId;
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
			if (weaponPersistenceConfigData != null && ownerEntity != null)
			{
				string empty = string.Empty;
				empty = (loopAudioInfo.CameraOwner ? weaponPersistenceConfigData.EnergyBuffFireLoopSoundStopFp : weaponPersistenceConfigData.EnergyBuffFireLoopSoundStopTp);
				FAudioParam audioParam = new FAudioParam(EAudioType.FireLoop, EAudioAction.LoopStop);
				service.PostFireEvent(world, ownerEntity, empty, audioParam);
				loopAudioInfo.Active = false;
			}
		}
	}

	public static void PostFireLoopStartEvent(World world, Entity wpEntity, Entity ownerEntity, ref LoopAudioInfo loopAudioInfo)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null)
		{
			return;
		}
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData != null && ownerEntity != null)
		{
			string text = string.Empty;
			bool flag = service.CheckInAudioTagSpace(world, EAudioTag.InRoom, ownerEntity);
			bool flag2 = CameraUtil.IsCameraOwnerEntity(world, ownerEntity.ID);
			if (flag)
			{
				text = (flag2 ? weaponPersistenceConfigData.FireLoopSoundStartFpInDoor : weaponPersistenceConfigData.FireLoopSoundStartTpInDoor);
			}
			if (!flag || string.IsNullOrEmpty(text))
			{
				text = (flag2 ? weaponPersistenceConfigData.FireLoopSoundStartFp : weaponPersistenceConfigData.FireLoopSoundStartTp);
			}
			FAudioParam audioParam = new FAudioParam(EAudioType.FireLoop, EAudioAction.LoopStart);
			service.PostFireEvent(world, ownerEntity, text, audioParam);
			loopAudioInfo.Indoor = flag;
			loopAudioInfo.CameraOwner = flag2;
			loopAudioInfo.Active = true;
		}
	}

	public static void PostFireLoopStopEvent(World world, Entity wpEntity, Entity ownerEntity, ref LoopAudioInfo loopAudioInfo)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null || wpEntity == null)
		{
			return;
		}
		WeaponTagComponent component = wpEntity.GetComponent<WeaponTagComponent, Game>();
		if (component == null)
		{
			return;
		}
		uint weaponId = component.WeaponId;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData != null && ownerEntity != null)
		{
			string text = string.Empty;
			bool indoor = loopAudioInfo.Indoor;
			bool cameraOwner = loopAudioInfo.CameraOwner;
			if (indoor)
			{
				text = (cameraOwner ? weaponPersistenceConfigData.FireLoopSoundStopFpInDoor : weaponPersistenceConfigData.FireLoopSoundStopTpInDoor);
			}
			if (!indoor || string.IsNullOrEmpty(text))
			{
				text = (cameraOwner ? weaponPersistenceConfigData.FireLoopSoundStopFp : weaponPersistenceConfigData.FireLoopSoundStopTp);
			}
			FAudioParam audioParam = new FAudioParam(EAudioType.FireLoop, EAudioAction.LoopStop);
			service.PostFireEvent(world, ownerEntity, text, audioParam);
			loopAudioInfo.Active = false;
		}
	}

	public static void PostFireTailEvent(World world, Entity wpEntity, Entity ownerEntity)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null)
		{
			return;
		}
		uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData != null && ownerEntity != null)
		{
			string text = string.Empty;
			bool flag = service.CheckInAudioTagSpace(world, EAudioTag.InRoom, ownerEntity);
			bool flag2 = CameraUtil.IsCameraOwnerEntity(world, ownerEntity.ID);
			if (flag)
			{
				text = (flag2 ? weaponPersistenceConfigData.FireTailSoundFpInDoor : weaponPersistenceConfigData.FireTailSoundTpInDoor);
			}
			if (!flag || string.IsNullOrEmpty(text))
			{
				text = (flag2 ? weaponPersistenceConfigData.FireTailSoundFp : weaponPersistenceConfigData.FireTailSoundTp);
			}
			service.PostFireEvent(world, ownerEntity, text);
		}
	}

	public static void PostBulletHitEvent(World world, ImpactInfo impactInfo)
	{
		if (world.IsRunningDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service != null && (impactInfo.HitGroup == EHitGroup.Default || (int)impactInfo.HitGroup >= 10))
		{
			PhysicMaterialConfig physicMaterialConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TBPhysicMaterialConfig.Get((int)impactInfo.materialId);
			if (physicMaterialConfig != null && !string.IsNullOrEmpty(physicMaterialConfig.DefaultBulletHitEvent))
			{
				service.PostEvent(world, physicMaterialConfig.DefaultBulletHitEvent, impactInfo.HitLocation);
			}
		}
	}

	public static void PlayFireAmmoExtraAudio(World world, Entity ownerEntity, Entity wpEntity)
	{
		if (!world.IsRunningClient() && !world.IsRunningSimlateDedicatedServer())
		{
			return;
		}
		IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
		if (service == null)
		{
			return;
		}
		BaseFireLogicComponent weaponCurrentFireLogic = WeaponFireUtil.GetWeaponCurrentFireLogic(wpEntity);
		if (weaponCurrentFireLogic == null)
		{
			return;
		}
		FireMode fireMode = weaponCurrentFireLogic.m_FireMode;
		ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(world, wpEntity);
		BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, wpEntity, fireMode);
		ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, wpEntity, ownerEntity, weaponFireLogicValue.ClipAmmoCount);
		float num = (float)(int)weaponClipComponent.GetAmmoCount(fireMode) * 100f / (float)(int)finalMaxClipAmmo;
		if (num < 20f)
		{
			uint weaponId = wpEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
			if (weaponPersistenceConfigData != null && ownerEntity != null)
			{
				string text = string.Empty;
				bool flag = service.CheckInAudioTagSpace(world, EAudioTag.InRoom, ownerEntity);
				CameraUtil.IsCameraOwnerEntity(world, ownerEntity.ID);
				if (flag)
				{
					text = weaponPersistenceConfigData.FireEmptySoundInDoor;
				}
				if (!flag || string.IsNullOrEmpty(text))
				{
					text = weaponPersistenceConfigData.FireEmptySound;
				}
				service.PostFireEvent(world, ownerEntity, text);
			}
		}
		service.SetRTPCValue(world, ownerEntity, "Weapon_Remain_Ammo", num);
	}

	public static void SetRTPCValue(World world, Entity ownerEntity, Entity wpEntity, string rtpcName, float value)
	{
		GetAudioService(world)?.SetRTPCValue(world, ownerEntity, rtpcName, value);
	}

	public static void UpdateWalkingAudio(World world, Entity entity)
	{
		if (world.IsRunningClient() || world.IsRunningSimlateDedicatedServer())
		{
			world.GetService<IAudioService>(EServiceType.AudioService)?.UpdateStepSound(world, entity);
		}
	}

	public static void PendingMonsterAudio(Entity entity, EMonsterAudioType audioType, string audioName)
	{
		if (!string.IsNullOrEmpty(audioName))
		{
			PendingMonsterAudio(entity, new FMonsterPendingAudioWrapper(entity, audioType, audioName));
		}
	}

	public static void PendingMonsterAudioWorldPosition(Entity entity, EMonsterAudioType audioType, string audioName, float3 worldPosition)
	{
		if (!string.IsNullOrEmpty(audioName))
		{
			PendingMonsterAudio(entity, new FMonsterPendingAudioWrapper(entity, audioType, audioName, worldPosition));
		}
	}

	public static void PendingMonsterAudio(Entity entity, FMonsterPendingAudioWrapper pendingAudioWrapper)
	{
		if (!string.IsNullOrEmpty(pendingAudioWrapper.audioName) && PawnUtil.IsMonster(entity))
		{
			entity.GetComponent<MonsterAudioComponent, Game>()?.PendingAudioList.Add(pendingAudioWrapper);
		}
	}

	public static void PostDeathEvent(World world, Entity targetEntity, Entity casterEntity)
	{
		if (!world.IsRunningClient() || targetEntity == null || !PawnUtil.IsRole(targetEntity))
		{
			return;
		}
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		bool flag = cameraOwnerEntityID == casterEntity.ID;
		bool flag2 = cameraOwnerEntityID == targetEntity.ID;
		if (!flag && !flag2)
		{
			return;
		}
		IAudioService audioService = GetAudioService(world);
		if (audioService == null)
		{
			return;
		}
		RoleAvatarInfoComponent component = targetEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		int playerSoundEffectIndex = component.PlayerSoundEffectIndex;
		TbPlayerSoundEffectConfig tbPlayerSoundEffectConfig = service.GetTables().TbPlayerSoundEffectConfig;
		if (tbPlayerSoundEffectConfig == null)
		{
			return;
		}
		PlayerSoundEffectConfig playerSoundEffectConfig = tbPlayerSoundEffectConfig.Get(playerSoundEffectIndex);
		if (playerSoundEffectConfig != null)
		{
			if (flag)
			{
				audioService.PostGlobalVFXEvent(world, playerSoundEffectConfig.KillSound);
			}
			else if (flag2)
			{
				audioService.PostGlobalVFXEvent(world, playerSoundEffectConfig.DeathSound);
			}
		}
	}

	public static void PostRoleBreakArmorEvent(World world, Entity targetEntity, Entity casterEntity)
	{
		if (!world.IsRunningClient() || targetEntity == null || !PawnUtil.IsRole(targetEntity))
		{
			return;
		}
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		bool flag = cameraOwnerEntityID == casterEntity.ID;
		bool flag2 = cameraOwnerEntityID == targetEntity.ID;
		if (!flag && !flag2)
		{
			return;
		}
		IAudioService audioService = GetAudioService(world);
		if (audioService == null)
		{
			return;
		}
		RoleAvatarInfoComponent component = targetEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		IPbConfigService service = world.GetService<IPbConfigService>(EServiceType.PbConfig);
		int playerSoundEffectIndex = component.PlayerSoundEffectIndex;
		TbPlayerSoundEffectConfig tbPlayerSoundEffectConfig = service.GetTables().TbPlayerSoundEffectConfig;
		if (tbPlayerSoundEffectConfig == null)
		{
			return;
		}
		PlayerSoundEffectConfig playerSoundEffectConfig = tbPlayerSoundEffectConfig.Get(playerSoundEffectIndex);
		if (playerSoundEffectConfig != null)
		{
			if (flag)
			{
				audioService.PostGlobalVFXEvent(world, playerSoundEffectConfig.BreakArmorAttacker);
			}
			else if (flag2)
			{
				audioService.PostGlobalVFXEvent(world, playerSoundEffectConfig.BreakArmorVictim);
			}
		}
	}
}

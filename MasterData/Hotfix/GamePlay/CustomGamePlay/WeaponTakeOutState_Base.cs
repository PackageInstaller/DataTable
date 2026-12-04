using CSnap.Core;
using CustomGamePlay.MessageService;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponTakeOutState_Base(CombatActorWeapon combatWeapon, World w) : WeaponFSMState_Base(combatWeapon, w)
{
	private float takeOutTimer;

	private float takeOutTime = 1.2f;

	public override void OnEnter()
	{
		base.OnEnter();
		AddPassiveSkillGroup();
		takeOutTimer = 0f;
		EquipWeaponToPlayer();
		attachedCombatActorWeapon.WeaponActor.SetVisual(value: true);
		if (IsAutonomousEntity() && attachedWorld.IsRunningClient())
		{
			WeaponFireUtil.SetWeaponWorldFOV_Client(attachedWorld, OwnerRoleEntity, attachedEntity, EScopeMode.ScopeDefault);
		}
		if (IsAutonomousEntity())
		{
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(4000u, attachedEntity.ID);
		}
		PlayDeploySound();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		if ((takeOutTimer += dt) >= takeOutTime)
		{
			fsm.RequestStateChange(2);
		}
		if (IsAutonomousEntity())
		{
			ElapseMainState(dt);
		}
		else
		{
			ElapseMainState(dt);
		}
	}

	public override void OnExit()
	{
		base.OnExit();
		StopDeploySound();
	}

	private void PlayDeploySound()
	{
		if (attachedWorld.IsRunningClient() && OwnerRoleEntity != null)
		{
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
			if (weaponPersistenceConfigData != null)
			{
				string eventName = (CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID) ? weaponPersistenceConfigData.DeploySound1P : weaponPersistenceConfigData.DeploySound3P);
				AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, eventName);
			}
		}
	}

	private void StopDeploySound()
	{
		if (attachedWorld.IsRunningClient() && OwnerRoleEntity != null)
		{
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
			if (weaponPersistenceConfigData != null)
			{
				string eventName = (CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID) ? weaponPersistenceConfigData.DeployStopSound1P : weaponPersistenceConfigData.DeployStopSound3P);
				AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, eventName);
			}
		}
	}
}

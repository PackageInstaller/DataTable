#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.HFSM;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

public abstract class WeaponFSMState_Base : State<byte>
{
	protected World attachedWorld;

	protected uint attachedEntityId;

	protected Entity m_attachedEntity;

	protected WeaponFSMComponent m_weaponFsmComp;

	protected CombatActorWeapon attachedCombatActorWeapon;

	protected BaseFireLogicComponent currentFireLogicComp;

	protected WeaponFireLogicData weaponFireLogicData;

	protected WeaponCurrentStateComponent weaponCurrentStateComp;

	protected Entity attachedEntity
	{
		get
		{
			if (attachedWorld != null && attachedEntityId != 0)
			{
				Entity entity = attachedWorld.GetEntity(attachedEntityId);
				if (entity != null)
				{
					return entity;
				}
			}
			return m_attachedEntity;
		}
	}

	protected WeaponFSMComponent weaponFsmComp
	{
		get
		{
			if (attachedEntity != null)
			{
				WeaponFSMComponent component = attachedEntity.GetComponent<WeaponFSMComponent, Game>();
				if (component != null)
				{
					return component;
				}
			}
			return m_weaponFsmComp;
		}
	}

	protected Entity OwnerRoleEntity => attachedCombatActorWeapon.WeaponOwnerEntity;

	protected uint OwnerPlayerEntityID
	{
		get
		{
			if (OwnerRoleEntity.GetComponent<RoleAvatarInfoComponent, Game>() != null)
			{
				return OwnerRoleEntity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId;
			}
			return 0u;
		}
	}

	protected Entity OwnerPlayerEntity => attachedWorld.GetEntity(OwnerPlayerEntityID);

	protected uint WeaponId => attachedEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;

	protected virtual bool NeedResetCurrentStateElapseTimeAndFrameOnEnterAndExit => true;

	protected bool IsCameraOwnerEntity()
	{
		if (OwnerRoleEntity == null)
		{
			return false;
		}
		return CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID);
	}

	protected T GetWeaponFireLogicValue<T>() where T : BaseFireLogicConfigData
	{
		return WeaponConfigManager.Manager.GetWeaponFireLogicValue<T>(attachedWorld, WeaponId, FireMode.First);
	}

	protected BaseFireLogicConfigData GetWeaponFireLogicValue()
	{
		return WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, WeaponId, FireMode.First);
	}

	protected WeaponFSMState_Base(CombatActorWeapon combatActorWeapon, World w)
		: base((Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Action<State<byte, string>>)null, (Func<State<byte, string>, bool>)null, false, false)
	{
		attachedCombatActorWeapon = combatActorWeapon;
		attachedWorld = w;
		attachedEntityId = combatActorWeapon.AttachedEntity.ID;
		m_attachedEntity = combatActorWeapon.AttachedEntity;
		m_weaponFsmComp = combatActorWeapon.AttachedEntity.GetComponent<WeaponFSMComponent, Game>();
		InitializeFireLogicComponent();
		InitializeGetBaseFireLogicData();
		InitializerPlayerCurrentWeaponComponent();
		SetFSMTransition();
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (NeedResetCurrentStateElapseTimeAndFrameOnEnterAndExit)
		{
			ResetCurrentStateElapseTimeAndFrame();
		}
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}

	public override void OnExit()
	{
		base.OnExit();
		if (NeedResetCurrentStateElapseTimeAndFrameOnEnterAndExit)
		{
			ResetCurrentStateElapseTimeAndFrame();
		}
	}

	public virtual void OnClear()
	{
	}

	public bool CanFireWithWillStopFire(World world)
	{
		if (CanFirePartOfWillStopFire(world))
		{
			return CurrentStateCanFire();
		}
		return false;
	}

	protected virtual bool CurrentStateCanFire()
	{
		return WeaponStateUtil.AmmoColdTimeCanFire(attachedWorld, OwnerRoleEntity, attachedEntity);
	}

	public bool AmmoCanFire()
	{
		return WeaponFireUtil.AmmoCanFire(OwnerRoleEntity, attachedEntity, currentFireLogicComp, attachedWorld);
	}

	public virtual bool CanFirePartOfWillStopFire(World world)
	{
		return !attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_WillStopFire;
	}

	public void StartFire()
	{
		CanFirePartOfWillStopFire(attachedWorld);
	}

	protected virtual void SetFSMTransition()
	{
	}

	protected virtual bool IsAutonomousEntity()
	{
		return attachedEntity.IsAutonomousEntity(attachedWorld);
	}

	protected void EquipWeaponToPlayer()
	{
		if (OwnerRoleEntity != null && OwnerRoleEntity.HasTag(63))
		{
			if (attachedCombatActorWeapon != null)
			{
				if (attachedCombatActorWeapon.WeaponOwnerActor == null)
				{
					Log.Error($"[Weapon mesh] [EquipWeaponToPlayer] weapon {attachedEntity?.ID} attachedCombatActorWeapon.WeaponOwnerActor == null");
					return;
				}
				if (!(attachedCombatActorWeapon.WeaponOwnerActor is IBasePawnActor basePawnActor))
				{
					Log.Error($"[Weapon mesh] [EquipWeaponToPlayer] weapon {attachedEntity?.ID} attachedCombatActorWeapon.WeaponOwnerActor as IBasePawnActor == null");
					return;
				}
				basePawnActor.EquipWeaponActorMesh(attachedWorld, attachedCombatActorWeapon.WeaponActor);
				attachedCombatActorWeapon.HasAttachedMeshToOwner = true;
			}
		}
		else if (OwnerRoleEntity == null)
		{
			Log.Error($"[Weapon mesh] [EquipWeaponToPlayer] weapon {attachedEntity?.ID} equip to owner == null");
		}
	}

	protected void CheckEquipWeaponMesh()
	{
		if (!attachedCombatActorWeapon.HasAttachedMeshToOwner)
		{
			EquipWeaponToPlayer();
		}
	}

	public virtual float GetFireInterval(World world)
	{
		float fireIntervalByConfigWithOverheat = GetFireIntervalByConfigWithOverheat(world);
		return WeaponUtil.GetFinalFireInterval(world, OwnerRoleEntity, attachedEntity, fireIntervalByConfigWithOverheat);
	}

	protected float GetFireIntervalByConfig()
	{
		if (weaponFireLogicData != null && weaponFireLogicData.FireLogicData != null)
		{
			return weaponFireLogicData.FireLogicData.FireInterval;
		}
		return 1f;
	}

	protected float GetFireIntervalByConfigWithOverheat(World world)
	{
		float fireInterval = GetFireIntervalByConfig();
		ModifyFireIntervalByOverheat(world, ref fireInterval);
		return fireInterval;
	}

	protected void ModifyFireIntervalByOverheat(World world, ref float fireInterval)
	{
		WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = attachedCombatActorWeapon?.GetWeaponAdditionOverheatComponent();
		WeaponAdditionOverheatConfigData weaponAdditionOverheatConfigData = weaponAdditionOverheatComponent?.OverheatConfigData;
		if (world == null || weaponAdditionOverheatComponent == null || OwnerRoleEntity == null || weaponAdditionOverheatConfigData == null)
		{
			return;
		}
		if (weaponAdditionOverheatComponent.OverheatState == EOverheatState.CompletelyOverheat)
		{
			if (GamePlayStaticUtils.GetFinalPropertyValue(world, OwnerRoleEntity.ID, EPropertyEnum.OverheatCanShoot) >= 1f)
			{
				if (weaponAdditionOverheatConfigData.FiringRateMultipleComplete <= 0f)
				{
					float y = weaponAdditionOverheatComponent.CurrentOverheatPoint * weaponAdditionOverheatConfigData.FiringRateAddPerPointUncomplete;
					y = math.min(weaponAdditionOverheatConfigData.MaxFiringRateAddUncomplete, y);
					y = math.max(0f, y);
					float num = 1f + y;
					fireInterval /= num;
				}
				else
				{
					fireInterval /= weaponAdditionOverheatConfigData.FiringRateMultipleComplete;
				}
			}
			else if (weaponAdditionOverheatConfigData.FiringRateMultipleComplete <= 0f)
			{
				fireInterval = float.PositiveInfinity;
			}
			else
			{
				fireInterval /= weaponAdditionOverheatConfigData.FiringRateMultipleComplete;
			}
		}
		else if (weaponAdditionOverheatComponent.OverheatState == EOverheatState.Normal)
		{
			float y2 = weaponAdditionOverheatComponent.CurrentOverheatPoint * weaponAdditionOverheatConfigData.FiringRateAddPerPointUncomplete;
			y2 = math.min(weaponAdditionOverheatConfigData.MaxFiringRateAddUncomplete, y2);
			y2 = math.max(0f, y2);
			float num2 = 1f + y2;
			fireInterval /= num2;
		}
	}

	private void InitializeFireLogicComponent()
	{
		_ = attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
		currentFireLogicComp = attachedEntity.GetComponent<WeaponParamLocalComponent, Game>().AllFireLogics[0];
	}

	private void InitializerPlayerCurrentWeaponComponent()
	{
		weaponCurrentStateComp = attachedEntity.GetComponent<WeaponCurrentStateComponent, Game>();
	}

	protected void InitializeGetBaseFireLogicData()
	{
		FireMode currentFireMode = attachedEntity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
		weaponFireLogicData = WeaponConfigManager.Manager.GetWeaponFireLogicData(attachedWorld, WeaponId, currentFireMode);
	}

	protected void WeaponGotoStateType<T>(T goToState) where T : Enum
	{
		WeaponManagerUtil.SwitchWeaponState(attachedWorld, attachedEntity, goToState, OwnerRoleEntity);
	}

	protected float GetStateElapseTime()
	{
		return attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().CurrentMainStateElapseTime;
	}

	protected void ElapseMainState(float deltaTime)
	{
		attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>().CurrentMainStateElapseTime += deltaTime;
	}

	protected void ResetCurrentStateElapseTimeAndFrame()
	{
		WeaponFireStateLocalComponent component = attachedEntity.GetComponent<WeaponFireStateLocalComponent, Game>();
		if (component != null)
		{
			component.CurrentMainStateElapseTime = 0f;
			component.CurrentMainStateFrame = 0u;
		}
	}

	protected bool IsSingleFireWeapon()
	{
		if (weaponFireLogicData == null || weaponFireLogicData.FireLogicData == null)
		{
			return true;
		}
		return weaponFireLogicData.FireLogicData.IsSingleShot;
	}

	protected bool AudioRegardAsIsSingleFireWeapon()
	{
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId);
		if (weaponPersistenceConfigData == null)
		{
			Log.Error($"[Weapon] AudioRegardAsIsSingleFireWeapon WeaponId={WeaponId} weaponConfigData == null");
			return true;
		}
		return weaponPersistenceConfigData.AudioRegardAsIsSingleFireWeapon;
	}

	protected void AddPassiveSkillGroup()
	{
		if (attachedWorld.IsRunningDedicatedServer())
		{
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId);
			if (weaponPersistenceConfigData == null)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = attachedEntity.ID;
				passiveGroupFromParams.TargetEntityID = OwnerRoleEntity.ID;
				passiveGroupFromParams.PassiveGroupID = weaponPersistenceConfigData.GunPassiveSkillGroupID;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(attachedWorld, pParams);
			}
		}
	}

	protected void RemovePassiveSkillGroup()
	{
		if (attachedWorld.IsRunningDedicatedServer())
		{
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, WeaponId);
			if (weaponPersistenceConfigData == null)
			{
				PassiveSkillUtils.RemovePassiveSkillGroup(attachedWorld, OwnerRoleEntity.ID, attachedEntity.ID, weaponPersistenceConfigData.GunPassiveSkillGroupID);
			}
		}
	}

	protected bool AmmoIsOverFull()
	{
		ushort ammoCount = WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity).GetAmmoCount(FireMode.First);
		ushort num = WeaponUtil.GetFinalMaxClipAmmo(baseValue: WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, attachedEntity, FireMode.First).ClipAmmoCount, world: attachedWorld, wpEntity: attachedEntity, ownerEntity: OwnerRoleEntity);
		return ammoCount > num;
	}

	protected bool AmmoIsFull()
	{
		ushort ammoCount = WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity).GetAmmoCount(FireMode.First);
		ushort num = WeaponUtil.GetFinalMaxClipAmmo(baseValue: WeaponConfigManager.Manager.GetWeaponFireLogicValue(attachedWorld, attachedEntity, FireMode.First).ClipAmmoCount, world: attachedWorld, wpEntity: attachedEntity, ownerEntity: OwnerRoleEntity);
		return ammoCount >= num;
	}

	protected bool AmmoReachMax()
	{
		if (WeaponUtil.GetCanTacticalReload(weaponFireLogicData.FireLogicData))
		{
			return AmmoIsOverFull();
		}
		return AmmoIsFull();
	}

	public bool CanReload_AmmoNotReachMax()
	{
		return !AmmoReachMax();
	}

	protected bool StateCanReload()
	{
		return !WeaponStateUtil.GetWeaponIsZoomingState(attachedEntity);
	}
}

#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponEntityFactory : EntityFactory
{
	public const string WeaponFireLogicInstantComponentName = "WeaponFireLogicInstantComponent";

	private WeaponSpawnParameters m_SpawnInfo;

	public WeaponEntityFactory()
	{
		SpawnParametersType = typeof(WeaponSpawnParameters);
	}

	protected override void OnPreInitializeEntity(World world, Entity entity)
	{
		m_SpawnInfo = m_SpawnParameter as WeaponSpawnParameters;
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EEntityArchetype.Weapon;
	}

	protected override void OnBeginPlayEntity(World world, Entity wpEntity)
	{
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		uint weaponId = m_SpawnInfo.WeaponId;
		entity.AddComponent<WeaponTagComponent, Game>(1, (WeaponTagComponent comp) =>
		{
			comp.WeaponId = weaponId;
		});
		entity.AddComponent<WeaponCurrentStateComponent, Game>(1, (WeaponCurrentStateComponent comp) =>
		{
			comp.OwnerEntityID = m_SpawnInfo.OwnerEntityId;
			comp.OriginalOwnerPlayerID = m_SpawnInfo.OwnerPlayerId;
		});
		entity.AddComponent<WeaponFireStateComponent, Game>(1, (WeaponFireStateComponent comp) =>
		{
			comp.m_WillStopFire = true;
			comp.m_CurrentFireMode = FireMode.First;
			comp.m_PreFireFlag = false;
		});
		entity.AddComponent<WeaponFSMComponent, Game>(1);
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
	}

	protected override void OnInitComponent_OnlyClient(World world, Entity entity)
	{
		entity.AddComponent<AnimationDataComponent, Game>(1);
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		entity.AddTag(1006);
		entity.AddComponent<WeaponShotChargeComponent>(1);
	}

	protected override void OnClientInitReplicationNetRole(World world, Entity entity)
	{
		if (IsEntityReplicated(entity) && entity.GetComponent<EntityReplicationDataComponent, Game>().BelongedPlayerId == GlobalDatastore.LocalPlayerId)
		{
			entity.GetComponent<ENetRoleComponent, Game>().NetRoleType = ENetRoleType.kRoleAutonomousProxy;
		}
	}

	protected override void OnPostInitializeEntity(World world, Entity entity)
	{
		InitComponent_FromConfig(world, entity);
		InitCombatActorWeaponComponentAndWeaponFSM(world, entity);
	}

	private void InitComponent_FromConfig(World world, Entity entity)
	{
		uint weaponId = entity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponPersistenceConfigComponentData persistenceData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (persistenceData == null)
		{
			Log.Error($"[WeaponEntityFactory] get weapon config failed, weapon id is {weaponId}");
			entity.MarkPendingKill();
			return;
		}
		WeaponParamLocalComponent weaponParamLocalComponent = entity.AddComponent<WeaponParamLocalComponent, Game>(1, (WeaponParamLocalComponent comp) =>
		{
			if (comp.AllFireLogics.Count > 0)
			{
				Log.Error("AddComponent<WeaponParamLocalComponent> wrong, entity.id:" + entity.ID + ", fireLogicComp.count:" + comp.AllFireLogics.Count);
				comp.AllFireLogics.Clear();
			}
			BaseFireLogicComponent baseFireLogicComponent = InitWeaponFireLogicComponent(world, entity, FireMode.First, persistenceData, weaponId);
			comp.AllFireLogics.Add(baseFireLogicComponent);
			if (baseFireLogicComponent == null)
			{
				Log.Error($"[Weapon] First Fire Logic is empty, weaponId = {weaponId}");
			}
			baseFireLogicComponent = InitWeaponFireLogicComponent(world, entity, FireMode.Second, persistenceData, weaponId);
			if (baseFireLogicComponent != null)
			{
				comp.AllFireLogics.Add(baseFireLogicComponent);
			}
			if (comp.AllAdditionFireLogics.Count > 0)
			{
				Log.Error("AddComponent<WeaponParamLocalComponent> wrong, entity.id:" + entity.ID + ", AdditionFireLogicComp.count:" + comp.AllFireLogics.Count);
				comp.AllAdditionFireLogics.Clear();
			}
			InitWeaponAdditionFireLogicComponent(world, entity, FireMode.First, weaponId, ref comp.AllAdditionFireLogics);
		});
		uint ownerEntityId = entity.GetComponent<WeaponCurrentStateComponent, Game>().OwnerEntityID;
		entity.AddComponent(1, (ClipDataComponent comp) =>
		{
			if (world.IsRunningDedicatedServer() || world.IsStandalone)
			{
				comp.OnReset();
				for (int i = 0; i < weaponParamLocalComponent.AllFireLogics.Count; i++)
				{
					BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, (FireMode)i);
					if (weaponFireLogicValue != null)
					{
						Entity entity2 = world.GetEntity(ownerEntityId);
						ushort finalInitCarriedAmmo = WeaponUtil.GetFinalInitCarriedAmmo(world, entity, entity2, weaponId, weaponFireLogicValue.CarriedAmmoCount);
						ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, entity, entity2, weaponFireLogicValue.ClipAmmoCount);
						ushort num = (ushort)weaponFireLogicValue.MaxAmmoCount;
						comp.SetAmmoCount((FireMode)i, 0);
						comp.SetAmmoCount((FireMode)i, finalMaxClipAmmo);
						comp.SetMaxCarriedAmmoCount((FireMode)i, num);
						comp.SetCurrentCarriedAmmoCount((FireMode)i, finalInitCarriedAmmo);
					}
				}
			}
		});
		entity.AddComponent<WeaponFireStateLocalComponent, Game>(1);
		entity.AddComponent<WeaponReloadPercentComponent, Game>(1);
		if (WeaponTypeUtil.WeaponHasScope(world, weaponId))
		{
			entity.AddComponent<WeaponScopeLocalComponent, Game>(1);
		}
		if (WeaponTypeUtil.IsShotGun(weaponId))
		{
			entity.AddComponent<WeaponShotGunStateComponent, Game>(1);
		}
		if (WeaponTypeUtil.IsSniperGun(weaponId))
		{
			entity.AddComponent<WeaponSniperStateComponent, Game>(1);
		}
	}

	private void InitWeaponAdditionFireLogicComponent(World world, Entity entity, FireMode fireMode, uint weaponId, ref List<WeaponAdditionFireLogicComponent> addtionAdditionFireLogicComponents)
	{
		WeaponAdditionOverheatComponent weaponAdditionOverheatComponent = null;
		WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(world, weaponId, fireMode);
		if (weaponFireLogicValue != null && weaponFireLogicValue.AdditionOverheatConfigID != 0)
		{
			weaponAdditionOverheatComponent = new WeaponAdditionOverheatComponent();
			weaponAdditionOverheatComponent.Initialize();
			addtionAdditionFireLogicComponents?.Add(weaponAdditionOverheatComponent);
		}
		WeaponAdditionEnergyBuffComponent weaponAdditionEnergyBuffComponent = null;
		if (weaponFireLogicValue != null && weaponFireLogicValue.AdditionEnergyBuffConfigID != 0)
		{
			weaponAdditionEnergyBuffComponent = new WeaponAdditionEnergyBuffComponent();
			weaponAdditionEnergyBuffComponent.Initialize();
			addtionAdditionFireLogicComponents?.Add(weaponAdditionEnergyBuffComponent);
		}
		WeaponAdditionSpinUpComponent weaponAdditionSpinUpComponent = null;
		if (weaponFireLogicValue != null && weaponFireLogicValue.AdditionSpinUpConfigID != 0)
		{
			weaponAdditionSpinUpComponent = new WeaponAdditionSpinUpComponent();
			weaponAdditionSpinUpComponent.Initialize();
			addtionAdditionFireLogicComponents?.Add(weaponAdditionSpinUpComponent);
		}
		WeaponAdditionChargeComponent weaponAdditionChargeComponent = null;
		if (weaponFireLogicValue != null && weaponFireLogicValue.IsChargingWeapon)
		{
			weaponAdditionChargeComponent = new WeaponAdditionChargeComponent();
			weaponAdditionChargeComponent.Initialize();
			addtionAdditionFireLogicComponents?.Add(weaponAdditionChargeComponent);
		}
	}

	private BaseFireLogicComponent InitWeaponFireLogicComponent(World world, Entity entity, FireMode fireMode, WeaponPersistenceConfigComponentData data, uint weaponId)
	{
		string text = null;
		string text2 = null;
		switch (fireMode)
		{
		case FireMode.First:
			text = data.FireLogicClassName;
			text2 = data.FireLogicClassConfigFileName;
			break;
		case FireMode.Second:
			text = data.SecondaryFireLogicClassName;
			text2 = data.SecondaryFireLogicConfigFileName;
			break;
		default:
			Log.Error("[Weapon] InitWeaponFireLogicComponent failed fireMode = {0}", fireMode);
			return null;
		}
		BaseFireLogicComponent baseFireLogicComponent = null;
		if (!string.IsNullOrEmpty(text))
		{
			if (text.StartsWith("WeaponFireLogicInstantComponent"))
			{
				if (WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, fireMode) is WeaponFireLogicInstantConfigData data2)
				{
					WeaponFireLogicInstantComponent weaponFireLogicInstantComponent = new WeaponFireLogicInstantComponent
					{
						m_FireMode = fireMode,
						FireLogicType = EWeaponFireLogicType.Instant
					};
					PopulateFireLogicInstantDataToComponent(data2, weaponFireLogicInstantComponent);
					baseFireLogicComponent = weaponFireLogicInstantComponent;
				}
			}
			else
			{
				Log.Error("[Weapon] fireLogicConfigFileName = " + text2 + " is wrong!");
			}
		}
		if (baseFireLogicComponent != null)
		{
			WeaponType weaponType = WeaponTypeUtil.GetWeaponType(weaponId);
			baseFireLogicComponent.WeaponType = weaponType;
		}
		return baseFireLogicComponent;
	}

	private void PopulateFireLogicInstantDataToComponent(WeaponFireLogicInstantConfigData data, WeaponFireLogicInstantComponent comp)
	{
		comp.m_ShotFired = 0;
		comp.m_TotalSpread = 0f;
		comp.m_CrosshairSpread = 0f;
		comp.m_bReachUpMax = false;
		comp.m_bReachSideMax = false;
		comp.m_CurrentRecoilDirection = 0;
		comp.m_GetHitPunchAngleXInUse = data.GetHitPunchAngleX;
		comp.m_GetHitPunchAngleXDecreseSpeedInUse = data.GetHitPunchAngleXDecreseSpeed;
		comp.m_bRecoverRecoilByGetHit = false;
		comp.m_ShotSpreadX = 0f;
		comp.m_ShotSpreadY = 0f;
		comp.m_CurrentCrosshairInaccuracy = 0f;
		comp.m_LastStateIdx = 0;
		comp.m_punchAngleOffset = float2.zero;
		comp.m_lastPunchAngle = float3.zero;
		comp.m_remainShotFireAmount = 0f;
		comp.m_PunchAngleRadius = 0f;
		comp.m_LandSpreadValue = 0f;
		comp.m_InAir = false;
		comp.m_mirrorOpenSpread = 0f;
		comp.DistanceList.Clear();
		comp.SpreadList.Clear();
	}

	private void InitCombatActorWeaponComponentAndWeaponFSM(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent, Game>(1);
		uint weaponId = entity.GetComponent<WeaponTagComponent, Game>().WeaponId;
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(world, weaponId);
		if (weaponPersistenceConfigData == null)
		{
			Log.Error($"[Weapon] weaponId={weaponId} persistenceData == null! 错误，阻塞流程，请策划检查武器相关的表 ");
			throw new ArgumentException($"[Weapon] weaponId={weaponId} persistenceData == null! 错误，阻塞流程，请策划检查武器相关的表");
		}
		EWeaponFireLogicType weaponFireLogicType = WeaponTypeUtil.GetWeaponFireLogicType(world, weaponId);
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			string fireLogicClassName = weaponPersistenceConfigData.FireLogicClassName;
			if (fireLogicClassName.StartsWith("WeaponFireLogicInstantComponent"))
			{
				switch (weaponFireLogicType)
				{
				case EWeaponFireLogicType.Instant:
					baseCombatActorComponent.BaseCombatActor = new CombatActorWeapon_Instant(world, entity);
					break;
				case EWeaponFireLogicType.EntityBullet:
					baseCombatActorComponent.BaseCombatActor = new CombatActorWeapon_Bullet(world, entity);
					break;
				case EWeaponFireLogicType.Laser:
					baseCombatActorComponent.BaseCombatActor = new CombatActorWeapon_Laser(world, entity);
					break;
				default:
					Log.Error($"[Weapon] Component of fireLogicType = {weaponFireLogicType} 非法 无法正常创建武器");
					break;
				}
			}
			else
			{
				Log.Error("[Weapon] Component of fireComponentClassName = " + fireLogicClassName + " 非法 无法正常创建武器");
			}
		}
		WeaponFSMComponent component = entity.GetComponent<WeaponFSMComponent, Game>();
		string stateMachineTypeName = weaponPersistenceConfigData.StateMachineTypeName;
		if (!string.IsNullOrEmpty(stateMachineTypeName))
		{
			switch (stateMachineTypeName)
			{
			case "WeaponFSM_Instant":
				component.FSMInstance = new WeaponFSM_Instant(world);
				if (weaponFireLogicType != EWeaponFireLogicType.Instant)
				{
					Log.Error($"[Weapon] fireLogicType = {weaponFireLogicType} 非法 不匹配{stateMachineTypeName}");
				}
				break;
			case "WeaponFSM_Scope":
				component.FSMInstance = new WeaponFSM_Scope(world);
				if (weaponFireLogicType != EWeaponFireLogicType.Instant)
				{
					Log.Error($"[Weapon] fireLogicType = {weaponFireLogicType} 非法 不匹配{stateMachineTypeName}");
				}
				break;
			case "WeaponFSM_Bullet":
				component.FSMInstance = new WeaponFSM_Bullet(world);
				if (weaponFireLogicType != EWeaponFireLogicType.EntityBullet)
				{
					ErrorStateMachineTypeName(entity, weaponFireLogicType, stateMachineTypeName);
				}
				break;
			case "WeaponFSM_Laser":
				component.FSMInstance = new WeaponFSM_Laser(world);
				if (weaponFireLogicType != EWeaponFireLogicType.Laser)
				{
					ErrorStateMachineTypeName(entity, weaponFireLogicType, stateMachineTypeName);
				}
				break;
			case "WeaponFSM_ShotGun":
				component.FSMInstance = new WeaponFSM_ShotGun(world);
				if (weaponFireLogicType != EWeaponFireLogicType.Instant)
				{
					ErrorStateMachineTypeName(entity, weaponFireLogicType, stateMachineTypeName);
				}
				break;
			case "WeaponFSM_Sniper":
				component.FSMInstance = new WeaponFSM_Sniper(world);
				if (weaponFireLogicType != EWeaponFireLogicType.Instant)
				{
					ErrorStateMachineTypeName(entity, weaponFireLogicType, stateMachineTypeName);
				}
				break;
			default:
				Log.Error($"[WeaponFSM]:---{entity?.ID} stateMachineTypeName = {stateMachineTypeName} 非法 无法正常创建武器");
				break;
			}
		}
		else
		{
			Log.Error($"[WeaponFSM]:---{entity?.ID} stateMachineTypeName = {stateMachineTypeName} isEmpty 非法 无法正常创建武器");
		}
		if (component.FSMInstance != null)
		{
			if (!(baseCombatActorComponent.BaseCombatActor is CombatActorWeapon combatActorWeapon))
			{
				Log.Error($"[Weapon] weaponId={weaponId} combatActorWeapon is null! 无法正常创建武器 请策划检查武器相关的表");
				throw new ArgumentException($"[Weapon] combatActorWeaponComponent.BaseCombatActor={baseCombatActorComponent.BaseCombatActor} combatActorWeapon is null");
			}
			component.FSMInstance.Initialize(entity, combatActorWeapon);
		}
	}

	private static void ErrorStateMachineTypeName(Entity entity, EWeaponFireLogicType fireLogicType, string stateMachineTypeName)
	{
		Log.Error($"[WeaponFSM]:ErrorStateMachineTypeName {entity?.ID} fireLogicType = {fireLogicType} 非法 不匹配{stateMachineTypeName}");
	}
}

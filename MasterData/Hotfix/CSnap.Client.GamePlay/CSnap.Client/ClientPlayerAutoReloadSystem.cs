using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientPlayerAutoReloadSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	private Entity _localRoleEntity;

	private Entity _localPlayerEntity;

	private Entity _localWeaponEntity;

	private AutoReloadComponent _autoReloadComponent;

	private AutoReloadConfig _config;

	private GameHandle _inputHandle;

	private IMatcher _localRoleMatcher = Matcher.AllOfTags(1002, 46);

	private bool InitSystem;

	public ClientPlayerAutoReloadSystem()
		: base((IMatcher)Matcher.AllOfTags(1002))
	{
	}

	public void Initialize()
	{
		InitSystem = false;
	}

	public void Init()
	{
		TryGetHandle();
		bool flag = MonoSingleton<GameSettingManager>.Instance.s_AutoReloadMode != 0;
		bool flag2 = MonoSingleton<GameSettingManager>.Instance.s_AutoReloadCustom != 0;
		_autoReloadComponent = GetWorld().GetSingletonComponent<AutoReloadComponent>();
		_config = AssetFacade4Battle.LoadAsset<AutoReloadConfig>("AutoReloadConfig_Default");
		_autoReloadComponent.ClipAmmoCountThresholdPercentage = (float)MonoSingleton<GameSettingManager>.Instance.s_AutoReloadAmmoPercent / 100f;
		if (!flag)
		{
			HudConfig.s_AutoReload_AR = false;
			HudConfig.s_AutoReload_SMG = false;
			HudConfig.s_AutoReload_SG = false;
			HudConfig.s_AutoReload_MG = false;
			HudConfig.s_AutoReload_SR = false;
			HudConfig.s_AutoReload_P = false;
			_autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.Disabled;
		}
		else if (!flag2)
		{
			HudConfig.s_AutoReload_AR = true;
			HudConfig.s_AutoReload_SMG = true;
			HudConfig.s_AutoReload_SG = true;
			HudConfig.s_AutoReload_MG = true;
			HudConfig.s_AutoReload_SR = true;
			HudConfig.s_AutoReload_P = true;
			_autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.EnabledForAll;
		}
		else
		{
			_autoReloadComponent.AutoReloadMode = AutoReloadComponent.AutoReloadModes.CustomByWeaponType;
			HudConfig.s_AutoReload_AR = MonoSingleton<GameSettingManager>.Instance.s_AutoReload_AR != 0;
			HudConfig.s_AutoReload_SMG = MonoSingleton<GameSettingManager>.Instance.s_AutoReload_SMG != 0;
			HudConfig.s_AutoReload_SG = MonoSingleton<GameSettingManager>.Instance.s_AutoReload_SG != 0;
			HudConfig.s_AutoReload_MG = MonoSingleton<GameSettingManager>.Instance.s_AutoReload_MG != 0;
			HudConfig.s_AutoReload_SR = MonoSingleton<GameSettingManager>.Instance.s_AutoReload_SR != 0;
			HudConfig.s_AutoReload_P = MonoSingleton<GameSettingManager>.Instance.s_AutoReload_P != 0;
		}
		AbilityUtils.SetAbilitySprintEndReloadSetting(GetWorld(), MonoSingleton<GameSettingManager>.Instance.s_SprintEndReload != 0);
		AbilityUtils.SetAbilityForbiddenFireEndReloadSetting(GetWorld(), MonoSingleton<GameSettingManager>.Instance.s_ForbiddenFireEndReload != 0);
		HudConfig.s_SafeAutoReloadDelay = MonoSingleton<GameSettingManager>.Instance.s_SafeAutoReloadDelay;
	}

	public override void Execute()
	{
		if (CheckSystemActive() && _localRoleEntity != null && _autoReloadComponent != null)
		{
			if (CheckWeaponActions())
			{
				_autoReloadComponent.LastActionTime = Time.time;
			}
			float num = Time.time - _autoReloadComponent.LastActionTime;
			float num2 = math.max(y: (_config != null) ? _config.time : 0f, x: HudConfig.s_SafeAutoReloadDelay);
			if (num >= num2 && CheckAmmoCount())
			{
				TriggerAutoReload();
			}
		}
	}

	private bool CheckAmmoCount()
	{
		if (_localWeaponEntity != null)
		{
			ClipDataComponent weaponClipComponent = WeaponFireUtil.GetWeaponClipComponent(GetWorld(), _localWeaponEntity);
			float num = (int)WeaponUtil.GetFinalMaxClipAmmo(baseValue: WeaponConfigManager.Manager.GetWeaponFireLogicValue(GetWorld(), _localWeaponEntity, FireMode.First).ClipAmmoCount, world: GetWorld(), wpEntity: _localWeaponEntity, ownerEntity: _localRoleEntity);
			return (float)(int)weaponClipComponent.GetAmmoCount(FireMode.First) / num <= _autoReloadComponent.ClipAmmoCountThresholdPercentage;
		}
		return false;
	}

	private bool CheckSystemActive()
	{
		World world = GetWorld();
		if (!InitSystem)
		{
			Entity[] entities = world.GetContexts().Get<Game>().GetEntities(_localRoleMatcher);
			if (entities == null || entities.Length == 0)
			{
				return false;
			}
			Init();
			InitSystem = true;
		}
		if (_autoReloadComponent == null)
		{
			_autoReloadComponent = GetWorld().GetSingletonComponent<AutoReloadComponent>();
		}
		if (_autoReloadComponent == null)
		{
			return false;
		}
		if (_autoReloadComponent.AutoReloadMode == AutoReloadComponent.AutoReloadModes.Disabled)
		{
			return false;
		}
		_localRoleEntity = PawnUtil.LocalRoleEntity(world);
		if (_localRoleEntity == null)
		{
			return false;
		}
		_localPlayerEntity = PawnUtil.LocalPlayerEntity(world);
		if (_localPlayerEntity == null)
		{
			return false;
		}
		_localWeaponEntity = PawnUtil.GetCurrentWeaponEntity(_localRoleEntity, world, log: false);
		if (_localWeaponEntity == null)
		{
			return false;
		}
		if (!IsAutoReloadActive())
		{
			return false;
		}
		if (!CameraUtil.IsCameraOwnerEntity(world, _localRoleEntity.ID))
		{
			return false;
		}
		return true;
	}

	private bool IsAutoReloadActive()
	{
		switch (_autoReloadComponent.AutoReloadMode)
		{
		case AutoReloadComponent.AutoReloadModes.Disabled:
			return false;
		case AutoReloadComponent.AutoReloadModes.EnabledForAll:
			return true;
		case AutoReloadComponent.AutoReloadModes.CustomByWeaponType:
		{
			MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(_localWeaponEntity);
			if (mainWeaponSubType != MainWeaponSubType2.None && HudConfig.AllWeaponAutoReloadSetting.TryGetValue(mainWeaponSubType, out var value))
			{
				return value;
			}
			break;
		}
		}
		return false;
	}

	private bool CheckWeaponActions()
	{
		if (IsFighting())
		{
			return true;
		}
		if (IsShooting())
		{
			return true;
		}
		if (IsReloading())
		{
			return true;
		}
		if (IsAiming())
		{
			return true;
		}
		if (IsUsingSkill())
		{
			return true;
		}
		return false;
	}

	private void TriggerAutoReload()
	{
		_autoReloadComponent.LastActionTime = Time.time;
		if (_inputHandle == null)
		{
			TryGetHandle();
		}
		_inputHandle?.SetExtraCommand(EInputParam.kReAmmoBtnDownInput);
	}

	private void TryGetHandle()
	{
		_inputHandle = HudConfig.InputGameHandle;
	}

	private bool IsShooting()
	{
		return WeaponStateUtil.GetWeaponIsFireState(_localWeaponEntity);
	}

	private bool IsFighting()
	{
		if (_localPlayerEntity == null)
		{
			return false;
		}
		PlayerCombatComponent playerCombatComponent = _localPlayerEntity?.GetComponent<PlayerCombatComponent, Game>();
		if (playerCombatComponent == null)
		{
			return false;
		}
		return playerCombatComponent.GetPlayerCombatState == EPlayerCombatState.InCombat;
	}

	private bool IsReloading()
	{
		return WeaponStateUtil.GetWeaponIsReloadState(_localWeaponEntity);
	}

	private bool IsAiming()
	{
		return WeaponStateUtil.GetWeaponIsAimState(_localWeaponEntity);
	}

	private bool IsUsingSkill()
	{
		return WeaponStateUtil.GetWeaponIsFireState(_localWeaponEntity);
	}
}

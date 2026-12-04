#define LOG_WARNING
using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponAdditionSpinUpComponent : WeaponAdditionFireLogicComponent
{
	private World _cachedWorld;

	private Entity _roleEntity;

	private Entity _weaponEntity;

	private EnergyProgressComponent _spinUpProgressComponent;

	private bool _cacheFiringState;

	private float _cacheDelayTime;

	public bool FullStateArrive;

	private WeaponAdditionSpinUpConfigData _spinUpConfigData;

	private const int EnergyProgressId = 50007000;

	public float SpinUpPointsTotalAmount
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponSpinUpProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.CurrentValue.MaxFloat;
					}
				}
			}
			return 0f;
		}
	}

	public float CurrentSpinUpPoint
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponSpinUpProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.CurrentProgressValue;
					}
				}
			}
			return 0f;
		}
	}

	public bool UpwardSnap
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponEnergyBuffProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.UpwardSnap;
					}
				}
			}
			return false;
		}
	}

	public bool DownSnap
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponEnergyBuffProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.DownSnap;
					}
				}
			}
			return true;
		}
	}

	public WeaponAdditionSpinUpConfigData SpinUpConfigData
	{
		get
		{
			if (_spinUpConfigData == null)
			{
				if (_cachedWorld == null || _weaponEntity == null)
				{
					return null;
				}
				uint weaponId = _weaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
				_spinUpConfigData = WeaponConfigManager.Manager.GetAdditionSpinUpConfigData(_cachedWorld, weaponId, FireMode.First);
			}
			return _spinUpConfigData;
		}
	}

	public bool IsFull()
	{
		return CurrentSpinUpPoint >= SpinUpPointsTotalAmount;
	}

	public WeaponAdditionSpinUpComponent()
	{
		AdditionFireLogicType = EWeaponAdditionFireLogicType.SpinUp;
	}

	public void Initialize()
	{
	}

	public void InitializeSpinUpProgressComponent(World world, Entity roleEntity)
	{
		_spinUpProgressComponent = roleEntity.GetComponent<EnergyProgressComponent, Game>();
		EnergyProgressUtil.TryInitProgress(world, roleEntity.ID, roleEntity.ID, 50007000, _spinUpProgressComponent, EnergyProgressType.WeaponSpinUpProgress);
		_spinUpProgressComponent.PostRefreshMinMax(EnergyProgressType.WeaponSpinUpProgress);
	}

	private void FiringStateSwitchLogic(bool newState, float deltaTime)
	{
		if (_cacheFiringState != newState)
		{
			_cacheFiringState = newState;
			if (newState)
			{
				SwitchToFiring(deltaTime);
			}
			else
			{
				SwitchToStopFiring(deltaTime);
			}
		}
	}

	private void SwitchToStopFiring(float deltaTime)
	{
		_cacheDelayTime = 0f;
	}

	private void SwitchToFiring(float deltaTime)
	{
		_cacheDelayTime = 0f;
	}

	private void CalculateDelayTime(float deltaTime)
	{
		_cacheDelayTime += deltaTime;
	}

	private bool CheckDelayTimeCondition()
	{
		if (FullStateArrive)
		{
			return _cacheDelayTime >= SpinUpConfigData.FullStateDecreaseDelayTime;
		}
		return _cacheDelayTime >= SpinUpConfigData.PreStateDecreaseDelayTime;
	}

	public void Tick(float deltaTime, World world, Entity roleEntity, Entity weaponEntity)
	{
		_cachedWorld = world;
		_roleEntity = roleEntity;
		_weaponEntity = weaponEntity;
		if (world == null || roleEntity == null || _weaponEntity == null || SpinUpConfigData == null)
		{
			return;
		}
		InitializeSpinUpProgressComponent(world, roleEntity);
		EWeaponMainStateType weaponBaseState = WeaponStateUtil.GetWeaponBaseState(_weaponEntity);
		FiringStateSwitchLogic(weaponBaseState == EWeaponMainStateType.WS_Fire, deltaTime);
		if (weaponBaseState == EWeaponMainStateType.WS_Fire)
		{
			_spinUpProgressComponent?.SetNetSync(EnergyProgressType.WeaponSpinUpProgress, EnergyProgressNetSyncType.UpwardSnap);
			IncreaseValue(world, roleEntity, deltaTime);
		}
		else
		{
			_spinUpProgressComponent?.SetNetSync(EnergyProgressType.WeaponSpinUpProgress, EnergyProgressNetSyncType.DownSnap);
			_ = SpinUpConfigData.PreStateDecreaseDelaySpeed;
			CalculateDelayTime(deltaTime);
			if (CheckDelayTimeCondition())
			{
				DecreaseValue(world, roleEntity, deltaTime);
			}
		}
		if (roleEntity.GetComponent<MovementFSMComponent, Game>().MoveState == EMoveState.DashMove)
		{
			_cacheDelayTime = 0f;
		}
	}

	private void IncreaseValue(World world, Entity roleEntity, float deltaTime)
	{
		float changeVal = SpinUpConfigData.IncreaseSpeed * deltaTime;
		AccumulateSpinUp(world, roleEntity.ID, roleEntity.ID, 50007000, changeVal);
		if (IsFull())
		{
			FullStateArrive = true;
		}
	}

	private void DecreaseValue(World world, Entity roleEntity, float deltaTime)
	{
		if (FullStateArrive)
		{
			float changeVal = (0f - SpinUpConfigData.FullStateDecreaseDelaySpeed) * deltaTime;
			AccumulateSpinUp(world, roleEntity.ID, roleEntity.ID, 50007000, changeVal);
		}
		else
		{
			float changeVal2 = (0f - SpinUpConfigData.PreStateDecreaseDelaySpeed) * deltaTime;
			AccumulateSpinUp(world, roleEntity.ID, roleEntity.ID, 50007000, changeVal2);
		}
		if (CurrentSpinUpPoint <= 0f)
		{
			FullStateArrive = false;
		}
	}

	public void MonoUpdate(float deltaTime)
	{
	}

	private void AccumulateSpinUp(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float changeVal)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			EnergyProgressUtil.AccumulateEnergy(world, targetEntityId, senderEntityId, energyProgressId, changeVal, refreshDecreasePreTime: false);
			return;
		}
		EnergyProgressNetSyncType energyProgressNetSyncType = EnergyProgressNetSyncType.DownSnap;
		if (_roleEntity != null && _cachedWorld != null)
		{
			EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
			if (component != null)
			{
				EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponSpinUpProgress);
				if (energyProgressBase != null)
				{
					energyProgressNetSyncType = energyProgressBase.NetSync;
				}
			}
		}
		if (energyProgressNetSyncType != EnergyProgressNetSyncType.DownSnap)
		{
			EnergyProgressUtil.AccumulateEnergyDirect(world, targetEntityId, senderEntityId, energyProgressId, changeVal, refreshDecreasePreTime: false);
		}
	}

	public float GetCurrentPercent_Client()
	{
		if (SpinUpPointsTotalAmount < 0.1f)
		{
			return 1f;
		}
		return CurrentSpinUpPoint / SpinUpPointsTotalAmount;
	}

	public override void Reset()
	{
		if (_cachedWorld != null && _roleEntity != null && _weaponEntity != null)
		{
			if (_cachedWorld.IsRunningDedicatedServer() || _cachedWorld.IsStandalone)
			{
				float changeVal = 0f - CurrentSpinUpPoint;
				AccumulateSpinUp(_cachedWorld, _roleEntity.ID, _weaponEntity.ID, 50007000, changeVal);
			}
		}
		else
		{
			Log.Warning($"[Overheat] Reset | _cachedWorld={_cachedWorld} _roleEntity={_roleEntity?.ID} _weaponEntity={_weaponEntity?.ID}");
		}
		_cacheFiringState = false;
		_cacheDelayTime = 0f;
		FullStateArrive = false;
	}
}

#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class WeaponAdditionOverheatComponent : WeaponAdditionFireLogicComponent
{
	private World _cachedWorld;

	private Entity _roleEntity;

	private Entity _weaponEntity;

	private float _currentElapseTime;

	private float _totalElapseTime;

	private bool _interPolationEnd = true;

	private float _lastFrameCompValue;

	private uint _lastOnRepFrameCount;

	public float StopFireTimer;

	public bool bIsDecreasing;

	private EnergyProgressComponent _energyProgressComponent;

	public float LastCurrentOverheatPoint;

	private WeaponAdditionOverheatConfigData _overheatConfigData;

	private const int EnergyProgressId = 50005000;

	public float OverheatPointsTotalAmount
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.CurrentValue.MaxFloat;
					}
				}
			}
			return 0f;
		}
	}

	public float CurrentOverheatPoint
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.CurrentProgressValue;
					}
				}
			}
			return 0f;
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
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.DownSnap;
					}
				}
			}
			return true;
		}
	}

	public EnergyProgressNetSyncType NetSync
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
					if (energyProgressBase != null)
					{
						return energyProgressBase.NetSync;
					}
				}
			}
			return EnergyProgressNetSyncType.DownSnap;
		}
		set
		{
			_energyProgressComponent?.SetNetSync(EnergyProgressType.WeaponOverheatProgress, value);
		}
	}

	public EOverheatState OverheatState
	{
		get
		{
			if (_roleEntity != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
					if (energyProgressBase != null)
					{
						return (EOverheatState)energyProgressBase.ProgressStateType;
					}
				}
			}
			return EOverheatState.Normal;
		}
	}

	public WeaponAdditionOverheatConfigData OverheatConfigData
	{
		get
		{
			if (_overheatConfigData == null)
			{
				if (_cachedWorld == null || _weaponEntity == null)
				{
					return null;
				}
				uint weaponId = _weaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
				_overheatConfigData = WeaponConfigManager.Manager.GetAdditionOverheatConfigData(_cachedWorld, weaponId, FireMode.First);
			}
			return _overheatConfigData;
		}
	}

	public WeaponAdditionOverheatComponent()
	{
		AdditionFireLogicType = EWeaponAdditionFireLogicType.Overheat;
	}

	public void Initialize()
	{
	}

	public void InitializeEnergyProgressComponent(World world, Entity roleEntity)
	{
		_energyProgressComponent = roleEntity.GetComponent<EnergyProgressComponent, Game>();
		EnergyProgressUtil.TryInitProgress(world, roleEntity.ID, roleEntity.ID, 50005000, _energyProgressComponent, EnergyProgressType.WeaponOverheatProgress);
		_energyProgressComponent.PostRefreshMinMax(EnergyProgressType.WeaponOverheatProgress);
	}

	public void Tick(float deltaTime, World world, Entity roleEntity, Entity weaponEntity)
	{
		_cachedWorld = world;
		_roleEntity = roleEntity;
		_weaponEntity = weaponEntity;
		if (world == null || roleEntity == null || _weaponEntity == null)
		{
			return;
		}
		EWeaponMainStateType weaponBaseState = WeaponStateUtil.GetWeaponBaseState(_weaponEntity);
		if (OverheatConfigData != null)
		{
			InitializeEnergyProgressComponent(world, roleEntity);
			if (weaponBaseState == EWeaponMainStateType.WS_Fire)
			{
				TickInFire(world, deltaTime, roleEntity);
			}
			else
			{
				TickInNotFire(world, deltaTime, roleEntity, _weaponEntity);
			}
			CheckAndUpdateOverheatState();
			TickSound(world, roleEntity, weaponEntity);
			LastCurrentOverheatPoint = CurrentOverheatPoint;
		}
	}

	private void TickSound(World world, Entity roleEntity, Entity weaponEntity)
	{
		if (!world.IsRunningClient() || !roleEntity.IsAutonomousEntity(world))
		{
			return;
		}
		WeaponPersistenceConfigInstantData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData<WeaponPersistenceConfigInstantData>(world, weaponEntity);
		int triggerSoundOverheatPercent = weaponPersistenceConfigData.TriggerSoundOverheatPercent;
		if (CurrentOverheatPoint > LastCurrentOverheatPoint)
		{
			if (CurrentOverheatPoint >= (float)triggerSoundOverheatPercent && LastCurrentOverheatPoint < (float)triggerSoundOverheatPercent)
			{
				AudioUtil.PostWeaponNormalEvent(world, roleEntity.ID, weaponPersistenceConfigData.OverheatTriggerStartSound);
			}
			if ((double)CurrentOverheatPoint + 0.1 > (double)OverheatPointsTotalAmount && LastCurrentOverheatPoint < OverheatPointsTotalAmount)
			{
				AudioUtil.PostWeaponNormalEvent(world, roleEntity.ID, weaponPersistenceConfigData.OverheatTriggerFullSound);
			}
		}
		else if (CurrentOverheatPoint < LastCurrentOverheatPoint && ((CurrentOverheatPoint <= (float)triggerSoundOverheatPercent && LastCurrentOverheatPoint > (float)triggerSoundOverheatPercent) || (CurrentOverheatPoint < (float)triggerSoundOverheatPercent && LastCurrentOverheatPoint >= (float)triggerSoundOverheatPercent)))
		{
			AudioUtil.PostWeaponNormalEvent(world, roleEntity.ID, weaponPersistenceConfigData.OverheatTriggerStopSound);
		}
		float currentPercent_Client = GetCurrentPercent_Client();
		AudioUtil.SetRTPCValue(world, roleEntity, weaponEntity, weaponPersistenceConfigData.OverheatRTPCSound, currentPercent_Client * 100f);
	}

	public void TickInFire(World world, float deltaTime, Entity roleEntity)
	{
		StopFireTimer = 0f;
		StopDecrease();
		if (!roleEntity.HasTag(35))
		{
			NetSync = EnergyProgressNetSyncType.UpwardSnap;
		}
	}

	public void TickInNotFire(World world, float deltaTime, Entity playerEntity, Entity weaponEntity)
	{
		StopFireTimer += deltaTime;
		CheckStartDecreaseTime();
		DecreaseWithSafeCheck(deltaTime, world, playerEntity, weaponEntity);
		if (!playerEntity.HasTag(35))
		{
			NetSync = EnergyProgressNetSyncType.UpwardSnap;
		}
		else
		{
			TryReStartNetSync();
		}
	}

	private void TryReStartNetSync()
	{
		if (_roleEntity != null && _cachedWorld != null)
		{
			NetSync = EnergyProgressNetSyncType.UpwardSnap;
		}
	}

	private void CheckStartDecreaseTime()
	{
		if (OverheatState == EOverheatState.CompletelyOverheat && StopFireTimer > OverheatConfigData.StartDecreaseTimeComplete)
		{
			StartDecrease();
		}
		else if (OverheatState == EOverheatState.Normal && StopFireTimer > OverheatConfigData.StartDecreaseTimeUncomplete)
		{
			StartDecrease();
		}
	}

	private void StartDecrease()
	{
		bIsDecreasing = true;
	}

	private void StopDecrease()
	{
		bIsDecreasing = false;
	}

	private void DecreaseWithSafeCheck(float deltaTime, World world, Entity roleEntity, Entity weaponEntity)
	{
		if (bIsDecreasing)
		{
			if (CurrentOverheatPoint <= 0f)
			{
				StopDecrease();
				return;
			}
			float decreaseSpeed = GetDecreaseSpeed();
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntity.ID, EPropertyEnum.OverheatDecreaseRate);
			float changeVal = (0f - decreaseSpeed * finalPropertyValue) * deltaTime;
			AccumulateEnergy(world, roleEntity.ID, weaponEntity.ID, 50005000, changeVal);
		}
	}

	private void AccumulateEnergy(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float changeVal)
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
				EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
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

	private float GetDecreaseSpeed()
	{
		float result = 0f;
		switch (OverheatState)
		{
		case EOverheatState.Normal:
			result = OverheatConfigData.StartDecreaseSpeedUncomplete;
			break;
		case EOverheatState.CompletelyOverheat:
			result = OverheatConfigData.StartDecreaseSpeedComplete;
			break;
		}
		return result;
	}

	public void OnOneShot_Autonomous(World world, Entity roleEntity, Entity weaponEntity)
	{
		if (OverheatConfigData != null)
		{
			float oneShotAccumulateAmount = OverheatConfigData.OneShotAccumulateAmount;
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, roleEntity.ID, EPropertyEnum.OverheatAddRate);
			oneShotAccumulateAmount *= 1f + finalPropertyValue;
			AccumulateEnergy(world, roleEntity.ID, weaponEntity.ID, 50005000, oneShotAccumulateAmount);
		}
	}

	public float GetCurrentPercent_Client()
	{
		if (OverheatPointsTotalAmount < 0.1f)
		{
			return 1f;
		}
		return CurrentOverheatPoint / OverheatPointsTotalAmount;
	}

	private void CheckAndUpdateOverheatState()
	{
		if (_cachedWorld == null || (!_cachedWorld.IsRunningDedicatedServer() && !_cachedWorld.IsStandalone && DownSnap) || _roleEntity == null)
		{
			return;
		}
		EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
		if (component == null)
		{
			return;
		}
		EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponOverheatProgress);
		if (energyProgressBase == null)
		{
			return;
		}
		switch ((EOverheatState)energyProgressBase.ProgressStateType)
		{
		case EOverheatState.Normal:
			if (CurrentOverheatPoint >= OverheatPointsTotalAmount && GamePlayStaticUtils.GetFinalPropertyValue(_cachedWorld, _roleEntity.ID, EPropertyEnum.OverheatCanShoot) <= 0f)
			{
				energyProgressBase.ProgressStateType = 1u;
			}
			break;
		case EOverheatState.CompletelyOverheat:
			if (CurrentOverheatPoint <= 0f || GamePlayStaticUtils.GetFinalPropertyValue(_cachedWorld, _roleEntity.ID, EPropertyEnum.OverheatCanShoot) > 0f)
			{
				energyProgressBase.ProgressStateType = 0u;
			}
			break;
		}
	}

	public float CalculateOverheatDamageCoeff()
	{
		if (OverheatConfigData == null)
		{
			return 1f;
		}
		if (OverheatConfigData.DamageAddPointRange == null || OverheatConfigData.DamageCoeff == null)
		{
			return 1f;
		}
		if (OverheatConfigData.DamageAddPointRange.Count != 0)
		{
			if (OverheatConfigData.DamageAddPointRange.Count == OverheatConfigData.DamageCoeff.Count)
			{
				int num = OverheatConfigData.DamageAddPointRange.Count;
				for (int i = 0; i < OverheatConfigData.DamageAddPointRange.Count; i++)
				{
					if (OverheatConfigData.DamageAddPointRange[i] > CurrentOverheatPoint)
					{
						num = i;
						break;
					}
				}
				if (num > 0)
				{
					return OverheatConfigData.DamageCoeff[num - 1];
				}
				return 1f;
			}
			Log.Error($"请策划检查配置：weapon={_weaponEntity?.ID} OverheatConfigData DamageAddPointRange、DamageCoeff数组数量不一致");
		}
		if (OverheatState == EOverheatState.Normal)
		{
			return 1f + CurrentOverheatPoint * OverheatConfigData.DamageAddPerPointUncomplete;
		}
		return 1f;
	}

	public override void Reset()
	{
		if (_cachedWorld != null && _roleEntity != null && _weaponEntity != null)
		{
			if (_cachedWorld.IsRunningDedicatedServer() || _cachedWorld.IsStandalone)
			{
				float changeVal = 0f - CurrentOverheatPoint;
				AccumulateEnergy(_cachedWorld, _roleEntity.ID, _weaponEntity.ID, 50005000, changeVal);
			}
		}
		else
		{
			Log.Warning($"[Overheat] Reset | _cachedWorld={_cachedWorld} _roleEntity={_roleEntity?.ID} _weaponEntity={_weaponEntity?.ID}");
		}
	}
}

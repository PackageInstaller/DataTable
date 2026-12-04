#define LOG_WARNING
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class WeaponAdditionChargeComponent : WeaponAdditionFireLogicComponent
{
	private World _cachedWorld;

	private Entity _roleEntity;

	private Entity _weaponEntity;

	private EnergyProgressComponent _energyProgressComponent;

	public bool IsChargeValueValid;

	public bool IsCancelCharge;

	private const int EnergyProgressId = 50008000;

	public float EnergyPointsTotalAmount
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.ChargeDamageMultiplier);
					if (energyProgressBase != null)
					{
						return energyProgressBase.CurrentValue.MaxFloat;
					}
				}
			}
			return 0f;
		}
	}

	public float MinChargeDamageMultiplierPoint
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.ChargeDamageMultiplier);
					if (energyProgressBase != null)
					{
						return energyProgressBase.CurrentValue.MinFloat;
					}
				}
			}
			return 0f;
		}
	}

	public float CurrentChargeDamageMultiplierPoint
	{
		get
		{
			if (_roleEntity != null && _cachedWorld != null)
			{
				EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
				if (component != null)
				{
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.ChargeDamageMultiplier);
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
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.ChargeDamageMultiplier);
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
					EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.ChargeDamageMultiplier);
					if (energyProgressBase != null)
					{
						return energyProgressBase.DownSnap;
					}
				}
			}
			return true;
		}
	}

	public WeaponAdditionChargeComponent()
	{
		AdditionFireLogicType = EWeaponAdditionFireLogicType.Charge;
	}

	public void Initialize()
	{
	}

	public void InitializeEnergyProgressComponent(World world, Entity roleEntity)
	{
		_energyProgressComponent = roleEntity.GetComponent<EnergyProgressComponent, Game>();
		EnergyProgressUtil.TryInitProgress(world, roleEntity.ID, roleEntity.ID, 50008000, _energyProgressComponent, EnergyProgressType.ChargeDamageMultiplier);
		_energyProgressComponent.PostRefreshMinMax(EnergyProgressType.ChargeDamageMultiplier);
	}

	public void Tick(float deltaTime, World world, Entity roleEntity, Entity weaponEntity)
	{
		_cachedWorld = world;
		_roleEntity = roleEntity;
		_weaponEntity = weaponEntity;
		if (world != null && roleEntity != null && _weaponEntity != null)
		{
			InitializeEnergyProgressComponent(world, roleEntity);
			if (roleEntity.HasTag(35))
			{
				_energyProgressComponent?.SetNetSync(EnergyProgressType.ChargeDamageMultiplier, EnergyProgressNetSyncType.DownSnap);
			}
			else
			{
				_energyProgressComponent?.SetNetSync(EnergyProgressType.ChargeDamageMultiplier, EnergyProgressNetSyncType.UpwardSnap);
			}
			EWeaponMainStateType weaponBaseState = WeaponStateUtil.GetWeaponBaseState(_weaponEntity);
			if (weaponBaseState != EWeaponMainStateType.WS_Charging && weaponBaseState != EWeaponMainStateType.WS_Fire)
			{
				ResetValue();
			}
		}
	}

	public void MonoUpdate(float deltaTime)
	{
	}

	private void AccumulateEnergy(World world, uint targetEntityId, uint senderEntityId, int energyProgressId, float changeVal)
	{
		if ((world.IsRunningDedicatedServer() || world.IsStandalone) && _roleEntity.HasTag(35))
		{
			EnergyProgressUtil.AccumulateEnergy(world, targetEntityId, senderEntityId, energyProgressId, changeVal, refreshDecreasePreTime: false);
			return;
		}
		EnergyProgressNetSyncType energyProgressNetSyncType = EnergyProgressNetSyncType.UpwardSnap;
		if (_roleEntity != null && _cachedWorld != null)
		{
			EnergyProgressComponent component = _roleEntity.GetComponent<EnergyProgressComponent, Game>();
			if (component != null)
			{
				EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.ChargeDamageMultiplier);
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

	public void Accumulate(World world, Entity roleEntity, float changeVal)
	{
		AccumulateEnergy(world, roleEntity.ID, roleEntity.ID, 50008000, changeVal);
	}

	public float GetCurrentPercent_Client()
	{
		if (EnergyPointsTotalAmount < 0.1f)
		{
			return 1f;
		}
		return CurrentChargeDamageMultiplierPoint / EnergyPointsTotalAmount;
	}

	public void ResetValue()
	{
		if (_cachedWorld != null && _roleEntity != null && _weaponEntity != null)
		{
			float num = -9999999f;
			if (num != 0f)
			{
				AccumulateEnergy(_cachedWorld, _roleEntity.ID, _weaponEntity.ID, 50008000, num);
			}
		}
	}

	public override void Reset()
	{
		if (_cachedWorld != null && _roleEntity != null && _weaponEntity != null)
		{
			if (_cachedWorld.IsRunningDedicatedServer() || _cachedWorld.IsStandalone)
			{
				float num = 0f - CurrentChargeDamageMultiplierPoint;
				if (num != 0f)
				{
					AccumulateEnergy(_cachedWorld, _roleEntity.ID, _weaponEntity.ID, 50008000, num);
				}
			}
		}
		else
		{
			Log.Warning($"[Overheat] Reset | _cachedWorld={_cachedWorld} _roleEntity={_roleEntity?.ID} _weaponEntity={_weaponEntity?.ID}");
		}
		IsChargeValueValid = false;
		IsCancelCharge = false;
	}
}

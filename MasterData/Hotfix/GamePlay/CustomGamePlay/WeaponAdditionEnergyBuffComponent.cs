#define LOG_WARNING
using CSnap.Core;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class WeaponAdditionEnergyBuffComponent : WeaponAdditionFireLogicComponent
{
	private World _cachedWorld;

	private Entity _roleEntity;

	private Entity _weaponEntity;

	private EnergyProgressComponent _energyProgressComponent;

	private uint _stopWalkFrame;

	private bool _isWalk;

	private WeaponAdditionEnergyBuffConfigData _energyBuffConfigData;

	private const int EnergyProgressId = 50006000;

	public float EnergyPointsTotalAmount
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
						return energyProgressBase.CurrentValue.MaxFloat;
					}
				}
			}
			return 0f;
		}
	}

	public float CurrentEnergyBuffPoint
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

	public WeaponAdditionEnergyBuffConfigData EnergyBuffConfigData
	{
		get
		{
			if (_energyBuffConfigData == null)
			{
				if (_cachedWorld == null || _weaponEntity == null)
				{
					return null;
				}
				uint weaponId = _weaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
				_energyBuffConfigData = WeaponConfigManager.Manager.GetAdditionEnergyBuffConfigData(_cachedWorld, weaponId, FireMode.First);
			}
			return _energyBuffConfigData;
		}
	}

	public WeaponAdditionEnergyBuffComponent()
	{
		AdditionFireLogicType = EWeaponAdditionFireLogicType.EnergyBuff;
	}

	public void Initialize()
	{
	}

	public void InitializeEnergyProgressComponent(World world, Entity roleEntity)
	{
		_energyProgressComponent = roleEntity.GetComponent<EnergyProgressComponent, Game>();
		EnergyProgressUtil.TryInitProgress(world, roleEntity.ID, roleEntity.ID, 50006000, _energyProgressComponent, EnergyProgressType.WeaponEnergyBuffProgress);
		_energyProgressComponent.PostRefreshMinMax(EnergyProgressType.WeaponEnergyBuffProgress);
	}

	public void Tick(float deltaTime, World world, Entity roleEntity, Entity weaponEntity)
	{
		_cachedWorld = world;
		_roleEntity = roleEntity;
		_weaponEntity = weaponEntity;
		if (world == null || roleEntity == null || _weaponEntity == null || EnergyBuffConfigData == null)
		{
			return;
		}
		InitializeEnergyProgressComponent(world, roleEntity);
		EWeaponMainStateType weaponBaseState = WeaponStateUtil.GetWeaponBaseState(_weaponEntity);
		if (roleEntity.HasTag(35))
		{
			_energyProgressComponent?.SetNetSync(EnergyProgressType.WeaponEnergyBuffProgress, EnergyProgressNetSyncType.DownSnap);
		}
		else
		{
			_energyProgressComponent?.SetNetSync(EnergyProgressType.WeaponEnergyBuffProgress, EnergyProgressNetSyncType.UpwardSnap);
		}
		if (roleEntity.GetComponent<MovementFSMComponent, Game>().MoveState == EMoveState.Walk)
		{
			_isWalk = true;
			float changeVal = EnergyBuffConfigData.RecoverAmount * deltaTime;
			if (weaponBaseState != EWeaponMainStateType.WS_Fire)
			{
				AccumulateEnergy(world, roleEntity.ID, roleEntity.ID, 50006000, changeVal);
			}
			return;
		}
		if (_isWalk)
		{
			_stopWalkFrame = world.CommandFrame;
		}
		_isWalk = false;
		if ((float)(world.CommandFrame - _stopWalkFrame) * world.ConstantCommandFrameInterval > EnergyBuffConfigData.DecreaseDelayTime)
		{
			float num = EnergyBuffConfigData.DecreaseAmount * deltaTime;
			if (weaponBaseState != EWeaponMainStateType.WS_Fire)
			{
				AccumulateEnergy(world, roleEntity.ID, roleEntity.ID, 50006000, 0f - num);
			}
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
				EnergyProgressBase energyProgressBase = component.TryFindEnergyProgressBase(EnergyProgressType.WeaponEnergyBuffProgress);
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
		if (EnergyPointsTotalAmount < 0.1f)
		{
			return 1f;
		}
		return CurrentEnergyBuffPoint / EnergyPointsTotalAmount;
	}

	public float CalculateEnergyDamageCoeff(World world, Entity roleEntity, Entity weaponEntity)
	{
		WeaponParamLocalComponent component = weaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
		if (CurrentEnergyBuffPoint >= 1f)
		{
			WeaponStateUtil.GetWeaponBaseState(_weaponEntity);
			if (!roleEntity.HasTag(35))
			{
				_energyProgressComponent?.SetNetSync(EnergyProgressType.WeaponEnergyBuffProgress, EnergyProgressNetSyncType.UpwardSnap);
			}
			if (EnergyBuffConfigData == null)
			{
				return 1f;
			}
			int num = -1;
			AccumulateEnergy(world, roleEntity.ID, weaponEntity.ID, 50006000, num);
			if (component != null)
			{
				component.EnergyBuffShot = true;
			}
			return 1f + EnergyBuffConfigData.IncreaseDmgRate;
		}
		if (component != null)
		{
			component.EnergyBuffShot = false;
		}
		return 1f;
	}

	public override void Reset()
	{
		if (_cachedWorld != null && _roleEntity != null && _weaponEntity != null)
		{
			if (_cachedWorld.IsRunningDedicatedServer() || _cachedWorld.IsStandalone)
			{
				float changeVal = 0f - CurrentEnergyBuffPoint;
				AccumulateEnergy(_cachedWorld, _roleEntity.ID, _weaponEntity.ID, 50006000, changeVal);
			}
		}
		else
		{
			Log.Warning($"[Overheat] Reset | _cachedWorld={_cachedWorld} _roleEntity={_roleEntity?.ID} _weaponEntity={_weaponEntity?.ID}");
		}
		_isWalk = false;
		_stopWalkFrame = 0u;
	}
}
